using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class PharmacyApiService
    {
        private readonly ApiClient _client = new ApiClient();

        public Task<ApiResult<PagedResult<MedicineDto>>> GetMedicinesAsync(int page = 1, int size = 20, string search = null)
        {
            var url = $"medicines?page={page}&size={size}";
            if (!string.IsNullOrWhiteSpace(search)) url += "&search=" + HttpUtility.UrlEncode(search.Trim());
            return _client.GetAsync<PagedResult<MedicineDto>>(url);
        }

        public Task<ApiResult<IdResponse>> CreateMedicineAsync(string code, string name, string unit, string category, int reorderLevel) =>
            _client.PostAsync<IdResponse>("medicines", new { code, name, unit, category, reorderLevel });

        public Task<ApiResult<List<PriceDto>>> GetMedicinePricesAsync(Guid medicineId) =>
            _client.GetAsync<List<PriceDto>>($"medicines/{medicineId}/prices");

        public Task<ApiResult<IdResponse>> AddMedicinePriceAsync(Guid medicineId, decimal amount, DateTimeOffset effectiveFrom, DateTimeOffset? effectiveTo) =>
            _client.PostAsync<IdResponse>($"medicines/{medicineId}/prices", new { amount, effectiveFrom, effectiveTo });

        public Task<ApiResult<IdResponse>> CreateBatchAsync(Guid medicineId, string batchNumber, string expiresOn) =>
            _client.PostAsync<IdResponse>("medicine-batches", new { medicineId, batchNumber, expiresOn });

        public Task<ApiResult<MedicineBatchDto>> GetBatchAsync(Guid batchId) =>
            _client.GetAsync<MedicineBatchDto>($"medicine-batches/{batchId}");

        public Task<ApiResult<QuantityResponse>> ChangeBatchStockAsync(Guid batchId, int quantity, string reference) =>
            _client.PostAsync<QuantityResponse>($"medicine-batches/{batchId}/stock", new { quantity, reference });

        public Task<ApiResult<List<InventoryStockDto>>> GetInventoryStockAsync() =>
            _client.GetAsync<List<InventoryStockDto>>("inventory/stock");

        public Task<ApiResult<List<InventoryMovementDto>>> GetInventoryMovementsAsync(Guid? batchId = null) =>
            _client.GetAsync<List<InventoryMovementDto>>(batchId.HasValue ? $"inventory/movements?batchId={batchId}" : "inventory/movements");

        public Task<ApiResult<IdResponse>> CreatePrescriptionAsync(Guid encounterId, object items) =>
            _client.PostAsync<IdResponse>("prescriptions", new { encounterId, items });

        public Task<ApiResult<PrescriptionDetailDto>> GetPrescriptionAsync(Guid id) =>
            _client.GetAsync<PrescriptionDetailDto>($"prescriptions/{id}");

        public Task<ApiResult<object>> SignPrescriptionAsync(Guid id) =>
            _client.PostAsync<object>($"prescriptions/{id}/sign");

        public Task<ApiResult<IdResponse>> CancelPrescriptionAsync(Guid id, string reason, string idempotencyKey) =>
            _client.PostAsync<IdResponse>($"prescriptions/{id}/cancel", new { reason, idempotencyKey });

        public Task<ApiResult<IdResponse>> AmendPrescriptionItemAsync(Guid prescriptionId, Guid itemId, int quantity, string reason, string idempotencyKey) =>
            _client.PostAsync<IdResponse>($"prescriptions/{prescriptionId}/items/{itemId}/amend", new { quantity, reason, idempotencyKey });

        public Task<ApiResult<List<PrescriptionAmendmentDto>>> GetPrescriptionAmendmentsAsync(Guid prescriptionId, Guid itemId) =>
            _client.GetAsync<List<PrescriptionAmendmentDto>>($"prescriptions/{prescriptionId}/items/{itemId}/amendments");

        public Task<ApiResult<QuantityResponse>> DispenseAsync(Guid prescriptionId, Guid itemId, int quantity, string idempotencyKey) =>
            _client.PostAsync<QuantityResponse>($"prescriptions/{prescriptionId}/dispense", new { itemId, quantity, idempotencyKey });

        public Task<ApiResult<List<DispensingRecordDto>>> GetDispensationsAsync(Guid prescriptionId) =>
            _client.GetAsync<List<DispensingRecordDto>>($"prescriptions/{prescriptionId}/dispensations");

        public Task<ApiResult<IdResponse>> ReverseDispensingAsync(Guid dispensingRecordId, string reason) =>
            _client.PostAsync<IdResponse>($"dispensing-records/{dispensingRecordId}/reverse", new { reason });
    }
}
