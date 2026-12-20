using System;
using System.Web.UI;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authentication;

namespace MediCoreHIS.Web.Pages.Authentication
{
    public partial class LoginPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && SessionAuthStore.IsAuthenticated)
            {
                Response.Redirect("~/Pages/Dashboard/Default.aspx", true);
            }
        }

        protected async void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            var email = txtEmail.Text?.Trim();
            var password = txtPassword.Text;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                alertBanner.ShowError("Vui lòng nhập đầy đủ email và mật khẩu.");
                return;
            }

            var auth = new AuthApiService();
            var result = await auth.LoginAsync(email, password);
            if (!result.IsSuccess)
            {
                alertBanner.ShowError(result.ErrorMessage, "Đăng nhập thất bại");
                return;
            }

            var returnUrl = Request.QueryString["returnUrl"];
            if (!string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith("/", StringComparison.Ordinal) && !returnUrl.StartsWith("//", StringComparison.Ordinal))
            {
                Response.Redirect(returnUrl, true);
                return;
            }

            Response.Redirect("~/Pages/Dashboard/Default.aspx", true);
        }
    }
}
