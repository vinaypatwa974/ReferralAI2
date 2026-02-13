using DocumentProcessingService_Dto;
using DocumentProcessingService_Infra.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Repositories
{
    public sealed class ExternalApiClient : IExternalApiClient
    {
        private readonly HttpClient _httpClient;

        public ExternalApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResultDto> ProcessAsync(Stream pdf, CancellationToken ct)
        {
            if (pdf == null || !pdf.CanRead)
                throw new ArgumentException("PDF stream is not readable.");

            using var content = new MultipartFormDataContent();

            var fileContent = new StreamContent(pdf);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

            content.Add(fileContent, "file", "document.pdf");

            using var response = await _httpClient.PostAsync(
                "/process-referral/",
                content,
                ct);

            // 4xx and 5xx are handled differently by caller,
            // but here we only expose the truth
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"External API returned {(int)response.StatusCode}",
                    null,
                    response.StatusCode);
            }

            // Read response body (JSON expected)
            var json = await response.Content.ReadAsStringAsync(ct);

            if (string.IsNullOrWhiteSpace(json))
                throw new JsonException("External API returned empty response.");

            // Parse immediately (inline parsing, no storage)
            try
            {
                // Deserialize directly to your DTO
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<ApiResultDto>(json, options);

                return result ?? throw new JsonException("Failed to deserialize OCR result.");
            }
            catch (JsonException)
            {
                // Bubble up — handler decides retry vs permanent
                throw;
            }
        }
    }
}
