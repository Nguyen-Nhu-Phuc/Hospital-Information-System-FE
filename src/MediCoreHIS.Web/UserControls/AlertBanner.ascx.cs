using System.Web.UI;
using MediCoreHIS.Web.Helpers;

namespace MediCoreHIS.Web.UserControls
{
    public partial class AlertBanner : UserControl
    {
        public void ShowSuccess(string message, string title = "Thành công") => Show("success", title, message);
        public void ShowError(string message, string title = "Không thể thực hiện yêu cầu") => Show("error", title, message);
        public void ShowWarning(string message, string title = "Cảnh báo") => Show("warning", title, message);
        public void ShowInfo(string message, string title = "Thông báo") => Show("info", title, message);

        public void Clear()
        {
            pnlAlert.Visible = false;
        }

        private void Show(string variant, string title, string message)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = $"mc-alert mc-alert-{variant}";
            litTitle.Text = FormatHelper.Encode(title);
            litMessage.Text = FormatHelper.Encode(message);
        }
    }
}
