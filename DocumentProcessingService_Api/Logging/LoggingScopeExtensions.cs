using DocumentProcessingService_Dto;

namespace DocumentProcessingService_Api.Logging
{
    public static class LoggingScopeExtensions
    {
        public static IDisposable BeginMessageScope(
            this ILogger logger,
            PdfReadyMessage message)
        {
            return logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = message.CorrelationId,
                ["GmailMessageId"] = message.GmailMessageId,
                
            })!;
        }
    }
}
