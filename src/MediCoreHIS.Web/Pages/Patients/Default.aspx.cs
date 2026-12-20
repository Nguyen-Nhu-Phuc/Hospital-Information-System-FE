using System;
using System.Threading.Tasks;
using System.Web;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Patients
{
    public partial class PatientsPage : BasePage
    {
        protected override string RequiredPermission => "patients.read";
        protected override string ActiveNavKey => "patients";

        protected async void Page_Load(object sender, EventArgs e)
        {
            btnToggleCreate.Visible = PermissionService.HasPermission("patients.write");
            if (!IsPostBack)
            {
                txtSearch.Text = Request.QueryString["search"] ?? string.Empty;
                await BindPatientsAsync();
            }
        }

        protected async void btnSearch_Click(object sender, EventArgs e)
        {
            await BindPatientsAsync(1);
        }

        protected void btnToggleCreate_Click(object sender, EventArgs e)
        {
            pnlCreate.Visible = !pnlCreate.Visible;
            pnlDuplicates.Visible = false;
        }

        protected async void btnCheckDuplicate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtDob.Text))
            {
                alertBanner.ShowWarning("Vui lòng nhập Họ tên và Ngày sinh để kiểm tra trùng.");
                return;
            }
            var svc = new VisitApiService();
            var res = await svc.GetDuplicateCandidatesAsync(txtFullName.Text.Trim(), txtDob.Text.Trim(), txtPhone.Text);
            if (HandleApiFailure(res, alertBanner)) return;

            if (res.Data != null && res.Data.Count > 0)
            {
                pnlDuplicates.Visible = true;
                rptDuplicates.DataSource = res.Data;
                rptDuplicates.DataBind();
            }
            else
            {
                pnlDuplicates.Visible = false;
                alertBanner.ShowInfo("Không tìm thấy hồ sơ trùng khớp.");
            }
        }

        protected async void btnCreatePatient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtDob.Text))
            {
                alertBanner.ShowError("Họ tên và ngày sinh là bắt buộc.");
                return;
            }

            var svc = new VisitApiService();
            var res = await svc.CreatePatientAsync(new
            {
                fullName = txtFullName.Text.Trim(),
                dateOfBirth = txtDob.Text.Trim(),
                sex = ddlSex.SelectedValue,
                phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
            });

            if (HandleApiFailure(res, alertBanner)) return;

            Response.Redirect($"Detail.aspx?id={res.Data.Id}", true);
        }

        private async Task BindPatientsAsync(int? overridePage = null)
        {
            var page = overridePage ?? ParseQueryPage();
            var svc = new VisitApiService();
            var res = await svc.GetPatientsAsync(page, 20, txtSearch.Text);
            if (HandleApiFailure(res, alertBanner)) return;

            var items = res.Data?.Items;
            rptPatients.DataSource = items;
            rptPatients.DataBind();

            if (items == null || items.Count == 0)
            {
                emptyState.Show("Không tìm thấy bệnh nhân", "Thử thay đổi từ khóa tìm kiếm hoặc đăng ký bệnh nhân mới.");
            }
            else
            {
                emptyState.Hide();
            }

            var baseUrl = ResolveUrl("~/Pages/Patients/Default.aspx");
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                baseUrl += "?search=" + HttpUtility.UrlEncode(txtSearch.Text.Trim());
            }
            pager.Bind(baseUrl, res.Data.PageNumber, res.Data.PageSize, res.Data.Total);
        }
    }
}
