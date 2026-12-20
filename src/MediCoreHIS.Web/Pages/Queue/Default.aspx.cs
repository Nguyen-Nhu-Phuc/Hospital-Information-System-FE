using System;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Queue
{
    public partial class QueuePage : BasePage
    {
        protected override string RequiredPermission => "queue.read";
        protected override string ActiveNavKey => "queue";

        protected async void Page_Load(object sender, EventArgs e)
        {
            pnlWalkIn.Visible = PermissionService.HasPermission("encounters.write");
            if (!IsPostBack)
            {
                txtQueueDate.Text = DateTime.UtcNow.AddHours(7).ToString("yyyy-MM-dd");
                await LoadLookupsAsync();
                await LoadEncountersAsync();
                if (ddlQueueDept.Items.Count > 0) await LoadQueueAsync();
            }
        }

        protected async void btnLoadQueue_Click(object sender, EventArgs e) => await LoadQueueAsync();

        protected async void btnWalkIn_Click(object sender, EventArgs e)
        {
            Guid patientId, deptId, docId;
            if (!Guid.TryParse(txtWalkInPatientId.Text.Trim(), out patientId) ||
                !Guid.TryParse(ddlWalkInDept.SelectedValue, out deptId))
            {
                alertBanner.ShowError("Vui lòng nhập GUID bệnh nhân và chọn khoa phòng.");
                return;
            }
            Guid? doctorOpt = Guid.TryParse(ddlWalkInDoctor.SelectedValue, out docId) ? (Guid?)docId : null;
            var svc = new VisitApiService();
            var res = await svc.CreateWalkInEncounterAsync(patientId, deptId, doctorOpt);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess($"Đã tiếp nhận vãng lai. Số thứ tự: #{res.Data.QueueNumber}.");
                await LoadQueueAsync();
                await LoadEncountersAsync();
            }
        }

        private async Task LoadLookupsAsync()
        {
            if (!PermissionService.HasPermission("organization.read")) return;
            var org = new OrganizationApiService();
            var depts = await org.GetDepartmentsAsync(1, 100);
            ddlQueueDept.Items.Clear();
            ddlWalkInDept.Items.Clear();
            if (depts.IsSuccess && depts.Data?.Items != null)
            {
                foreach (var d in depts.Data.Items)
                {
                    ddlQueueDept.Items.Add(new ListItem($"{d.Code} — {d.Name}", d.Id.ToString()));
                    ddlWalkInDept.Items.Add(new ListItem($"{d.Code} — {d.Name}", d.Id.ToString()));
                }
            }
            var docs = await org.GetDoctorsAsync(1, 100);
            ddlWalkInDoctor.Items.Clear();
            ddlWalkInDoctor.Items.Add(new ListItem("— Chưa chỉ định bác sĩ —", string.Empty));
            if (docs.IsSuccess && docs.Data?.Items != null)
            {
                foreach (var d in docs.Data.Items)
                    ddlWalkInDoctor.Items.Add(new ListItem($"{d.LicenseNumber} ({d.Specialty})", d.Id.ToString()));
            }
        }

        private async Task LoadQueueAsync()
        {
            Guid deptId;
            if (!Guid.TryParse(ddlQueueDept.SelectedValue, out deptId)) return;
            var svc = new VisitApiService();
            var res = await svc.GetQueuesAsync(deptId, txtQueueDate.Text);
            if (!HandleApiFailure(res, alertBanner))
            {
                rptQueue.DataSource = res.Data;
                rptQueue.DataBind();
            }
        }

        private async Task LoadEncountersAsync()
        {
            if (!PermissionService.HasPermission("encounters.read")) return;
            var svc = new VisitApiService();
            var res = await svc.GetEncountersAsync(1, 20);
            if (res.IsSuccess && res.Data?.Items != null)
            {
                rptEncounters.DataSource = res.Data.Items;
                rptEncounters.DataBind();
            }
        }
    }
}
