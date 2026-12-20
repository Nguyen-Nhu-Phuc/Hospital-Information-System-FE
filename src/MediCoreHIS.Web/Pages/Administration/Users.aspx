<%@ Page Title="Người dùng & Phân quyền — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Users.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Administration.UsersPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Người dùng &amp; Phân quyền — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Quản trị" Title="Quản lý người dùng, Vai trò &amp; Ma trận quyền" Subtitle="Cấp phát tài khoản nhân viên, khóa/mở tài khoản, đặt lại mật khẩu và cấu hình quyền theo vai trò." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-grid-2">
        <!-- Create User -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Cấp tài khoản nhân viên mới</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Email <span class="mc-required">*</span></label><asp:TextBox ID="txtEmail" runat="server" CssClass="mc-input" TextMode="Email" /></div>
                <div class="mc-form-group"><label class="mc-label">Mật khẩu khởi tạo (≥ 12 ký tự, có ký tự đặc biệt) <span class="mc-required">*</span></label><asp:TextBox ID="txtPassword" runat="server" CssClass="mc-input" TextMode="Password" /></div>
                <div class="mc-grid-2">
                    <div class="mc-form-group"><label class="mc-label">Vai trò</label><asp:DropDownList ID="ddlRole" runat="server" CssClass="mc-select" /></div>
                    <div class="mc-form-group"><label class="mc-label">Khoa phòng (tùy chọn)</label><asp:DropDownList ID="ddlDept" runat="server" CssClass="mc-select" /></div>
                </div>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnCreateUser" runat="server" Text="Tạo tài khoản" CssClass="mc-btn mc-btn-primary" OnClick="btnCreateUser_Click" data-mc-once="true" /></div>
        </div>

        <!-- Role Permission Matrix -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Cập nhật ma trận quyền cho vai trò</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Chọn vai trò cần cập nhật quyền</label><asp:DropDownList ID="ddlMatrixRole" runat="server" CssClass="mc-select" /></div>
                <div class="mc-form-group" style="max-height:220px;overflow-y:auto;border:1px solid var(--mc-hairline);padding:12px;">
                    <asp:CheckBoxList ID="cblPermissions" runat="server" CssClass="mc-body-sm" />
                </div>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnSaveRolePerms" runat="server" Text="Lưu phân quyền vai trò" CssClass="mc-btn mc-btn-secondary" OnClick="btnSaveRolePerms_Click" data-mc-confirm="Thay thế toàn bộ danh sách quyền cho vai trò đã chọn?" /></div>
        </div>
    </div>

    <!-- Users Table -->
    <div class="mc-table-wrap">
        <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
            <HeaderTemplate><table class="mc-table"><thead><tr><th>Email</th><th>Khoa phòng</th><th>Trạng thái</th><th class="mc-numeric">Thao tác</th></tr></thead><tbody></HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Email") as string) %></strong></td>
                    <td class="mc-mono"><%# Eval("DepartmentId") %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml((bool)Eval("IsActive") ? "Active" : "Inactive") %></td>
                    <td class="mc-numeric">
                        <asp:LinkButton ID="lnkToggle" runat="server" CommandName='<%# (bool)Eval("IsActive") ? "Disable" : "Enable" %>' CommandArgument='<%# Eval("Id") %>' CssClass='<%# (bool)Eval("IsActive") ? "mc-btn mc-btn-danger mc-btn-sm" : "mc-btn mc-btn-primary mc-btn-sm" %>' Text='<%# (bool)Eval("IsActive") ? "Vô hiệu hóa" : "Kích hoạt" %>' data-mc-confirm="Xác nhận thay đổi trạng thái tài khoản này?" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>
    <mc:Pagination ID="pager" runat="server" />
</asp:Content>
