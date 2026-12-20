<%@ Page Title="IT Helpdesk — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Helpdesk.HelpdeskPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">IT Helpdesk — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Quản trị & Hỗ trợ" Title="IT Helpdesk — Quản lý yêu cầu hỗ trợ kỹ thuật" Subtitle="Tạo phiếu hỗ trợ, phân công xử lý, trao đổi bình luận và theo dõi trạng thái xử lý. Không sao chép dữ liệu bệnh án vào phiếu IT." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-grid-2">
        <!-- Create Ticket -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tạo phiếu yêu cầu hỗ trợ mới</h2></div>
            <div class="mc-panel-body">
                <div class="mc-grid-2">
                    <div class="mc-form-group"><label class="mc-label">Danh mục sự cố <span class="mc-required">*</span></label><asp:TextBox ID="txtCategory" runat="server" CssClass="mc-input" placeholder="Hardware / Network / HIS" /></div>
                    <div class="mc-form-group">
                        <label class="mc-label">Mức độ ưu tiên</label>
                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="mc-select">
                            <asp:ListItem Value="Low" Text="Thấp (Low)" />
                            <asp:ListItem Value="Medium" Text="Trung bình (Medium)" Selected="True" />
                            <asp:ListItem Value="High" Text="Cao (High)" />
                            <asp:ListItem Value="Critical" Text="Khẩn cấp (Critical)" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="mc-form-group"><label class="mc-label">Tiêu đề <span class="mc-required">*</span></label><asp:TextBox ID="txtTitle" runat="server" CssClass="mc-input" MaxLength="200" /></div>
                <div class="mc-form-group"><label class="mc-label">Mô tả chi tiết <span class="mc-required">*</span></label><asp:TextBox ID="txtDescription" runat="server" CssClass="mc-textarea" TextMode="MultiLine" /></div>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnCreate" runat="server" Text="Gửi yêu cầu hỗ trợ" CssClass="mc-btn mc-btn-primary" OnClick="btnCreate_Click" data-mc-once="true" /></div>
        </div>

        <!-- Ticket Detail & Actions -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Xử lý &amp; Chi tiết phiếu</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã phiếu (Ticket GUID)</label><asp:TextBox ID="txtTicketId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-flex mc-flex-wrap mc-gap-xs mc-mb-md">
                    <asp:Button ID="btnLoadTicket" runat="server" Text="Tải phiếu" CssClass="mc-btn mc-btn-primary mc-btn-sm" OnClick="btnLoadTicket_Click" />
                    <asp:Button ID="btnStartTicket" runat="server" Visible="false" Text="Bắt đầu xử lý" CssClass="mc-btn mc-btn-secondary mc-btn-sm" OnClick="btnStartTicket_Click" />
                    <asp:Button ID="btnCloseTicket" runat="server" Visible="false" Text="Đóng phiếu" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" OnClick="btnCloseTicket_Click" />
                    <asp:Button ID="btnReopenTicket" runat="server" Visible="false" Text="Mở lại" CssClass="mc-btn mc-btn-danger mc-btn-sm" OnClick="btnReopenTicket_Click" />
                </div>

                <asp:Panel ID="pnlTicketDetail" runat="server" Visible="false">
                    <div class="mc-mb-sm"><strong><asp:Literal ID="litTicketTitle" runat="server" /></strong> — <asp:Literal ID="litTicketStatus" runat="server" /></div>
                    <p class="mc-body-sm mc-text-muted mc-mb-md"><asp:Literal ID="litTicketDesc" runat="server" /></p>

                    <asp:Panel ID="pnlItActions" runat="server" Visible="false" CssClass="mc-mb-md">
                        <div class="mc-form-group"><label class="mc-label">Nội dung xử lý / Giải pháp (Resolution)</label><asp:TextBox ID="txtResolution" runat="server" CssClass="mc-input" /></div>
                        <asp:Button ID="btnResolve" runat="server" Text="Đánh dấu đã xử lý (Resolve)" CssClass="mc-btn mc-btn-primary mc-btn-sm" OnClick="btnResolve_Click" />
                    </asp:Panel>

                    <div class="mc-form-group"><label class="mc-label">Thêm bình luận trao đổi</label><asp:TextBox ID="txtComment" runat="server" CssClass="mc-input" /></div>
                    <asp:Button ID="btnAddComment" runat="server" Text="Gửi bình luận" CssClass="mc-btn mc-btn-tertiary mc-btn-sm mc-mb-md" OnClick="btnAddComment_Click" />

                    <asp:Repeater ID="rptComments" runat="server">
                        <HeaderTemplate><ul class="mc-timeline"></HeaderTemplate>
                        <ItemTemplate>
                            <li class="mc-timeline-item">
                                <div class="mc-caption"><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("CreatedAt")) %></div>
                                <div class="mc-body-sm"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Text") as string) %></div>
                            </li>
                        </ItemTemplate>
                        <FooterTemplate></ul></FooterTemplate>
                    </asp:Repeater>
                </asp:Panel>
            </div>
        </div>
    </div>

    <!-- Tickets Table -->
    <div class="mc-table-wrap">
        <asp:Repeater ID="rptTickets" runat="server">
            <HeaderTemplate><table class="mc-table"><thead><tr><th>Tiêu đề</th><th>Danh mục</th><th>Ưu tiên</th><th>Trạng thái</th><th>Ngày tạo</th><th class="mc-numeric">Xem</th></tr></thead><tbody></HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Title") as string) %></strong></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Category") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Priority") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Status") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("CreatedAt")) %></td>
                    <td class="mc-numeric"><a class="mc-btn mc-btn-tertiary mc-btn-sm" href="Default.aspx?ticketId=<%# Eval("Id") %>">Chi tiết</a></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>
    <mc:EmptyState ID="emptyState" runat="server" />
    <mc:Pagination ID="pager" runat="server" />
</asp:Content>
