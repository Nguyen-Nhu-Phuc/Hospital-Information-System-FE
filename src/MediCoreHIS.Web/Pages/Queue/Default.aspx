<%@ Page Title="Hàng đợi & Tiếp nhận — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Queue.QueuePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Hàng đợi &amp; Tiếp nhận — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Tiếp nhận" Title="Hàng đợi &amp; Tiếp nhận khám vãng lai" Subtitle="Theo dõi số thứ tự theo khoa/ngày làm việc và tiếp nhận bệnh nhân không đặt hẹn trước (walk-in)." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-grid-2">
        <!-- Queue lookup -->
        <div class="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Hàng đợi theo khoa phòng</h2></div>
            <div class="mc-panel-body">
                <div class="mc-grid-2">
                    <div class="mc-form-group">
                        <label class="mc-label" for="ddlQueueDept">Khoa phòng</label>
                        <asp:DropDownList ID="ddlQueueDept" runat="server" CssClass="mc-select" />
                    </div>
                    <div class="mc-form-group">
                        <label class="mc-label" for="txtQueueDate">Ngày làm việc</label>
                        <asp:TextBox ID="txtQueueDate" runat="server" CssClass="mc-input" TextMode="Date" />
                    </div>
                </div>
                <asp:Button ID="btnLoadQueue" runat="server" Text="Tải danh sách hàng đợi" CssClass="mc-btn mc-btn-primary mc-mb-md" OnClick="btnLoadQueue_Click" />

                <asp:Repeater ID="rptQueue" runat="server">
                    <HeaderTemplate>
                        <table class="mc-table">
                            <thead><tr><th>STT</th><th>Mã lượt khám</th><th>Ngày</th><th class="mc-numeric">Lâm sàng</th></tr></thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><span class="mc-badge mc-badge-info">#<%# Eval("Number") %></span></td>
                            <td class="mc-mono"><%# Eval("EncounterId") %></td>
                            <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateString(Eval("BusinessDate") as string) %></td>
                            <td class="mc-numeric"><a class="mc-btn mc-btn-tertiary mc-btn-sm" href="../Clinical/Default.aspx?encounterId=<%# Eval("EncounterId") %>">Mở khám</a></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </div>

        <!-- Walk-in Registration -->
        <asp:Panel ID="pnlWalkIn" runat="server" CssClass="mc-panel">
            <div class="mc-panel-header"><h2 class="mc-card-title">Tiếp nhận khám vãng lai (Walk-in)</h2></div>
            <div class="mc-panel-body">
                <div class="mc-form-group">
                    <label class="mc-label" for="txtWalkInPatientId">Mã GUID bệnh nhân <span class="mc-required">*</span></label>
                    <asp:TextBox ID="txtWalkInPatientId" runat="server" CssClass="mc-input mc-mono" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="ddlWalkInDept">Khoa tiếp nhận <span class="mc-required">*</span></label>
                    <asp:DropDownList ID="ddlWalkInDept" runat="server" CssClass="mc-select" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="ddlWalkInDoctor">Bác sĩ chỉ định (tùy chọn)</label>
                    <asp:DropDownList ID="ddlWalkInDoctor" runat="server" CssClass="mc-select" />
                </div>
            </div>
            <div class="mc-panel-footer">
                <asp:Button ID="btnWalkIn" runat="server" Text="Tạo lượt khám &amp; Cấp STT" CssClass="mc-btn mc-btn-primary" OnClick="btnWalkIn_Click" data-mc-once="true" />
            </div>
        </asp:Panel>
    </div>

    <!-- Active Encounters -->
    <div class="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Danh sách lượt khám gần đây</h2></div>
        <div class="mc-table-wrap" style="border:0;">
            <asp:Repeater ID="rptEncounters" runat="server">
                <HeaderTemplate>
                    <table class="mc-table">
                        <thead><tr><th>Mã lượt khám</th><th>Bệnh nhân</th><th>Khoa</th><th>Trạng thái</th><th class="mc-numeric">Thao tác</th></tr></thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="mc-mono"><%# Eval("Id") %></td>
                        <td class="mc-mono"><a href="../Patients/Detail.aspx?id=<%# Eval("PatientId") %>"><%# Eval("PatientId") %></a></td>
                        <td class="mc-mono"><%# Eval("DepartmentId") %></td>
                        <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Status") as string) %></td>
                        <td class="mc-numeric"><a class="mc-btn mc-btn-tertiary mc-btn-sm" href="../Clinical/Default.aspx?encounterId=<%# Eval("Id") %>">Khám bệnh</a></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
