using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Clinical
{
    public partial class ClinicalWorkspacePage : BasePage
    {
        protected override string RequiredPermission => "clinical.read";
        protected override string ActiveNavKey => "clinical";

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await LoadIcd10Async();
                var qId = ParseQueryGuid("encounterId");
                if (qId != Guid.Empty)
                {
                    txtEncounterId.Text = qId.ToString();
                    await LoadEncounterWorkspaceAsync(qId);
                }
            }
        }

        protected async void btnLoadEncounter_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out id))
            {
                alertBanner.ShowError("Mã lượt khám (GUID) không hợp lệ.");
                return;
            }
            await LoadEncounterWorkspaceAsync(id);
        }

        protected async void btnStartExam_Click(object sender, EventArgs e) => await TransitionAsync("start");
        protected async void btnReadyDischarge_Click(object sender, EventArgs e) => await TransitionAsync("ready");
        protected async void btnCompleteExam_Click(object sender, EventArgs e) => await TransitionAsync("complete");

        private async Task TransitionAsync(string action)
        {
            Guid id;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out id)) return;
            var visit = new VisitApiService();
            var res = action == "start" ? await visit.StartEncounterAsync(id)
                    : action == "ready" ? await visit.ReadyForDischargeAsync(id)
                    : await visit.CompleteEncounterAsync(id);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess("Đã cập nhật trạng thái lượt khám.");
                await LoadEncounterWorkspaceAsync(id);
            }
        }

        protected async void btnSaveVitals_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out id)) return;
            var svc = new ClinicalApiService();
            var res = await svc.RecordVitalsAsync(id, ParseInt(txtSys.Text), ParseInt(txtDia.Text), ParseInt(txtHr.Text), ParseDec(txtTemp.Text), ParseInt(txtSpo2.Text));
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess("Đã lưu dấu hiệu sinh tồn.");
                await LoadEncounterWorkspaceAsync(id);
            }
        }

        protected async void btnAddAllergy_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out id)) return;
            var svc = new ClinicalApiService();
            var res = await svc.RecordAllergyAsync(id, txtSubstance.Text.Trim(), txtReaction.Text.Trim(), ddlSeverity.SelectedValue);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtSubstance.Text = txtReaction.Text = string.Empty;
                alertBanner.ShowSuccess("Đã ghi nhận cảnh báo dị ứng.");
                await LoadEncounterWorkspaceAsync(id);
            }
        }

        protected async void btnAddDiagnosis_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out id)) return;
            var svc = new ClinicalApiService();
            var res = await svc.AddDiagnosisAsync(id, ddlIcd10.SelectedValue, txtDiagNote.Text);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtDiagNote.Text = string.Empty;
                alertBanner.ShowSuccess("Đã thêm chẩn đoán ICD-10.");
                await LoadEncounterWorkspaceAsync(id);
            }
        }

        protected async void btnSaveRecord_Click(object sender, EventArgs e)
        {
            Guid encId;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out encId)) return;
            var svc = new ClinicalApiService();
            Guid recId;
            if (Guid.TryParse(hfRecordId.Value, out recId))
            {
                var upd = await svc.UpdateRecordAsync(recId, txtSymptoms.Text, txtHistory.Text, txtExamination.Text, txtTreatment.Text);
                if (!HandleApiFailure(upd, alertBanner))
                {
                    alertBanner.ShowSuccess("Đã cập nhật bệnh án nháp.");
                    await LoadEncounterWorkspaceAsync(encId);
                }
            }
            else
            {
                var crt = await svc.CreateRecordAsync(encId, txtSymptoms.Text, txtHistory.Text, txtExamination.Text, txtTreatment.Text);
                if (!HandleApiFailure(crt, alertBanner))
                {
                    alertBanner.ShowSuccess("Đã khởi tạo bệnh án điện tử.");
                    await LoadEncounterWorkspaceAsync(encId);
                }
            }
        }

        protected async void btnSignRecord_Click(object sender, EventArgs e)
        {
            Guid encId, recId;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out encId) || !Guid.TryParse(hfRecordId.Value, out recId)) return;
            var svc = new ClinicalApiService();
            var res = await svc.SignRecordAsync(recId);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess("Đã ký xác thực bệnh án. Bản gốc chuyển sang chế độ bất biến.");
                await LoadEncounterWorkspaceAsync(encId);
            }
        }

        protected async void btnAmendRecord_Click(object sender, EventArgs e)
        {
            Guid encId, recId;
            if (!Guid.TryParse(txtEncounterId.Text.Trim(), out encId) || !Guid.TryParse(hfRecordId.Value, out recId)) return;
            var svc = new ClinicalApiService();
            var res = await svc.AmendRecordAsync(recId, txtAmendReason.Text.Trim(), txtSymptoms.Text, txtHistory.Text, txtExamination.Text, txtTreatment.Text);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtAmendReason.Text = string.Empty;
                alertBanner.ShowSuccess($"Đã tạo bản bổ sung phiên bản v{res.Data?.VersionNumber}.");
                await LoadEncounterWorkspaceAsync(encId);
            }
        }

        private async Task LoadIcd10Async()
        {
            var svc = new ClinicalApiService();
            var res = await svc.SearchIcd10Async();
            ddlIcd10.Items.Clear();
            if (res.IsSuccess && res.Data != null)
            {
                foreach (var c in res.Data)
                    ddlIcd10.Items.Add(new ListItem($"{c.Code} — {c.Description}", c.Code));
            }
        }

        private async Task LoadEncounterWorkspaceAsync(Guid encounterId)
        {
            var visit = new VisitApiService();
            var encRes = await visit.GetEncounterAsync(encounterId);
            if (HandleApiFailure(encRes, alertBanner))
            {
                pnlWorkspace.Visible = false;
                return;
            }

            pnlWorkspace.Visible = true;
            var enc = encRes.Data;
            litEncounterStatus.Text = FormatHelper.StatusBadgeHtml(enc.Status);

            var canTransition = PermissionService.HasPermission("encounters.transition");
            btnStartExam.Visible = canTransition && enc.Status == "Waiting";
            btnReadyDischarge.Visible = canTransition && (enc.Status == "InProgress" || enc.Status == "AwaitingResults");
            btnCompleteExam.Visible = canTransition && enc.Status == "ReadyForDischarge";

            pnlVitalsForm.Visible = PermissionService.HasPermission("clinical.vitals.write");
            pnlAllergyForm.Visible = PermissionService.HasPermission("clinical.vitals.write");
            pnlDiagnosisForm.Visible = PermissionService.HasPermission("clinical.records.write");

            var clinical = new ClinicalApiService();
            var allergiesRes = await clinical.GetAllergiesAsync(encounterId);
            var patRes = await visit.GetPatientDetailAsync(enc.PatientId);
            if (patRes.IsSuccess && patRes.Data?.Patient != null)
            {
                patientBanner.Bind(patRes.Data.Patient, allergiesRes.IsSuccess ? allergiesRes.Data : null);
            }

            var vitalsRes = await clinical.GetVitalSignsAsync(encounterId);
            if (vitalsRes.IsSuccess)
            {
                rptVitals.DataSource = vitalsRes.Data;
                rptVitals.DataBind();
            }

            var diagRes = await clinical.GetDiagnosesAsync(encounterId);
            if (diagRes.IsSuccess)
            {
                rptDiagnoses.DataSource = diagRes.Data;
                rptDiagnoses.DataBind();
            }

            var recRes = await clinical.GetEncounterRecordAsync(encounterId);
            var canWriteRec = PermissionService.HasPermission("clinical.records.write");
            if (recRes.IsSuccess && recRes.Data != null)
            {
                var r = recRes.Data;
                hfRecordId.Value = r.Id.ToString();
                txtSymptoms.Text = r.Symptoms;
                txtHistory.Text = r.History;
                txtExamination.Text = r.Examination;
                txtTreatment.Text = r.TreatmentNotes;
                lnkViewEmr.Visible = true;
                lnkViewEmr.NavigateUrl = $"../MedicalRecords/Default.aspx?recordId={r.Id}";

                if (r.IsSigned)
                {
                    litRecordState.Text = "Đã ký lúc " + FormatHelper.FormatDateTime(r.SignedAt);
                    btnSignRecord.Visible = false;
                    btnSaveRecord.Visible = false;
                    pnlAmendReason.Visible = canWriteRec;
                    btnAmendRecord.Visible = canWriteRec;
                }
                else
                {
                    litRecordState.Text = "Bản nháp (chưa ký)";
                    btnSignRecord.Visible = PermissionService.HasPermission("clinical.sign");
                    btnSaveRecord.Visible = canWriteRec;
                    pnlAmendReason.Visible = false;
                    btnAmendRecord.Visible = false;
                }
            }
            else
            {
                hfRecordId.Value = string.Empty;
                txtSymptoms.Text = txtHistory.Text = txtExamination.Text = txtTreatment.Text = string.Empty;
                litRecordState.Text = "Chưa có bệnh án cho lượt khám này";
                lnkViewEmr.Visible = false;
                btnSignRecord.Visible = false;
                btnSaveRecord.Visible = canWriteRec;
                pnlAmendReason.Visible = false;
                btnAmendRecord.Visible = false;
            }
        }

        private static int? ParseInt(string s) { int v; return int.TryParse(s, out v) ? (int?)v : null; }
        private static decimal? ParseDec(string s) { decimal v; return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v) ? (decimal?)v : null; }
    }
}
