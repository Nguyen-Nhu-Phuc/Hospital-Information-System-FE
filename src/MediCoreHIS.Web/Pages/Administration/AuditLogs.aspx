<%@ Page Title="Nhật ký hệ thống — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="AuditLogs.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Administration.AuditLogsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Nhật ký hệ thống — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Quản trị" Title="Nhật ký kiểm toán hệ thống (Audit Logs)" Subtitle="Nhật ký chỉ ghi thêm (append-only) chứa siêu dữ liệu hành động, tài nguyên, kết quả và mã tương quan — không lưu mật khẩu hay nội dung bệnh án." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtResourceType">Lọc theo loại tài nguyên (ResourceType)</label>
            <asp:TextBox ID="txtResourceType" runat="server" CssClass="mc-input" placeholder="VD: StaffUser, MedicalRecord, Invoice, Department..." MaxLength="100" />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnFilter" runat="server" Text="Lọc nhật ký" CssClass="mc-btn mc-btn-primary" OnClick="btnFilter_Click" />
        </div>
    </div>

    <div class="mc-table-wrap">
        <asp:Repeater ID="rptLogs" runat="server">
            <HeaderTemplate>
                <table class="mc-table">
                    <thead><tr><th>Thời gian</th><th>Hành động</th><th>Tài nguyên</th><th>Resource ID</th><th>Kết quả</th><th>Actor ID</th><th>Correlation ID</th></tr></thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("OccurredAt")) %></td>
                    <td><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Action") as string) %></strong></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ResourceType") as string) %></td>
                    <td class="mc-mono"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ResourceId") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Outcome") as string) %></td>
                    <td class="mc-mono"><%# Eval("ActorId") %></td>
                    <td class="mc-mono mc-caption"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("CorrelationId") as string) %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>
    <mc:EmptyState ID="emptyState" runat="server" />
    <mc:Pagination ID="pager" runat="server" />
</asp:Content>
