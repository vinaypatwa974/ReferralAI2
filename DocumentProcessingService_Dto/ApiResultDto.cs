using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DocumentProcessingService_Dto
{
    public class ApiResultDto
    {
        [JsonPropertyName("extracted_data")]
        public ExtractedDataDto ExtractedData { get; set; }

        [JsonPropertyName("preprocessing_applied")]
        public bool PreprocessingApplied { get; set; }

        [JsonPropertyName("preprocessing_failed")]
        public bool PreprocessingFailed { get; set; }

        [JsonPropertyName("preprocessing_error")]
        public string? PreprocessingError { get; set; }
    }

    public class ExtractedDataDto
    {
        [JsonPropertyName("patient_info")]
        public PatientInfoDto PatientInfo { get; set; }

        [JsonPropertyName("referring_doctor_info")]
        public DoctorInfoDto ReferringDoctorInfo { get; set; }

        // ⚠️ CRITICAL: The JSON has dynamic keys ("modality_1", "modality_2")
        // We use Dictionary to capture them all.
        [JsonPropertyName("modalities")]
        public Dictionary<string, ModalityDto> Modalities { get; set; }

        [JsonPropertyName("special_instructions")]
        public SpecialInstructionsDto SpecialInstructions { get; set; }

        [JsonPropertyName("audit_log")]
        public AuditLogDto AuditLog { get; set; }

        [JsonPropertyName("metadata")]
        public MetadataDto Metadata { get; set; }
    }

    public class PatientInfoDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("date_of_birth")]
        public string? DateOfBirth { get; set; } // JSON might send null or string

        [JsonPropertyName("health_card_number")]
        public string? HealthCardNumber { get; set; }

        [JsonPropertyName("address")]
        public string? Address { get; set; }

        [JsonPropertyName("phone_mobile")]
        public string? PhoneMobile { get; set; }
    }

    public class DoctorInfoDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("billing_cpso_number")]
        public string BillingCpsoNumber { get; set; }

        [JsonPropertyName("clinic_name")]
        public string ClinicName { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }
    }

    public class ModalityDto
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("scans")]
        public List<ScanDto> Scans { get; set; }
    }

    public class ScanDto
    {
        [JsonPropertyName("scan_label")]
        public string ScanLabel { get; set; }

        [JsonPropertyName("visual_evidence")]
        public string VisualEvidence { get; set; }
    }

    public class SpecialInstructionsDto
    {
        [JsonPropertyName("clinical_notes")]
        public string? ClinicalNotes { get; set; }

        [JsonPropertyName("patient_instructions")]
        public List<string> PatientInstructions { get; set; }
    }

    public class AuditLogDto
    {
        [JsonPropertyName("zero_trust_check")]
        public string ZeroTrustCheck { get; set; }

        [JsonPropertyName("rejected_scans")]
        public List<string> RejectedScans { get; set; }
    }

    public class MetadataDto
    {
        [JsonPropertyName("extraction_date")]
        public string ExtractionDate { get; set; }

        [JsonPropertyName("document_type")]
        public string DocumentType { get; set; }
    }
}
