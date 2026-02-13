using DocumentProcessingService_Application.Exceptions;
using DocumentProcessingService_Application.Interface;
using DocumentProcessingService_Application.Mappings;
using DocumentProcessingService_Dto;
using DocumentProcessingService_Infra.Persistence;
using Microsoft.Extensions.Logging;

namespace DocumentProcessingService_Application.Service
{
    public sealed class PdfProcessingHandler : IPdfProcessingHandler
    {
        private readonly IExtractedResultRepository _extractedResultRepository; 
        private readonly IPdfLoader _pdfLoader;
        private readonly IExternalApiClient _apiClient;
        private readonly IProcessingResultRepository _repository;
        private readonly ILogger<PdfProcessingHandler> _logger;

        private const int MaxRetries = 5;

        public PdfProcessingHandler(
            IPdfLoader pdfLoader,
            IExternalApiClient apiClient,
            IProcessingResultRepository repository,
            IExtractedResultRepository extractedResultRepository,
            ILogger<PdfProcessingHandler> logger)
        {
            _extractedResultRepository = extractedResultRepository;
            _pdfLoader = pdfLoader;
            _apiClient = apiClient;
            _repository = repository;
            _logger = logger;
        }

        public async Task HandleAsync(PdfReadyMessage message, CancellationToken ct)
        {
            // 1️⃣ Idempotency
            if (await _repository.ExistsAsync(message.GmailMessageId, ct))
            {
                _logger.LogInformation("Document already processed. Skipping.");
                return;
            }

            // 2️⃣ Create pending record
            await _repository.CreatePendingAsync(message, ct);
            _logger.LogInformation("Document processing started.");

            try
            {
                // 3️⃣ Load PDF
                using var pdfStream = await _pdfLoader.LoadAsync(message.PdfLocation, ct);

                // 4️⃣ Call external API (includes parsing inline)
                var ocrDto = await _apiClient.ProcessAsync(pdfStream, ct);

                // 5️⃣ Success
                var entity = ocrDto.ToEntity();

                // 6 Marked the completed in processResultRepository

                await _extractedResultRepository.SaveExtractionResultAsync(entity, ct);

                await _repository.MarkCompletedAsync(
                    message.GmailMessageId,
                    ct);
                _logger.LogInformation("Document processing completed successfully.");
            }
            catch (RetryableException)
            {
                await _repository.IncrementRetryAsync(
                    message.GmailMessageId,
                    ct);

                _logger.LogWarning("Retryable failure occurred. Will retry.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Permanent failure occurred.");
                await _repository.MarkFailedAsync(
                    message.GmailMessageId,
                    ct);

                throw new PermanentException("500","Document processing failed permanently.");
            }
        }
    }
}
