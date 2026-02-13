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
    public class PatientInfoConfiguration : IEntityTypeConfiguration<PatientInfo>
    {
        public void Configure(EntityTypeBuilder<PatientInfo> builder)
        {
            builder.ToTable("PatientInfos");
            builder.HasKey(e => e.Id);

            // Optional: Add max lengths for DB optimization
            builder.Property(e => e.Name).HasMaxLength(200);
            builder.Property(e => e.HealthCardNumber).HasMaxLength(50);
        }
    }
}
