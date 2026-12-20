using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Models;
using MediCoreHIS.Web.Services.Api;

namespace MediCoreHIS.Web.Pages.Administration
{
    public partial class UsersPage : BasePage
    {
        protected override string RequiredPermission => "identity.manage";
        protected override string ActiveNavKey => "users";

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await LoadLookupsAsync();
                await BindUsersAsync();
            }
        }

        protected async void btnCreateUser_Click(object sender, EventArgs e)
        {
            Guid deptId;
            Guid? deptOpt = Guid.TryParse(ddlDept.SelectedValue, out deptId) ? (Guid?)deptId : null;
            var res = await new AuthApiService().CreateUserAsync(new CreateUserRequest
            {
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                Role = ddlRole.SelectedValue,
                DepartmentId = deptOpt
            });
            if (!HandleApiFailure(res, alertBanner))
            {
                txtEmail.Text = txtPassword.Text = string.Empty;
                alertBanner.ShowSuccess("Đã tạo tài khoản nhân viên mới.");
                await BindUsersAsync();
            }
        }

        protected async void btnSaveRolePerms_Click(object sender, EventArgs e)
        {
            Guid roleId;
            if (!Guid.TryParse(ddlMatrixRole.SelectedValue, out roleId)) return;
            var selected = cblPermissions.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Value).ToList();
            var res = await new AuthApiService().SetRolePermissionsAsync(roleId, selected);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess("Đã cập nhật ma trận quyền cho vai trò.");
            }
        }

        protected async void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Guid userId;
            if (!Guid.TryParse(e.CommandArgument as string, out userId)) return;
            var active = e.CommandName == "Enable";
            var res = await new AuthApiService().SetUserStateAsync(userId, active);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess(active ? "Đã kích hoạt lại tài khoản." : "Đã vô hiệu hóa tài khoản và thu hồi phiên đăng nhập.");
                await BindUsersAsync();
            }
        }

        private async Task LoadLookupsAsync()
        {
            var auth = new AuthApiService();
            var roles = await auth.GetRolesAsync();
            ddlRole.Items.Clear();
            ddlMatrixRole.Items.Clear();
            if (roles.IsSuccess && roles.Data != null)
            {
                foreach (var r in roles.Data)
                {
                    ddlRole.Items.Add(new ListItem(r.Name, r.Name));
                    ddlMatrixRole.Items.Add(new ListItem(r.Name, r.Id.ToString()));
                }
            }

            var perms = await auth.GetPermissionsAsync();
            cblPermissions.Items.Clear();
            if (perms.IsSuccess && perms.Data != null)
            {
                foreach (var p in perms.Data)
                    cblPermissions.Items.Add(new ListItem(p.Code, p.Code));
            }

            var depts = await new OrganizationApiService().GetDepartmentsAsync(1, 100);
            ddlDept.Items.Clear();
            ddlDept.Items.Add(new ListItem("— Toàn viện / Không gắn khoa —", string.Empty));
            if (depts.IsSuccess && depts.Data?.Items != null)
            {
                foreach (var d in depts.Data.Items)
                    ddlDept.Items.Add(new ListItem($"{d.Code} — {d.Name}", d.Id.ToString()));
            }
        }

        private async Task BindUsersAsync()
        {
            var page = ParseQueryPage();
            var res = await new AuthApiService().GetUsersAsync(page, 20);
            if (HandleApiFailure(res, alertBanner)) return;
            rptUsers.DataSource = res.Data?.Items;
            rptUsers.DataBind();
            pager.Bind(ResolveUrl("~/Pages/Administration/Users.aspx"), res.Data.PageNumber, res.Data.PageSize, res.Data.Total);
        }
    }
}
