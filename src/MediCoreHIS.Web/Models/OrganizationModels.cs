using System;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class DepartmentDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
    }

    public sealed class EmployeeDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("departmentId")]
        public Guid DepartmentId { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("userId")]
        public Guid? UserId { get; set; }

        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
    }

    public sealed class DoctorDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("employeeId")]
        public Guid EmployeeId { get; set; }

        [JsonProperty("licenseNumber")]
        public string LicenseNumber { get; set; }

        [JsonProperty("specialty")]
        public string Specialty { get; set; }
    }

    public sealed class ServiceDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
    }

    public sealed class PriceDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("effectiveFrom")]
        public DateTimeOffset EffectiveFrom { get; set; }

        [JsonProperty("effectiveTo")]
        public DateTimeOffset? EffectiveTo { get; set; }
    }
}
