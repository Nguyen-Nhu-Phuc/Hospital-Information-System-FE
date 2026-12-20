using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Billing
{
    public partial class BillingPage : BasePage
    {
        protected override string RequiredPermission => "billing.read";
        protected override string ActiveNavKey => "billing";
        protected bool CanWrite => PermissionService.HasPermission("billing.write");

        protected async void Page_Load(object sender, EventArgs e)
        {
            pnlCreateInvoice.Visible = CanWrite;
            pnlFinancialActions.Visible = CanWrite;
            if (!IsPostBack)
            {
                var id = ParseQueryGuid("invoiceId");
                if (id != Guid.Empty) { txtInvoiceId.Text = id.ToString(); await LoadInvoiceAsync(id); }
            }
        }

        protected async void btnCreateInvoice_Click(object sender, EventArgs e)
        {
            Guid encId, svcId;
            int qty;
            if (!Guid.TryParse(txtNewEncounterId.Text.Trim(), out encId))
            {
                alertBanner.ShowError("GUID lượt khám không hợp lệ.");
                return;
            }
            var services = new List<object>();
            if (Guid.TryParse(txtServiceId.Text.Trim(), out svcId) && int.TryParse(txtServiceQty.Text, out qty) && qty > 0)
            {
                services.Add(new { serviceId = svcId, quantity = qty });
            }
            var res = await new BillingApiService().CreateInvoiceAsync(encId, services);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtInvoiceId.Text = res.Data.Id.ToString();
                alertBanner.ShowSuccess($"Đã lập hóa đơn {res.Data.Id}.");
                await LoadInvoiceAsync(res.Data.Id);
            }
        }

        protected async void btnLoadInvoice_Click(object sender, EventArgs e)
        {
            Guid id;
            if (Guid.TryParse(txtInvoiceId.Text.Trim(), out id)) await LoadInvoiceAsync(id);
            else alertBanner.ShowError("GUID hóa đơn không hợp lệ.");
        }

        protected async void btnVoidInvoice_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtInvoiceId.Text.Trim(), out id)) return;
            var res = await new BillingApiService().VoidInvoiceAsync(id);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowWarning("Đã hủy hóa đơn."); await LoadInvoiceAsync(id); }
        }

        protected async void btnPay_Click(object sender, EventArgs e)
        {
            Guid id; decimal amount;
            if (!Guid.TryParse(txtInvoiceId.Text.Trim(), out id) || !decimal.TryParse(txtPayAmount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0)
            {
                alertBanner.ShowError("Số tiền thanh toán không hợp lệ.");
                return;
            }
            var res = await new BillingApiService().RecordPaymentAsync(id, amount, ddlPayMethod.SelectedValue, FormatHelper.NewIdempotencyKey("pay"));
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã ghi nhận thanh toán."); await LoadInvoiceAsync(id); }
        }

        protected async void btnRefund_Click(object sender, EventArgs e)
        {
            Guid id; decimal amount;
            if (!Guid.TryParse(txtInvoiceId.Text.Trim(), out id) || !decimal.TryParse(txtRefundAmount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0 || string.IsNullOrWhiteSpace(txtRefundReason.Text))
            {
                alertBanner.ShowError("Vui lòng nhập số tiền hoàn và lý do.");
                return;
            }
            var res = await new BillingApiService().RecordRefundAsync(id, amount, txtRefundReason.Text.Trim(), FormatHelper.NewIdempotencyKey("ref"));
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowWarning("Đã ghi nhận hoàn tiền."); await LoadInvoiceAsync(id); }
        }

        protected async void btnAdjust_Click(object sender, EventArgs e)
        {
            Guid id; decimal amount;
            if (!Guid.TryParse(txtInvoiceId.Text.Trim(), out id) || !decimal.TryParse(txtAdjAmount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0 || string.IsNullOrWhiteSpace(txtAdjReason.Text))
            {
                alertBanner.ShowError("Vui lòng nhập số tiền điều chỉnh và lý do.");
                return;
            }
            var res = await new BillingApiService().AddAdjustmentAsync(id, ddlAdjKind.SelectedValue, amount, txtAdjReason.Text.Trim(), FormatHelper.NewIdempotencyKey("adj"), null, null);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã ghi nhận bút toán điều chỉnh."); await LoadInvoiceAsync(id); }
        }

        protected async void rptPayments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Guid invId, payId;
            if (e.CommandName != "ReversePayment" || !Guid.TryParse(txtInvoiceId.Text.Trim(), out invId) || !Guid.TryParse(e.CommandArgument as string, out payId)) return;
            var reason = string.IsNullOrWhiteSpace(txtRefundReason.Text) ? "Đảo giao dịch thanh toán theo yêu cầu kế toán" : txtRefundReason.Text.Trim();
            var res = await new BillingApiService().ReversePaymentAsync(payId, reason, FormatHelper.NewIdempotencyKey("revpay"));
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowWarning("Đã đảo giao dịch thanh toán."); await LoadInvoiceAsync(invId); }
        }

        private async Task LoadInvoiceAsync(Guid id)
        {
            var svc = new BillingApiService();
            var detail = await svc.GetInvoiceAsync(id);
            if (HandleApiFailure(detail, alertBanner)) { pnlInvoiceDetail.Visible = false; return; }

            pnlInvoiceDetail.Visible = true;
            var inv = detail.Data.Invoice;
            litTotal.Text = FormatHelper.FormatVnd(inv.Total);
            litPaid.Text = FormatHelper.FormatVnd(inv.Paid);
            litRefunded.Text = FormatHelper.FormatVnd(inv.Refunded);
            litOutstanding.Text = FormatHelper.FormatVnd(inv.Outstanding);
            litInvStatus.Text = FormatHelper.StatusBadgeHtml(inv.Status);
            btnVoidInvoice.Visible = CanWrite && inv.Status == "Unpaid";

            rptServiceItems.DataSource = detail.Data.Items;
            rptServiceItems.DataBind();
            rptMedicineItems.DataSource = detail.Data.MedicineItems;
            rptMedicineItems.DataBind();

            var tx = await svc.GetTransactionsAsync(id);
            if (tx.IsSuccess && tx.Data != null)
            {
                rptPayments.DataSource = tx.Data.Payments;
                rptPayments.DataBind();
                rptAdjustments.DataSource = tx.Data.Adjustments;
                rptAdjustments.DataBind();
            }
        }
    }
}
