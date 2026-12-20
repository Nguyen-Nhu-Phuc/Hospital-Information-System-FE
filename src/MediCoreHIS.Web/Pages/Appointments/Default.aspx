<%@ Page Title="Lịch khám — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Appointments.AppointmentsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Lịch khám — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.15/index.global.min.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Tiếp nhận" Title="Quản lý lịch khám" Subtitle="Đặt lịch, đổi lịch, tiếp nhận (check-in cấp số thứ tự tự động), hủy lịch và đánh dấu vắng mặt." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtFilterDate">Ngày khám (Asia/Ho_Chi_Minh)</label>
            <asp:TextBox ID="txtFilterDate" runat="server" CssClass="mc-input" TextMode="Date" />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnFilter" runat="server" Text="Lọc lịch" CssClass="mc-btn mc-btn-primary" OnClick="btnFilter_Click" />
            <asp:Button ID="btnToggleCreate" runat="server" Text="+ Đặt lịch khám" CssClass="mc-btn mc-btn-secondary" OnClick="btnToggleCreate_Click" />
        </div>
    </div>

    <asp:Panel ID="pnlCreate" runat="server" Visible="false" CssClass="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Đặt lịch hẹn mới</h2></div>
        <div class="mc-panel-body">
            <div class="mc-grid-3">
                <div class="mc-form-group">
                    <label class="mc-label" for="txtPatientId">Mã GUID bệnh nhân <span class="mc-required">*</span></label>
                    <asp:TextBox ID="txtPatientId" runat="server" CssClass="mc-input mc-mono" placeholder="UUID bệnh nhân" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="ddlDepartment">Khoa phòng <span class="mc-required">*</span></label>
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="mc-select" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="ddlDoctor">Bác sĩ phụ trách <span class="mc-required">*</span></label>
                    <asp:DropDownList ID="ddlDoctor" runat="server" CssClass="mc-select" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="txtStartsAt">Bắt đầu (ISO / Local) <span class="mc-required">*</span></label>
                    <asp:TextBox ID="txtStartsAt" runat="server" CssClass="mc-input" TextMode="DateTimeLocal" />
                </div>
                <div class="mc-form-group">
                    <label class="mc-label" for="txtEndsAt">Kết thúc <span class="mc-required">*</span></label>
                    <asp:TextBox ID="txtEndsAt" runat="server" CssClass="mc-input" TextMode="DateTimeLocal" />
                </div>
            </div>
        </div>
        <div class="mc-panel-footer">
            <asp:Button ID="btnCreate" runat="server" Text="Xác nhận đặt lịch" CssClass="mc-btn mc-btn-primary" OnClick="btnCreate_Click" data-mc-once="true" />
        </div>
    </asp:Panel>

    <!-- FullCalendar View -->
    <div class="mc-panel">
        <div class="mc-panel-header"><h2 class="mc-card-title">Biểu đồ lịch hẹn (FullCalendar)</h2></div>
        <div class="mc-panel-body">
            <div id="mcAppointmentCalendar" style="min-height:360px;"></div>
        </div>
    </div>

    <!-- Appointment Table -->
    <div class="mc-table-wrap">
        <asp:Repeater ID="rptAppointments" runat="server" OnItemCommand="rptAppointments_ItemCommand">
            <HeaderTemplate>
                <table class="mc-table">
                    <thead>
                        <tr>
                            <th>Thời gian</th>
                            <th>Bệnh nhân (ID)</th>
                            <th>Bác sĩ (ID)</th>
                            <th>Trạng thái</th>
                            <th class="mc-numeric">Thao tác</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("StartsAt")) %> – <%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("EndsAt")) %></td>
                    <td class="mc-mono"><a href="../Patients/Detail.aspx?id=<%# Eval("PatientId") %>"><%# Eval("PatientId") %></a></td>
                    <td class="mc-mono"><%# Eval("DoctorProfileId") %></td>
                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.StatusBadgeHtml(Eval("Status") as string) %></td>
                    <td class="mc-numeric">
                        <asp:LinkButton ID="lnkCheckIn" runat="server" CommandName="CheckIn" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-primary mc-btn-sm" Visible='<%# CanWrite && (Eval("Status") as string) == "Scheduled" %>' Text="Tiếp nhận" />
                        <asp:LinkButton ID="lnkCancel" runat="server" CommandName="Cancel" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-danger mc-btn-sm" Visible='<%# CanWrite && (Eval("Status") as string) == "Scheduled" %>' Text="Hủy" data-mc-confirm="Xác nhận hủy lịch khám này?" />
                        <asp:LinkButton ID="lnkNoShow" runat="server" CommandName="NoShow" CommandArgument='<%# Eval("Id") %>' CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Visible='<%# CanWrite && (Eval("Status") as string) == "Scheduled" %>' Text="Vắng mặt" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>

    <mc:EmptyState ID="emptyState" runat="server" />
    <mc:Pagination ID="pager" runat="server" />
    <asp:HiddenField ID="hfCalendarEvents" runat="server" />
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.15/index.global.min.js"></script>
    <script>
      document.addEventListener("DOMContentLoaded", function () {
        var el = document.getElementById("mcAppointmentCalendar");
        var raw = document.getElementById("hfCalendarEvents");
        if (!el || !window.FullCalendar) return;
        var events = [];
        try { events = raw && raw.value ? JSON.parse(raw.value) : []; } catch (_) {}
        var cal = new window.FullCalendar.Calendar(el, {
          initialView: "dayGridMonth",
          locale: "vi",
          headerToolbar: { left: "prev,next today", center: "title", right: "dayGridMonth,timeGridWeek,listDay" },
          events: events
        });
        cal.render();
      });
    </script>
</asp:Content>
