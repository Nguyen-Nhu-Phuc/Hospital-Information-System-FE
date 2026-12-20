using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class OperationsApiService
    {
        private readonly ApiClient _client = new ApiClient();

        // Reports
        public Task<ApiResult<ReportOverviewDto>> GetOverviewReportAsync(Guid? departmentId = null) =>
            _client.GetAsync<ReportOverviewDto>(departmentId.HasValue ? $"reports/overview?departmentId={departmentId}" : "reports/overview");

        public Task<ApiResult<VisitReportDto>> GetVisitsReportAsync(string from, string to, Guid? departmentId = null)
        {
            var url = $"reports/visits?from={HttpUtility.UrlEncode(from)}&to={HttpUtility.UrlEncode(to)}";
            if (departmentId.HasValue) url += "&departmentId=" + departmentId;
            return _client.GetAsync<VisitReportDto>(url);
        }

        public Task<ApiResult<RevenueReportDto>> GetRevenueReportAsync(string from, string to, Guid? departmentId = null)
        {
            var url = $"reports/revenue?from={HttpUtility.UrlEncode(from)}&to={HttpUtility.UrlEncode(to)}";
            if (departmentId.HasValue) url += "&departmentId=" + departmentId;
            return _client.GetAsync<RevenueReportDto>(url);
        }

        public Task<ApiResult<List<InventoryReportRowDto>>> GetInventoryReportAsync() =>
            _client.GetAsync<List<InventoryReportRowDto>>("reports/inventory");

        public Task<ApiResult<FileDownloadResult>> ExportRevenueExcelAsync(string from, string to, Guid? departmentId = null)
        {
            var url = $"reports/export?from={HttpUtility.UrlEncode(from)}&to={HttpUtility.UrlEncode(to)}";
            if (departmentId.HasValue) url += "&departmentId=" + departmentId;
            return _client.DownloadFileAsync(url);
        }

        // Helpdesk
        public Task<ApiResult<PagedResult<SupportTicketSummaryDto>>> GetTicketsAsync(int page = 1, int size = 20) =>
            _client.GetAsync<PagedResult<SupportTicketSummaryDto>>($"support-tickets?page={page}&size={size}");

        public Task<ApiResult<SupportTicketDetailDto>> GetTicketDetailAsync(Guid id) =>
            _client.GetAsync<SupportTicketDetailDto>($"support-tickets/{id}");

        public Task<ApiResult<IdResponse>> CreateTicketAsync(string category, string title, string description, string priority) =>
            _client.PostAsync<IdResponse>("support-tickets", new { category, title, description, priority });

        public Task<ApiResult<object>> AssignTicketAsync(Guid id, Guid staffId) =>
            _client.PostAsync<object>($"support-tickets/{id}/assign", new { staffId });

        public Task<ApiResult<object>> StartTicketAsync(Guid id) =>
            _client.PostAsync<object>($"support-tickets/{id}/start");

        public Task<ApiResult<object>> ResolveTicketAsync(Guid id, string resolution) =>
            _client.PostAsync<object>($"support-tickets/{id}/resolve", new { resolution });

        public Task<ApiResult<object>> CloseTicketAsync(Guid id) =>
            _client.PostAsync<object>($"support-tickets/{id}/close");

        public Task<ApiResult<object>> ReopenTicketAsync(Guid id) =>
            _client.PostAsync<object>($"support-tickets/{id}/reopen");

        public Task<ApiResult<IdResponse>> AddTicketCommentAsync(Guid id, string text) =>
            _client.PostAsync<IdResponse>($"support-tickets/{id}/comments", new { text });

        public Task<ApiResult<List<StatusCountDto>>> GetTicketStatisticsAsync() =>
            _client.GetAsync<List<StatusCountDto>>("support-tickets/statistics");

        // Notifications
        public Task<ApiResult<PagedResult<NotificationDto>>> GetNotificationsAsync(int page = 1, int size = 20, bool? unread = null, string kind = null)
        {
            var url = $"notifications?page={page}&size={size}";
            if (unread.HasValue) url += "&unread=" + (unread.Value ? "true" : "false");
            if (!string.IsNullOrWhiteSpace(kind)) url += "&kind=" + HttpUtility.UrlEncode(kind.Trim());
            return _client.GetAsync<PagedResult<NotificationDto>>(url);
        }

        public Task<ApiResult<CountResponse>> GetUnreadNotificationCountAsync() =>
            _client.GetAsync<CountResponse>("notifications/unread-count");

        public Task<ApiResult<object>> MarkNotificationReadAsync(Guid id) =>
            _client.PostAsync<object>($"notifications/{id}/read");

        public Task<ApiResult<CountResponse>> MarkAllNotificationsReadAsync() =>
            _client.PostAsync<CountResponse>("notifications/read-all");

        // Audit Logs
        public Task<ApiResult<PagedResult<AuditLogDto>>> GetAuditLogsAsync(int page = 1, int size = 20, string resourceType = null)
        {
            var url = $"audit-logs?page={page}&size={size}";
            if (!string.IsNullOrWhiteSpace(resourceType)) url += "&resourceType=" + HttpUtility.UrlEncode(resourceType.Trim());
            return _client.GetAsync<PagedResult<AuditLogDto>>(url);
        }
    }
}
