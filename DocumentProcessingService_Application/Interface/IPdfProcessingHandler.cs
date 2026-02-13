using DocumentProcessingService_Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Application.Interface
{
    public interface IPdfProcessingHandler 
    {
        Task HandleAsync(PdfReadyMessage message, CancellationToken ct);
    }
}

