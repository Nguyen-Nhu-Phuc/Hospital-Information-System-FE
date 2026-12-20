<%@ Page Title="Trung tâm thông báo — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Notifications.NotificationsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Trung tâm thông báo — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Hệ thống" Title="Trung tâm thông báo" Subtitle="Thông báo chỉ chứa siêu dữ liệu (loại sự kiện và mã tài nguyên), không chứa thông tin lâm sàng nhạy cảm." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="ddlUnread">Trạng thái đọc</label>
            <asp:DropDownList ID="ddlUnread" runat="server" CssClass="mc-select">
                <asp:ListItem Value="" Text="Tất cả" />
                <asp:ListItem Value="true" Text="Chỉ chưa đọc" />
                <asp:ListItem Value="false" Text="Đã đọc" />
            </asp:DropDownList>
        </div>
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtKind">Loại sự kiện (kind)</label>
            <asp:TextBox ID="txtKind" runat="server" CssClass="mc-input" MaxLength="60" placeholder="Ví dụ: LabVerified, LowStock..." />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnFilter" runat="server" Text="Lọc" CssClass="mc-btn mc-btn-primary" OnClick="btnFilter_Click" />
            <asp:Button ID="btnReadAll" runat="server" Text="Đánh dấu đã đọc tất cả" CssClass="mc-btn mc-btn-secondary" OnClick="btnReadAll_Click" data-mc-once="true" />
        </div>
    </div>

    <div class="mc-table-wrap">
        <asp:Repeater ID="rptNotifications" runat="server" OnItemCommand="rptNotifications_ItemCommand">
            <HeaderTemplate>
                <table class="mc-table">
                    <thead>
                        <tr>
                            <th>Thời gian</th>
                            <th>Loại thông báo</th>
                            <th>Tài nguyên</th>
                            <th>Mã tham chiếu</th>
                            <th>Trạng thái</th>
                            <th class="mc-numeric">Thao tác</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("CreatedAt")) %></td>
                    <td><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Kind") as string) %></strong></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ResourceType") as string) %></td>
                    <td class="mc-mono"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ResourceId") as string) %></td>
                    <td><%# (bool)Eval("IsRead") ? MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml("Completed") : MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml("Open") %></td>
                    <td class="mc-numeric">
                        <asp:LinkButton ID="lnkMarkRead" runat="server" CommandName="MarkRead" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Visible='<%# !(bool)Eval("IsRead") %>' Text="Đánh dấu đã đọc" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>

    <mc:EmptyState ID="emptyState" runat="server" />
    <mc:Pagination ID="pager" runat="server" />
</asp:Content>
