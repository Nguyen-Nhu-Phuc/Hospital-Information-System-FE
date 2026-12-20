using System;
using System.Threading.Tasks;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;

namespace MediCoreHIS.Web.Pages.Administration
{
    public partial class AuditLogsPage : BasePage
    {
        protected override string RequiredPermission => "audit.read";
        protected override string ActiveNavKey => "audit";

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) await BindLogsAsync();
        }

        protected async void btnFilter_Click(object sender, EventArgs e) => await BindLogsAsync(1);

        private async Task BindLogsAsync(int? overridePage = null)
        {
            var page = overridePage ?? ParseQueryPage();
            var res = await new OperationsApiService().GetAuditLogsAsync(page, 20, txtResourceType.Text);
            if (HandleApiFailure(res, alertBanner)) return;
            var items = res.Data?.Items;
            rptLogs.DataSource = items;
            rptLogs.DataBind();
            if (items == null || items.Count == 0) emptyState.Show("Không có bản ghi nhật ký", "Không tìm thấy sự kiện phù hợp với bộ lọc.");
            else emptyState.Hide();
            pager.Bind(ResolveUrl("~/Pages/Administration/AuditLogs.aspx"), res.Data.PageNumber, res.Data.PageSize, res.Data.Total);
        }
    }
}
