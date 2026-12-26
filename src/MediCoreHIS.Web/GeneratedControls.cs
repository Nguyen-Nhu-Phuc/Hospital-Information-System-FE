// Generated declarations for server controls in .aspx and .ascx markup.
// Keep IDs and types synchronized with markup changes.

namespace MediCoreHIS.Web.Pages.Administration
{
    public partial class AuditLogsPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtResourceType;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.Repeater rptLogs;
        protected global::MediCoreHIS.Web.UserControls.EmptyState emptyState;
        protected global::MediCoreHIS.Web.UserControls.Pagination pager;
    }
}

namespace MediCoreHIS.Web.Pages.Administration
{
    public partial class OrganizationPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.Panel pnlCreateDept;
        protected global::System.Web.UI.WebControls.TextBox txtDeptCode;
        protected global::System.Web.UI.WebControls.TextBox txtDeptName;
        protected global::System.Web.UI.WebControls.Button btnAddDept;
        protected global::System.Web.UI.WebControls.Repeater rptDepartments;
        protected global::System.Web.UI.WebControls.Panel pnlCreateService;
        protected global::System.Web.UI.WebControls.TextBox txtSvcCode;
        protected global::System.Web.UI.WebControls.TextBox txtSvcName;
        protected global::System.Web.UI.WebControls.Button btnAddService;
        protected global::System.Web.UI.WebControls.Repeater rptServices;
        protected global::System.Web.UI.WebControls.Repeater rptEmployees;
        protected global::System.Web.UI.WebControls.Repeater rptDoctors;
    }
}

namespace MediCoreHIS.Web.Pages.Administration
{
    public partial class UsersPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.DropDownList ddlRole;
        protected global::System.Web.UI.WebControls.DropDownList ddlDept;
        protected global::System.Web.UI.WebControls.Button btnCreateUser;
        protected global::System.Web.UI.WebControls.DropDownList ddlMatrixRole;
        protected global::System.Web.UI.WebControls.CheckBoxList cblPermissions;
        protected global::System.Web.UI.WebControls.Button btnSaveRolePerms;
        protected global::System.Web.UI.WebControls.Repeater rptUsers;
        protected global::System.Web.UI.WebControls.LinkButton lnkToggle;
        protected global::MediCoreHIS.Web.UserControls.Pagination pager;
    }
}

namespace MediCoreHIS.Web.Pages.Appointments
{
    public partial class AppointmentsPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::System.Web.UI.WebControls.Content Content3;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtFilterDate;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.Button btnToggleCreate;
        protected global::System.Web.UI.WebControls.Panel pnlCreate;
        protected global::System.Web.UI.WebControls.TextBox txtPatientId;
        protected global::System.Web.UI.WebControls.DropDownList ddlDepartment;
        protected global::System.Web.UI.WebControls.DropDownList ddlDoctor;
        protected global::System.Web.UI.WebControls.TextBox txtStartsAt;
        protected global::System.Web.UI.WebControls.TextBox txtEndsAt;
        protected global::System.Web.UI.WebControls.Button btnCreate;
        protected global::System.Web.UI.WebControls.Repeater rptAppointments;
        protected global::System.Web.UI.WebControls.LinkButton lnkCheckIn;
        protected global::System.Web.UI.WebControls.LinkButton lnkCancel;
        protected global::System.Web.UI.WebControls.LinkButton lnkNoShow;
        protected global::MediCoreHIS.Web.UserControls.EmptyState emptyState;
        protected global::MediCoreHIS.Web.UserControls.Pagination pager;
        protected global::System.Web.UI.WebControls.HiddenField hfCalendarEvents;
        protected global::System.Web.UI.WebControls.Content Content4;
    }
}

namespace MediCoreHIS.Web.Pages.Authentication
{
    public partial class ChangePasswordPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtCurrent;
        protected global::System.Web.UI.WebControls.TextBox txtNew;
        protected global::System.Web.UI.WebControls.TextBox txtConfirm;
        protected global::System.Web.UI.WebControls.Button btnSave;
    }
}

