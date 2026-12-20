<%@ Page Title="Xét nghiệm (LIS) — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Laboratory.LaboratoryPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Xét nghiệm (LIS) — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Lâm sàng" Title="Hệ thống Xét nghiệm (LIS)" Subtitle="Danh mục xét nghiệm, chỉ định, lấy mẫu, xử lý, nhập kết quả, duyệt độc lập và lịch sử bổ sung." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-grid-2">
        <!-- Create Lab Order (Doctor) -->
        <asp:Panel ID="pnlCreateOrder" runat="server" CssClass="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tạo chỉ định xét nghiệm</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã lượt khám (Encounter GUID)</label><asp:TextBox ID="txtOrderEncounterId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-form-group"><label class="mc-label">Chọn xét nghiệm</label><asp:CheckBoxList ID="cblLabTests" runat="server" CssClass="mc-body-sm" /></div>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnCreateOrder" runat="server" Text="Tạo phiếu chỉ định" CssClass="mc-btn mc-btn-primary" OnClick="btnCreateOrder_Click" data-mc-once="true" /></div>
        </asp:Panel>

        <!-- Lookup Lab Order -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tra cứu &amp; Xử lý phiếu xét nghiệm</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã phiếu xét nghiệm (LabOrder GUID)</label><asp:TextBox ID="txtLabOrderId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-flex mc-gap-xs">
                    <asp:Button ID="btnLoadOrder" runat="server" Text="Tải phiếu xét nghiệm" CssClass="mc-btn mc-btn-primary" OnClick="btnLoadOrder_Click" />
                    <asp:Button ID="btnProcessOrder" runat="server" Visible="false" Text="Bắt đầu xử lý mẫu" CssClass="mc-btn mc-btn-secondary" OnClick="btnProcessOrder_Click" />
                    <asp:Button ID="btnCompleteOrder" runat="server" Visible="false" Text="Hoàn tất phiếu" CssClass="mc-btn mc-btn-tertiary" OnClick="btnCompleteOrder_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Order Detail -->
    <asp:Panel ID="pnlOrderDetail" runat="server" Visible="false" CssClass="mc-panel">
        <div class="mc-panel-header">
            <h2 class="mc-card-title">Chi tiết phiếu xét nghiệm</h2>
            <div><asp:Literal ID="litOrderStatus" runat="server" /></div>
        </div>
        <div class="mc-panel-body">
            <div class="mc-grid-3 mc-mb-md">
                <div><label class="mc-label">Mã mẫu (Sample Identifier)</label><asp:TextBox ID="txtSampleId" runat="server" CssClass="mc-input" placeholder="SMP-001" /></div>
                <div><label class="mc-label">Giá trị kết quả</label><asp:TextBox ID="txtResultVal" runat="server" CssClass="mc-input" placeholder="Ví dụ: 5.4" /></div>
                <div><label class="mc-label">Lý do bổ sung (nếu amend)</label><asp:TextBox ID="txtAmendReason" runat="server" CssClass="mc-input" placeholder="Lý do hiệu chỉnh sau duyệt" /></div>
            </div>
            <asp:Repeater ID="rptOrderItems" runat="server" OnItemCommand="rptOrderItems_ItemCommand">
                <HeaderTemplate>
                    <table class="mc-table">
                        <thead><tr><th>Mã mục</th><th>Mã mẫu</th><th>Kết quả</th><th>Đơn vị / Tham chiếu</th><th>Trạng thái duyệt</th><th class="mc-numeric">Thao tác</th></tr></thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="mc-mono"><%# Eval("Id") %></td>
                        <td class="mc-mono"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("SampleIdentifier") as string) %></td>
                        <td><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ResultValue") as string) %></strong></td>
                        <td class="mc-caption"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ResultUnit") as string) %> (<%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ReferenceText") as string) %>)</td>
                        <td><%# Eval("VerifiedAt") != null ? MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml("Verified") : MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml("Processing") %></td>
                        <td class="mc-numeric">
                            <asp:LinkButton ID="lnkCollect" runat="server" CommandName="Collect" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Visible='<%# CanProcess && Eval("CollectedAt") == null %>' Text="Lấy mẫu" />
                            <asp:LinkButton ID="lnkResult" runat="server" CommandName="Result" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-primary mc-btn-sm" Visible='<%# CanProcess && Eval("VerifiedAt") == null %>' Text="Nhập KQ" />
                            <asp:LinkButton ID="lnkVerify" runat="server" CommandName="Verify" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-secondary mc-btn-sm" Visible='<%# CanVerify && Eval("EnteredAt") != null && Eval("VerifiedAt") == null %>' Text="Duyệt KQ" />
                            <asp:LinkButton ID="lnkAmend" runat="server" CommandName="Amend" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-danger mc-btn-sm" Visible='<%# CanVerify && Eval("VerifiedAt") != null %>' Text="Bổ sung" />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </asp:Panel>

    <!-- Lab Test Catalog -->
    <div class="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Danh mục xét nghiệm hoạt động</h2></div>
        <div class="mc-table-wrap" style="border:0;">
            <asp:Repeater ID="rptCatalog" runat="server">
                <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã</th><th>Tên xét nghiệm</th><th>Nhóm</th><th>Đơn vị</th><th>Khoảng tham chiếu</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></strong></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Category") as string) %></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Unit") as string) %></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("ReferenceText") as string) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
