using DocumentProcessingService_Domain_.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Domain_.Entities.cs
{
    public class ExtractionResult
    {
        [Key]
        public Guid Id { get; set; }

        public bool PreprocessingApplied { get; set; }
        public bool PreprocessingFailed { get; set; }
        public string? PreprocessingError { get; set; }

        public ReferralAIStatus ReferralAIStatus { get; set; }

        // Navigation Property (1:1)
        public virtual ExtractedData? ExtractedData { get; set; }
    }

    // Table: ExtractedDatas
    public class ExtractedData
    {
        [Key, ForeignKey("ExtractionResult")]
        public Guid Id { get; set; }

        // Navigation Properties
        public virtual PatientInfo? PatientInfo { get; set; }
        public virtual ReferringDoctorInfo? ReferringDoctorInfo { get; set; }
        public virtual SpecialInstructions? SpecialInstructions { get; set; }
        public virtual AuditLog? AuditLog { get; set; }
        public virtual Metadata? Metadata { get; set; }

        // 1:Many Relationship
        public virtual ICollection<Modality> Modalities { get; set; } = new List<Modality>();

        // Link back to Parent
        public virtual ExtractionResult ExtractionResult { get; set; } = null!;
    }

    // Table: PatientInfos
    public class PatientInfo
    {
        [Key, ForeignKey("ExtractedData")]
        public Guid Id { get; set; }

        public string? Name { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? HealthCardNumber { get; set; }
        public string? Address { get; set; }
        public string? PhoneHome { get; set; }
        public string? PhoneMobile { get; set; }

        public virtual ExtractedData ExtractedData { get; set; } = null!;
    }

    // Table: ReferringDoctorInfos
    public class ReferringDoctorInfo
    {
        [Key, ForeignKey("ExtractedData")]
        public Guid Id { get; set; }

        public string? Name { get; set; }
        public string? BillingCpsoNumber { get; set; }
        public string? ClinicName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }

        public virtual ExtractedData ExtractedData { get; set; } = null!;
    }

    // Table: Modalities
    public class Modality
    {
        [Key]
        public Guid Id { get; set; }

        // This holds the key from JSON (e.g., "modality_1") if needed, or just the Type
        public string? ModalityKey { get; set; }
        public string? Type { get; set; } // e.g. "ULTRASOUND"

        // Foreign Key
        public Guid ExtractedDataId { get; set; }
        public virtual ExtractedData ExtractedData { get; set; } = null!;

        public virtual ICollection<Scan> Scans { get; set; } = new List<Scan>();
    }

    // Table: Scans
    public class Scan
    {
        [Key]
        public Guid Id { get; set; }

        public string? ScanLabel { get; set; }
        public string? VisualEvidence { get; set; }

        // Foreign Key
        public Guid ModalityId { get; set; }
        public virtual Modality Modality { get; set; } = null!;
    }

    // Table: SpecialInstructions
    public class SpecialInstructions
    {
        [Key, ForeignKey("ExtractedData")]
        public Guid Id { get; set; }

        public string? ClinicalNotes { get; set; }

        // EF Core 8+ supports primitive collections (Postgres/SQLServer)
        // If using older EF, this needs a conversion to JSON string
        public List<string> PatientInstructions { get; set; } = new();

        public virtual ExtractedData ExtractedData { get; set; } = null!;
    }

    // Table: AuditLogs
    public class AuditLog
    {
        [Key, ForeignKey("ExtractedData")]
        public Guid Id { get; set; }

        public string? ZeroTrustCheck { get; set; }
        public List<string> RejectedScans { get; set; } = new();

        public virtual ExtractedData ExtractedData { get; set; } = null!;
    }

    // Table: Metadata
    public class Metadata
    {
        [Key, ForeignKey("ExtractedData")]
        public Guid Id { get; set; }

        public DateTime? ExtractionDate { get; set; }
        public string? DocumentType { get; set; }

        public virtual ExtractedData ExtractedData { get; set; } = null!;
    }
}
