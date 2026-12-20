<%@ Page Title="Quản lý bệnh nhân — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Patients.PatientsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Quản lý bệnh nhân — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Tiếp nhận" Title="Quản lý bệnh nhân" Subtitle="Tra cứu, đăng ký mới, kiểm tra trùng hồ sơ và xem chi tiết hành chính bệnh nhân." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <!-- Search Toolbar -->
    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtSearch">Tìm theo mã hoặc họ tên</label>
            <asp:TextBox ID="txtSearch" runat="server" CssClass="mc-input" MaxLength="100" placeholder="Nhập mã BN hoặc họ tên..." />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="mc-btn mc-btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnToggleCreate" runat="server" Text="+ Đăng ký bệnh nhân mới" CssClass="mc-btn mc-btn-secondary" OnClick="btnToggleCreate_Click" CausesValidation="false" />
        </div>
    </div>

    <!-- Registration Panel (gated by patients.write) -->
    <asp:Panel ID="pnlCreate" runat="server" Visible="false" CssClass="mc-panel">
        <div class="mc-panel-header">
            <h2 class="mc-card-title">Đăng ký bệnh nhân mới</h2>
            <asp:Button ID="btnCheckDuplicate" runat="server" Text="Kiểm tra hồ sơ trùng" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" OnClick="btnCheckDuplicate_Click" CausesValidation="false" />
        </div>
        <div class="mc-panel-body">
            <asp:Panel ID="pnlDuplicates" runat="server" Visible="false" CssClass="mc-alert mc-alert-warning">
                <div>
                    <div class="mc-alert-title">Phát hiện hồ sơ nghi ngờ trùng khớp</div>
                    <asp:Repeater ID="rptDuplicates" runat="server">
                        <ItemTemplate>
                            <div><span class="mc-mono"><%# Eval("Code") %></span> — <strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("FullName") as string) %></strong> (NS: <%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateString(Eval("DateOfBirth") as string) %>) — <a href="Detail.aspx?id=<%# Eval("Id") %>">Xem hồ sơ</a></div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:Panel>

            <div class="mc-grid-3">
                <div class="mc-form-group">
                    <label class="mc-label" for="txtFullName">Họ và tên <span class="mc-required">*</span></label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="mc-input" MaxLength="200" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="txtDob">Ngày sinh <span class="mc-required">*</span></label>
                    <asp:TextBox ID="txtDob" runat="server" CssClass="mc-input" TextMode="Date" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="ddlSex">Giới tính <span class="mc-required">*</span></label>
                    <asp:DropDownList ID="ddlSex" runat="server" CssClass="mc-select">
                        <asp:ListItem Value="Female" Text="Nữ" />
                        <asp:ListItem Value="Male" Text="Nam" />
                        <asp:ListItem Value="Other" Text="Khác" />
                        <asp:ListItem Value="Unknown" Text="Chưa xác định" />
                    </asp:DropDownList>
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="txtPhone">Số điện thoại</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="mc-input" MaxLength="30" />
                </div>
                <div class="mc-form-group" style="grid-column: span 2;">
                    <label class="mc-label" for="txtAddress">Địa chỉ</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="mc-input" MaxLength="500" />
                </div>
            </div>
        </div>
        <div class="mc-panel-footer">
            <asp:Button ID="btnCancelCreate" runat="server" Text="Đóng" CssClass="mc-btn mc-btn-ghost" OnClick="btnToggleCreate_Click" CausesValidation="false" />
            <asp:Button ID="btnCreatePatient" runat="server" Text="Lưu hồ sơ bệnh nhân" CssClass="mc-btn mc-btn-primary" OnClick="btnCreatePatient_Click" data-mc-once="true" />
        </div>
    </asp:Panel>

    <!-- Patient Table -->
    <div class="mc-table-wrap">
        <asp:Repeater ID="rptPatients" runat="server">
            <HeaderTemplate>
                <table class="mc-table">
                    <thead>
                        <tr>
                            <th>Mã BN</th>
                            <th>Họ và tên</th>
                            <th>Ngày sinh</th>
                            <th>Giới tính</th>
                            <th>Điện thoại</th>
                            <th>Trạng thái</th>
                            <th class="mc-numeric">Thao tác</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></strong></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("FullName") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateString(Eval("DateOfBirth") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Sex") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Phone") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml((bool)Eval("IsArchived") ? "Inactive" : "Active") %></td>
                    <td class="mc-numeric">
                        <a class="mc-btn mc-btn-tertiary mc-btn-sm" href="Detail.aspx?id=<%# Eval("Id") %>">Chi tiết</a>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>

    <mc:EmptyState ID="emptyState" runat="server" />
    <mc:Pagination ID="pager" runat="server" />
</asp:Content>
