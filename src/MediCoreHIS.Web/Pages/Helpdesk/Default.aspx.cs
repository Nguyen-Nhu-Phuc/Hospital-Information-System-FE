using System;
using System.Threading.Tasks;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Helpdesk
{
    public partial class HelpdeskPage : BasePage
    {
        protected override string RequiredPermission => "helpdesk.read";
        protected override string ActiveNavKey => "helpdesk";

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindListAsync();
                var id = ParseQueryGuid("ticketId");
                if (id != Guid.Empty) { txtTicketId.Text = id.ToString(); await LoadTicketAsync(id); }
            }
        }

        protected async void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategory.Text) || string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                alertBanner.ShowError("Vui lòng nhập danh mục, tiêu đề và mô tả sự cố.");
                return;
            }
            var res = await new OperationsApiService().CreateTicketAsync(txtCategory.Text.Trim(), txtTitle.Text.Trim(), txtDescription.Text.Trim(), ddlPriority.SelectedValue);
            if (!HandleApiFailure(res, alertBanner))
            {
                txtTitle.Text = txtDescription.Text = string.Empty;
                txtTicketId.Text = res.Data.Id.ToString();
                alertBanner.ShowSuccess("Đã tạo phiếu hỗ trợ thành công.");
                await BindListAsync();
                await LoadTicketAsync(res.Data.Id);
            }
        }

        protected async void btnLoadTicket_Click(object sender, EventArgs e)
        {
            Guid id;
            if (Guid.TryParse(txtTicketId.Text.Trim(), out id)) await LoadTicketAsync(id);
            else alertBanner.ShowError("GUID phiếu không hợp lệ.");
        }

        protected async void btnStartTicket_Click(object sender, EventArgs e) => await RunActionAsync(id => new OperationsApiService().StartTicketAsync(id), "Đã chuyển trạng thái Đang xử lý.");
        protected async void btnCloseTicket_Click(object sender, EventArgs e) => await RunActionAsync(id => new OperationsApiService().CloseTicketAsync(id), "Đã đóng phiếu.");
        protected async void btnReopenTicket_Click(object sender, EventArgs e) => await RunActionAsync(id => new OperationsApiService().ReopenTicketAsync(id), "Đã mở lại phiếu.");
        protected async void btnResolve_Click(object sender, EventArgs e) => await RunActionAsync(id => new OperationsApiService().ResolveTicketAsync(id, txtResolution.Text.Trim()), "Đã ghi nhận giải pháp xử lý.");

        protected async void btnAddComment_Click(object sender, EventArgs e)
        {
            Guid id;
            if (!Guid.TryParse(txtTicketId.Text.Trim(), out id) || string.IsNullOrWhiteSpace(txtComment.Text)) return;
            var res = await new OperationsApiService().AddTicketCommentAsync(id, txtComment.Text.Trim());
            if (!HandleApiFailure(res, alertBanner))
            {
                txtComment.Text = string.Empty;
                await LoadTicketAsync(id);
            }
        }

        private async Task RunActionAsync(Func<Guid, Task<Models.ApiResult<object>>> op, string okMsg)
        {
            Guid id;
            if (!Guid.TryParse(txtTicketId.Text.Trim(), out id)) return;
            var res = await op(id);
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess(okMsg);
                await BindListAsync();
                await LoadTicketAsync(id);
            }
        }

        private async Task LoadTicketAsync(Guid id)
        {
            var res = await new OperationsApiService().GetTicketDetailAsync(id);
            if (HandleApiFailure(res, alertBanner)) { pnlTicketDetail.Visible = false; return; }
            pnlTicketDetail.Visible = true;
            var t = res.Data.Ticket;
            litTicketTitle.Text = FormatHelper.Encode(t.Title);
            litTicketDesc.Text = FormatHelper.Encode(t.Description);
            litTicketStatus.Text = FormatHelper.StatusBadgeHtml(t.Status);

            var canManage = PermissionService.HasPermission("helpdesk.manage");
            pnlItActions.Visible = canManage && (t.Status == "InProgress" || t.Status == "Assigned" || t.Status == "Open");
            btnStartTicket.Visible = canManage && (t.Status == "Open" || t.Status == "Assigned" || t.Status == "Reopened");
            btnCloseTicket.Visible = t.Status == "Resolved";
            btnReopenTicket.Visible = t.Status == "Resolved" || t.Status == "Closed";

            rptComments.DataSource = res.Data.Comments;
            rptComments.DataBind();
        }

        private async Task BindListAsync()
        {
            var page = ParseQueryPage();
            var res = await new OperationsApiService().GetTicketsAsync(page, 20);
            if (HandleApiFailure(res, alertBanner)) return;
            var items = res.Data?.Items;
            rptTickets.DataSource = items;
            rptTickets.DataBind();
            if (items == null || items.Count == 0) emptyState.Show("Chưa có phiếu hỗ trợ", "Tạo phiếu hỗ trợ mới khi gặp sự cố kỹ thuật.");
            else emptyState.Hide();
            pager.Bind(ResolveUrl("~/Pages/Helpdesk/Default.aspx"), res.Data.PageNumber, res.Data.PageSize, res.Data.Total);
        }
    }
}
