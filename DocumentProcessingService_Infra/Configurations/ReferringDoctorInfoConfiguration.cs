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
    public class ReferringDoctorInfoConfiguration : IEntityTypeConfiguration<ReferringDoctorInfo>
    {
        public void Configure(EntityTypeBuilder<ReferringDoctorInfo> builder)
        {
            builder.ToTable("DoctorInfos");
            builder.HasKey(e => e.Id);
        }
    }
}
