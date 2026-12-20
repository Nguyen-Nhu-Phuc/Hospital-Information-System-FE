using System;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Reports
{
    public partial class ReportsPage : BasePage
    {
        protected override string RequiredPermission => "reports.read";
        protected override string ActiveNavKey => "reports";

        protected async void Page_Load(object sender, EventArgs e)
        {
            btnExport.Visible = PermissionService.HasPermission("reports.export");
            if (!IsPostBack)
            {
                txtFrom.Text = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd");
                txtTo.Text = DateTime.UtcNow.ToString("yyyy-MM-dd");
                await LoadDepartmentsAsync();
                await LoadReportsAsync();
            }
        }

        protected async void btnRun_Click(object sender, EventArgs e) => await LoadReportsAsync();

        protected async void btnExport_Click(object sender, EventArgs e)
        {
            Guid deptId;
            Guid? deptFilter = Guid.TryParse(ddlDepartment.SelectedValue, out deptId) ? (Guid?)deptId : null;
            var res = await new OperationsApiService().ExportRevenueExcelAsync(txtFrom.Text, txtTo.Text, deptFilter);
            if (HandleApiFailure(res, alertBanner)) return;

            Response.Clear();
            Response.ContentType = res.Data.ContentType;
            Response.AddHeader("Content-Disposition", "attachment; filename=\"medicore-revenue.xlsx\"");
            Response.AddHeader("X-Content-Type-Options", "nosniff");
            Response.BinaryWrite(res.Data.Content);
            Response.End();
        }

        private async Task LoadDepartmentsAsync()
        {
            ddlDepartment.Items.Clear();
            ddlDepartment.Items.Add(new ListItem("Tất cả khoa phòng", string.Empty));
            if (!PermissionService.HasPermission("organization.read")) return;
            var res = await new OrganizationApiService().GetDepartmentsAsync(1, 100);
            if (res.IsSuccess && res.Data?.Items != null)
            {
                foreach (var d in res.Data.Items)
                    ddlDepartment.Items.Add(new ListItem($"{d.Code} — {d.Name}", d.Id.ToString()));
            }
        }

        private async Task LoadReportsAsync()
        {
            Guid deptId;
            Guid? deptFilter = Guid.TryParse(ddlDepartment.SelectedValue, out deptId) ? (Guid?)deptId : null;
            var ops = new OperationsApiService();

            var rev = await ops.GetRevenueReportAsync(txtFrom.Text, txtTo.Text, deptFilter);
            if (!HandleApiFailure(rev, alertBanner) && rev.Data != null)
            {
                litBilled.Text = FormatHelper.FormatVnd(rev.Data.Billed);
                litCollected.Text = FormatHelper.FormatVnd(rev.Data.Collected);
                litRefunded.Text = FormatHelper.FormatVnd(rev.Data.Refunded);
                litNet.Text = FormatHelper.FormatVnd(rev.Data.NetCollected);
            }

            var vis = await ops.GetVisitsReportAsync(txtFrom.Text, txtTo.Text, deptFilter);
            if (vis.IsSuccess && vis.Data != null)
            {
                litVisitsAppt.Text = vis.Data.Appointments.ToString("N0");
                rptVisits.DataSource = vis.Data.Encounters;
                rptVisits.DataBind();
            }

            var inv = await ops.GetInventoryReportAsync();
            if (inv.IsSuccess && inv.Data != null)
            {
                rptInventory.DataSource = inv.Data;
                rptInventory.DataBind();
            }
        }
    }
}
