<%@ Page Title="Hóa đơn & Thanh toán — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Billing.BillingPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Hóa đơn &amp; Thanh toán — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Tài chính" Title="Hóa đơn, Thanh toán &amp; Điều chỉnh tài chính" Subtitle="Hiển thị số tiền do máy chủ tính toán (VNĐ). Hỗ trợ thu một phần, hoàn tiền, đảo giao dịch (reversal), điều chỉnh Nợ/Có và hủy hóa đơn." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-grid-2">
        <!-- Create Invoice -->
        <asp:Panel ID="pnlCreateInvoice" runat="server" CssClass="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Lập hóa đơn cho lượt khám</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã lượt khám (Encounter GUID)</label><asp:TextBox ID="txtNewEncounterId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-grid-2">
                    <div class="mc-form-group"><label class="mc-label">Mã dịch vụ (tùy chọn)</label><asp:TextBox ID="txtServiceId" runat="server" CssClass="mc-input mc-mono" placeholder="UUID dịch vụ" /></div>
                    <div class="mc-form-group"><label class="mc-label">Số lượng dịch vụ</label><asp:TextBox ID="txtServiceQty" runat="server" CssClass="mc-input" TextMode="Number" Text="1" /></div>
                </div>
                <p class="mc-caption mc-mb-0">Các đơn thuốc đã ký và chỉ định XN/CĐHA có gắn dịch vụ sẽ được máy chủ tự động tính giá vào hóa đơn.</p>
            </div>
            <div class="mc-panel-footer"><asp:Button ID="btnCreateInvoice" runat="server" Text="Tạo hóa đơn" CssClass="mc-btn mc-btn-primary" OnClick="btnCreateInvoice_Click" data-mc-once="true" /></div>
        </asp:Panel>

        <!-- Lookup Invoice -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tra cứu hóa đơn</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group"><label class="mc-label">Mã hóa đơn (Invoice GUID)</label><asp:TextBox ID="txtInvoiceId" runat="server" CssClass="mc-input mc-mono" /></div>
                <div class="mc-flex mc-gap-xs">
                    <asp:Button ID="btnLoadInvoice" runat="server" Text="Tải hóa đơn" CssClass="mc-btn mc-btn-primary" OnClick="btnLoadInvoice_Click" />
                    <asp:Button ID="btnVoidInvoice" runat="server" Visible="false" Text="Hủy hóa đơn (Void)" CssClass="mc-btn mc-btn-danger" OnClick="btnVoidInvoice_Click" data-mc-confirm="Xác nhận hủy hóa đơn này?" data-mc-once="true" />
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlInvoiceDetail" runat="server" Visible="false">
        <!-- Server-calculated Totals KPI -->
        <div class="mc-kpi-grid">
            <div class="mc-kpi-card is-primary"><span class="mc-kpi-label">Tổng hóa đơn</span><span class="mc-kpi-value"><asp:Literal ID="litTotal" runat="server" /></span><span class="mc-kpi-meta"><asp:Literal ID="litInvStatus" runat="server" /></span></div>
            <div class="mc-kpi-card is-success"><span class="mc-kpi-label">Đã thanh toán</span><span class="mc-kpi-value"><asp:Literal ID="litPaid" runat="server" /></span><span class="mc-kpi-meta">Tổng tiền đã thu</span></div>
            <div class="mc-kpi-card is-warning"><span class="mc-kpi-label">Đã hoàn tiền</span><span class="mc-kpi-value"><asp:Literal ID="litRefunded" runat="server" /></span><span class="mc-kpi-meta">Gồm hoàn một phần &amp; đảo giao dịch</span></div>
            <div class="mc-kpi-card is-error"><span class="mc-kpi-label">Còn phải thu (Outstanding)</span><span class="mc-kpi-value"><asp:Literal ID="litOutstanding" runat="server" /></span><span class="mc-kpi-meta">Do máy chủ tính toán</span></div>
        </div>

        <!-- Service Items & Medicine Items -->
        <div class="mc-grid-2">
            <div class="mc-panel">
                <div class="mc-panel-header"><h2 class="mc-card-title">Chi tiết dịch vụ y tế</h2></div>
                <div class="mc-table-wrap" style="border:0;">
                    <asp:Repeater ID="rptServiceItems" runat="server">
                        <HeaderTemplate><table class="mc-table"><thead><tr><th>Mô tả</th><th class="mc-numeric">SL</th><th class="mc-numeric">Đơn giá (VNĐ)</th></tr></thead><tbody></HeaderTemplate>
                        <ItemTemplate><tr><td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Description") as string) %></td><td class="mc-numeric"><%# Eval("Quantity") %></td><td class="mc-numeric"><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatVnd((decimal)Eval("UnitPrice")) %></td></tr></ItemTemplate>
                        <FooterTemplate></tbody></table></FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
            <div class="mc-panel">
                <div class="mc-panel-header"><h2 class="mc-card-title">Chi tiết tiền thuốc</h2></div>
                <div class="mc-table-wrap" style="border:0;">
                    <asp:Repeater ID="rptMedicineItems" runat="server">
                        <HeaderTemplate><table class="mc-table"><thead><tr><th>Mô tả thuốc</th><th class="mc-numeric">SL</th><th class="mc-numeric">Đơn giá (VNĐ)</th></tr></thead><tbody></HeaderTemplate>
                        <ItemTemplate><tr><td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Description") as string) %></td><td class="mc-numeric"><%# Eval("Quantity") %></td><td class="mc-numeric"><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatVnd((decimal)Eval("UnitPrice")) %></td></tr></ItemTemplate>
                        <FooterTemplate></tbody></table></FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>

        <!-- Payment, Refund, Adjustment Actions -->
        <asp:Panel ID="pnlFinancialActions" runat="server" CssClass="mc-grid-3">
            <div class="mc-panel">
                <div class="mc-panel-header"><h2 class="mc-card-title">Ghi nhận thanh toán</h2></div>
                <div class="mc-panel-body">
                    <div class="mc-form-group"><label class="mc-label">Số tiền (VNĐ)</label><asp:TextBox ID="txtPayAmount" runat="server" CssClass="mc-input" TextMode="Number" /></div>
                    <div class="mc-form-group">
                        <label class="mc-label">Phương thức</label>
                        <asp:DropDownList ID="ddlPayMethod" runat="server" CssClass="mc-select">
                            <asp:ListItem Value="Cash" Text="Tiền mặt (Cash)" />
                            <asp:ListItem Value="BankTransfer" Text="Chuyển khoản (BankTransfer)" />
                            <asp:ListItem Value="Simulated" Text="Thanh toán mô phỏng (Simulated)" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="mc-panel-footer"><asp:Button ID="btnPay" runat="server" Text="Thu tiền" CssClass="mc-btn mc-btn-primary" OnClick="btnPay_Click" data-mc-confirm="Xác nhận ghi nhận giao dịch thanh toán?" data-mc-once="true" /></div>
            </div>

            <div class="mc-panel">
                <div class="mc-panel-header"><h2 class="mc-card-title">Hoàn tiền (Refund)</h2></div>
                <div class="mc-panel-body">
                    <div class="mc-form-group"><label class="mc-label">Số tiền hoàn (VNĐ)</label><asp:TextBox ID="txtRefundAmount" runat="server" CssClass="mc-input" TextMode="Number" /></div>
                    <div class="mc-form-group"><label class="mc-label">Lý do hoàn tiền <span class="mc-required">*</span></label><asp:TextBox ID="txtRefundReason" runat="server" CssClass="mc-input" /></div>
                </div>
                <div class="mc-panel-footer"><asp:Button ID="btnRefund" runat="server" Text="Ghi nhận hoàn tiền" CssClass="mc-btn mc-btn-danger" OnClick="btnRefund_Click" data-mc-confirm="Xác nhận hoàn tiền cho hóa đơn này?" data-mc-once="true" /></div>
            </div>

            <div class="mc-panel">
                <div class="mc-panel-header"><h2 class="mc-card-title">Điều chỉnh Nợ / Có (Adjustment)</h2></div>
                <div class="mc-panel-body">
                    <div class="mc-grid-2">
                        <div class="mc-form-group">
                            <label class="mc-label">Loại</label>
                            <asp:DropDownList ID="ddlAdjKind" runat="server" CssClass="mc-select">
                                <asp:ListItem Value="Debit" Text="Ghi nợ (Tăng)" />
                                <asp:ListItem Value="Credit" Text="Ghi có (Giảm)" />
                            </asp:DropDownList>
                        </div>
                        <div class="mc-form-group"><label class="mc-label">Số tiền (VNĐ)</label><asp:TextBox ID="txtAdjAmount" runat="server" CssClass="mc-input" TextMode="Number" /></div>
                    </div>
                    <div class="mc-form-group"><label class="mc-label">Lý do điều chỉnh <span class="mc-required">*</span></label><asp:TextBox ID="txtAdjReason" runat="server" CssClass="mc-input" /></div>
                </div>
                <div class="mc-panel-footer"><asp:Button ID="btnAdjust" runat="server" Text="Ghi nhận điều chỉnh" CssClass="mc-btn mc-btn-secondary" OnClick="btnAdjust_Click" data-mc-confirm="Xác nhận tạo bút toán điều chỉnh tài chính?" data-mc-once="true" /></div>
            </div>
        </asp:Panel>

        <!-- Transactions History (Payments + Reverse, Refunds, Adjustments) -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Lịch sử giao dịch tài chính</h2></div>
            <div class="mc-panel-body">
                <h3 class="mc-body-emphasis mc-mb-xs">Thanh toán (Payments)</h3>
                <asp:Repeater ID="rptPayments" runat="server" OnItemCommand="rptPayments_ItemCommand">
                    <HeaderTemplate><table class="mc-table mc-mb-md"><thead><tr><th>Mã giao dịch</th><th>Phương thức</th><th class="mc-numeric">Số tiền</th><th>Thời gian</th><th class="mc-numeric">Đảo giao dịch</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="mc-mono"><%# Eval("Id") %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Method") as string) %></td>
                            <td class="mc-numeric"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatVnd((decimal)Eval("Amount")) %></strong></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("PaidAt")) %></td>
                            <td class="mc-numeric"><asp:LinkButton ID="lnkReversePay" runat="server" CommandName="ReversePayment" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-danger mc-btn-sm" Visible='<%# CanWrite %>' Text="Đảo giao dịch" data-mc-confirm="Xác nhận đảo toàn bộ giao dịch thanh toán này?" /></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>

                <h3 class="mc-body-emphasis mc-mb-xs">Hoàn tiền (Refunds) &amp; Điều chỉnh (Adjustments)</h3>
                <asp:Repeater ID="rptAdjustments" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Loại</th><th class="mc-numeric">Số tiền</th><th>Lý do</th><th>Thời gian</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Kind") as string) %></td>
                            <td class="mc-numeric"><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatVnd((decimal)Eval("Amount")) %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Reason") as string) %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("CreatedAt")) %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
