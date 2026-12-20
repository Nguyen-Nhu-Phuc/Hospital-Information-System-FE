<%@ Page Title="Không có quyền truy cập — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mc-empty-state" style="max-width:600px;margin:48px auto;">
        <p class="mc-eyebrow mc-mb-xs">HTTP 403</p>
        <h1 class="mc-headline mc-mb-sm">Không có quyền truy cập</h1>
        <p class="mc-body-sm mc-text-muted mc-mb-lg">Tài khoản hiện tại không được phân quyền sử dụng chức năng này. Vui lòng liên hệ Quản trị hệ thống nếu bạn cần bổ sung quyền.</p>
        <a class="mc-btn mc-btn-primary" href="<%= ResolveUrl("~/Pages/Dashboard/Default.aspx") %>">Quay lại Bảng điều khiển</a>
    </div>
</asp:Content>
