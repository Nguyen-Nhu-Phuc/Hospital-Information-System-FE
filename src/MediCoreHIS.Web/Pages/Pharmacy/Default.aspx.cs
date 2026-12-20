using System;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Pharmacy
{
    public partial class PharmacyPage : BasePage
    {
        protected override string RequiredPermission => "pharmacy.read";
        protected override string ActiveNavKey => "pharmacy";
        protected bool CanPrescribe => PermissionService.HasPermission("pharmacy.prescribe");
        protected bool CanDispense => PermissionService.HasPermission("pharmacy.dispense");

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindCatalogAsync();
                var rxId = ParseQueryGuid("prescriptionId");
                if (rxId != Guid.Empty) { txtRxId.Text = rxId.ToString(); await LoadPrescriptionAsync(rxId); }
            }
        }

        protected async void btnSearch_Click(object sender, EventArgs e) => await BindCatalogAsync(1);

        protected async void btnLoadRx_Click(object sender, EventArgs e)
        {
            Guid id;
            if (Guid.TryParse(txtRxId.Text.Trim(), out id)) await LoadPrescriptionAsync(id);
            else alertBanner.ShowError("Mã đơn thuốc (GUID) không hợp lệ.");
        }

        protected async void btnSignRx_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtRxId.Text.Trim(), out id)) return;
            var res = await new PharmacyApiService().SignPrescriptionAsync(id);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã ký đơn thuốc."); await LoadPrescriptionAsync(id); }
        }

        protected async void btnCancelRx_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtRxId.Text.Trim(), out id)) return;
            var res = await new PharmacyApiService().CancelPrescriptionAsync(id, txtActionReason.Text.Trim(), FormatHelper.NewIdempotencyKey("rxcancel"));
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowWarning("Đã hủy đơn thuốc."); await LoadPrescriptionAsync(id); }
        }

        protected async void rptRxItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Guid rxId, itemId;
            int qty;
            if (!Guid.TryParse(txtRxId.Text.Trim(), out rxId) || !Guid.TryParse(e.CommandArgument as string, out itemId) || !int.TryParse(txtActionQty.Text, out qty) || qty <= 0)
            {
                alertBanner.ShowError("Số lượng phải là số nguyên dương.");
                return;
            }
            var svc = new PharmacyApiService();
            if (e.CommandName == "Dispense")
            {
                var res = await svc.DispenseAsync(rxId, itemId, qty, FormatHelper.NewIdempotencyKey("disp"));
                if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess($"Đã cấp phát {res.Data?.Quantity} đơn vị theo FEFO."); await LoadPrescriptionAsync(rxId); }
            }
            else if (e.CommandName == "AmendQty")
            {
                var res = await svc.AmendPrescriptionItemAsync(rxId, itemId, qty, txtActionReason.Text.Trim(), FormatHelper.NewIdempotencyKey("rxamend"));
                if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã điều chỉnh số lượng thuốc trên đơn."); await LoadPrescriptionAsync(rxId); }
            }
        }

        protected async void rptDispensations_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Guid rxId, dispId;
            if (e.CommandName != "Reverse" || !Guid.TryParse(txtRxId.Text.Trim(), out rxId) || !Guid.TryParse(e.CommandArgument as string, out dispId)) return;
            var res = await new PharmacyApiService().ReverseDispensingAsync(dispId, txtActionReason.Text.Trim());
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowWarning("Đã hoàn nhập lô cấp phát về tồn kho."); await LoadPrescriptionAsync(rxId); }
        }

        private async Task LoadPrescriptionAsync(Guid id)
        {
            var svc = new PharmacyApiService();
            var res = await svc.GetPrescriptionAsync(id);
            if (HandleApiFailure(res, alertBanner)) { pnlRxDetail.Visible = false; return; }

            pnlRxDetail.Visible = true;
            var p = res.Data.Prescription;
            litRxStatus.Text = FormatHelper.StatusBadgeHtml(p.Status);
            btnSignRx.Visible = CanPrescribe && p.Status == "Draft";
            btnCancelRx.Visible = CanPrescribe && (p.Status == "Signed" || p.Status == "PartiallyDispensed");
            rptRxItems.DataSource = res.Data.Items;
            rptRxItems.DataBind();

            if (CanDispense)
            {
                var disp = await svc.GetDispensationsAsync(id);
                if (disp.IsSuccess && disp.Data != null)
                {
                    pnlDispensations.Visible = true;
                    rptDispensations.DataSource = disp.Data;
                    rptDispensations.DataBind();
                }
            }
        }

        private async Task BindCatalogAsync(int? overridePage = null)
        {
            var page = overridePage ?? ParseQueryPage();
            var res = await new PharmacyApiService().GetMedicinesAsync(page, 20, txtSearch.Text);
            if (HandleApiFailure(res, alertBanner)) return;
            var items = res.Data?.Items;
            rptMedicines.DataSource = items;
            rptMedicines.DataBind();
            if (items == null || items.Count == 0) emptyState.Show("Chưa có dữ liệu thuốc", "Danh mục thuốc trống hoặc không khớp từ khóa tìm kiếm.");
            else emptyState.Hide();
            pager.Bind(ResolveUrl("~/Pages/Pharmacy/Default.aspx"), res.Data.PageNumber, res.Data.PageSize, res.Data.Total);
        }
    }
}
