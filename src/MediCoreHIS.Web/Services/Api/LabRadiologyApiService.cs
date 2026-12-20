using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class LabRadiologyApiService
    {
        private readonly ApiClient _client = new ApiClient();

        // Laboratory
        public Task<ApiResult<List<LabTestDto>>> GetLabTestsAsync() =>
            _client.GetAsync<List<LabTestDto>>("lab-tests");

        public Task<ApiResult<IdResponse>> CreateLabTestAsync(string code, string name, string category, string unit, string referenceText, Guid? billingServiceId) =>
            _client.PostAsync<IdResponse>("lab-tests", new { code, name, category, unit, referenceText, billingServiceId });

        public Task<ApiResult<IdResponse>> CreateLabOrderAsync(Guid encounterId, IReadOnlyList<Guid> testIds) =>
            _client.PostAsync<IdResponse>("lab-orders", new { encounterId, testIds });

        public Task<ApiResult<LabOrderDetailDto>> GetLabOrderAsync(Guid orderId) =>
            _client.GetAsync<LabOrderDetailDto>($"lab-orders/{orderId}");

        public Task<ApiResult<object>> CollectLabSampleAsync(Guid orderId, Guid itemId, string sampleIdentifier) =>
            _client.PostAsync<object>($"lab-orders/{orderId}/items/{itemId}/collect", new { sampleIdentifier });

        public Task<ApiResult<object>> StartLabProcessingAsync(Guid orderId) =>
            _client.PostAsync<object>($"lab-orders/{orderId}/process");

        public Task<ApiResult<object>> EnterLabResultAsync(Guid orderId, Guid itemId, string value) =>
            _client.PostAsync<object>($"lab-orders/{orderId}/items/{itemId}/result", new { value });

        public Task<ApiResult<object>> VerifyLabResultAsync(Guid orderId, Guid itemId) =>
            _client.PostAsync<object>($"lab-orders/{orderId}/items/{itemId}/verify");

        public Task<ApiResult<object>> CompleteLabOrderAsync(Guid orderId) =>
            _client.PostAsync<object>($"lab-orders/{orderId}/complete");

        public Task<ApiResult<VersionResponse>> AmendLabResultAsync(Guid orderId, Guid itemId, string value, string reason) =>
            _client.PostAsync<VersionResponse>($"lab-orders/{orderId}/items/{itemId}/amend", new { value, reason });

        public Task<ApiResult<List<LabAmendmentDto>>> GetLabAmendmentsAsync(Guid orderId, Guid itemId) =>
            _client.GetAsync<List<LabAmendmentDto>>($"lab-orders/{orderId}/items/{itemId}/amendments");

        // Radiology
        public Task<ApiResult<List<ImagingServiceDto>>> GetImagingServicesAsync() =>
            _client.GetAsync<List<ImagingServiceDto>>("imaging-services");

        public Task<ApiResult<IdResponse>> CreateImagingServiceAsync(string code, string name, string category, Guid? billingServiceId) =>
            _client.PostAsync<IdResponse>("imaging-services", new { code, name, category, billingServiceId });

        public Task<ApiResult<IdResponse>> CreateImagingOrderAsync(Guid encounterId, IReadOnlyList<Guid> serviceIds) =>
            _client.PostAsync<IdResponse>("imaging-orders", new { encounterId, serviceIds });

        public Task<ApiResult<ImagingOrderDetailDto>> GetImagingOrderAsync(Guid orderId) =>
            _client.GetAsync<ImagingOrderDetailDto>($"imaging-orders/{orderId}");

        public Task<ApiResult<object>> ScheduleImagingOrderAsync(Guid orderId, DateTimeOffset scheduledAt) =>
            _client.PostAsync<object>($"imaging-orders/{orderId}/schedule", new { scheduledAt });

        public Task<ApiResult<object>> StartImagingOrderAsync(Guid orderId) =>
            _client.PostAsync<object>($"imaging-orders/{orderId}/start");

        public Task<ApiResult<IdResponse>> EnterImagingReportAsync(Guid orderId, string findings, string conclusion) =>
            _client.PostAsync<IdResponse>($"imaging-orders/{orderId}/report", new { findings, conclusion });

        public Task<ApiResult<object>> VerifyImagingReportAsync(Guid orderId) =>
            _client.PostAsync<object>($"imaging-orders/{orderId}/verify");

        public Task<ApiResult<object>> CompleteImagingOrderAsync(Guid orderId) =>
            _client.PostAsync<object>($"imaging-orders/{orderId}/complete");

        public Task<ApiResult<VersionResponse>> AmendImagingReportAsync(Guid orderId, string findings, string conclusion, string reason) =>
            _client.PostAsync<VersionResponse>($"imaging-orders/{orderId}/amend", new { findings, conclusion, reason });

        public Task<ApiResult<List<ImagingAmendmentDto>>> GetImagingAmendmentsAsync(Guid orderId) =>
            _client.GetAsync<List<ImagingAmendmentDto>>($"imaging-orders/{orderId}/amendments");

        public Task<ApiResult<IdResponse>> UploadImagingAttachmentAsync(Guid orderId, string fileName, string contentType, string base64Content) =>
            _client.PostAsync<IdResponse>($"imaging-orders/{orderId}/attachments", new { fileName, contentType, base64Content });

        public Task<ApiResult<FileDownloadResult>> DownloadImagingAttachmentAsync(Guid orderId, Guid attachmentId) =>
            _client.DownloadFileAsync($"imaging-orders/{orderId}/attachments/{attachmentId}");
    }
}
