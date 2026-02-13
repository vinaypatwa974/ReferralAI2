using DocumentProcessingService_Domain_.Entities.cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Persistence
{
    public interface IExtractedResultRepository
    {
        
        Task SaveExtractionResultAsync(ExtractionResult result, CancellationToken ct);
    }
}
