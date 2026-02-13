using DocumentProcessingService_Domain_.Entities.cs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Configurations
{
    public class ExtractedDataConfiguration : IEntityTypeConfiguration<ExtractedData>
    {
        public void Configure(EntityTypeBuilder<ExtractedData> builder)
        {
            builder.ToTable("ExtractedDatas");

            builder.HasKey(e => e.Id);

            // 1:1 Relationships (ExtractedData is the Principal)
            builder.HasOne(e => e.PatientInfo)
                   .WithOne(p => p.ExtractedData)
                   .HasForeignKey<PatientInfo>(p => p.Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.ReferringDoctorInfo)
                   .WithOne(d => d.ExtractedData)
                   .HasForeignKey<ReferringDoctorInfo>(d => d.Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.SpecialInstructions)
                   .WithOne(s => s.ExtractedData)
                   .HasForeignKey<SpecialInstructions>(s => s.Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.AuditLog)
                   .WithOne(a => a.ExtractedData)
                   .HasForeignKey<AuditLog>(a => a.Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Metadata)
                   .WithOne(m => m.ExtractedData)
                   .HasForeignKey<Metadata>(m => m.Id)
                   .OnDelete(DeleteBehavior.Cascade);

            // 1:Many Relationship with Modalities
            builder.HasMany(e => e.Modalities)
                   .WithOne(m => m.ExtractedData)
                   .HasForeignKey(m => m.ExtractedDataId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
