<%@ Page Title="Đổi mật khẩu — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="ChangePassword.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Authentication.ChangePasswordPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Đổi mật khẩu — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Tài khoản" Title="Đổi mật khẩu" Subtitle="Sau khi đổi mật khẩu thành công, toàn bộ phiên đăng nhập cũ sẽ bị thu hồi." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-panel" style="max-width:540px;">
        <div class="mc-panel-header"><h2 class="mc-card-title">Cập nhật mật khẩu cá nhân</h2></div>
        <div class="mc-panel-body">
            <div class="mc-form-group">
                <label class="mc-label" for="txtCurrent">Mật khẩu hiện tại <span class="mc-required">*</span></label>
                <asp:TextBox ID="txtCurrent" runat="server" CssClass="mc-input" TextMode="Password" />
            </div>
            <div class="mc-form-group">
                <label class="mc-label" for="txtNew">Mật khẩu mới (tối thiểu 12 ký tự, có ký tự đặc biệt) <span class="mc-required">*</span></label>
                <asp:TextBox ID="txtNew" runat="server" CssClass="mc-input" TextMode="Password" />
            </div>
            <div class="mc-form-group">
                <label class="mc-label" for="txtConfirm">Xác nhận mật khẩu mới <span class="mc-required">*</span></label>
                <asp:TextBox ID="txtConfirm" runat="server" CssClass="mc-input" TextMode="Password" />
            </div>
        </div>
        <div class="mc-panel-footer">
            <asp:Button ID="btnSave" runat="server" Text="Cập nhật mật khẩu" CssClass="mc-btn mc-btn-primary" OnClick="btnSave_Click" data-mc-once="true" />
        </div>
    </div>
</asp:Content>
