using System;
using System.Globalization;
using System.Web;

namespace MediCoreHIS.Web.Helpers
{
    public static class FormatHelper
    {
        private static readonly CultureInfo ViCulture = new CultureInfo("vi-VN");

        public static string FormatVnd(decimal amount)
        {
            return string.Format(ViCulture, "{0:N0} ₫", amount);
        }

        public static string FormatDate(DateTimeOffset? value)
        {
            if (!value.HasValue) return "—";
            return ToHospitalTime(value.Value).ToString("dd/MM/yyyy", ViCulture);
        }

        public static string FormatDateTime(DateTimeOffset? value)
        {
            if (!value.HasValue) return "—";
            return ToHospitalTime(value.Value).ToString("dd/MM/yyyy HH:mm", ViCulture);
        }

        public static string FormatDateString(string isoDate)
        {
            if (string.IsNullOrWhiteSpace(isoDate)) return "—";
            DateTime dt;
            if (DateTime.TryParse(isoDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                return dt.ToString("dd/MM/yyyy", ViCulture);
            }
            return HttpUtility.HtmlEncode(isoDate);
        }

        public static DateTimeOffset ToHospitalTime(DateTimeOffset utc)
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(Configuration.AppSettings.TimeZoneId);
                return TimeZoneInfo.ConvertTime(utc, tz);
            }
            catch
            {
                return utc.ToOffset(TimeSpan.FromHours(7));
            }
        }

        public static string Encode(string value)
        {
            return HttpUtility.HtmlEncode(value ?? string.Empty);
        }

        public static string StatusBadgeHtml(string status)
        {
            var safe = Encode(string.IsNullOrWhiteSpace(status) ? "Unknown" : status);
            var variant = GetBadgeVariant(status);
            var label = TranslateStatus(status);
            return $"<span class=\"mc-badge mc-badge-{variant}\"><span class=\"mc-badge-dot\" aria-hidden=\"true\"></span>{Encode(label)}</span>";
        }

        public static string GetBadgeVariant(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "neutral";
            switch (status.Trim().ToLowerInvariant())
            {
                case "completed":
                case "paid":
                case "dispensed":
                case "verified":
                case "resolved":
                case "closed":
                case "active":
                case "success":
                    return "success";
                case "inprogress":
                case "processing":
                case "signed":
                case "checkedin":
                case "scheduled":
                case "assigned":
                case "samplecollected":
                case "resultentered":
                case "open":
                    return "info";
                case "waiting":
                case "awaitingresults":
                case "readyfordischarge":
                case "partiallypaid":
                case "partiallydispensed":
                case "reopened":
                case "draft":
                case "medium":
                case "high":
                    return "warning";
                case "cancelled":
                case "noshow":
                case "voided":
                case "unpaid":
                case "severe":
                case "critical":
                case "denied":
                case "inactive":
                    return "error";
                default:
                    return "neutral";
            }
        }

        public static string TranslateStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "Không xác định";
            switch (status.Trim())
            {
                case "Scheduled": return "Đã đặt lịch";
                case "CheckedIn": return "Đã tiếp nhận";
                case "Cancelled": return "Đã hủy";
                case "NoShow": return "Vắng mặt";
                case "Completed": return "Hoàn tất";
                case "Registered": return "Đã đăng ký";
                case "Waiting": return "Đang chờ";
                case "InProgress": return "Đang thực hiện";
                case "AwaitingResults": return "Chờ kết quả";
                case "ReadyForDischarge": return "Chờ xuất viện/kết thúc";
                case "Draft": return "Nháp";
                case "Signed": return "Đã ký";
                case "PartiallyDispensed": return "Cấp phát một phần";
                case "Dispensed": return "Đã cấp phát";
                case "Unpaid": return "Chưa thanh toán";
                case "PartiallyPaid": return "Thanh toán một phần";
                case "Paid": return "Đã thanh toán";
                case "Voided": return "Đã hủy hóa đơn";
                case "Ordered": return "Đã chỉ định";
                case "SampleCollected": return "Đã lấy mẫu";
                case "Processing": return "Đang xử lý";
                case "ResultEntered": return "Đã nhập kết quả";
                case "Verified": return "Đã duyệt kết quả";
                case "Open": return "Mở mới";
                case "Assigned": return "Đã phân công";
                case "Resolved": return "Đã xử lý";
                case "Closed": return "Đã đóng";
                case "Reopened": return "Mở lại";
                default: return status;
            }
        }

        public static string NewIdempotencyKey(string prefix)
        {
            return $"{prefix}-{Guid.NewGuid():N}";
        }
    }
}
