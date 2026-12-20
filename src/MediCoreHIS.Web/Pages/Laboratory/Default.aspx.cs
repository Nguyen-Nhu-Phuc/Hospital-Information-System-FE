using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Laboratory
{
    public partial class LaboratoryPage : BasePage
    {
        protected override string RequiredPermission => "lab.read";
        protected override string ActiveNavKey => "laboratory";
        protected bool CanProcess => PermissionService.HasPermission("lab.process");
        protected bool CanVerify => PermissionService.HasPermission("lab.verify");

        protected async void Page_Load(object sender, EventArgs e)
        {
            pnlCreateOrder.Visible = PermissionService.HasPermission("lab.order");
            if (!IsPostBack)
            {
                await LoadCatalogAsync();
                var id = ParseQueryGuid("orderId");
                if (id != Guid.Empty)
                {
                    txtLabOrderId.Text = id.ToString();
                    await LoadOrderAsync(id);
                }
            }
        }

        protected async void btnCreateOrder_Click(object sender, EventArgs e)
        {
            Guid encId;
            var testIds = cblLabTests.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => Guid.Parse(i.Value)).ToList();
            if (!Guid.TryParse(txtOrderEncounterId.Text.Trim(), out encId) || testIds.Count == 0)
            {
                alertBanner.ShowError("Vui lòng nhập GUID lượt khám và chọn ít nhất 1 xét nghiệm.");
                return;
            }
            var svc = new LabRadiologyApiService();
            var res = await svc.CreateLabOrderAsync(encId, testIds);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtLabOrderId.Text = res.Data.Id.ToString();
                alertBanner.ShowSuccess($"Đã tạo phiếu xét nghiệm {res.Data.Id}.");
                await LoadOrderAsync(res.Data.Id);
            }
        }

        protected async void btnLoadOrder_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtLabOrderId.Text.Trim(), out id)) { alertBanner.ShowError("GUID phiếu không hợp lệ."); return; }
            await LoadOrderAsync(id);
        }

        protected async void btnProcessOrder_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtLabOrderId.Text.Trim(), out id)) return;
            var svc = new LabRadiologyApiService();
            var res = await svc.StartLabProcessingAsync(id);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã chuyển trạng thái xử lý mẫu."); await LoadOrderAsync(id); }
        }

        protected async void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtLabOrderId.Text.Trim(), out id)) return;
            var svc = new LabRadiologyApiService();
            var res = await svc.CompleteLabOrderAsync(id);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã hoàn tất phiếu xét nghiệm."); await LoadOrderAsync(id); }
        }

        protected async void rptOrderItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Guid orderId, itemId;
            if (!Guid.TryParse(txtLabOrderId.Text.Trim(), out orderId) || !Guid.TryParse(e.CommandArgument as string, out itemId)) return;
            var svc = new LabRadiologyApiService();
            if (e.CommandName == "Collect")
            {
                var r = await svc.CollectLabSampleAsync(orderId, itemId, txtSampleId.Text.Trim());
                if (!HandleApiFailure(r, alertBanner)) { alertBanner.ShowSuccess("Đã ghi nhận lấy mẫu."); await LoadOrderAsync(orderId); }
            }
            else if (e.CommandName == "Result")
            {
                var r = await svc.EnterLabResultAsync(orderId, itemId, txtResultVal.Text.Trim());
                if (!HandleApiFailure(r, alertBanner)) { alertBanner.ShowSuccess("Đã nhập kết quả xét nghiệm."); await LoadOrderAsync(orderId); }
            }
            else if (e.CommandName == "Verify")
            {
                var r = await svc.VerifyLabResultAsync(orderId, itemId);
                if (!HandleApiFailure(r, alertBanner)) { alertBanner.ShowSuccess("Đã duyệt kết quả xét nghiệm."); await LoadOrderAsync(orderId); }
            }
            else if (e.CommandName == "Amend")
            {
                var r = await svc.AmendLabResultAsync(orderId, itemId, txtResultVal.Text.Trim(), txtAmendReason.Text.Trim());
                if (!HandleApiFailure(r, alertBanner)) { alertBanner.ShowSuccess($"Đã bổ sung kết quả phiên bản v{r.Data?.VersionNumber}."); await LoadOrderAsync(orderId); }
            }
        }

        private async Task LoadCatalogAsync()
        {
            var svc = new LabRadiologyApiService();
            var res = await svc.GetLabTestsAsync();
            if (res.IsSuccess && res.Data != null)
            {
                rptCatalog.DataSource = res.Data;
                rptCatalog.DataBind();
                cblLabTests.Items.Clear();
                foreach (var t in res.Data)
                    cblLabTests.Items.Add(new ListItem($"{t.Code} — {t.Name} ({t.Category})", t.Id.ToString()));
            }
        }

        private async Task LoadOrderAsync(Guid orderId)
        {
            var svc = new LabRadiologyApiService();
            var res = await svc.GetLabOrderAsync(orderId);
            if (HandleApiFailure(res, alertBanner)) { pnlOrderDetail.Visible = false; return; }

            pnlOrderDetail.Visible = true;
            litOrderStatus.Text = FormatHelper.StatusBadgeHtml(res.Data.Order.Status);
            btnProcessOrder.Visible = CanProcess && res.Data.Order.Status == "SampleCollected";
            btnCompleteOrder.Visible = CanProcess && res.Data.Order.Status == "Verified";
            rptOrderItems.DataSource = res.Data.Items;
            rptOrderItems.DataBind();
        }
    }
}
