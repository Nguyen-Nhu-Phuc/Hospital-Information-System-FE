using System;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;

namespace MediCoreHIS.Web.Pages.Authentication
{
    public partial class ChangePasswordPage : BasePage
    {
        protected async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrent.Text) || string.IsNullOrWhiteSpace(txtNew.Text))
            {
                alertBanner.ShowError("Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.");
                return;
            }
            if (txtNew.Text != txtConfirm.Text)
            {
                alertBanner.ShowError("Mật khẩu xác nhận không khớp.");
                return;
            }

            var auth = new AuthApiService();
            var res = await auth.ChangePasswordAsync(txtCurrent.Text, txtNew.Text);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess("Đổi mật khẩu thành công. Các phiên đăng nhập cũ đã được thu hồi.");
            }
        }
    }
}