namespace MediCoreHIS.Web.Pages.Authentication
{
    public partial class LoginPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPassword;
        protected global::System.Web.UI.WebControls.Button btnLogin;
    }
}

namespace MediCoreHIS.Web.Pages.Billing
{
    public partial class BillingPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.Panel pnlCreateInvoice;
        protected global::System.Web.UI.WebControls.TextBox txtNewEncounterId;
        protected global::System.Web.UI.WebControls.TextBox txtServiceId;
        protected global::System.Web.UI.WebControls.TextBox txtServiceQty;
        protected global::System.Web.UI.WebControls.Button btnCreateInvoice;
        protected global::System.Web.UI.WebControls.TextBox txtInvoiceId;
        protected global::System.Web.UI.WebControls.Button btnLoadInvoice;
        protected global::System.Web.UI.WebControls.Button btnVoidInvoice;
        protected global::System.Web.UI.WebControls.Panel pnlInvoiceDetail;
        protected global::System.Web.UI.WebControls.Literal litTotal;
        protected global::System.Web.UI.WebControls.Literal litInvStatus;
        protected global::System.Web.UI.WebControls.Literal litPaid;
        protected global::System.Web.UI.WebControls.Literal litRefunded;
        protected global::System.Web.UI.WebControls.Literal litOutstanding;
        protected global::System.Web.UI.WebControls.Repeater rptServiceItems;
        protected global::System.Web.UI.WebControls.Repeater rptMedicineItems;
        protected global::System.Web.UI.WebControls.Panel pnlFinancialActions;
        protected global::System.Web.UI.WebControls.TextBox txtPayAmount;
        protected global::System.Web.UI.WebControls.DropDownList ddlPayMethod;
        protected global::System.Web.UI.WebControls.Button btnPay;
        protected global::System.Web.UI.WebControls.TextBox txtRefundAmount;
        protected global::System.Web.UI.WebControls.TextBox txtRefundReason;
        protected global::System.Web.UI.WebControls.Button btnRefund;
        protected global::System.Web.UI.WebControls.DropDownList ddlAdjKind;
        protected global::System.Web.UI.WebControls.TextBox txtAdjAmount;
        protected global::System.Web.UI.WebControls.TextBox txtAdjReason;
        protected global::System.Web.UI.WebControls.Button btnAdjust;
        protected global::System.Web.UI.WebControls.Repeater rptPayments;
        protected global::System.Web.UI.WebControls.LinkButton lnkReversePay;
        protected global::System.Web.UI.WebControls.Repeater rptAdjustments;
    }
}

namespace MediCoreHIS.Web.Pages.Clinical
{
    public partial class ClinicalWorkspacePage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtEncounterId;
        protected global::System.Web.UI.WebControls.Button btnLoadEncounter;
        protected global::System.Web.UI.WebControls.Panel pnlWorkspace;
        protected global::MediCoreHIS.Web.UserControls.PatientBanner patientBanner;
        protected global::System.Web.UI.WebControls.Literal litEncounterStatus;
        protected global::System.Web.UI.WebControls.Button btnStartExam;
        protected global::System.Web.UI.WebControls.Button btnReadyDischarge;
        protected global::System.Web.UI.WebControls.Button btnCompleteExam;
        protected global::System.Web.UI.WebControls.Panel pnlVitalsForm;
        protected global::System.Web.UI.WebControls.TextBox txtSys;
        protected global::System.Web.UI.WebControls.TextBox txtDia;
        protected global::System.Web.UI.WebControls.TextBox txtHr;
        protected global::System.Web.UI.WebControls.TextBox txtTemp;
        protected global::System.Web.UI.WebControls.TextBox txtSpo2;
        protected global::System.Web.UI.WebControls.Button btnSaveVitals;
        protected global::System.Web.UI.WebControls.Repeater rptVitals;
        protected global::System.Web.UI.WebControls.Panel pnlAllergyForm;
        protected global::System.Web.UI.WebControls.TextBox txtSubstance;
        protected global::System.Web.UI.WebControls.TextBox txtReaction;
        protected global::System.Web.UI.WebControls.DropDownList ddlSeverity;
        protected global::System.Web.UI.WebControls.Button btnAddAllergy;
        protected global::System.Web.UI.WebControls.Panel pnlDiagnosisForm;
        protected global::System.Web.UI.WebControls.DropDownList ddlIcd10;
        protected global::System.Web.UI.WebControls.TextBox txtDiagNote;
        protected global::System.Web.UI.WebControls.Button btnAddDiagnosis;
        protected global::System.Web.UI.WebControls.Repeater rptDiagnoses;
        protected global::System.Web.UI.WebControls.Literal litRecordState;
        protected global::System.Web.UI.WebControls.HyperLink lnkViewEmr;
        protected global::System.Web.UI.WebControls.Button btnSignRecord;
        protected global::System.Web.UI.WebControls.HiddenField hfRecordId;
        protected global::System.Web.UI.WebControls.TextBox txtSymptoms;
        protected global::System.Web.UI.WebControls.TextBox txtHistory;
        protected global::System.Web.UI.WebControls.TextBox txtExamination;
        protected global::System.Web.UI.WebControls.TextBox txtTreatment;
        protected global::System.Web.UI.WebControls.Panel pnlAmendReason;
        protected global::System.Web.UI.WebControls.TextBox txtAmendReason;
        protected global::System.Web.UI.WebControls.Button btnSaveRecord;
        protected global::System.Web.UI.WebControls.Button btnAmendRecord;
    }
}

