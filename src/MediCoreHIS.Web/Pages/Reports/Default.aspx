<%@ Page Title="Báo cáo & Xuất Excel — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Reports.ReportsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Báo cáo &amp; Xuất Excel — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Báo cáo" Title="Báo cáo thống kê &amp; Xuất Excel" Subtitle="Thống kê lượt khám, doanh thu (hóa đơn vs thực thu vs hoàn tiền), tồn kho dược và xuất tệp Excel (.xlsx) từ máy chủ." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtFrom">Từ ngày (UTC)</label>
            <asp:TextBox ID="txtFrom" runat="server" CssClass="mc-input" TextMode="Date" />
        </div>
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtTo">Đến ngày (UTC)</label>
            <asp:TextBox ID="txtTo" runat="server" CssClass="mc-input" TextMode="Date" />
        </div>
        <div class="mc-toolbar-item">
            <label class="mc-label" for="ddlDepartment">Khoa phòng</label>
            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="mc-select" />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnRun" runat="server" Text="Xem báo cáo" CssClass="mc-btn mc-btn-primary" OnClick="btnRun_Click" />
            <asp:Button ID="btnExport" runat="server" Text="Xuất Excel (.xlsx)" CssClass="mc-btn mc-btn-secondary" OnClick="btnExport_Click" />
        </div>
    </div>

    <!-- Revenue Summary -->
    <div class="mc-kpi-grid">
        <div class="mc-kpi-card is-primary"><span class="mc-kpi-label">Tổng hóa đơn (Billed)</span><span class="mc-kpi-value"><asp:Literal ID="litBilled" runat="server" Text="0 ₫" /></span></div>
        <div class="mc-kpi-card is-success"><span class="mc-kpi-label">Tổng thu (Collected)</span><span class="mc-kpi-value"><asp:Literal ID="litCollected" runat="server" Text="0 ₫" /></span></div>
        <div class="mc-kpi-card is-warning"><span class="mc-kpi-label">Tổng hoàn tiền (Refunded)</span><span class="mc-kpi-value"><asp:Literal ID="litRefunded" runat="server" Text="0 ₫" /></span></div>
        <div class="mc-kpi-card"><span class="mc-kpi-label">Thực thu ròng (Net)</span><span class="mc-kpi-value"><asp:Literal ID="litNet" runat="server" Text="0 ₫" /></span></div>
    </div>

    <div class="mc-grid-2">
        <!-- Visits Report -->
        <div class="mc-panel">
            <div class="mc-panel-header">
                <h2 class="mc-card-title">Báo cáo lượt khám theo trạng thái</h2>
                <span class="mc-caption">Lịch hẹn trong kỳ: <asp:Literal ID="litVisitsAppt" runat="server" Text="0" /></span>
            </div>
            <div class="mc-table-wrap" style="border:0;">
                <asp:Repeater ID="rptVisits" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Trạng thái lượt khám</th><th class="mc-numeric">Số lượng</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate><tr><td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Status") as string) %></td><td class="mc-numeric"><strong><%# Eval("Count") %></strong></td></tr></ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>

        <!-- Inventory Report -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Báo cáo tồn kho &amp; Thuốc sắp hết hạn (30 ngày)</h2></div>
            <div class="mc-table-wrap" style="border:0;">
                <asp:Repeater ID="rptInventory" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã</th><th>Tên thuốc</th><th class="mc-numeric">Khả dụng</th><th class="mc-numeric">Sắp hết hạn</th><th>Cảnh báo</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="mc-mono"><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                            <td class="mc-numeric"><%# Eval("UsableStock") %></td>
                            <td class="mc-numeric"><%# Eval("ExpiringUnits") %></td>
                            <td><%# (bool)Eval("LowStock") ? "<span class=\"mc-badge mc-badge-error\"><span class=\"mc-badge-dot\"></span>Tồn thấp</span>" : "<span class=\"mc-badge mc-badge-success\"><span class=\"mc-badge-dot\"></span>Ổn định</span>" %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
