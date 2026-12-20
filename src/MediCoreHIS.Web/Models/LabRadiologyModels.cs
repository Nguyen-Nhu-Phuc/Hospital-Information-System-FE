using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class LabTestDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("referenceText")]
        public string ReferenceText { get; set; }

        [JsonProperty("billingServiceId")]
        public Guid? BillingServiceId { get; set; }
    }

    public sealed class LabOrderSummaryDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("encounterId")]
        public Guid EncounterId { get; set; }

        [JsonProperty("orderedBy")]
        public Guid OrderedBy { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("orderedAt")]
        public DateTimeOffset OrderedAt { get; set; }

        [JsonProperty("completedAt")]
        public DateTimeOffset? CompletedAt { get; set; }
    }

    public sealed class LabOrderItemDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("labTestId")]
        public Guid LabTestId { get; set; }

        [JsonProperty("sampleIdentifier")]
        public string SampleIdentifier { get; set; }

        [JsonProperty("collectedAt")]
        public DateTimeOffset? CollectedAt { get; set; }

        [JsonProperty("resultValue")]
        public string ResultValue { get; set; }

        [JsonProperty("resultUnit")]
        public string ResultUnit { get; set; }

        [JsonProperty("referenceText")]
        public string ReferenceText { get; set; }

        [JsonProperty("enteredAt")]
        public DateTimeOffset? EnteredAt { get; set; }

        [JsonProperty("verifiedAt")]
        public DateTimeOffset? VerifiedAt { get; set; }
    }

    public sealed class LabOrderDetailDto
    {
        [JsonProperty("order")]
        public LabOrderSummaryDto Order { get; set; }

        [JsonProperty("items")]
        public List<LabOrderItemDto> Items { get; set; } = new List<LabOrderItemDto>();
    }

    public sealed class LabAmendmentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("versionNumber")]
        public int VersionNumber { get; set; }

        [JsonProperty("previousValue")]
        public string PreviousValue { get; set; }

        [JsonProperty("newValue")]
        public string NewValue { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("authorId")]
        public Guid AuthorId { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }
    }

    public sealed class ImagingServiceDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("billingServiceId")]
        public Guid? BillingServiceId { get; set; }
    }

    public sealed class ImagingOrderSummaryDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("encounterId")]
        public Guid EncounterId { get; set; }

        [JsonProperty("orderedBy")]
        public Guid OrderedBy { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("orderedAt")]
        public DateTimeOffset OrderedAt { get; set; }

        [JsonProperty("scheduledAt")]
        public DateTimeOffset? ScheduledAt { get; set; }

        [JsonProperty("completedAt")]
        public DateTimeOffset? CompletedAt { get; set; }
    }

    public sealed class ImagingOrderItemDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("imagingServiceId")]
        public Guid ImagingServiceId { get; set; }
    }

    public sealed class ImagingReportDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("findings")]
        public string Findings { get; set; }

        [JsonProperty("conclusion")]
        public string Conclusion { get; set; }

        [JsonProperty("authorId")]
        public Guid AuthorId { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonProperty("verifiedBy")]
        public Guid? VerifiedBy { get; set; }

        [JsonProperty("verifiedAt")]
        public DateTimeOffset? VerifiedAt { get; set; }
    }

    public sealed class ImagingOrderDetailDto
    {
        [JsonProperty("order")]
        public ImagingOrderSummaryDto Order { get; set; }

        [JsonProperty("items")]
        public List<ImagingOrderItemDto> Items { get; set; } = new List<ImagingOrderItemDto>();

        [JsonProperty("report")]
        public ImagingReportDto Report { get; set; }
    }

    public sealed class ImagingAmendmentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("versionNumber")]
        public int VersionNumber { get; set; }

        [JsonProperty("findings")]
        public string Findings { get; set; }

        [JsonProperty("conclusion")]
        public string Conclusion { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("authorId")]
        public Guid AuthorId { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }
    }
}