namespace MediCoreHIS.Web.Pages.Dashboard
{
    public partial class DashboardPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.Panel pnlFilters;
        protected global::System.Web.UI.WebControls.DropDownList ddlDepartment;
        protected global::System.Web.UI.WebControls.TextBox txtFrom;
        protected global::System.Web.UI.WebControls.TextBox txtTo;
        protected global::System.Web.UI.WebControls.Button btnApply;
        protected global::System.Web.UI.WebControls.Panel pnlExecutiveKpis;
        protected global::System.Web.UI.WebControls.Literal litPatients;
        protected global::System.Web.UI.WebControls.Literal litEncounters;
        protected global::System.Web.UI.WebControls.Literal litAppointments;
        protected global::System.Web.UI.WebControls.Literal litCollected;
        protected global::System.Web.UI.WebControls.Literal litBilled;
        protected global::System.Web.UI.WebControls.Literal litOutstanding;
        protected global::System.Web.UI.WebControls.Literal litLowStock;
        protected global::System.Web.UI.WebControls.Literal litPeriodLabel;
        protected global::System.Web.UI.WebControls.Panel pnlRoleWorkspace;
        protected global::System.Web.UI.WebControls.HyperLink lnkQuickPatients;
        protected global::System.Web.UI.WebControls.HyperLink lnkQuickAppointments;
        protected global::System.Web.UI.WebControls.HyperLink lnkQuickQueue;
        protected global::System.Web.UI.WebControls.HyperLink lnkQuickClinical;
        protected global::System.Web.UI.WebControls.HyperLink lnkQuickPharmacy;
        protected global::System.Web.UI.WebControls.HyperLink lnkQuickBilling;
        protected global::System.Web.UI.WebControls.HyperLink lnkQuickHelpdesk;
        protected global::System.Web.UI.WebControls.Panel pnlHelpdeskSummary;
        protected global::System.Web.UI.WebControls.Repeater rptHelpdeskStats;
        protected global::System.Web.UI.WebControls.Literal litUnreadNotif;
        protected global::System.Web.UI.WebControls.HiddenField hfChartDataJson;
        protected global::System.Web.UI.WebControls.Content Content3;
    }
}

