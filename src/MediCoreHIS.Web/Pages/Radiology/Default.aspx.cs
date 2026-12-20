using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Radiology
{
    public partial class RadiologyPage : BasePage
    {
        protected override string RequiredPermission => "radiology.read";
        protected override string ActiveNavKey => "radiology";

        protected async void Page_Load(object sender, EventArgs e)
        {
            pnlCreateOrder.Visible = PermissionService.HasPermission("radiology.order");
            if (!IsPostBack)
            {
                await LoadCatalogAsync();
                var id = ParseQueryGuid("orderId");
                if (id != Guid.Empty) { txtOrderId.Text = id.ToString(); await LoadOrderAsync(id); }
            }
        }

        protected async void btnCreateOrder_Click(object sender, EventArgs e)
        {
            Guid encId;
            var ids = cblServices.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => Guid.Parse(i.Value)).ToList();
            if (!Guid.TryParse(txtOrderEncounterId.Text.Trim(), out encId) || ids.Count == 0)
            {
                alertBanner.ShowError("Vui lòng nhập GUID lượt khám và chọn dịch vụ CĐHA.");
                return;
            }
            var svc = new LabRadiologyApiService();
            var res = await svc.CreateImagingOrderAsync(encId, ids);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtOrderId.Text = res.Data.Id.ToString();
                alertBanner.ShowSuccess($"Đã tạo phiếu CĐHA {res.Data.Id}.");
                await LoadOrderAsync(res.Data.Id);
            }
        }

        protected async void btnLoadOrder_Click(object sender, EventArgs e)
        {
            Guid id;
            if (Guid.TryParse(txtOrderId.Text.Trim(), out id)) await LoadOrderAsync(id);
            else alertBanner.ShowError("GUID phiếu CĐHA không hợp lệ.");
        }

        protected async void btnSchedule_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out id)) return;
            var res = await new LabRadiologyApiService().ScheduleImagingOrderAsync(id, DateTimeOffset.UtcNow.AddMinutes(15));
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã lập lịch chụp."); await LoadOrderAsync(id); }
        }

        protected async void btnStart_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out id)) return;
            var res = await new LabRadiologyApiService().StartImagingOrderAsync(id);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã bắt đầu thực hiện."); await LoadOrderAsync(id); }
        }

        protected async void btnSaveReport_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out id)) return;
            var res = await new LabRadiologyApiService().EnterImagingReportAsync(id, txtFindings.Text.Trim(), txtConclusion.Text.Trim());
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã lưu báo cáo kết quả."); await LoadOrderAsync(id); }
        }

        protected async void btnVerify_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out id)) return;
            var res = await new LabRadiologyApiService().VerifyImagingReportAsync(id);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã duyệt kết quả CĐHA."); await LoadOrderAsync(id); }
        }

        protected async void btnComplete_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out id)) return;
            var res = await new LabRadiologyApiService().CompleteImagingOrderAsync(id);
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess("Đã hoàn tất phiếu CĐHA."); await LoadOrderAsync(id); }
        }

        protected async void btnAmendReport_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out id)) return;
            var res = await new LabRadiologyApiService().AmendImagingReportAsync(id, txtFindings.Text.Trim(), txtConclusion.Text.Trim(), txtAmendReason.Text.Trim());
            if (!HandleApiFailure(res, alertBanner)) { alertBanner.ShowSuccess($"Đã bổ sung báo cáo v{res.Data?.VersionNumber}."); await LoadOrderAsync(id); }
        }

        protected async void btnUpload_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out id) || !fuAttachment.HasFile)
            {
                alertBanner.ShowError("Vui lòng chọn tệp PDF, PNG hoặc JPEG (tối đa 5 MB).");
                return;
            }
            if (fuAttachment.PostedFile.ContentLength > 5 * 1024 * 1024)
            {
                alertBanner.ShowError("Kích thước tệp vượt quá giới hạn 5 MB.");
                return;
            }
            var b64 = Convert.ToBase64String(fuAttachment.FileBytes);
            var fileName = Path.GetFileName(fuAttachment.FileName);
            var res = await new LabRadiologyApiService().UploadImagingAttachmentAsync(id, fileName, fuAttachment.PostedFile.ContentType, b64);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtDownloadAttachmentId.Text = res.Data.Id.ToString();
                alertBanner.ShowSuccess($"Đã tải lên tệp bảo mật. Attachment ID: {res.Data.Id}.");
            }
        }

        protected async void btnDownload_Click(object sender, EventArgs e)
        {
            Guid orderId, attId;
            if (!Guid.TryParse(txtOrderId.Text.Trim(), out orderId) || !Guid.TryParse(txtDownloadAttachmentId.Text.Trim(), out attId))
            {
                alertBanner.ShowError("Cần nhập GUID phiếu và GUID tệp đính kèm.");
                return;
            }
            var res = await new LabRadiologyApiService().DownloadImagingAttachmentAsync(orderId, attId);
            if (HandleApiFailure(res, alertBanner)) return;

            Response.Clear();
            Response.ContentType = res.Data.ContentType;
            Response.AddHeader("X-Content-Type-Options", "nosniff");
            Response.AddHeader("Content-Disposition", "attachment; filename=\"" + Path.GetFileName(res.Data.FileName) + "\"");
            Response.BinaryWrite(res.Data.Content);
            Response.End();
        }

        private async Task LoadCatalogAsync()
        {
            var res = await new LabRadiologyApiService().GetImagingServicesAsync();
            if (res.IsSuccess && res.Data != null)
            {
                rptCatalog.DataSource = res.Data;
                rptCatalog.DataBind();
                cblServices.Items.Clear();
                foreach (var s in res.Data)
                    cblServices.Items.Add(new ListItem($"{s.Code} — {s.Name} ({s.Category})", s.Id.ToString()));
            }
        }

        private async Task LoadOrderAsync(Guid orderId)
        {
            var res = await new LabRadiologyApiService().GetImagingOrderAsync(orderId);
            if (HandleApiFailure(res, alertBanner)) { pnlOrderDetail.Visible = false; return; }
            pnlOrderDetail.Visible = true;
            var o = res.Data.Order;
            litStatus.Text = FormatHelper.StatusBadgeHtml(o.Status);
            var canProcess = PermissionService.HasPermission("radiology.process");
            var canVerify = PermissionService.HasPermission("radiology.verify");
            btnSchedule.Visible = canProcess && o.Status == "Ordered";
            btnStart.Visible = canProcess && (o.Status == "Ordered" || o.Status == "Scheduled");
            btnVerify.Visible = canVerify && res.Data.Report != null && !res.Data.Report.VerifiedAt.HasValue;
            btnComplete.Visible = canProcess && o.Status == "Verified";
            btnSaveReport.Visible = canProcess && res.Data.Report == null;
            btnAmendReport.Visible = canVerify && res.Data.Report != null && res.Data.Report.VerifiedAt.HasValue;

            if (res.Data.Report != null)
            {
                txtFindings.Text = res.Data.Report.Findings;
                txtConclusion.Text = res.Data.Report.Conclusion;
            }
        }
    }
}
