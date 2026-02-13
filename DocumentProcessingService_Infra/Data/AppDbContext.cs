using DocumentProcessingService_Domain.Entities;
using DocumentProcessingService_Domain_.Entities.cs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DocumentProcessingService_Infra.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
    public DbSet<PdfProcessingResult> PdfProcessingResults => Set<PdfProcessingResult>();
    public DbSet<ExtractionResult> ExtractionResults { get; set; }
    public DbSet<ExtractedData> ExtractedDatas { get; set; }
    public DbSet<PatientInfo> PatientInfos { get; set; }
    public DbSet<ReferringDoctorInfo> DoctorInfos { get; set; }
    public DbSet<Modality> Modalities { get; set; }
    public DbSet<Scan> Scans { get; set; }
    public DbSet<SpecialInstructions> SpecialInstructions { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Metadata> Metadatas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