namespace MediCoreHIS.Web.Pages.Helpdesk
{
    public partial class HelpdeskPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlPriority;
        protected global::System.Web.UI.WebControls.TextBox txtTitle;
        protected global::System.Web.UI.WebControls.TextBox txtDescription;
        protected global::System.Web.UI.WebControls.Button btnCreate;
        protected global::System.Web.UI.WebControls.TextBox txtTicketId;
        protected global::System.Web.UI.WebControls.Button btnLoadTicket;
        protected global::System.Web.UI.WebControls.Button btnStartTicket;
        protected global::System.Web.UI.WebControls.Button btnCloseTicket;
        protected global::System.Web.UI.WebControls.Button btnReopenTicket;
        protected global::System.Web.UI.WebControls.Panel pnlTicketDetail;
        protected global::System.Web.UI.WebControls.Literal litTicketTitle;
        protected global::System.Web.UI.WebControls.Literal litTicketStatus;
        protected global::System.Web.UI.WebControls.Literal litTicketDesc;
        protected global::System.Web.UI.WebControls.Panel pnlItActions;
        protected global::System.Web.UI.WebControls.TextBox txtResolution;
        protected global::System.Web.UI.WebControls.Button btnResolve;
        protected global::System.Web.UI.WebControls.TextBox txtComment;
        protected global::System.Web.UI.WebControls.Button btnAddComment;
        protected global::System.Web.UI.WebControls.Repeater rptComments;
        protected global::System.Web.UI.WebControls.Repeater rptTickets;
        protected global::MediCoreHIS.Web.UserControls.EmptyState emptyState;
        protected global::MediCoreHIS.Web.UserControls.Pagination pager;
    }
}

namespace MediCoreHIS.Web.Pages.Inventory
{
    public partial class InventoryPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.Panel pnlStockActions;
        protected global::System.Web.UI.WebControls.TextBox txtBatchMedId;
        protected global::System.Web.UI.WebControls.TextBox txtBatchNum;
        protected global::System.Web.UI.WebControls.TextBox txtBatchExp;
        protected global::System.Web.UI.WebControls.Button btnCreateBatch;
        protected global::System.Web.UI.WebControls.TextBox txtStockBatchId;
        protected global::System.Web.UI.WebControls.TextBox txtStockQty;
        protected global::System.Web.UI.WebControls.TextBox txtStockRef;
        protected global::System.Web.UI.WebControls.Button btnChangeStock;
        protected global::System.Web.UI.WebControls.Repeater rptStock;
        protected global::System.Web.UI.WebControls.Repeater rptMovements;
    }
}

namespace MediCoreHIS.Web.Pages.Laboratory
{
    public partial class LaboratoryPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.Panel pnlCreateOrder;
        protected global::System.Web.UI.WebControls.TextBox txtOrderEncounterId;
        protected global::System.Web.UI.WebControls.CheckBoxList cblLabTests;
        protected global::System.Web.UI.WebControls.Button btnCreateOrder;
        protected global::System.Web.UI.WebControls.TextBox txtLabOrderId;
        protected global::System.Web.UI.WebControls.Button btnLoadOrder;
        protected global::System.Web.UI.WebControls.Button btnProcessOrder;
        protected global::System.Web.UI.WebControls.Button btnCompleteOrder;
        protected global::System.Web.UI.WebControls.Panel pnlOrderDetail;
        protected global::System.Web.UI.WebControls.Literal litOrderStatus;
        protected global::System.Web.UI.WebControls.TextBox txtSampleId;
        protected global::System.Web.UI.WebControls.TextBox txtResultVal;
        protected global::System.Web.UI.WebControls.TextBox txtAmendReason;
        protected global::System.Web.UI.WebControls.Repeater rptOrderItems;
        protected global::System.Web.UI.WebControls.LinkButton lnkCollect;
        protected global::System.Web.UI.WebControls.LinkButton lnkResult;
        protected global::System.Web.UI.WebControls.LinkButton lnkVerify;
        protected global::System.Web.UI.WebControls.LinkButton lnkAmend;
        protected global::System.Web.UI.WebControls.Repeater rptCatalog;
    }
}

namespace MediCoreHIS.Web.Pages.MedicalRecords
{
    public partial class MedicalRecordsPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtRecordId;
        protected global::System.Web.UI.WebControls.Button btnLoad;
        protected global::System.Web.UI.WebControls.Panel pnlDocument;
        protected global::System.Web.UI.WebControls.Literal litEncounterId;
        protected global::System.Web.UI.WebControls.Literal litSignedBadge;
        protected global::System.Web.UI.WebControls.Literal litSymptoms;
        protected global::System.Web.UI.WebControls.Literal litHistory;
        protected global::System.Web.UI.WebControls.Literal litExamination;
        protected global::System.Web.UI.WebControls.Literal litTreatment;
        protected global::System.Web.UI.WebControls.Repeater rptVersions;
        protected global::MediCoreHIS.Web.UserControls.EmptyState emptyVersions;
    }
}

