using DocumentProcessingService_Domain.Entities;
using DocumentProcessingService_Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Persistence
{
    public interface IProcessingResultRepository
    {
        Task<PdfProcessingResult?> GetAsync(
            string gmailMessageId,
            CancellationToken ct);
        Task<bool> ExistsAsync(string gmailMessageId, CancellationToken ct);
        Task CreatePendingAsync(PdfReadyMessage message, CancellationToken ct);
        Task IncrementRetryAsync(string gmailMessageId, CancellationToken ct);
        Task MarkCompletedAsync(string gmailMessageId, CancellationToken ct);
        Task MarkFailedAsync(string gmailMessageId, CancellationToken ct);
    }
}
