using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class VisitApiService
    {
        private readonly ApiClient _client = new ApiClient();

        // Patients
        public Task<ApiResult<PagedResult<PatientDto>>> GetPatientsAsync(int page = 1, int size = 20, string search = null)
        {
            var url = $"patients?page={page}&size={size}";
            if (!string.IsNullOrWhiteSpace(search)) url += "&search=" + HttpUtility.UrlEncode(search.Trim());
            return _client.GetAsync<PagedResult<PatientDto>>(url);
        }

        public Task<ApiResult<List<PatientDto>>> GetDuplicateCandidatesAsync(string fullName, string dateOfBirth, string phone = null)
        {
            var url = $"patients/duplicate-candidates?fullName={HttpUtility.UrlEncode(fullName)}&dateOfBirth={HttpUtility.UrlEncode(dateOfBirth)}";
            if (!string.IsNullOrWhiteSpace(phone)) url += "&phone=" + HttpUtility.UrlEncode(phone.Trim());
            return _client.GetAsync<List<PatientDto>>(url);
        }

        public Task<ApiResult<PatientDetailDto>> GetPatientDetailAsync(Guid id) =>
            _client.GetAsync<PatientDetailDto>($"patients/{id}");

        public Task<ApiResult<PatientDto>> CreatePatientAsync(object payload) =>
            _client.PostAsync<PatientDto>("patients", payload);

        public Task<ApiResult<PatientDto>> UpdatePatientAsync(Guid id, object payload) =>
            _client.PutAsync<PatientDto>($"patients/{id}", payload);

        public Task<ApiResult<object>> ArchivePatientAsync(Guid id) =>
            _client.PostAsync<object>($"patients/{id}/archive");

        public Task<ApiResult<IdResponse>> AddContactAsync(Guid patientId, string name, string relationship, string phone) =>
            _client.PostAsync<IdResponse>($"patients/{patientId}/contacts", new { name, relationship, phone });

        public Task<ApiResult<IdResponse>> AddInsuranceAsync(Guid patientId, string provider, string policyNumber, string expiresOn) =>
            _client.PostAsync<IdResponse>($"patients/{patientId}/insurance", new { provider, policyNumber, expiresOn = string.IsNullOrWhiteSpace(expiresOn) ? null : expiresOn });

        public Task<ApiResult<PagedResult<EncounterDto>>> GetPatientEncountersAsync(Guid patientId, int page = 1, int size = 20) =>
            _client.GetAsync<PagedResult<EncounterDto>>($"patients/{patientId}/encounters?page={page}&size={size}");

        // Appointments
        public Task<ApiResult<PagedResult<AppointmentDto>>> GetAppointmentsAsync(int page = 1, int size = 20, string date = null)
        {
            var url = $"appointments?page={page}&size={size}";
            if (!string.IsNullOrWhiteSpace(date)) url += "&date=" + HttpUtility.UrlEncode(date);
            return _client.GetAsync<PagedResult<AppointmentDto>>(url);
        }

        public Task<ApiResult<AppointmentDto>> CreateAppointmentAsync(Guid patientId, Guid departmentId, Guid doctorProfileId, DateTimeOffset startsAt, DateTimeOffset endsAt) =>
            _client.PostAsync<AppointmentDto>("appointments", new { patientId, departmentId, doctorProfileId, startsAt, endsAt });

        public Task<ApiResult<AppointmentDto>> RescheduleAppointmentAsync(Guid id, DateTimeOffset startsAt, DateTimeOffset endsAt) =>
            _client.PostAsync<AppointmentDto>($"appointments/{id}/reschedule", new { startsAt, endsAt });

        public Task<ApiResult<EncounterDto>> CheckInAppointmentAsync(Guid id) =>
            _client.PostAsync<EncounterDto>($"appointments/{id}/check-in");

        public Task<ApiResult<AppointmentDto>> CancelAppointmentAsync(Guid id) =>
            _client.PostAsync<AppointmentDto>($"appointments/{id}/cancel");

        public Task<ApiResult<AppointmentDto>> MarkNoShowAsync(Guid id) =>
            _client.PostAsync<AppointmentDto>($"appointments/{id}/no-show");

        // Encounters & Queue
        public Task<ApiResult<PagedResult<EncounterDto>>> GetEncountersAsync(int page = 1, int size = 20) =>
            _client.GetAsync<PagedResult<EncounterDto>>($"encounters?page={page}&size={size}");

        public Task<ApiResult<EncounterDto>> GetEncounterAsync(Guid id) =>
            _client.GetAsync<EncounterDto>($"encounters/{id}");

        public Task<ApiResult<EncounterDto>> CreateWalkInEncounterAsync(Guid patientId, Guid departmentId, Guid? doctorProfileId) =>
            _client.PostAsync<EncounterDto>("encounters", new { patientId, departmentId, doctorProfileId });

        public Task<ApiResult<EncounterDto>> StartEncounterAsync(Guid id) =>
            _client.PostAsync<EncounterDto>($"encounters/{id}/start");

        public Task<ApiResult<EncounterDto>> ReadyForDischargeAsync(Guid id) =>
            _client.PostAsync<EncounterDto>($"encounters/{id}/ready-for-discharge");

        public Task<ApiResult<EncounterDto>> CompleteEncounterAsync(Guid id) =>
            _client.PostAsync<EncounterDto>($"encounters/{id}/complete");

        public Task<ApiResult<EncounterDto>> CancelEncounterAsync(Guid id) =>
            _client.PostAsync<EncounterDto>($"encounters/{id}/cancel");

        public Task<ApiResult<List<QueueTicketDto>>> GetQueuesAsync(Guid departmentId, string date = null)
        {
            var url = $"queues?departmentId={departmentId}";
            if (!string.IsNullOrWhiteSpace(date)) url += "&date=" + HttpUtility.UrlEncode(date);
            return _client.GetAsync<List<QueueTicketDto>>(url);
        }
    }
}
