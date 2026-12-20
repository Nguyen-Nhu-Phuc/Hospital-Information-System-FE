using System;
using System.Threading.Tasks;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Patients
{
    public partial class PatientDetailPage : BasePage
    {
        protected override string RequiredPermission => "patients.read";
        protected override string ActiveNavKey => "patients";

        private Guid PatientId => ParseQueryGuid("id");

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (PatientId == Guid.Empty)
            {
                Response.Redirect("Default.aspx", true);
                return;
            }
            var canWrite = PermissionService.HasPermission("patients.write");
            pnlEditFooter.Visible = canWrite;
            btnArchive.Visible = canWrite;
            pnlAddContact.Visible = canWrite;
            pnlAddInsurance.Visible = canWrite;

            if (!IsPostBack)
            {
                await LoadDetailAsync();
            }
        }

        protected async void btnUpdate_Click(object sender, EventArgs e)
        {
            var svc = new VisitApiService();
            var res = await svc.UpdatePatientAsync(PatientId, new
            {
                fullName = txtFullName.Text.Trim(),
                dateOfBirth = txtDob.Text.Trim(),
                sex = ddlSex.SelectedValue,
                phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
            });
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess("Đã cập nhật thông tin hành chính bệnh nhân.");
                await LoadDetailAsync();
            }
        }

        protected async void btnArchive_Click(object sender, EventArgs e)
        {
            var svc = new VisitApiService();
            var res = await svc.ArchivePatientAsync(PatientId);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowWarning("Đã lưu trữ hồ sơ bệnh nhân.");
                await LoadDetailAsync();
            }
        }

        protected async void btnAddContact_Click(object sender, EventArgs e)
        {
            var svc = new VisitApiService();
            var res = await svc.AddContactAsync(PatientId, txtContactName.Text.Trim(), txtContactRel.Text.Trim(), txtContactPhone.Text.Trim());
            if (!HandleApiFailure(res, alertBanner))
            {
                txtContactName.Text = txtContactRel.Text = txtContactPhone.Text = string.Empty;
                alertBanner.ShowSuccess("Đã thêm người liên hệ khẩn cấp.");
                await LoadDetailAsync();
            }
        }

        protected async void btnAddInsurance_Click(object sender, EventArgs e)
        {
            var svc = new VisitApiService();
            var res = await svc.AddInsuranceAsync(PatientId, txtInsProvider.Text.Trim(), txtInsPolicy.Text.Trim(), txtInsExpires.Text.Trim());
            if (!HandleApiFailure(res, alertBanner))
            {
                txtInsProvider.Text = txtInsPolicy.Text = txtInsExpires.Text = string.Empty;
                alertBanner.ShowSuccess("Đã thêm thông tin bảo hiểm.");
                await LoadDetailAsync();
            }
        }

        private async Task LoadDetailAsync()
        {
            var svc = new VisitApiService();
            var detail = await svc.GetPatientDetailAsync(PatientId);
            if (HandleApiFailure(detail, alertBanner)) return;

            var p = detail.Data.Patient;
            patientBanner.Bind(p);
            txtFullName.Text = p.FullName;
            txtDob.Text = p.DateOfBirth;
            if (ddlSex.Items.FindByValue(p.Sex) != null) ddlSex.SelectedValue = p.Sex;
            txtPhone.Text = p.Phone;
            txtAddress.Text = p.Address;

            rptContacts.DataSource = detail.Data.EmergencyContacts;
            rptContacts.DataBind();
            rptInsurance.DataSource = detail.Data.Insurance;
            rptInsurance.DataBind();

            var enc = await svc.GetPatientEncountersAsync(PatientId, 1, 20);
            if (enc.IsSuccess && enc.Data?.Items != null)
            {
                rptEncounters.DataSource = enc.Data.Items;
                rptEncounters.DataBind();
            }
        }
    }
}
