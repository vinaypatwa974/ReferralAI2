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
    public class ModalityConfiguration : IEntityTypeConfiguration<Modality>
    {
        public void Configure(EntityTypeBuilder<Modality> builder)
        {
            builder.ToTable("Modalities");
            builder.HasKey(e => e.Id);

            // 1:Many with Scans
            builder.HasMany(m => m.Scans)
                   .WithOne(s => s.Modality)
                   .HasForeignKey(s => s.ModalityId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
