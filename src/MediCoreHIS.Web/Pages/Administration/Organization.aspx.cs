using System;
using System.Threading.Tasks;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Administration
{
    public partial class OrganizationPage : BasePage
    {
        protected override string RequiredPermission => "organization.read";
        protected override string ActiveNavKey => "organization";

        protected async void Page_Load(object sender, EventArgs e)
        {
            var canWrite = PermissionService.HasPermission("organization.write");
            pnlCreateDept.Visible = canWrite;
            pnlCreateService.Visible = canWrite;
            if (!IsPostBack) await LoadAllAsync();
        }

        protected async void btnAddDept_Click(object sender, EventArgs e)
        {
            var res = await new OrganizationApiService().CreateDepartmentAsync(txtDeptCode.Text.Trim(), txtDeptName.Text.Trim());
            if (!HandleApiFailure(res, alertBanner))
            {
                txtDeptCode.Text = txtDeptName.Text = string.Empty;
                alertBanner.ShowSuccess("Đã tạo khoa phòng mới.");
                await LoadAllAsync();
            }
        }

        protected async void btnAddService_Click(object sender, EventArgs e)
        {
            var res = await new OrganizationApiService().CreateServiceAsync(txtSvcCode.Text.Trim(), txtSvcName.Text.Trim());
            if (!HandleApiFailure(res, alertBanner))
            {
                txtSvcCode.Text = txtSvcName.Text = string.Empty;
                alertBanner.ShowSuccess("Đã thêm dịch vụ y tế mới.");
                await LoadAllAsync();
            }
        }

        private async Task LoadAllAsync()
        {
            var org = new OrganizationApiService();
            var depts = await org.GetDepartmentsAsync(1, 50);
            if (!HandleApiFailure(depts, alertBanner)) { rptDepartments.DataSource = depts.Data?.Items; rptDepartments.DataBind(); }

            var svcs = await org.GetServicesAsync(1, 50);
            if (svcs.IsSuccess) { rptServices.DataSource = svcs.Data?.Items; rptServices.DataBind(); }

            var emps = await org.GetEmployeesAsync(1, 50);
            if (emps.IsSuccess) { rptEmployees.DataSource = emps.Data?.Items; rptEmployees.DataBind(); }

            var docs = await org.GetDoctorsAsync(1, 50);
            if (docs.IsSuccess) { rptDoctors.DataSource = docs.Data?.Items; rptDoctors.DataBind(); }
        }
    }
}
