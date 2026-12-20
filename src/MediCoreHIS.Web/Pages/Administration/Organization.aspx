<%@ Page Title="Khoa phòng & Dịch vụ — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Organization.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Administration.OrganizationPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Khoa phòng &amp; Dịch vụ — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Quản trị" Title="Khoa phòng, Nhân sự, Bác sĩ &amp; Dịch vụ y tế" Subtitle="Quản lý cơ cấu tổ chức bệnh viện và bảng giá dịch vụ theo thời gian hiệu lực." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-grid-2">
        <!-- Departments -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Danh mục khoa phòng</h2></div>
            <div class="mc-panel-body">
                <asp:Panel ID="pnlCreateDept" runat="server" CssClass="mc-grid-3 mc-mb-md">
                    <asp:TextBox ID="txtDeptCode" runat="server" CssClass="mc-input" placeholder="Mã khoa (VD: NOIKHOA)" MaxLength="20" />
                    <asp:TextBox ID="txtDeptName" runat="server" CssClass="mc-input" placeholder="Tên khoa phòng" MaxLength="200" />
                    <asp:Button ID="btnAddDept" runat="server" Text="+ Thêm khoa" CssClass="mc-btn mc-btn-primary mc-btn-sm" OnClick="btnAddDept_Click" />
                </asp:Panel>
                <asp:Repeater ID="rptDepartments" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã</th><th>Tên khoa phòng</th><th>Trạng thái</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></strong></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml((bool)Eval("IsActive") ? "Active" : "Inactive") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>

        <!-- Services -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Danh mục dịch vụ y tế</h2></div>
            <div class="mc-panel-body">
                <asp:Panel ID="pnlCreateService" runat="server" CssClass="mc-grid-3 mc-mb-md">
                    <asp:TextBox ID="txtSvcCode" runat="server" CssClass="mc-input" placeholder="Mã dịch vụ" MaxLength="20" />
                    <asp:TextBox ID="txtSvcName" runat="server" CssClass="mc-input" placeholder="Tên dịch vụ" MaxLength="200" />
                    <asp:Button ID="btnAddService" runat="server" Text="+ Thêm dịch vụ" CssClass="mc-btn mc-btn-primary mc-btn-sm" OnClick="btnAddService_Click" />
                </asp:Panel>
                <asp:Repeater ID="rptServices" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã</th><th>Tên dịch vụ</th><th>Trạng thái</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></strong></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml((bool)Eval("IsActive") ? "Active" : "Inactive") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>

    <!-- Employees & Doctors -->
    <div class="mc-grid-2">
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Nhân viên (phạm vi khoa phòng)</h2></div>
            <div class="mc-table-wrap" style="border:0;">
                <asp:Repeater ID="rptEmployees" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã NV</th><th>Họ và tên</th><th>Trạng thái</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="mc-mono"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("FullName") as string) %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml((bool)Eval("IsActive") ? "Active" : "Inactive") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Hồ sơ bác sĩ</h2></div>
            <div class="mc-table-wrap" style="border:0;">
                <asp:Repeater ID="rptDoctors" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Số chứng chỉ hành nghề</th><th>Chuyên khoa</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("LicenseNumber") as string) %></strong></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Specialty") as string) %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
