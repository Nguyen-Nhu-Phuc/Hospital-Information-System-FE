using System;
using System.Threading.Tasks;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;

namespace MediCoreHIS.Web.Pages.MedicalRecords
{
    public partial class MedicalRecordsPage : BasePage
    {
        protected override string RequiredPermission => "clinical.read";
        protected override string ActiveNavKey => "emr";

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var id = ParseQueryGuid("recordId");
                if (id != Guid.Empty)
                {
                    txtRecordId.Text = id.ToString();
                    await LoadRecordAsync(id);
                }
            }
        }

        protected async void btnLoad_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtRecordId.Text.Trim(), out id))
            {
                alertBanner.ShowError("Mã bệnh án không hợp lệ.");
                return;
            }
            await LoadRecordAsync(id);
        }

        private async Task LoadRecordAsync(Guid recordId)
        {
            var svc = new ClinicalApiService();
            var rec = await svc.GetRecordAsync(recordId);
            if (HandleApiFailure(rec, alertBanner))
            {
                pnlDocument.Visible = false;
                return;
            }

            pnlDocument.Visible = true;
            var r = rec.Data;
            litEncounterId.Text = r.EncounterId.ToString();
            litSignedBadge.Text = FormatHelper.StatusBadgeHtml(r.IsSigned ? "Signed" : "Draft");
            litSymptoms.Text = FormatHelper.Encode(r.Symptoms);
            litHistory.Text = FormatHelper.Encode(r.History);
            litExamination.Text = FormatHelper.Encode(r.Examination);
            litTreatment.Text = FormatHelper.Encode(r.TreatmentNotes);

            var ver = await svc.GetRecordVersionsAsync(recordId);
            if (ver.IsSuccess && ver.Data != null && ver.Data.Count > 0)
            {
                rptVersions.DataSource = ver.Data;
                rptVersions.DataBind();
                emptyVersions.Hide();
            }
            else
            {
                rptVersions.DataSource = null;
                rptVersions.DataBind();
                emptyVersions.Show("Chưa có phiên bản bổ sung", "Hồ sơ bệnh án hiện chỉ có bản gốc ban đầu.");
            }
        }
    }
}
