<%@ Page Title="Đăng nhập — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Auth.Master" AutoEventWireup="true" Async="true" CodeBehind="Login.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Authentication.LoginPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Đăng nhập — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mc-auth-card">
        <p class="mc-eyebrow mc-mb-xs">Cổng nhân viên bệnh viện</p>
        <h1 class="mc-headline mc-mb-md">Đăng nhập MediCore HIS</h1>
        <mc:AlertBanner ID="alertBanner" runat="server" />

        <div class="mc-form-group">
            <label class="mc-label" for="txtEmail">Email công vụ <span class="mc-required">*</span></label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="mc-input" TextMode="Email" MaxLength="200" autocomplete="username" placeholder="nhanvien@medicore.local" />
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Vui lòng nhập email." CssClass="mc-field-error" Display="Dynamic" />
        </div>

        <div class="mc-form-group">
            <label class="mc-label" for="txtPassword">Mật khẩu <span class="mc-required">*</span></label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="mc-input" TextMode="Password" MaxLength="128" autocomplete="current-password" />
            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Vui lòng nhập mật khẩu." CssClass="mc-field-error" Display="Dynamic" />
        </div>

        <div class="mc-mt-lg">
            <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="mc-btn mc-btn-primary" Style="width:100%;" OnClick="btnLogin_Click" data-mc-once="true" />
        </div>

        <hr />
        <p class="mc-caption mc-mb-0">
            Tài khoản nhân viên được cấp phát bởi quản trị hệ thống. Phiên làm việc lưu trữ mã xác thực ở phía máy chủ và tự động xoay vòng refresh token.
        </p>
    </div>
</asp:Content>
