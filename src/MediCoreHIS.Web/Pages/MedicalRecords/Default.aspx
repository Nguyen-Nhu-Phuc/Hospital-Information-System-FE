<%@ Page Title="Hồ sơ bệnh án điện tử (EMR) — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.MedicalRecords.MedicalRecordsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Hồ sơ bệnh án điện tử — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Lâm sàng" Title="Hồ sơ bệnh án điện tử (EMR)" Subtitle="Xem hồ sơ bệnh án đã ký ở chế độ chỉ đọc và toàn bộ lịch sử phiên bản bổ sung (amendments)." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtRecordId">Mã bệnh án (MedicalRecord GUID)</label>
            <asp:TextBox ID="txtRecordId" runat="server" CssClass="mc-input mc-mono" placeholder="UUID bệnh án..." />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnLoad" runat="server" Text="Tra cứu hồ sơ" CssClass="mc-btn mc-btn-primary" OnClick="btnLoad_Click" />
        </div>
    </div>

    <asp:Panel ID="pnlDocument" runat="server" Visible="false">
        <div class="mc-panel">
            <div class="mc-panel-header">
                <div>
                    <h2 class="mc-card-title">Bản gốc bệnh án</h2>
                    <span class="mc-caption">Mã lượt khám: <span class="mc-mono"><asp:Literal ID="litEncounterId" runat="server" /></span></span>
                </div>
                <div><asp:Literal ID="litSignedBadge" runat="server" /></div>
            </div>
            <div class="mc-panel-body">
                <div class="mc-grid-2">
                    <div class="mc-form-group"><span class="mc-label">Triệu chứng</span><div class="mc-body-sm"><asp:Literal ID="litSymptoms" runat="server" /></div></div>
                    <div class="mc-form-group"><span class="mc-label">Tiền sử</span><div class="mc-body-sm"><asp:Literal ID="litHistory" runat="server" /></div></div>
                    <div class="mc-form-group"><span class="mc-label">Khám lâm sàng</span><div class="mc-body-sm"><asp:Literal ID="litExamination" runat="server" /></div></div>
                    <div class="mc-form-group"><span class="mc-label">Ghi chú điều trị</span><div class="mc-body-sm"><asp:Literal ID="litTreatment" runat="server" /></div></div>
                </div>
            </div>
        </div>

        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Lịch sử phiên bản bổ sung (Append-Only Amendments)</h2></div>
            <div class="mc-panel-body">
                <asp:Repeater ID="rptVersions" runat="server">
                    <HeaderTemplate><ul class="mc-timeline"></HeaderTemplate>
                    <ItemTemplate>
                        <li class="mc-timeline-item">
                            <div class="mc-body-emphasis">Phiên bản v<%# Eval("VersionNumber") %> — <%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("CreatedAt")) %></div>
                            <div class="mc-caption mc-mb-xs">Lý do: <%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Reason") as string) %></div>
                            <div class="mc-body-sm"><strong>Khám:</strong> <%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Examination") as string) %></div>
                            <div class="mc-body-sm"><strong>Điều trị:</strong> <%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("TreatmentNotes") as string) %></div>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate></ul></FooterTemplate>
                </asp:Repeater>
                <mc:EmptyState ID="emptyVersions" runat="server" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
