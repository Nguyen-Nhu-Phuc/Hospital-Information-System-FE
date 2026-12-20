<%@ Page Title="Lỗi hệ thống — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Auth.Master" AutoEventWireup="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mc-auth-card" style="text-align:center;">
        <p class="mc-eyebrow mc-mb-xs">HTTP 500</p>
        <h1 class="mc-headline mc-mb-sm">Đã xảy ra lỗi ngoài dự kiến</h1>
        <p class="mc-body-sm mc-text-muted mc-mb-lg">Hệ thống gặp sự cố khi xử lý yêu cầu. Không có dữ liệu nhạy cảm nào được hiển thị.</p>
        <a class="mc-btn mc-btn-primary" href="<%= ResolveUrl("~/Pages/Dashboard/Default.aspx") %>">Về trang chính</a>
    </div>
</asp:Content>
