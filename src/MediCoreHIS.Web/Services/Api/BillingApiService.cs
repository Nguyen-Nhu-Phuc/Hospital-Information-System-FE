using System;
using System.Threading.Tasks;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class BillingApiService
    {
        private readonly ApiClient _client = new ApiClient();

        public Task<ApiResult<IdResponse>> CreateInvoiceAsync(Guid encounterId, object services) =>
            _client.PostAsync<IdResponse>("invoices", new { encounterId, services });

        public Task<ApiResult<InvoiceDetailDto>> GetInvoiceAsync(Guid id) =>
            _client.GetAsync<InvoiceDetailDto>($"invoices/{id}");

        public Task<ApiResult<InvoiceTransactionsDto>> GetTransactionsAsync(Guid invoiceId) =>
            _client.GetAsync<InvoiceTransactionsDto>($"invoices/{invoiceId}/transactions");

        public Task<ApiResult<IdResponse>> RecordPaymentAsync(Guid invoiceId, decimal amount, string method, string idempotencyKey) =>
            _client.PostAsync<IdResponse>($"invoices/{invoiceId}/payments", new { amount, method, idempotencyKey });

        public Task<ApiResult<IdResponse>> RecordRefundAsync(Guid invoiceId, decimal amount, string reason, string idempotencyKey) =>
            _client.PostAsync<IdResponse>($"invoices/{invoiceId}/refunds", new { amount, reason, idempotencyKey });

        public Task<ApiResult<IdResponse>> AddAdjustmentAsync(Guid invoiceId, string kind, decimal amount, string reason, string idempotencyKey, Guid? serviceItemId, Guid? medicineItemId) =>
            _client.PostAsync<IdResponse>($"invoices/{invoiceId}/adjustments", new { kind, amount, reason, idempotencyKey, serviceItemId, medicineItemId });

        public Task<ApiResult<IdResponse>> ReversePaymentAsync(Guid paymentId, string reason, string idempotencyKey) =>
            _client.PostAsync<IdResponse>($"payments/{paymentId}/reverse", new { reason, idempotencyKey });

        public Task<ApiResult<object>> VoidInvoiceAsync(Guid invoiceId) =>
            _client.PostAsync<object>($"invoices/{invoiceId}/void");
    }
}