namespace MediCoreHIS.Web.Pages.Notifications
{
    public partial class NotificationsPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.DropDownList ddlUnread;
        protected global::System.Web.UI.WebControls.TextBox txtKind;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.Button btnReadAll;
        protected global::System.Web.UI.WebControls.Repeater rptNotifications;
        protected global::System.Web.UI.WebControls.LinkButton lnkMarkRead;
        protected global::MediCoreHIS.Web.UserControls.EmptyState emptyState;
        protected global::MediCoreHIS.Web.UserControls.Pagination pager;
    }
}

namespace MediCoreHIS.Web.Pages.Patients
{
    public partial class PatientsPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.Button btnToggleCreate;
        protected global::System.Web.UI.WebControls.Panel pnlCreate;
        protected global::System.Web.UI.WebControls.Button btnCheckDuplicate;
        protected global::System.Web.UI.WebControls.Panel pnlDuplicates;
        protected global::System.Web.UI.WebControls.Repeater rptDuplicates;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.TextBox txtDob;
        protected global::System.Web.UI.WebControls.DropDownList ddlSex;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.TextBox txtAddress;
        protected global::System.Web.UI.WebControls.Button btnCancelCreate;
        protected global::System.Web.UI.WebControls.Button btnCreatePatient;
        protected global::System.Web.UI.WebControls.Repeater rptPatients;
        protected global::MediCoreHIS.Web.UserControls.EmptyState emptyState;
        protected global::MediCoreHIS.Web.UserControls.Pagination pager;
    }
}

namespace MediCoreHIS.Web.Pages.Patients
{
    public partial class PatientDetailPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::MediCoreHIS.Web.UserControls.PatientBanner patientBanner;
        protected global::System.Web.UI.WebControls.Button btnArchive;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.TextBox txtDob;
        protected global::System.Web.UI.WebControls.DropDownList ddlSex;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.TextBox txtAddress;
        protected global::System.Web.UI.WebControls.Panel pnlEditFooter;
        protected global::System.Web.UI.WebControls.Button btnUpdate;
        protected global::System.Web.UI.WebControls.Repeater rptContacts;
        protected global::System.Web.UI.WebControls.Panel pnlAddContact;
        protected global::System.Web.UI.WebControls.TextBox txtContactName;
        protected global::System.Web.UI.WebControls.TextBox txtContactRel;
        protected global::System.Web.UI.WebControls.TextBox txtContactPhone;
        protected global::System.Web.UI.WebControls.Button btnAddContact;
        protected global::System.Web.UI.WebControls.Repeater rptInsurance;
        protected global::System.Web.UI.WebControls.Panel pnlAddInsurance;
        protected global::System.Web.UI.WebControls.TextBox txtInsProvider;
        protected global::System.Web.UI.WebControls.TextBox txtInsPolicy;
        protected global::System.Web.UI.WebControls.TextBox txtInsExpires;
        protected global::System.Web.UI.WebControls.Button btnAddInsurance;
        protected global::System.Web.UI.WebControls.Repeater rptEncounters;
    }
}

namespace MediCoreHIS.Web.Pages.Pharmacy
{
    public partial class PharmacyPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtRxId;
        protected global::System.Web.UI.WebControls.TextBox txtActionQty;
        protected global::System.Web.UI.WebControls.TextBox txtActionReason;
        protected global::System.Web.UI.WebControls.Button btnLoadRx;
        protected global::System.Web.UI.WebControls.Button btnSignRx;
        protected global::System.Web.UI.WebControls.Button btnCancelRx;
        protected global::System.Web.UI.WebControls.Panel pnlRxDetail;
        protected global::System.Web.UI.WebControls.Literal litRxStatus;
        protected global::System.Web.UI.WebControls.Repeater rptRxItems;
        protected global::System.Web.UI.WebControls.LinkButton lnkDispense;
        protected global::System.Web.UI.WebControls.LinkButton lnkAmendQty;
        protected global::System.Web.UI.WebControls.Panel pnlDispensations;
        protected global::System.Web.UI.WebControls.Repeater rptDispensations;
        protected global::System.Web.UI.WebControls.LinkButton lnkReverse;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.Repeater rptMedicines;
        protected global::MediCoreHIS.Web.UserControls.EmptyState emptyState;
        protected global::MediCoreHIS.Web.UserControls.Pagination pager;
    }
}

