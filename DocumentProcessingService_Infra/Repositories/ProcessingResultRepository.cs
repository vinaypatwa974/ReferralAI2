using DocumentProcessingService_Domain.Entities;
using DocumentProcessingService_Domain.Enums;
using DocumentProcessingService_Dto;
using DocumentProcessingService_Infra.Data;
using DocumentProcessingService_Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Repositories
{
    public sealed class ProcessingResultRepository : IProcessingResultRepository
    {
        private readonly AppDbContext _db;

        public ProcessingResultRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> ExistsAsync(
            string gmailMessageId,
            CancellationToken ct)
        {
            return await _db.PdfProcessingResults
                .AnyAsync(x =>
                    x.GmailMessageId == gmailMessageId &&
                    x.Status == PdfProcessingStatus.Completed,
                    ct);
        }

        public async Task<PdfProcessingResult?> GetAsync(
            string gmailMessageId,
            CancellationToken ct)
        {
            return await _db.PdfProcessingResults
                .SingleOrDefaultAsync(x =>
                    x.GmailMessageId == gmailMessageId,
                    ct);
        }

        public async Task CreatePendingAsync(
            PdfReadyMessage message,
            CancellationToken ct)
        {
            var entity = new PdfProcessingResult
            {
                GmailMessageId = message.GmailMessageId,
                CorrelationId = message.CorrelationId,
                PdfLocation = message.PdfLocation,
                Status = PdfProcessingStatus.Pending,
                RetryCount = 0,
                CreatedUtc = DateTime.UtcNow,
                UpdatedUtc = DateTime.UtcNow
            };

            _db.PdfProcessingResults.Add(entity);

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // Unique constraint hit → another worker already inserted
                // Safe to ignore (idempotency)
            }
        }

        public async Task IncrementRetryAsync(
            string gmailMessageId,
            CancellationToken ct)
        {
            var entity = await _db.PdfProcessingResults
                .SingleAsync(x =>
                    x.GmailMessageId == gmailMessageId,
                    ct);

            entity.RetryCount++;
            entity.UpdatedUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
        }

        public async Task MarkCompletedAsync(
            string gmailMessageId,
            CancellationToken ct)
        {
            var entity = await _db.PdfProcessingResults
                .SingleAsync(x =>
                    x.GmailMessageId == gmailMessageId,
                    ct);

            entity.Status = PdfProcessingStatus.Completed;
            entity.CompletedUtc = DateTime.UtcNow;
            entity.UpdatedUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
        }

        public async Task MarkFailedAsync(
            string gmailMessageId,
            CancellationToken ct)
        {
            var entity = await _db.PdfProcessingResults
                .SingleAsync(x =>
                    x.GmailMessageId == gmailMessageId,
                    ct);

            entity.Status = PdfProcessingStatus.Failed;
            entity.UpdatedUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
        }
    }
}
