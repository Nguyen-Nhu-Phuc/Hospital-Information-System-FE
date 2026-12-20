<%@ Page Title="Hồ sơ bệnh nhân — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Detail.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Patients.PatientDetailPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Hồ sơ bệnh nhân — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Bệnh nhân" Title="Hồ sơ chi tiết bệnh nhân" />
    <mc:AlertBanner ID="alertBanner" runat="server" />
    <mc:PatientBanner ID="patientBanner" runat="server" />

    <div class="mc-grid-2">
        <!-- Administrative Info -->
        <div class="mc-panel">
            <div class="mc-panel-header">
                <h2 class="mc-card-title">Thông tin hành chính</h2>
                <asp:Button ID="btnArchive" runat="server" Text="Lưu trữ hồ sơ" CssClass="mc-btn mc-btn-danger mc-btn-sm" OnClick="btnArchive_Click" data-mc-confirm="Xác nhận lưu trữ hồ sơ bệnh nhân này? Hồ sơ đã lưu trữ sẽ không thể chỉnh sửa." />
            </div>
            <div class="mc-panel-body">
                <div class="mc-form-group">
                    <label class="mc-label" for="txtFullName">Họ và tên</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="mc-input" MaxLength="200" />
                </div>
                <div class="mc-grid-2">
                    <div class="mc-form-group">
                        <label class="mc-label" for="txtDob">Ngày sinh</label>
                        <asp:TextBox ID="txtDob" runat="server" CssClass="mc-input" TextMode="Date" />
                    </div>
                    <div class="mc-form-group">
                        <label class="mc-label" for="ddlSex">Giới tính</label>
                        <asp:DropDownList ID="ddlSex" runat="server" CssClass="mc-select">
                            <asp:ListItem Value="Female" Text="Nữ" />
                            <asp:ListItem Value="Male" Text="Nam" />
                            <asp:ListItem Value="Other" Text="Khác" />
                            <asp:ListItem Value="Unknown" Text="Chưa xác định" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="txtPhone">Số điện thoại</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="mc-input" MaxLength="30" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="txtAddress">Địa chỉ</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="mc-input" MaxLength="500" />
                </div>
            </div>
            <asp:Panel ID="pnlEditFooter" runat="server" CssClass="mc-panel-footer">
                <asp:Button ID="btnUpdate" runat="server" Text="Cập nhật thông tin" CssClass="mc-btn mc-btn-primary" OnClick="btnUpdate_Click" />
            </asp:Panel>
        </div>

        <!-- Emergency Contacts & Insurance -->
        <div>
            <div class="mc-panel">
                <div class="mc-panel-header"><h2 class="mc-card-title">Người liên hệ khẩn cấp</h2></div>
                <div class="mc-panel-body">
                    <asp:Repeater ID="rptContacts" runat="server">
                        <HeaderTemplate><table class="mc-table mc-mb-md"><thead><tr><th>Họ tên</th><th>Quan hệ</th><th>Điện thoại</th></tr></thead><tbody></HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                                <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Relationship") as string) %></td>
                                <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Phone") as string) %></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate></tbody></table></FooterTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlAddContact" runat="server" CssClass="mc-grid-3">
                        <asp:TextBox ID="txtContactName" runat="server" CssClass="mc-input" placeholder="Tên người liên hệ" />
                        <asp:TextBox ID="txtContactRel" runat="server" CssClass="mc-input" placeholder="Quan hệ" />
                        <asp:TextBox ID="txtContactPhone" runat="server" CssClass="mc-input" placeholder="Số điện thoại" />
                        <div style="grid-column: span 3;">
                            <asp:Button ID="btnAddContact" runat="server" Text="+ Thêm liên hệ khẩn cấp" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" OnClick="btnAddContact_Click" />
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <div class="mc-panel">
                <div class="mc-panel-header"><h2 class="mc-card-title">Thông tin bảo hiểm y tế</h2></div>
                <div class="mc-panel-body">
                    <asp:Repeater ID="rptInsurance" runat="server">
                        <HeaderTemplate><table class="mc-table mc-mb-md"><thead><tr><th>Đơn vị bảo hiểm</th><th>Số thẻ / Hợp đồng</th><th>Hiệu lực đến</th></tr></thead><tbody></HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Provider") as string) %></td>
                                <td class="mc-mono"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("PolicyNumber") as string) %></td>
                                <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateString(Eval("ExpiresOn") as string) %></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate></tbody></table></FooterTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlAddInsurance" runat="server" CssClass="mc-grid-3">
                        <asp:TextBox ID="txtInsProvider" runat="server" CssClass="mc-input" placeholder="Đơn vị bảo hiểm" />
                        <asp:TextBox ID="txtInsPolicy" runat="server" CssClass="mc-input" placeholder="Số thẻ bảo hiểm" />
                        <asp:TextBox ID="txtInsExpires" runat="server" CssClass="mc-input" TextMode="Date" />
                        <div style="grid-column: span 3;">
                            <asp:Button ID="btnAddInsurance" runat="server" Text="+ Thêm bảo hiểm" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" OnClick="btnAddInsurance_Click" />
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>

    <!-- Encounter History -->
    <div class="mc-panel">
        <div class="mc-panel-header">
            <h2 class="mc-card-title">Lịch sử lượt khám (Encounters)</h2>
            <a class="mc-btn mc-btn-ghost mc-btn-sm" href="Default.aspx">Quay lại danh sách</a>
        </div>
        <div class="mc-table-wrap" style="border:0;">
            <asp:Repeater ID="rptEncounters" runat="server">
                <HeaderTemplate>
                    <table class="mc-table">
                        <thead><tr><th>Mã lượt khám</th><th>Khoa</th><th>Trạng thái</th><th class="mc-numeric">Mở lâm sàng</th></tr></thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="mc-mono"><%# Eval("Id") %></td>
                        <td class="mc-mono"><%# Eval("DepartmentId") %></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Status") as string) %></td>
                        <td class="mc-numeric">
                            <a class="mc-btn mc-btn-tertiary mc-btn-sm" href="../Clinical/Default.aspx?encounterId=<%# Eval("Id") %>">Khám bệnh / EMR</a>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
