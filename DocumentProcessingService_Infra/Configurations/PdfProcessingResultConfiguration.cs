using DocumentProcessingService_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Configurations
{
    public sealed class PdfProcessingResultConfiguration
    : IEntityTypeConfiguration<PdfProcessingResult>
    {
        public void Configure(EntityTypeBuilder<PdfProcessingResult> entity)
        {
            entity.ToTable("pdf_processing_results");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Status)
                  .HasConversion<short>();

            entity.Property(x => x.CreatedUtc).IsRequired();
            entity.Property(x => x.UpdatedUtc).IsRequired();
        }
    }

}
