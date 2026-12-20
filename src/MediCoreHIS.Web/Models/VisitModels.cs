using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class PatientDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }

        [JsonProperty("sex")]
        public string Sex { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("isArchived")]
        public bool IsArchived { get; set; }
    }

    public sealed class ContactDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("relationship")]
        public string Relationship { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }
    }

    public sealed class InsuranceDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("provider")]
        public string Provider { get; set; }

        [JsonProperty("policyNumber")]
        public string PolicyNumber { get; set; }

        [JsonProperty("expiresOn")]
        public string ExpiresOn { get; set; }
    }

    public sealed class PatientDetailDto
    {
        [JsonProperty("patient")]
        public PatientDto Patient { get; set; }

        [JsonProperty("emergencyContacts")]
        public List<ContactDto> EmergencyContacts { get; set; } = new List<ContactDto>();

        [JsonProperty("insurance")]
        public List<InsuranceDto> Insurance { get; set; } = new List<InsuranceDto>();
    }

    public sealed class AppointmentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("patientId")]
        public Guid PatientId { get; set; }

        [JsonProperty("departmentId")]
        public Guid DepartmentId { get; set; }

        [JsonProperty("doctorProfileId")]
        public Guid DoctorProfileId { get; set; }

        [JsonProperty("startsAt")]
        public DateTimeOffset StartsAt { get; set; }

        [JsonProperty("endsAt")]
        public DateTimeOffset EndsAt { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public sealed class EncounterDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("patientId")]
        public Guid PatientId { get; set; }

        [JsonProperty("departmentId")]
        public Guid DepartmentId { get; set; }

        [JsonProperty("doctorProfileId")]
        public Guid? DoctorProfileId { get; set; }

        [JsonProperty("appointmentId")]
        public Guid? AppointmentId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("queueNumber")]
        public int? QueueNumber { get; set; }
    }

    public sealed class QueueTicketDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("encounterId")]
        public Guid EncounterId { get; set; }

        [JsonProperty("number")]
        public int Number { get; set; }

        [JsonProperty("businessDate")]
        public string BusinessDate { get; set; }
    }
}