namespace MediCoreHIS.Web.Pages.Queue
{
    public partial class QueuePage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.DropDownList ddlQueueDept;
        protected global::System.Web.UI.WebControls.TextBox txtQueueDate;
        protected global::System.Web.UI.WebControls.Button btnLoadQueue;
        protected global::System.Web.UI.WebControls.Repeater rptQueue;
        protected global::System.Web.UI.WebControls.Panel pnlWalkIn;
        protected global::System.Web.UI.WebControls.TextBox txtWalkInPatientId;
        protected global::System.Web.UI.WebControls.DropDownList ddlWalkInDept;
        protected global::System.Web.UI.WebControls.DropDownList ddlWalkInDoctor;
        protected global::System.Web.UI.WebControls.Button btnWalkIn;
        protected global::System.Web.UI.WebControls.Repeater rptEncounters;
    }
}

namespace MediCoreHIS.Web.Pages.Radiology
{
    public partial class RadiologyPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.Panel pnlCreateOrder;
        protected global::System.Web.UI.WebControls.TextBox txtOrderEncounterId;
        protected global::System.Web.UI.WebControls.CheckBoxList cblServices;
        protected global::System.Web.UI.WebControls.Button btnCreateOrder;
        protected global::System.Web.UI.WebControls.TextBox txtOrderId;
        protected global::System.Web.UI.WebControls.Button btnLoadOrder;
        protected global::System.Web.UI.WebControls.Button btnSchedule;
        protected global::System.Web.UI.WebControls.Button btnStart;
        protected global::System.Web.UI.WebControls.Button btnVerify;
        protected global::System.Web.UI.WebControls.Button btnComplete;
        protected global::System.Web.UI.WebControls.Panel pnlOrderDetail;
        protected global::System.Web.UI.WebControls.Literal litStatus;
        protected global::System.Web.UI.WebControls.TextBox txtFindings;
        protected global::System.Web.UI.WebControls.TextBox txtConclusion;
        protected global::System.Web.UI.WebControls.TextBox txtAmendReason;
        protected global::System.Web.UI.WebControls.Button btnSaveReport;
        protected global::System.Web.UI.WebControls.Button btnAmendReport;
        protected global::System.Web.UI.WebControls.FileUpload fuAttachment;
        protected global::System.Web.UI.WebControls.Button btnUpload;
        protected global::System.Web.UI.WebControls.TextBox txtDownloadAttachmentId;
        protected global::System.Web.UI.WebControls.Button btnDownload;
        protected global::System.Web.UI.WebControls.Repeater rptCatalog;
    }
}

namespace MediCoreHIS.Web.Pages.Reports
{
    public partial class ReportsPage
    {
        protected global::System.Web.UI.WebControls.Content Content1;
        protected global::System.Web.UI.WebControls.Content Content2;
        protected global::MediCoreHIS.Web.UserControls.PageHeader pageHeader;
        protected global::MediCoreHIS.Web.UserControls.AlertBanner alertBanner;
        protected global::System.Web.UI.WebControls.TextBox txtFrom;
        protected global::System.Web.UI.WebControls.TextBox txtTo;
        protected global::System.Web.UI.WebControls.DropDownList ddlDepartment;
        protected global::System.Web.UI.WebControls.Button btnRun;
        protected global::System.Web.UI.WebControls.Button btnExport;
        protected global::System.Web.UI.WebControls.Literal litBilled;
        protected global::System.Web.UI.WebControls.Literal litCollected;
        protected global::System.Web.UI.WebControls.Literal litRefunded;
        protected global::System.Web.UI.WebControls.Literal litNet;
        protected global::System.Web.UI.WebControls.Literal litVisitsAppt;
        protected global::System.Web.UI.WebControls.Repeater rptVisits;
        protected global::System.Web.UI.WebControls.Repeater rptInventory;
    }
}

