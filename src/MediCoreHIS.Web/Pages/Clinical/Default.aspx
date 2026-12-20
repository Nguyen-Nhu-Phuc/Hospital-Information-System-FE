<%@ Page Title="Khám bệnh lâm sàng — MediCore HIS" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Default.aspx.cs" Inherits="MediCoreHIS.Web.Pages.Clinical.ClinicalWorkspacePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Khám bệnh lâm sàng — MediCore HIS</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <mc:PageHeader ID="pageHeader" runat="server" Section="Lâm sàng" Title="Không gian khám bệnh (Clinical Workspace)" Subtitle="Ghi nhận sinh hiệu, dị ứng, chẩn đoán ICD-10, bệnh án điện tử, ký xác thực và bổ sung (amendment)." />
    <mc:AlertBanner ID="alertBanner" runat="server" />

    <!-- Encounter Selector -->
    <div class="mc-toolbar">
        <div class="mc-toolbar-item">
            <label class="mc-label" for="txtEncounterId">Mã lượt khám (Encounter GUID)</label>
            <asp:TextBox ID="txtEncounterId" runat="server" CssClass="mc-input mc-mono" placeholder="Nhập hoặc chọn từ Hàng đợi..." />
        </div>
        <div class="mc-toolbar-actions">
            <asp:Button ID="btnLoadEncounter" runat="server" Text="Tải lượt khám" CssClass="mc-btn mc-btn-primary" OnClick="btnLoadEncounter_Click" />
            <a class="mc-btn mc-btn-tertiary" href="../Queue/Default.aspx">Chọn từ Hàng đợi</a>
        </div>
    </div>

    <asp:Panel ID="pnlWorkspace" runat="server" Visible="false">
        <mc:PatientBanner ID="patientBanner" runat="server" />

        <!-- Encounter Status & Transitions -->
        <div class="mc-panel">
            <div class="mc-panel-header">
                <div>
                    <span class="mc-caption">Trạng thái lượt khám: </span>
                    <asp:Literal ID="litEncounterStatus" runat="server" />
                </div>
                <div class="mc-flex mc-flex-wrap mc-gap-xs">
                    <asp:Button ID="btnStartExam" runat="server" Text="Bắt đầu khám" CssClass="mc-btn mc-btn-primary mc-btn-sm" OnClick="btnStartExam_Click" />
                    <asp:Button ID="btnReadyDischarge" runat="server" Text="Chuyển chờ kết thúc" CssClass="mc-btn mc-btn-secondary mc-btn-sm" OnClick="btnReadyDischarge_Click" data-mc-confirm="Yêu cầu đã ký bệnh án trước khi chuyển chờ kết thúc. Tiếp tục?" />
                    <asp:Button ID="btnCompleteExam" runat="server" Text="Hoàn tất lượt khám" CssClass="mc-btn mc-btn-primary mc-btn-sm" OnClick="btnCompleteExam_Click" data-mc-confirm="Xác nhận hoàn tất lượt khám này?" />
                </div>
            </div>
        </div>

        <div class="mc-clinical-grid">
            <!-- Left Column: Vitals & Allergies -->
            <div>
                <div class="mc-panel">
                    <div class="mc-panel-header"><h2 class="mc-card-title">Dấu hiệu sinh tồn (Vital Signs)</h2></div>
                    <div class="mc-panel-body">
                        <asp:Panel ID="pnlVitalsForm" runat="server">
                            <div class="mc-grid-2">
                                <div class="mc-form-group"><label class="mc-label">Huyết áp tâm thu</label><asp:TextBox ID="txtSys" runat="server" CssClass="mc-input" TextMode="Number" placeholder="mmHg" /></div>
                                <div class="mc-form-group"><label class="mc-label">Huyết áp tâm trương</label><asp:TextBox ID="txtDia" runat="server" CssClass="mc-input" TextMode="Number" placeholder="mmHg" /></div>
                                <div class="mc-form-group"><label class="mc-label">Mạch (lần/phút)</label><asp:TextBox ID="txtHr" runat="server" CssClass="mc-input" TextMode="Number" /></div>
                                <div class="mc-form-group"><label class="mc-label">Nhiệt độ (°C)</label><asp:TextBox ID="txtTemp" runat="server" CssClass="mc-input" placeholder="36.8" /></div>
                                <div class="mc-form-group" style="grid-column:span 2;"><label class="mc-label">SpO2 (%)</label><asp:TextBox ID="txtSpo2" runat="server" CssClass="mc-input" TextMode="Number" /></div>
                            </div>
                            <asp:Button ID="btnSaveVitals" runat="server" Text="Lưu sinh hiệu" CssClass="mc-btn mc-btn-primary mc-btn-sm mc-mb-md" OnClick="btnSaveVitals_Click" />
                        </asp:Panel>
                        <asp:Repeater ID="rptVitals" runat="server">
                            <HeaderTemplate><table class="mc-table"><thead><tr><th>Thời gian</th><th>HA</th><th>Mạch</th><th>Nhiệt</th><th>SpO2</th></tr></thead><tbody></HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td class="mc-caption"><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("RecordedAt")) %></td>
                                    <td><%# Eval("SystolicMmHg") %>/<%# Eval("DiastolicMmHg") %></td>
                                    <td><%# Eval("HeartRatePerMinute") %></td>
                                    <td><%# Eval("TemperatureCelsius") %></td>
                                    <td><%# Eval("OxygenSaturationPercent") %>%</td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate></tbody></table></FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div class="mc-panel">
                    <div class="mc-panel-header"><h2 class="mc-card-title">Dị ứng bệnh nhân</h2></div>
                    <div class="mc-panel-body">
                        <asp:Panel ID="pnlAllergyForm" runat="server">
                            <div class="mc-form-group"><label class="mc-label">Tác nhân dị ứng</label><asp:TextBox ID="txtSubstance" runat="server" CssClass="mc-input" MaxLength="200" /></div>
                            <div class="mc-form-group"><label class="mc-label">Phản ứng</label><asp:TextBox ID="txtReaction" runat="server" CssClass="mc-input" MaxLength="500" /></div>
                            <div class="mc-form-group">
                                <label class="mc-label">Mức độ</label>
                                <asp:DropDownList ID="ddlSeverity" runat="server" CssClass="mc-select">
                                    <asp:ListItem Value="Mild" Text="Nhẹ (Mild)" />
                                    <asp:ListItem Value="Moderate" Text="Trung bình (Moderate)" />
                                    <asp:ListItem Value="Severe" Text="Nặng (Severe)" />
                                    <asp:ListItem Value="Unknown" Text="Chưa rõ (Unknown)" />
                                </asp:DropDownList>
                            </div>
                            <asp:Button ID="btnAddAllergy" runat="server" Text="+ Ghi nhận dị ứng" CssClass="mc-btn mc-btn-danger mc-btn-sm" OnClick="btnAddAllergy_Click" />
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <!-- Right Column: Diagnoses & Medical Record -->
            <div>
                <div class="mc-panel">
                    <div class="mc-panel-header"><h2 class="mc-card-title">Chẩn đoán ICD-10</h2></div>
                    <div class="mc-panel-body">
                        <asp:Panel ID="pnlDiagnosisForm" runat="server" CssClass="mc-grid-3 mc-mb-md">
                            <div>
                                <label class="mc-label">Mã ICD-10</label>
                                <asp:DropDownList ID="ddlIcd10" runat="server" CssClass="mc-select" />
                            </div>
                            <div>
                                <label class="mc-label">Ghi chú chẩn đoán</label>
                                <asp:TextBox ID="txtDiagNote" runat="server" CssClass="mc-input" MaxLength="2000" />
                            </div>
                            <div style="display:flex;align-items:flex-end;">
                                <asp:Button ID="btnAddDiagnosis" runat="server" Text="+ Thêm chẩn đoán" CssClass="mc-btn mc-btn-primary mc-btn-sm" OnClick="btnAddDiagnosis_Click" />
                            </div>
                        </asp:Panel>
                        <asp:Repeater ID="rptDiagnoses" runat="server">
                            <HeaderTemplate><table class="mc-table"><thead><tr><th>Mã ICD-10</th><th>Ghi chú</th><th>Thời gian</th></tr></thead><tbody></HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td class="mc-mono"><strong><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Icd10Code") as string) %></strong></td>
                                    <td><%# MediCoreHIS.Web.Helpers.FormatHelper.Encode(Eval("Note") as string) %></td>
                                    <td class="mc-caption"><%# MediCoreHIS.Web.Helpers.FormatHelper.FormatDateTime((DateTimeOffset?)Eval("RecordedAt")) %></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate></tbody></table></FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <!-- Medical Record (Draft vs Signed Read-Only + Append-only Amendment) -->
                <div class="mc-panel">
                    <div class="mc-panel-header">
                        <div>
                            <h2 class="mc-card-title">Bệnh án điện tử (EMR)</h2>
                            <span class="mc-caption"><asp:Literal ID="litRecordState" runat="server" Text="Chưa khởi tạo" /></span>
                        </div>
                        <div class="mc-flex mc-gap-xs">
                            <asp:HyperLink ID="lnkViewEmr" runat="server" Visible="false" CssClass="mc-btn mc-btn-ghost mc-btn-sm" Text="Xem lịch sử phiên bản" />
                            <asp:Button ID="btnSignRecord" runat="server" Visible="false" Text="Ký xác thực bệnh án" CssClass="mc-btn mc-btn-secondary mc-btn-sm" OnClick="btnSignRecord_Click" data-mc-confirm="Bệnh án sau khi ký sẽ không thể chỉnh sửa trực tiếp (chỉ được bổ sung amendment). Xác nhận ký?" data-mc-once="true" />
                        </div>
                    </div>
                    <div class="mc-panel-body">
                        <asp:HiddenField ID="hfRecordId" runat="server" />
                        <div class="mc-form-group"><label class="mc-label">Triệu chứng</label><asp:TextBox ID="txtSymptoms" runat="server" CssClass="mc-textarea" TextMode="MultiLine" /></div>
                        <div class="mc-form-group"><label class="mc-label">Tiền sử bệnh</label><asp:TextBox ID="txtHistory" runat="server" CssClass="mc-textarea" TextMode="MultiLine" /></div>
                        <div class="mc-form-group"><label class="mc-label">Khám lâm sàng <span class="mc-required">*</span></label><asp:TextBox ID="txtExamination" runat="server" CssClass="mc-textarea" TextMode="MultiLine" /></div>
                        <div class="mc-form-group"><label class="mc-label">Hướng điều trị</label><asp:TextBox ID="txtTreatment" runat="server" CssClass="mc-textarea" TextMode="MultiLine" /></div>

                        <asp:Panel ID="pnlAmendReason" runat="server" Visible="false" CssClass="mc-form-group">
                            <div class="mc-alert mc-alert-warning mc-mb-sm">
                                <div><strong>Bệnh án đã ký (chỉ đọc bản gốc):</strong> Nhập lý do bổ sung bên dưới để tạo phiên bản chỉnh sửa bổ sung (append-only amendment).</div>
                            </div>
                            <label class="mc-label">Lý do bổ sung (Amendment Reason) <span class="mc-required">*</span></label>
                            <asp:TextBox ID="txtAmendReason" runat="server" CssClass="mc-input" MaxLength="1000" />
                        </asp:Panel>
                    </div>
                    <div class="mc-panel-footer">
                        <asp:Button ID="btnSaveRecord" runat="server" Text="Lưu bệnh án nháp" CssClass="mc-btn mc-btn-primary" OnClick="btnSaveRecord_Click" />
                        <asp:Button ID="btnAmendRecord" runat="server" Visible="false" Text="Tạo bản bổ sung (Amend)" CssClass="mc-btn mc-btn-primary" OnClick="btnAmendRecord_Click" data-mc-once="true" />
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
