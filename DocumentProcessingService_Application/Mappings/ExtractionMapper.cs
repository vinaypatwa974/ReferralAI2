using DocumentProcessingService_Domain_.Entities.cs;
using DocumentProcessingService_Dto;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DocumentProcessingService_Application.Mappings
{
    public static class ExtractionMapper
    {
        public static ExtractionResult ToEntity(this ApiResultDto dto)
        {
            // We generate one ID to share across the 1:1 relationship 
            // between ExtractionResult and ExtractedData
            var rootId = Guid.NewGuid();

            return new ExtractionResult
            {
                Id = rootId,
                PreprocessingApplied = dto.PreprocessingApplied,
                PreprocessingFailed = dto.PreprocessingFailed,
                PreprocessingError = dto.PreprocessingError,

                ExtractedData = new ExtractedData
                {
                    Id = rootId, // Shared ID with parent for 1:1 mapping

                    PatientInfo = new PatientInfo
                    {
                        Id = rootId, // Shared ID
                        Name = dto.ExtractedData.PatientInfo.Name,
                        Address = dto.ExtractedData.PatientInfo.Address,
                        PhoneMobile = dto.ExtractedData.PatientInfo.PhoneMobile,
                        HealthCardNumber = dto.ExtractedData.PatientInfo.HealthCardNumber,
                        DateOfBirth = TryParseDate(dto.ExtractedData.PatientInfo.DateOfBirth)
                    },

                    ReferringDoctorInfo = new ReferringDoctorInfo
                    {
                        Id = rootId, // Shared ID
                        Name = dto.ExtractedData.ReferringDoctorInfo.Name,
                        BillingCpsoNumber = dto.ExtractedData.ReferringDoctorInfo.BillingCpsoNumber,
                        ClinicName = dto.ExtractedData.ReferringDoctorInfo.ClinicName,
                        Phone = dto.ExtractedData.ReferringDoctorInfo.Phone
                    },

                    // Handle the Dictionary -> List conversion for Modalities
                    Modalities = dto.ExtractedData.Modalities.Select(kvp => new Modality
                    {
                        Id = Guid.NewGuid(),
                        ModalityKey = kvp.Key,      // Captures "modality_1"
                        Type = kvp.Value.Type,      // Captures "ULTRASOUND"
                        ExtractedDataId = rootId,
                        Scans = kvp.Value.Scans.Select(s => new Scan
                        {
                            Id = Guid.NewGuid(),
                            ScanLabel = s.ScanLabel,
                            VisualEvidence = s.VisualEvidence
                        }).ToList()
                    }).ToList(),

                    SpecialInstructions = new SpecialInstructions
                    {
                        Id = rootId, // Shared ID
                        ClinicalNotes = dto.ExtractedData.SpecialInstructions.ClinicalNotes,
                        // Ensure we create a new list to avoid reference issues
                        PatientInstructions = dto.ExtractedData.SpecialInstructions.PatientInstructions?.ToList() ?? new List<string>()
                    },

                    AuditLog = new AuditLog
                    {
                        Id = rootId, // Shared ID
                        ZeroTrustCheck = dto.ExtractedData.AuditLog.ZeroTrustCheck,
                        RejectedScans = dto.ExtractedData.AuditLog.RejectedScans?.ToList() ?? new List<string>()
                    },

                    Metadata = new Metadata
                    {
                        Id = rootId, // Shared ID
                        DocumentType = dto.ExtractedData.Metadata.DocumentType,
                        ExtractionDate = TryParseDate(dto.ExtractedData.Metadata.ExtractionDate) ?? DateTime.UtcNow
                    }
                }
            };
        }

        private static DateTime? TryParseDate(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return null;
            return DateTime.TryParse(dateStr, out var result) ? result : null;
        }
    }
}