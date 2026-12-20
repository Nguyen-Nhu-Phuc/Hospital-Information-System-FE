using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class InvoiceSummaryDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("encounterId")]
        public Guid EncounterId { get; set; }

        [JsonProperty("total")]
        public decimal Total { get; set; }

        [JsonProperty("paid")]
        public decimal Paid { get; set; }

        [JsonProperty("refunded")]
        public decimal Refunded { get; set; }

        [JsonProperty("outstanding")]
        public decimal Outstanding { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }
    }

    public sealed class InvoiceServiceItemDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("serviceId")]
        public Guid ServiceId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("unitPrice")]
        public decimal UnitPrice { get; set; }
    }

    public sealed class InvoiceMedicineItemDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("prescriptionItemId")]
        public Guid PrescriptionItemId { get; set; }

        [JsonProperty("medicineId")]
        public Guid MedicineId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("unitPrice")]
        public decimal UnitPrice { get; set; }
    }

    public sealed class InvoiceDetailDto
    {
        [JsonProperty("invoice")]
        public InvoiceSummaryDto Invoice { get; set; }

        [JsonProperty("items")]
        public List<InvoiceServiceItemDto> Items { get; set; } = new List<InvoiceServiceItemDto>();

        [JsonProperty("medicineItems")]
        public List<InvoiceMedicineItemDto> MedicineItems { get; set; } = new List<InvoiceMedicineItemDto>();
    }

    public sealed class PaymentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("method")]
        public string Method { get; set; }

        [JsonProperty("paidAt")]
        public DateTimeOffset PaidAt { get; set; }
    }

    public sealed class RefundDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("paymentId")]
        public Guid? PaymentId { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("refundedAt")]
        public DateTimeOffset RefundedAt { get; set; }
    }

    public sealed class InvoiceAdjustmentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("serviceItemId")]
        public Guid? ServiceItemId { get; set; }

        [JsonProperty("medicineItemId")]
        public Guid? MedicineItemId { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }
    }

    public sealed class InvoiceTransactionsDto
    {
        [JsonProperty("payments")]
        public List<PaymentDto> Payments { get; set; } = new List<PaymentDto>();

        [JsonProperty("refunds")]
        public List<RefundDto> Refunds { get; set; } = new List<RefundDto>();

        [JsonProperty("adjustments")]
        public List<InvoiceAdjustmentDto> Adjustments { get; set; } = new List<InvoiceAdjustmentDto>();
    }
}
