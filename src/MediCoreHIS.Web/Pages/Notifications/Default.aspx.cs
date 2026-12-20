using System;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;

namespace MediCoreHIS.Web.Pages.Notifications
{
    public partial class NotificationsPage : BasePage
    {
        protected override string RequiredPermission => "notifications.read";
        protected override string ActiveNavKey => "notifications";

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindListAsync();
            }
        }

        protected async void btnFilter_Click(object sender, EventArgs e)
        {
            await BindListAsync(1);
        }

        protected async void btnReadAll_Click(object sender, EventArgs e)
        {
            var ops = new OperationsApiService();
            var res = await ops.MarkAllNotificationsReadAsync();
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess($"Đã đánh dấu đã đọc {res.Data?.Count ?? 0} thông báo.");
                await BindListAsync();
            }
        }

        protected async void rptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Guid id;
            if (e.CommandName == "MarkRead" && Guid.TryParse(e.CommandArgument as string, out id))
            {
                var ops = new OperationsApiService();
                var res = await ops.MarkNotificationReadAsync(id);
                if (!HandleApiFailure(res, alertBanner))
                {
                    await BindListAsync();
                }
            }
        }

        private async Task BindListAsync(int? overridePage = null)
        {
            var page = overridePage ?? ParseQueryPage();
            bool? unread = null;
            if (ddlUnread.SelectedValue == "true") unread = true;
            else if (ddlUnread.SelectedValue == "false") unread = false;

            var ops = new OperationsApiService();
            var res = await ops.GetNotificationsAsync(page, 20, unread, txtKind.Text);
            if (HandleApiFailure(res, alertBanner)) return;

            var items = res.Data?.Items;
            rptNotifications.DataSource = items;
            rptNotifications.DataBind();

            if (items == null || items.Count == 0)
            {
                emptyState.Show("Không có thông báo nào", "Chưa có thông báo phù hợp với bộ lọc hiện tại.");
            }
            else
            {
                emptyState.Hide();
            }
            pager.Bind(ResolveUrl("~/Pages/Notifications/Default.aspx"), res.Data.PageNumber, res.Data.PageSize, res.Data.Total);
        }
    }
}
