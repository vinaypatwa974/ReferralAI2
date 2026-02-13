using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Dto
{
    public sealed class PdfReadyMessage
    {
        public Guid CorrelationId { get; init; }

        public string GmailMessageId { get; init; } = default!;
        public string AttachmentId { get; init; } = default!;

        public string PdfLocation { get; init; } = default!;
    }
}
