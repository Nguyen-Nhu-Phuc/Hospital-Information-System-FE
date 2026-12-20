using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class ReportOverviewDto
    {
        [JsonProperty("patients")]
        public int Patients { get; set; }

        [JsonProperty("appointments")]
        public int Appointments { get; set; }

        [JsonProperty("encounters")]
        public int Encounters { get; set; }

        [JsonProperty("billed")]
        public decimal Billed { get; set; }

        [JsonProperty("collected")]
        public decimal Collected { get; set; }

        [JsonProperty("outstanding")]
        public decimal Outstanding { get; set; }
    }

    public sealed class StatusCountDto
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }
    }

    public sealed class VisitReportDto
    {
        [JsonProperty("from")]
        public string From { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }

        [JsonProperty("appointments")]
        public int Appointments { get; set; }

        [JsonProperty("encounters")]
        public List<StatusCountDto> Encounters { get; set; } = new List<StatusCountDto>();
    }

    public sealed class RevenueReportDto
    {
        [JsonProperty("from")]
        public string From { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }

        [JsonProperty("billed")]
        public decimal Billed { get; set; }

        [JsonProperty("collected")]
        public decimal Collected { get; set; }

        [JsonProperty("refunded")]
        public decimal Refunded { get; set; }

        [JsonProperty("netCollected")]
        public decimal NetCollected { get; set; }
    }

    public sealed class InventoryReportRowDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("usableStock")]
        public int UsableStock { get; set; }

        [JsonProperty("expiringUnits")]
        public int ExpiringUnits { get; set; }

        [JsonProperty("lowStock")]
        public bool LowStock { get; set; }
    }

    public sealed class SupportTicketSummaryDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("priority")]
        public string Priority { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("requesterId")]
        public Guid RequesterId { get; set; }

        [JsonProperty("assignedToId")]
        public Guid? AssignedToId { get; set; }

        [JsonProperty("resolution")]
        public string Resolution { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonProperty("resolvedAt")]
        public DateTimeOffset? ResolvedAt { get; set; }
    }

    public sealed class TicketCommentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("authorId")]
        public Guid AuthorId { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }
    }

    public sealed class SupportTicketDetailDto
    {
        [JsonProperty("ticket")]
        public SupportTicketSummaryDto Ticket { get; set; }

        [JsonProperty("comments")]
        public List<TicketCommentDto> Comments { get; set; } = new List<TicketCommentDto>();
    }

    public sealed class NotificationDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("resourceType")]
        public string ResourceType { get; set; }

        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonProperty("readAt")]
        public DateTimeOffset? ReadAt { get; set; }

        public bool IsRead => ReadAt.HasValue;
    }

    public sealed class AuditLogDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("actorId")]
        public Guid? ActorId { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("resourceType")]
        public string ResourceType { get; set; }

        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }

        [JsonProperty("outcome")]
        public string Outcome { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("occurredAt")]
        public DateTimeOffset OccurredAt { get; set; }
    }
}
