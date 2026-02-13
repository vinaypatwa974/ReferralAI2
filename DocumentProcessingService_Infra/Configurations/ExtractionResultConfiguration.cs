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
    public class ExtractionResultConfiguration : IEntityTypeConfiguration<ExtractionResult>
    {
        public void Configure(EntityTypeBuilder<ExtractionResult> builder)
        {
            builder.ToTable("ExtractionResults");

            builder.HasKey(e => e.Id);

            // 1:1 Relationship with ExtractedData
            // ExtractionResult is the Principal (Parent)
            builder.HasOne(e => e.ExtractedData)
                   .WithOne(d => d.ExtractionResult)
                   .HasForeignKey<ExtractedData>(d => d.Id) // Id is both PK and FK
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
