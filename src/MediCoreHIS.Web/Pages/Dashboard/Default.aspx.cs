using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Pages.Dashboard
{
    public partial class DashboardPage : BasePage
    {
        protected override string ActiveNavKey => "dashboard";

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFrom.Text = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd");
                txtTo.Text = DateTime.UtcNow.ToString("yyyy-MM-dd");
                ConfigureQuickLinks();
                await LoadDepartmentsAsync();
                await LoadDashboardDataAsync();
            }
        }

        protected async void btnApply_Click(object sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        private void ConfigureQuickLinks()
        {
            lnkQuickPatients.Visible = PermissionService.HasPermission("patients.read");
            lnkQuickAppointments.Visible = PermissionService.HasPermission("appointments.read");
            lnkQuickQueue.Visible = PermissionService.HasPermission("queue.read");
            lnkQuickClinical.Visible = PermissionService.HasPermission("clinical.read");
            lnkQuickPharmacy.Visible = PermissionService.HasPermission("pharmacy.read");
            lnkQuickBilling.Visible = PermissionService.HasPermission("billing.read");
            lnkQuickHelpdesk.Visible = PermissionService.HasPermission("helpdesk.read");
        }

        private async Task LoadDepartmentsAsync()
        {
            if (!PermissionService.HasPermission("organization.read")) return;
            var org = new OrganizationApiService();
            var res = await org.GetDepartmentsAsync(1, 100);
            ddlDepartment.Items.Clear();
            ddlDepartment.Items.Add(new ListItem("Tất cả khoa phòng", string.Empty));
            if (res.IsSuccess && res.Data?.Items != null)
            {
                foreach (var d in res.Data.Items)
                {
                    ddlDepartment.Items.Add(new ListItem($"{d.Code} — {d.Name}", d.Id.ToString()));
                }
            }
        }

        private async Task LoadDashboardDataAsync()
        {
            var ops = new OperationsApiService();

            var unread = await ops.GetUnreadNotificationCountAsync();
            if (unread.IsSuccess && unread.Data != null)
            {
                litUnreadNotif.Text = unread.Data.Count.ToString("N0");
            }

            if (PermissionService.HasPermission("helpdesk.manage"))
            {
                var hd = await ops.GetTicketStatisticsAsync();
                if (hd.IsSuccess && hd.Data != null && hd.Data.Count > 0)
                {
                    pnlHelpdeskSummary.Visible = true;
                    rptHelpdeskStats.DataSource = hd.Data;
                    rptHelpdeskStats.DataBind();
                }
            }

            if (!PermissionService.HasPermission("reports.read"))
            {
                pnlRoleWorkspace.Visible = true;
                return;
            }

            pnlFilters.Visible = true;
            pnlExecutiveKpis.Visible = true;

            Guid deptId;
            Guid? deptFilter = Guid.TryParse(ddlDepartment.SelectedValue, out deptId) ? (Guid?)deptId : null;

            var overview = await ops.GetOverviewReportAsync(deptFilter);
            if (HandleApiFailure(overview, alertBanner)) return;

            var data = overview.Data;
            litPatients.Text = data.Patients.ToString("N0");
            litAppointments.Text = data.Appointments.ToString("N0");
            litEncounters.Text = data.Encounters.ToString("N0");
            litBilled.Text = FormatHelper.FormatVnd(data.Billed);
            litCollected.Text = FormatHelper.FormatVnd(data.Collected);
            litOutstanding.Text = FormatHelper.FormatVnd(data.Outstanding);

            var inv = await ops.GetInventoryReportAsync();
            if (inv.IsSuccess && inv.Data != null)
            {
                litLowStock.Text = inv.Data.Count(x => x.LowStock).ToString("N0");
            }

            var from = string.IsNullOrWhiteSpace(txtFrom.Text) ? DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd") : txtFrom.Text;
            var to = string.IsNullOrWhiteSpace(txtTo.Text) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : txtTo.Text;
            litPeriodLabel.Text = $"{from} → {to}";

            var visits = await ops.GetVisitsReportAsync(from, to, deptFilter);
            var labels = new List<string>();
            var counts = new List<int>();
            if (visits.IsSuccess && visits.Data?.Encounters != null)
            {
                foreach (var row in visits.Data.Encounters)
                {
                    labels.Add(FormatHelper.TranslateStatus(row.Status));
                    counts.Add(row.Count);
                }
            }

            hfChartDataJson.Value = JsonConvert.SerializeObject(new
            {
                statusLabels = labels,
                statusCounts = counts,
                financialValues = new[] { data.Billed, data.Collected, data.Outstanding }
            });
        }
    }
}