namespace MediCoreHIS.Web.UserControls
{
    public partial class AlertBanner
    {
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litTitle;
        protected global::System.Web.UI.WebControls.Literal litMessage;
    }
}

namespace MediCoreHIS.Web.UserControls
{
    public partial class EmptyState
    {
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;
        protected global::System.Web.UI.WebControls.Literal litTitle;
        protected global::System.Web.UI.WebControls.Literal litDescription;
    }
}

namespace MediCoreHIS.Web.UserControls
{
    public partial class PageHeader
    {
        protected global::System.Web.UI.WebControls.PlaceHolder phSection;
        protected global::System.Web.UI.WebControls.Literal litSection;
        protected global::System.Web.UI.WebControls.Literal litBreadcrumbTitle;
        protected global::System.Web.UI.WebControls.Literal litTitle;
        protected global::System.Web.UI.WebControls.Panel pnlSubtitle;
        protected global::System.Web.UI.WebControls.Literal litSubtitle;
    }
}

namespace MediCoreHIS.Web.UserControls
{
    public partial class Pagination
    {
        protected global::System.Web.UI.WebControls.Panel pnlPager;
        protected global::System.Web.UI.WebControls.Literal litSummary;
        protected global::System.Web.UI.WebControls.HyperLink lnkPrev;
        protected global::System.Web.UI.WebControls.Literal litPageInfo;
        protected global::System.Web.UI.WebControls.HyperLink lnkNext;
    }
}

namespace MediCoreHIS.Web.UserControls
{
    public partial class PatientBanner
    {
        protected global::System.Web.UI.WebControls.Panel pnlBanner;
        protected global::System.Web.UI.WebControls.Literal litCode;
        protected global::System.Web.UI.WebControls.Literal litFullName;
        protected global::System.Web.UI.WebControls.Literal litDob;
        protected global::System.Web.UI.WebControls.Literal litSex;
        protected global::System.Web.UI.WebControls.Literal litPhone;
        protected global::System.Web.UI.WebControls.Literal litStatusBadge;
        protected global::System.Web.UI.WebControls.Panel pnlAllergies;
        protected global::System.Web.UI.WebControls.Literal litAllergies;
    }
}

namespace MediCoreHIS.Web.MasterPages
{
    public partial class AuthMaster
    {
        protected global::System.Web.UI.WebControls.ContentPlaceHolder TitleContent;
        protected global::System.Web.UI.WebControls.ContentPlaceHolder MainContent;
    }
}

namespace MediCoreHIS.Web.MasterPages
{
    public partial class SiteMaster
    {
        protected global::System.Web.UI.WebControls.ContentPlaceHolder TitleContent;
        protected global::System.Web.UI.WebControls.ContentPlaceHolder HeadContent;
        protected global::System.Web.UI.WebControls.Panel pnlGlobalSearch;
        protected global::System.Web.UI.WebControls.TextBox txtQuickPatientSearch;
        protected global::System.Web.UI.WebControls.Button btnQuickPatientSearch;
        protected global::System.Web.UI.WebControls.Panel pnlDeptMeta;
        protected global::System.Web.UI.WebControls.Literal litDepartmentLabel;
        protected global::System.Web.UI.WebControls.Literal litUserEmail;
        protected global::System.Web.UI.WebControls.Literal litUserRoles;
        protected global::System.Web.UI.WebControls.LinkButton lnkLogout;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavReception;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavPatients;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavAppointments;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavQueue;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavClinical;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavExam;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavLab;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavRadiology;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavPharmacy;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavBilling;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavReports;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavOrg;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavIdentity;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavAudit;
        protected global::System.Web.UI.WebControls.PlaceHolder phNavHelpdesk;
        protected global::System.Web.UI.WebControls.ContentPlaceHolder MainContent;
        protected global::System.Web.UI.WebControls.ContentPlaceHolder ScriptsContent;
    }
}
