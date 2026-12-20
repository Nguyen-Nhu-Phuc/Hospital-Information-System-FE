using System;
using System.Web;
using System.Web.UI;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authentication;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.MasterPages
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var user = SessionAuthStore.CurrentUser;
            if (user != null)
            {
                litUserEmail.Text = FormatHelper.Encode(user.Email);
                litUserRoles.Text = FormatHelper.Encode(string.Join(", ", user.Roles));
                if (user.DepartmentId.HasValue)
                {
                    pnlDeptMeta.Visible = true;
                    litDepartmentLabel.Text = "Khoa: " + FormatHelper.Encode(user.DepartmentId.Value.ToString("N").Substring(0, 8).ToUpperInvariant());
                }
            }

            ApplyPermissionVisibility();
        }

        private void ApplyPermissionVisibility()
        {
            pnlGlobalSearch.Visible = PermissionService.HasPermission("patients.read");

            phNavPatients.Visible = PermissionService.HasPermission("patients.read");
            phNavAppointments.Visible = PermissionService.HasPermission("appointments.read");
            phNavQueue.Visible = PermissionService.HasAnyPermission("queue.read", "encounters.read");
            phNavReception.Visible = phNavPatients.Visible || phNavAppointments.Visible || phNavQueue.Visible;

            phNavExam.Visible = PermissionService.HasAnyPermission("clinical.read", "encounters.read");
            phNavLab.Visible = PermissionService.HasPermission("lab.read");
            phNavRadiology.Visible = PermissionService.HasPermission("radiology.read");
            phNavClinical.Visible = phNavExam.Visible || phNavLab.Visible || phNavRadiology.Visible;

            phNavPharmacy.Visible = PermissionService.HasPermission("pharmacy.read");
            phNavBilling.Visible = PermissionService.HasPermission("billing.read");
            phNavReports.Visible = PermissionService.HasPermission("reports.read");

            phNavOrg.Visible = PermissionService.HasPermission("organization.read");
            phNavIdentity.Visible = PermissionService.HasPermission("identity.manage");
            phNavAudit.Visible = PermissionService.HasPermission("audit.read");
            phNavHelpdesk.Visible = PermissionService.HasPermission("helpdesk.read");
        }

        protected string NavClass(string key)
        {
            var basePage = Page as BasePage;
            return basePage != null && string.Equals(basePage.GetActiveNavKey(), key, StringComparison.OrdinalIgnoreCase)
                ? "is-active"
                : string.Empty;
        }

        protected void btnQuickPatientSearch_Click(object sender, EventArgs e)
        {
            var q = txtQuickPatientSearch.Text?.Trim();
            Response.Redirect("~/Pages/Patients/Default.aspx?search=" + HttpUtility.UrlEncode(q ?? string.Empty));
        }

        protected async void lnkLogout_Click(object sender, EventArgs e)
        {
            var auth = new AuthApiService();
            await auth.LogoutAsync();
            Response.Redirect("~/Pages/Authentication/Login.aspx", true);
        }
    }
}
