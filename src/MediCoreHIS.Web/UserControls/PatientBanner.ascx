<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PatientBanner.ascx.cs" Inherits="MediCoreHIS.Web.UserControls.PatientBanner" %>
<asp:Panel ID="pnlBanner" runat="server" Visible="false">
    <div class="mc-patient-banner" role="region" aria-label="Thông tin nhận diện bệnh nhân">
        <div class="mc-patient-banner-meta">
            <div>
                <span class="mc-patient-field-label">Mã bệnh nhân</span>
                <span class="mc-patient-field-val mc-mono"><asp:Literal ID="litCode" runat="server" /></span>
            </div>
            <div>
                <span class="mc-patient-field-label">Họ và tên</span>
                <span class="mc-patient-field-val"><asp:Literal ID="litFullName" runat="server" /></span>
            </div>
            <div>
                <span class="mc-patient-field-label">Ngày sinh</span>
                <span class="mc-patient-field-val"><asp:Literal ID="litDob" runat="server" /></span>
            </div>
            <div>
                <span class="mc-patient-field-label">Giới tính</span>
                <span class="mc-patient-field-val"><asp:Literal ID="litSex" runat="server" /></span>
            </div>
            <div>
                <span class="mc-patient-field-label">Điện thoại</span>
                <span class="mc-patient-field-val"><asp:Literal ID="litPhone" runat="server" /></span>
            </div>
        </div>
        <div>
            <asp:Literal ID="litStatusBadge" runat="server" />
        </div>
    </div>
    <asp:Panel ID="pnlAllergies" runat="server" Visible="false" CssClass="mc-allergy-banner" role="alert">
        <strong>Cảnh báo dị ứng:</strong>
        <asp:Literal ID="litAllergies" runat="server" />
    </asp:Panel>
</asp:Panel>
