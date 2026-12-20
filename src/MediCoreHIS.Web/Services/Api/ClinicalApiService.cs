using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class ClinicalApiService
    {
        private readonly ApiClient _client = new ApiClient();

        public Task<ApiResult<List<VitalSignDto>>> GetVitalSignsAsync(Guid encounterId) =>
            _client.GetAsync<List<VitalSignDto>>($"encounters/{encounterId}/vital-signs");

        public Task<ApiResult<IdResponse>> RecordVitalsAsync(Guid encounterId, int? systolicMmHg, int? diastolicMmHg, int? heartRatePerMinute, decimal? temperatureCelsius, int? oxygenSaturationPercent) =>
            _client.PostAsync<IdResponse>($"encounters/{encounterId}/vital-signs", new
            {
                systolicMmHg,
                diastolicMmHg,
                heartRatePerMinute,
                temperatureCelsius,
                oxygenSaturationPercent
            });

        public Task<ApiResult<List<AllergyDto>>> GetAllergiesAsync(Guid encounterId) =>
            _client.GetAsync<List<AllergyDto>>($"encounters/{encounterId}/allergies");

        public Task<ApiResult<IdResponse>> RecordAllergyAsync(Guid encounterId, string substance, string reaction, string severity) =>
            _client.PostAsync<IdResponse>($"encounters/{encounterId}/allergies", new { substance, reaction, severity });

        public Task<ApiResult<List<DiagnosisDto>>> GetDiagnosesAsync(Guid encounterId) =>
            _client.GetAsync<List<DiagnosisDto>>($"encounters/{encounterId}/diagnoses");

        public Task<ApiResult<IdResponse>> AddDiagnosisAsync(Guid encounterId, string icd10Code, string note) =>
            _client.PostAsync<IdResponse>($"encounters/{encounterId}/diagnoses", new { icd10Code, note });

        public Task<ApiResult<List<Icd10CodeDto>>> SearchIcd10Async(string search = null)
        {
            var url = "icd10-codes";
            if (!string.IsNullOrWhiteSpace(search)) url += "?search=" + HttpUtility.UrlEncode(search.Trim());
            return _client.GetAsync<List<Icd10CodeDto>>(url);
        }

        public Task<ApiResult<MedicalRecordDto>> GetEncounterRecordAsync(Guid encounterId) =>
            _client.GetAsync<MedicalRecordDto>($"encounters/{encounterId}/medical-records");

        public Task<ApiResult<IdResponse>> CreateRecordAsync(Guid encounterId, string symptoms, string history, string examination, string treatmentNotes) =>
            _client.PostAsync<IdResponse>($"encounters/{encounterId}/medical-records", new { symptoms, history, examination, treatmentNotes });

        public Task<ApiResult<MedicalRecordDto>> GetRecordAsync(Guid recordId) =>
            _client.GetAsync<MedicalRecordDto>($"medical-records/{recordId}");

        public Task<ApiResult<object>> UpdateRecordAsync(Guid recordId, string symptoms, string history, string examination, string treatmentNotes) =>
            _client.PutAsync<object>($"medical-records/{recordId}", new { symptoms, history, examination, treatmentNotes });

        public Task<ApiResult<object>> SignRecordAsync(Guid recordId) =>
            _client.PostAsync<object>($"medical-records/{recordId}/sign");

        public Task<ApiResult<VersionResponse>> AmendRecordAsync(Guid recordId, string reason, string symptoms, string history, string examination, string treatmentNotes) =>
            _client.PostAsync<VersionResponse>($"medical-records/{recordId}/amend", new { reason, symptoms, history, examination, treatmentNotes });

        public Task<ApiResult<List<MedicalRecordVersionDto>>> GetRecordVersionsAsync(Guid recordId) =>
            _client.GetAsync<List<MedicalRecordVersionDto>>($"medical-records/{recordId}/versions");
    }
}
