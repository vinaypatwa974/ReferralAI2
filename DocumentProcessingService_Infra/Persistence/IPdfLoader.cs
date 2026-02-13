using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Persistence
{
    public interface IPdfLoader
    {
        Task<Stream> LoadAsync(string location, CancellationToken ct);
    }
}
