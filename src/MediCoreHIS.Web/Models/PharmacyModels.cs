using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class MedicineDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("reorderLevel")]
        public int ReorderLevel { get; set; }

        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
    }

    public sealed class MedicineBatchDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("medicineId")]
        public Guid MedicineId { get; set; }

        [JsonProperty("batchNumber")]
        public string BatchNumber { get; set; }

        [JsonProperty("expiresOn")]
        public string ExpiresOn { get; set; }

        [JsonProperty("quantityOnHand")]
        public int QuantityOnHand { get; set; }
    }

    public sealed class InventoryStockDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("quantityOnHand")]
        public int QuantityOnHand { get; set; }

        [JsonProperty("reorderLevel")]
        public int ReorderLevel { get; set; }

        public bool IsLowStock => QuantityOnHand <= ReorderLevel;
    }

    public sealed class InventoryMovementDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("batchId")]
        public Guid BatchId { get; set; }

        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("quantityDelta")]
        public int QuantityDelta { get; set; }

        [JsonProperty("reference")]
        public string Reference { get; set; }

        [JsonProperty("occurredAt")]
        public DateTimeOffset OccurredAt { get; set; }
    }

    public sealed class PrescriptionSummaryDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("encounterId")]
        public Guid EncounterId { get; set; }

        [JsonProperty("doctorId")]
        public Guid DoctorId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonProperty("signedAt")]
        public DateTimeOffset? SignedAt { get; set; }
    }

    public sealed class PrescriptionItemDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("medicineId")]
        public Guid MedicineId { get; set; }

        [JsonProperty("dose")]
        public string Dose { get; set; }

        [JsonProperty("route")]
        public string Route { get; set; }

        [JsonProperty("frequency")]
        public string Frequency { get; set; }

        [JsonProperty("durationDays")]
        public int DurationDays { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("dispensedQuantity")]
        public int DispensedQuantity { get; set; }

        public int RemainingQuantity => Math.Max(0, Quantity - DispensedQuantity);
    }

    public sealed class PrescriptionDetailDto
    {
        [JsonProperty("prescription")]
        public PrescriptionSummaryDto Prescription { get; set; }

        [JsonProperty("items")]
        public List<PrescriptionItemDto> Items { get; set; } = new List<PrescriptionItemDto>();
    }

    public sealed class DispensingRecordDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("prescriptionItemId")]
        public Guid PrescriptionItemId { get; set; }

        [JsonProperty("batchId")]
        public Guid BatchId { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("dispensedAt")]
        public DateTimeOffset DispensedAt { get; set; }

        [JsonProperty("reversed")]
        public bool Reversed { get; set; }
    }

    public sealed class PrescriptionAmendmentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("previousQuantity")]
        public int PreviousQuantity { get; set; }

        [JsonProperty("newQuantity")]
        public int NewQuantity { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("amendedAt")]
        public DateTimeOffset AmendedAt { get; set; }
    }
}
