using System;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class VitalSignDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("recordedAt")]
        public DateTimeOffset RecordedAt { get; set; }

        [JsonProperty("recordedBy")]
        public Guid RecordedBy { get; set; }

        [JsonProperty("systolicMmHg")]
        public int? SystolicMmHg { get; set; }

        [JsonProperty("diastolicMmHg")]
        public int? DiastolicMmHg { get; set; }

        [JsonProperty("heartRatePerMinute")]
        public int? HeartRatePerMinute { get; set; }

        [JsonProperty("temperatureCelsius")]
        public decimal? TemperatureCelsius { get; set; }

        [JsonProperty("oxygenSaturationPercent")]
        public int? OxygenSaturationPercent { get; set; }
    }

    public sealed class AllergyDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("substance")]
        public string Substance { get; set; }

        [JsonProperty("reaction")]
        public string Reaction { get; set; }

        [JsonProperty("severity")]
        public string Severity { get; set; }

        [JsonProperty("recordedAt")]
        public DateTimeOffset RecordedAt { get; set; }

        [JsonProperty("encounterId")]
        public Guid EncounterId { get; set; }
    }

    public sealed class DiagnosisDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("icd10Code")]
        public string Icd10Code { get; set; }

        [JsonProperty("note")]
        public string Note { get; set; }

        [JsonProperty("recordedAt")]
        public DateTimeOffset RecordedAt { get; set; }
    }

    public sealed class Icd10CodeDto
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public sealed class MedicalRecordDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("encounterId")]
        public Guid EncounterId { get; set; }

        [JsonProperty("authorId")]
        public Guid AuthorId { get; set; }

        [JsonProperty("symptoms")]
        public string Symptoms { get; set; }

        [JsonProperty("history")]
        public string History { get; set; }

        [JsonProperty("examination")]
        public string Examination { get; set; }

        [JsonProperty("treatmentNotes")]
        public string TreatmentNotes { get; set; }

        [JsonProperty("signedAt")]
        public DateTimeOffset? SignedAt { get; set; }

        public bool IsSigned => SignedAt.HasValue;
    }

    public sealed class MedicalRecordVersionDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("versionNumber")]
        public int VersionNumber { get; set; }

        [JsonProperty("authorId")]
        public Guid AuthorId { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("symptoms")]
        public string Symptoms { get; set; }

        [JsonProperty("history")]
        public string History { get; set; }

        [JsonProperty("examination")]
        public string Examination { get; set; }

        [JsonProperty("treatmentNotes")]
        public string TreatmentNotes { get; set; }

        [JsonProperty("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }
    }
}
