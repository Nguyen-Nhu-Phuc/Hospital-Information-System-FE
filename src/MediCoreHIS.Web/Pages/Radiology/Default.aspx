<%@ Page Title="Chẩn đoán hình ảnh (RIS) — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Radiology.RadiologyPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Chẩn đoán hình ảnh (RIS) — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Lâm sàng" Title="Hệ thống Chẩn đoán hình ảnh (RIS)" Subtitle="Danh mục X-quang/CT/MRI/Siêu âm, lập lịch, nhập kết quả, duyệt độc lập và tệp đính kèm bảo mật (không tích hợp PACS/DICOM)." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-grid-2">
        <asp:Panel ID="pnlCreateOrder" runat="server" CssClass="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tạo chỉ định CĐHA</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã lượt khám (Encounter GUID)</label><asp:TextBox ID="txtOrderEncounterId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-form-group"><label class="mc-label">Chọn dịch vụ CĐHA</label><asp:CheckBoxList ID="cblServices" runat="server" CssClass="mc-body-sm" /></div>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnCreateOrder" runat="server" Text="Tạo chỉ định CĐHA" CssClass="mc-btn mc-btn-primary" OnClick="btnCreateOrder_Click" data-mc-once="true" /></div>
        </asp:Panel>

        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tra cứu phiếu CĐHA</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã phiếu CĐHA (ImagingOrder GUID)</label><asp:TextBox ID="txtOrderId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-flex mc-flex-wrap mc-gap-xs">
                    <asp:Button ID="btnLoadOrder" runat="server" Text="Tải phiếu" CssClass="mc-btn mc-btn-primary" OnClick="btnLoadOrder_Click" />
                    <asp:Button ID="btnSchedule" runat="server" Visible="false" Text="Lập lịch ngay" CssClass="mc-btn mc-btn-tertiary" OnClick="btnSchedule_Click" />
                    <asp:Button ID="btnStart" runat="server" Visible="false" Text="Bắt đầu chụp" CssClass="mc-btn mc-btn-secondary" OnClick="btnStart_Click" />
                    <asp:Button ID="btnVerify" runat="server" Visible="false" Text="Duyệt kết quả" CssClass="mc-btn mc-btn-primary" OnClick="btnVerify_Click" />
                    <asp:Button ID="btnComplete" runat="server" Visible="false" Text="Hoàn tất" CssClass="mc-btn mc-btn-secondary" OnClick="btnComplete_Click" />
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlOrderDetail" runat="server" Visible="false" CssClass="mc-grid-2">
        <div class="mc-panel">
            <div class="mc-panel-header">
                <h2 class="mc-card-title">Báo cáo kết quả CĐHA</h2>
                <div><asp:Literal ID="litStatus" runat="server" /></div>
            </div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mô tả hình ảnh (Findings)</label><asp:TextBox ID="txtFindings" runat="server" CssClass="mc-textarea" TextMode="MultiLine" /></div>
                <div class="mc-form-group"><label class="mc-label">Kết luận (Conclusion)</label><asp:TextBox ID="txtConclusion" runat="server" CssClass="mc-textarea" TextMode="MultiLine" /></div>
                <div class="mc-form-group"><label class="mc-label">Lý do bổ sung (nếu đã duyệt)</label><asp:TextBox ID="txtAmendReason" runat="server" CssClass="mc-input" /></div>
            </div>
            <div class="mc-panel-footer">
                <asp:Button ID="btnSaveReport" runat="server" Text="Lưu báo cáo" CssClass="mc-btn mc-btn-primary" OnClick="btnSaveReport_Click" />
                <asp:Button ID="btnAmendReport" runat="server" Text="Bổ sung (Amend)" CssClass="mc-btn mc-btn-danger" OnClick="btnAmendReport_Click" />
            </div>
        </div>

        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tệp đính kèm bảo mật (PDF / PNG / JPEG ≤ 5MB)</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group">
                    <label class="mc-label">Tải lên tệp kết quả</label>
                    <asp:FileUpload ID="fuAttachment" runat="server" CssClass="mc-input" />
                </div>
                <asp:Button ID="btnUpload" runat="server" Text="Tải lên đính kèm" CssClass="mc-btn mc-btn-primary mc-btn-sm mc-mb-md" OnClick="btnUpload_Click" />
                <hr />
                <div class="mc-form-group">
                    <label class="mc-label">Tải xuống theo Attachment GUID (được kiểm tra quyền &amp; ghi audit)</label>
                    <asp:TextBox ID="txtDownloadAttachmentId" runat="server" CssClass="mc-input mc-mono" placeholder="UUID tệp đính kèm..." />
                </div>
                <asp:Button ID="btnDownload" runat="server" Text="Tải xuống bảo mật" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" OnClick="btnDownload_Click" />
            </div>
        </div>
    </asp:Panel>

    <div class="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Danh mục dịch vụ CĐHA</h2></div>
        <div class="mc-table-wrap" style="border:0;">
            <asp:Repeater ID="rptCatalog" runat="server">
                <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã</th><th>Tên dịch vụ</th><th>Phân loại</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></strong></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Category") as string) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
