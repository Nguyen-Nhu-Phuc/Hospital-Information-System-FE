<%@ Page Title="Bảng điều khiển — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Dashboard.DashboardPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Bảng điều khiển — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Title="Bảng điều khiển vận hành bệnh viện" Subtitle="Số liệu tổng hợp thời gian thực từ máy chủ MediCore HIS API (múi giờ UTC cho báo cáo hiện tại)." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <!-- Filter bar for users with reports.read -->
    <asp:Panel ID="pnlFilters" runat="server" Visible="false" CssClass="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="ddlDepartment">Khoa phòng</label>
            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="mc-select" />
        </div>
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtFrom">Từ ngày (UTC)</label>
            <asp:TextBox ID="txtFrom" runat="server" CssClass="mc-input" TextMode="Date" />
        </div>
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtTo">Đến ngày (UTC)</label>
            <asp:TextBox ID="txtTo" runat="server" CssClass="mc-input" TextMode="Date" />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnApply" runat="server" Text="Cập nhật số liệu" CssClass="mc-btn mc-btn-primary" OnClick="btnApply_Click" />
            <a class="mc-btn mc-btn-tertiary" href="<%= ResolveUrl("~/Pages/Reports/Default.aspx") %>">Báo cáo chi tiết</a>
        </div>
    </asp:Panel>

    <!-- Manager / SuperAdmin KPI Grid -->
    <asp:Panel ID="pnlExecutiveKpis" runat="server" Visible="false">
        <div class="mc-kpi-grid">
            <div class="mc-kpi-card is-primary">
                <span class="mc-kpi-label"><span>Bệnh nhân hoạt động</span><i data-lucide="users" width="16" height="16"></i></span>
                <span class="mc-kpi-value"><asp:Literal ID="litPatients" runat="server" Text="0" /></span>
                <span class="mc-kpi-meta">Tổng hồ sơ bệnh nhân chưa lưu trữ</span>
            </div>
            <div class="mc-kpi-card">
                <span class="mc-kpi-label"><span>Lịch hẹn &amp; Lượt khám</span><i data-lucide="calendar" width="16" height="16"></i></span>
                <span class="mc-kpi-value"><asp:Literal ID="litEncounters" runat="server" Text="0" /></span>
                <span class="mc-kpi-meta">Lịch hẹn: <asp:Literal ID="litAppointments" runat="server" Text="0" /></span>
            </div>
            <div class="mc-kpi-card is-success">
                <span class="mc-kpi-label"><span>Thực thu (Collected)</span><i data-lucide="banknote" width="16" height="16"></i></span>
                <span class="mc-kpi-value"><asp:Literal ID="litCollected" runat="server" Text="0 ₫" /></span>
                <span class="mc-kpi-meta">Tổng hóa đơn: <asp:Literal ID="litBilled" runat="server" Text="0 ₫" /></span>
            </div>
            <div class="mc-kpi-card is-warning">
                <span class="mc-kpi-label"><span>Công nợ chưa thu</span><i data-lucide="alert-circle" width="16" height="16"></i></span>
                <span class="mc-kpi-value"><asp:Literal ID="litOutstanding" runat="server" Text="0 ₫" /></span>
                <span class="mc-kpi-meta">Cảnh báo tồn kho thấp: <asp:Literal ID="litLowStock" runat="server" Text="0" /> thuốc</span>
            </div>
        </div>

        <div class="mc-grid-2">
            <div class="mc-panel">
                <div class="mc-panel-header">
                    <h2 class="mc-card-title">Phân bố trạng thái lượt khám (trong kỳ)</h2>
                    <span class="mc-caption"><asp:Literal ID="litPeriodLabel" runat="server" /></span>
                </div>
                <div class="mc-panel-body">
                    <div class="mc-chart-box"><canvas id="chartEncounterStatus" aria-label="Biểu đồ trạng thái lượt khám"></canvas></div>
                </div>
            </div>
            <div class="mc-panel">
                <div class="mc-panel-header">
                    <h2 class="mc-card-title">Tổng quan tài chính (VNĐ)</h2>
                    <span class="mc-caption">Hóa đơn vs Thực thu vs Công nợ</span>
                </div>
                <div class="mc-panel-body">
                    <div class="mc-chart-box"><canvas id="chartFinancialSummary" aria-label="Biểu đồ tài chính"></canvas></div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- Role-specific operational workspace when reports.read is not granted -->
    <asp:Panel ID="pnlRoleWorkspace" runat="server" Visible="false">
        <div class="mc-alert mc-alert-info">
            <div>
                <div class="mc-alert-title">Phạm vi hiển thị theo vai trò</div>
                <div>Số liệu tổng hợp toàn viện yêu cầu quyền <code>reports.read</code>. Bên dưới là các phân hệ tác nghiệp được cấp phép cho tài khoản của bạn.</div>
            </div>
        </div>
    </asp:Panel>

    <!-- Quick Access Modules & Helpdesk Summary -->
    <div class="mc-grid-3">
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Lối tắt tác nghiệp</h2></div>
            <div class="mc-panel-body">
                <div class="mc-flex mc-flex-wrap mc-gap-xs">
                    <asp:HyperLink ID="lnkQuickPatients" runat="server" NavigateUrl="~/Pages/Patients/Default.aspx" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Bệnh nhân" />
                    <asp:HyperLink ID="lnkQuickAppointments" runat="server" NavigateUrl="~/Pages/Appointments/Default.aspx" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Lịch khám" />
                    <asp:HyperLink ID="lnkQuickQueue" runat="server" NavigateUrl="~/Pages/Queue/Default.aspx" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Hàng đợi" />
                    <asp:HyperLink ID="lnkQuickClinical" runat="server" NavigateUrl="~/Pages/Clinical/Default.aspx" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Khám bệnh" />
                    <asp:HyperLink ID="lnkQuickPharmacy" runat="server" NavigateUrl="~/Pages/Pharmacy/Default.aspx" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Dược" />
                    <asp:HyperLink ID="lnkQuickBilling" runat="server" NavigateUrl="~/Pages/Billing/Default.aspx" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Hóa đơn" />
                    <asp:HyperLink ID="lnkQuickHelpdesk" runat="server" NavigateUrl="~/Pages/Helpdesk/Default.aspx" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="IT Helpdesk" />
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlHelpdeskSummary" runat="server" Visible="false" CssClass="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Thống kê IT Helpdesk</h2></div>
            <div class="mc-panel-body">
                <asp:Repeater ID="rptHelpdeskStats" runat="server">
                    <HeaderTemplate><table class="mc-table"><thead><tr><th>Trạng thái</th><th class="mc-numeric">Số phiếu</th></tr></thead><tbody></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Status") as string) %></td>
                            <td class="mc-numeric"><%# Eval("Count") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </asp:Panel>

        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Trạng thái thông báo cá nhân</h2></div>
            <div class="mc-panel-body">
                <p class="mc-body-sm mc-mb-sm">Thông báo chưa đọc: <strong><asp:Literal ID="litUnreadNotif" runat="server" Text="0" /></strong></p>
                <a class="mc-btn mc-btn-secondary mc-btn-sm" href="<%= ResolveUrl("~/Pages/Notifications/Default.aspx") %>">Mở Trung tâm thông báo</a>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hfChartDataJson" runat="server" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
      document.addEventListener("DOMContentLoaded", function () {
        var raw = document.getElementById("hfChartDataJson");
        if (!raw || !raw.value || !window.MediCoreCharts) return;
        try {
          var payload = JSON.parse(raw.value);
          if (payload.statusLabels && payload.statusLabels.length > 0) {
            window.MediCoreCharts.renderDoughnutChart("chartEncounterStatus", payload.statusLabels, payload.statusCounts);
          }
          if (payload.financialValues) {
            window.MediCoreCharts.renderBarChart("chartFinancialSummary", ["Tổng hóa đơn", "Thực thu", "Công nợ"], payload.financialValues, "VNĐ");
          }
        } catch (_) {}
      });
    </script>
</asp:Content>
