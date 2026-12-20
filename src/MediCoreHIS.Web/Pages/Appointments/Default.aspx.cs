using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Pages.Appointments
{
    public partial class AppointmentsPage : BasePage
    {
        protected override string RequiredPermission => "appointments.read";
        protected override string ActiveNavKey => "appointments";
        protected bool CanWrite => PermissionService.HasPermission("appointments.write");

        protected async void Page_Load(object sender, EventArgs e)
        {
            btnToggleCreate.Visible = CanWrite;
            if (!IsPostBack)
            {
                await LoadLookupsAsync();
                await BindAppointmentsAsync();
            }
        }

        protected async void btnFilter_Click(object sender, EventArgs e) => await BindAppointmentsAsync(1);

        protected void btnToggleCreate_Click(object sender, EventArgs e) => pnlCreate.Visible = !pnlCreate.Visible;

        protected async void btnCreate_Click(object sender, EventArgs e)
        {
            Guid patientId, deptId, docId;
            DateTimeOffset startsAt, endsAt;
            if (!Guid.TryParse(txtPatientId.Text.Trim(), out patientId) ||
                !Guid.TryParse(ddlDepartment.SelectedValue, out deptId) ||
                !Guid.TryParse(ddlDoctor.SelectedValue, out docId) ||
                !DateTimeOffset.TryParse(txtStartsAt.Text, out startsAt) ||
                !DateTimeOffset.TryParse(txtEndsAt.Text, out endsAt))
            {
                alertBanner.ShowError("Vui lòng nhập đầy đủ mã bệnh nhân, khoa, bác sĩ và khung giờ hợp lệ.");
                return;
            }

            var svc = new VisitApiService();
            var res = await svc.CreateAppointmentAsync(patientId, deptId, docId, startsAt.ToUniversalTime(), endsAt.ToUniversalTime());
            if (!HandleApiFailure(res, alertBanner))
            {
                pnlCreate.Visible = false;
                alertBanner.ShowSuccess("Đặt lịch khám thành công.");
                await BindAppointmentsAsync(1);
            }
        }

        protected async void rptAppointments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(e.CommandArgument as string, out id)) return;
            var svc = new VisitApiService();
            if (e.CommandName == "CheckIn")
            {
                var res = await svc.CheckInAppointmentAsync(id);
                if (!HandleApiFailure(res, alertBanner))
                {
                    alertBanner.ShowSuccess($"Đã tiếp nhận bệnh nhân. Số thứ tự hàng đợi: #{res.Data.QueueNumber}.");
                    await BindAppointmentsAsync();
                }
            }
            else if (e.CommandName == "Cancel")
            {
                var res = await svc.CancelAppointmentAsync(id);
                if (!HandleApiFailure(res, alertBanner))
                {
                    alertBanner.ShowWarning("Đã hủy lịch khám.");
                    await BindAppointmentsAsync();
                }
            }
            else if (e.CommandName == "NoShow")
            {
                var res = await svc.MarkNoShowAsync(id);
                if (!HandleApiFailure(res, alertBanner))
                {
                    alertBanner.ShowInfo("Đã cập nhật trạng thái Vắng mặt (NoShow).");
                    await BindAppointmentsAsync();
                }
            }
        }

        private async Task LoadLookupsAsync()
        {
            if (!PermissionService.HasPermission("organization.read")) return;
            var org = new OrganizationApiService();
            var depts = await org.GetDepartmentsAsync(1, 100);
            ddlDepartment.Items.Clear();
            if (depts.IsSuccess && depts.Data?.Items != null)
            {
                foreach (var d in depts.Data.Items)
                    ddlDepartment.Items.Add(new ListItem($"{d.Code} — {d.Name}", d.Id.ToString()));
            }
            var docs = await org.GetDoctorsAsync(1, 100);
            ddlDoctor.Items.Clear();
            if (docs.IsSuccess && docs.Data?.Items != null)
            {
                foreach (var d in docs.Data.Items)
                    ddlDoctor.Items.Add(new ListItem($"{d.LicenseNumber} ({d.Specialty})", d.Id.ToString()));
            }
        }

        private async Task BindAppointmentsAsync(int? overridePage = null)
        {
            var page = overridePage ?? ParseQueryPage();
            var svc = new VisitApiService();
            var res = await svc.GetAppointmentsAsync(page, 20, txtFilterDate.Text);
            if (HandleApiFailure(res, alertBanner)) return;

            var items = res.Data?.Items;
            rptAppointments.DataSource = items;
            rptAppointments.DataBind();

            if (items == null || items.Count == 0)
                emptyState.Show("Chưa có lịch hẹn", "Không có lịch hẹn nào trong bộ lọc hiện tại.");
            else
                emptyState.Hide();

            hfCalendarEvents.Value = JsonConvert.SerializeObject((items ?? new System.Collections.Generic.List<Models.AppointmentDto>()).Select(a => new
            {
                id = a.Id,
                title = $"{FormatHelper.TranslateStatus(a.Status)} ({a.PatientId.ToString().Substring(0, 8)})",
                start = a.StartsAt.ToString("o"),
                end = a.EndsAt.ToString("o"),
                color = a.Status == "Cancelled" || a.Status == "NoShow" ? "#da1e28" : "#0f62fe"
            }));

            pager.Bind(ResolveUrl("~/Pages/Appointments/Default.aspx"), res.Data.PageNumber, res.Data.PageSize, res.Data.Total);
        }
    }
}
