<%@ Page Title="Quản lý kho & Lô thuốc — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Inventory.InventoryPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Quản lý kho &amp; Lô thuốc — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Dược và kho" Title="Quản lý kho &amp; Sổ cái tồn kho" Subtitle="Theo dõi tồn kho khả dụng (chưa hết hạn), cảnh báo sắp hết hàng, tạo lô nhập kho và lịch sử giao dịch bất biến." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <asp:Panel ID="pnlStockActions" runat="server" CssClass="mc-grid-2">
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tạo lô thuốc mới</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã thuốc (Medicine GUID)</label><asp:TextBox ID="txtBatchMedId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-grid-2">
                    <div class="mc-form-group"><label class="mc-label">Số lô (Batch Number)</label><asp:TextBox ID="txtBatchNum" runat="server" CssClass="mc-input" /></div>
                    <div class="mc-form-group"><label class="mc-label">Hạn sử dụng</label><asp:TextBox ID="txtBatchExp" runat="server" CssClass="mc-input" TextMode="Date" /></div>
                </div>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnCreateBatch" runat="server" Text="Tạo lô thuốc" CssClass="mc-btn mc-btn-primary" OnClick="btnCreateBatch_Click" data-mc-once="true" /></div>
        </div>

        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Nhập kho / Điều chỉnh tồn lô</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã lô (Batch GUID)</label><asp:TextBox ID="txtStockBatchId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-grid-2">
                    <div class="mc-form-group"><label class="mc-label">Biến động SL (+ nhập / - điều chỉnh)</label><asp:TextBox ID="txtStockQty" runat="server" CssClass="mc-input" TextMode="Number" /></div>
                    <div class="mc-form-group"><label class="mc-label">Chứng từ tham chiếu</label><asp:TextBox ID="txtStockRef" runat="server" CssClass="mc-input" placeholder="PNK-2026-001" /></div>
                </div>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnChangeStock" runat="server" Text="Ghi sổ tồn kho" CssClass="mc-btn mc-btn-secondary" OnClick="btnChangeStock_Click" data-mc-once="true" /></div>
        </div>
    </asp:Panel>

    <!-- Current Usable Stock -->
    <div class="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Tồn kho khả dụng (Chưa hết hạn)</h2></div>
        <div class="mc-table-wrap" style="border:0;">
            <asp:Repeater ID="rptStock" runat="server">
                <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã</th><th>Tên thuốc</th><th class="mc-numeric">Tồn khả dụng</th><th class="mc-numeric">Ngưỡng tối thiểu</th><th>Cảnh báo</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></strong></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                        <td class="mc-numeric"><strong><%# Eval("QuantityOnHand") %></strong></td>
                        <td class="mc-numeric"><%# Eval("ReorderLevel") %></td>
                        <td><%# (bool)Eval("IsLowStock") ? "<span class=\"mc-badge mc-badge-error\"><span class=\"mc-badge-dot\"></span>Tồn kho thấp</span>" : "<span class=\"mc-badge mc-badge-success\"><span class=\"mc-badge-dot\"></span>Đủ hàng</span>" %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>

    <!-- Immutable Movements Ledger -->
    <div class="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Sổ cái giao dịch tồn kho gần đây</h2></div>
        <div class="mc-table-wrap" style="border:0;">
            <asp:Repeater ID="rptMovements" runat="server">
                <HeaderTemplate><table class="mc-table"><thead><tr><th>Thời gian</th><th>Lô thuốc</th><th>Loại giao dịch</th><th class="mc-numeric">Biến động SL</th><th>Tham chiếu</th></tr></thead><tbody></HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("OccurredAt")) %></td>
                        <td class="mc-mono"><%# Eval("BatchId") %></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Kind") as string) %></td>
                        <td class="mc-numeric"><strong><%# Eval("QuantityDelta") %></strong></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Reference") as string) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
