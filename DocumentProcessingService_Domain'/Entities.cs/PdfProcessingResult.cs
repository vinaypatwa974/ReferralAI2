using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentProcessingService_Domain.Enums;

namespace DocumentProcessingService_Domain.Entities
{
    public sealed class PdfProcessingResult
    {
        public long Id { get; set; }

        public string GmailMessageId { get; set; } = default!;
       // public string AttachmentId { get; set; } = default!;

        public Guid CorrelationId { get; set; }

        public string PdfLocation { get; set; } = default!;

        public PdfProcessingStatus Status { get; set; }
        public int RetryCount { get; set; }

        public DateTime CreatedUtc { get; set; }
        public DateTime UpdatedUtc { get; set; }
        public DateTime? CompletedUtc { get; set; }
    }

}
