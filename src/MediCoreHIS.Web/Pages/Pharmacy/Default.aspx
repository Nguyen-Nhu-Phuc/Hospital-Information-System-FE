<%@ Page Title="Dược & Đơn thuốc — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Pharmacy.PharmacyPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Dược &amp; Đơn thuốc — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Dược và kho" Title="Danh mục thuốc, Kê đơn &amp; Cấp phát" Subtitle="Quản lý danh mục thuốc, bảng giá hiệu lực, kê đơn bác sĩ, cấp phát FEFO có khóa chống trùng (idempotency) và hoàn nhập cấp phát." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <!-- Prescription Lookup & Dispensing -->
    <div class="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Tra cứu, Ký, Hủy &amp; Cấp phát đơn thuốc</h2></div>
        <div class="mc-panel-body">
            <div class="mc-grid-3 mc-mb-md">
                <div><label class="mc-label">Mã đơn thuốc (Prescription GUID)</label><asp:TextBox ID="txtRxId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div><label class="mc-label">Số lượng cấp phát / Điều chỉnh</label><asp:TextBox ID="txtActionQty" runat="server" CssClass="mc-input" TextMode="Number" Text="1" /></div>
                <div><label class="mc-label">Lý do (Hủy / Điều chỉnh / Hoàn nhập)</label><asp:TextBox ID="txtActionReason" runat="server" CssClass="mc-input" placeholder="Bắt buộc khi hủy/sửa/hoàn nhập" /></div>
            </div>
            <div class="mc-flex mc-flex-wrap mc-gap-xs mc-mb-md">
                <asp:Button ID="btnLoadRx" runat="server" Text="Tải đơn thuốc" CssClass="mc-btn mc-btn-primary" OnClick="btnLoadRx_Click" />
                <asp:Button ID="btnSignRx" runat="server" Visible="false" Text="Ký đơn thuốc (Bác sĩ)" CssClass="mc-btn mc-btn-secondary" OnClick="btnSignRx_Click" data-mc-confirm="Ký đơn thuốc trước khi lập hóa đơn. Xác nhận?" data-mc-once="true" />
                <asp:Button ID="btnCancelRx" runat="server" Visible="false" Text="Hủy đơn thuốc" CssClass="mc-btn mc-btn-danger" OnClick="btnCancelRx_Click" data-mc-confirm="Xác nhận hủy đơn thuốc này? Nếu đã xuất hóa đơn, hệ thống sẽ tự động tạo ghi có." data-mc-once="true" />
            </div>

            <asp:Panel ID="pnlRxDetail" runat="server" Visible="false">
                <div class="mc-mb-sm">
                    <span class="mc-caption">Trạng thái đơn: </span><asp:Literal ID="litRxStatus" runat="server" />
                </div>
                <asp:Repeater ID="rptRxItems" runat="server" OnItemCommand="rptRxItems_ItemCommand">
                    <HeaderTemplate>
                        <table class="mc-table mc-mb-md">
                            <thead><tr><th>Thuốc (ID)</th><th>Liều / Đường dùng / Tần suất</th><th class="mc-numeric">Kê</th><th class="mc-numeric">Đã phát</th><th class="mc-numeric">Còn lại</th><th class="mc-numeric">Thao tác</th></tr></thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="mc-mono"><%# Eval("MedicineId") %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Dose") as string) %> · <%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Route") as string) %> · <%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Frequency") as string) %> (<%# Eval("DurationDays") %> ngày)</td>
                            <td class="mc-numeric"><%# Eval("Quantity") %></td>
                            <td class="mc-numeric"><%# Eval("DispensedQuantity") %></td>
                            <td class="mc-numeric"><strong><%# Eval("RemainingQuantity") %></strong></td>
                            <td class="mc-numeric">
                                <asp:LinkButton ID="lnkDispense" runat="server" CommandName="Dispense" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-primary mc-btn-sm" Visible='<%# CanDispense && (int)Eval("RemainingQuantity") > 0 %>' Text="Cấp phát FEFO" />
                                <asp:LinkButton ID="lnkAmendQty" runat="server" CommandName="AmendQty" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Visible='<%# CanPrescribe %>' Text="Sửa SL" />
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>

                <asp:Panel ID="pnlDispensations" runat="server" Visible="false">
                    <h3 class="mc-body-emphasis mc-mb-xs">Lịch sử cấp phát (Dispensations)</h3>
                    <asp:Repeater ID="rptDispensations" runat="server" OnItemCommand="rptDispensations_ItemCommand">
                        <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã cấp phát</th><th>Lô thuốc</th><th class="mc-numeric">SL</th><th>Thời gian</th><th>Trạng thái</th><th class="mc-numeric">Hoàn nhập</th></tr></thead><tbody></HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td class="mc-mono"><%# Eval("Id") %></td>
                                <td class="mc-mono"><%# Eval("BatchId") %></td>
                                <td class="mc-numeric"><%# Eval("Quantity") %></td>
                                <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("DispensedAt")) %></td>
                                <td><%# (bool)Eval("Reversed") ? MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml("Cancelled") : MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml("Dispensed") %></td>
                                <td class="mc-numeric">
                                    <asp:LinkButton ID="lnkReverse" runat="server" CommandName="Reverse" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-danger mc-btn-sm" Visible='<%# CanDispense && !(bool)Eval("Reversed") %>' Text="Hoàn nhập" data-mc-confirm="Xác nhận hoàn nhập lô cấp phát này về kho?" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate></tbody></table></FooterTemplate>
                    </asp:Repeater>
                </asp:Panel>
            </asp:Panel>
        </div>
    </div>

    <!-- Medicine Catalog -->
    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtSearch">Tìm thuốc theo mã / tên</label>
            <asp:TextBox ID="txtSearch" runat="server" CssClass="mc-input" MaxLength="100" />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="mc-btn mc-btn-primary" OnClick="btnSearch_Click" />
            <a class="mc-btn mc-btn-tertiary" href="../Inventory/Default.aspx">Quản lý kho &amp; Lô thuốc</a>
        </div>
    </div>

    <div class="mc-table-wrap">
        <asp:Repeater ID="rptMedicines" runat="server">
            <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã thuốc</th><th>Tên thuốc</th><th>Đơn vị</th><th>Nhóm</th><th class="mc-numeric">Ngưỡng cảnh báo</th><th>Trạng thái</th></tr></thead><tbody></HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Code") as string) %></strong></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Name") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Unit") as string) %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Category") as string) %></td>
                    <td class="mc-numeric"><%# Eval("ReorderLevel") %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml((bool)Eval("IsActive") ? "Active" : "Inactive") %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>
    <mc:EmptyState ID="emptyState" runat="server" />
    <mc:Pagination ID="pager" runat="server" />
</asp:Content>
