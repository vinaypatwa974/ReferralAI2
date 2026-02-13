using DocumentProcessingService_Infra.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Repositories
{
    public sealed class FileSystemPdfLoader : IPdfLoader
    {
        public async Task<Stream> LoadAsync(string location, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(location))
                throw new ArgumentException("PDF location is empty.");

            // File does not exist → deterministic failure
            if (!File.Exists(location))
                throw new FileNotFoundException("PDF file not found.", location);

            // Open stream in async-friendly mode
            var stream = new FileStream(
                location,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            // Optional sanity check (cheap)
            if (stream.Length == 0)
            {
                stream.Dispose();
                throw new InvalidDataException("PDF file is empty.");
            }

            return stream;
        }
    }
}
