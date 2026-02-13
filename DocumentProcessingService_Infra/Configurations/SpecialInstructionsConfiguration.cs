using DocumentProcessingService_Domain_.Entities.cs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Configurations
{
    public class SpecialInstructionsConfiguration : IEntityTypeConfiguration<SpecialInstructions>
    {
        public void Configure(EntityTypeBuilder<SpecialInstructions> builder)
        {
            builder.ToTable("SpecialInstructions");
            builder.HasKey(e => e.Id);

            // JSON Conversion for List<string>
            builder.Property(e => e.PatientInstructions)
                   .HasConversion(
                       v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                       v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                   );
        }
    }
}
