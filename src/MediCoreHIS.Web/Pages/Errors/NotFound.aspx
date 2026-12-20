<%@ Page Title="Không tìm thấy trang — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mc-empty-state" style="max-width:600px;margin:48px auto;">
        <p class="mc-eyebrow mc-mb-xs">HTTP 404</p>
        <h1 class="mc-headline mc-mb-sm">Không tìm thấy tài nguyên</h1>
        <p class="mc-body-sm mc-text-muted mc-mb-lg">Trang hoặc bản ghi bạn yêu cầu không tồn tại hoặc nằm ngoài phạm vi khoa phòng được phân quyền.</p>
        <a class="mc-btn mc-btn-primary" href="<%= ResolveUrl("~/Pages/Dashboard/Default.aspx") %>">Quay lại Bảng điều khiển</a>
    </div>
</asp:Content>
