using DocumentProcessingService_Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Persistence
{
    public interface IExternalApiClient
    {
        Task<ApiResultDto> ProcessAsync(Stream pdf, CancellationToken ct);
    }
}
