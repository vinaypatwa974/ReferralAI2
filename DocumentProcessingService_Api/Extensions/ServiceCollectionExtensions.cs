using DocumentProcessingService_Api.Service;
using DocumentProcessingService_Application.Interface;
using DocumentProcessingService_Application.Service;
using DocumentProcessingService_Infra.Data;
using DocumentProcessingService_Infra.Persistence;
using DocumentProcessingService_Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

namespace DocumentProcessingService_Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // --- Database Context ---
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
            });
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


            // --- RabbitMQ Configuration ---
            services.AddSingleton<IConnectionFactory>(sp =>
            {
                return new ConnectionFactory
                {
                    HostName = configuration["RabbitMq:HostName"] ?? "localhost",
                    Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                    UserName = configuration["RabbitMQ:UserName"] ?? "guest",
                    Password = configuration["RabbitMQ:Password"] ?? "guest",
                    VirtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/"
                };
            });

            // Fix for IExternalApiClient: It needs HttpClient
            var ocrConfig = configuration.GetSection("ExternalServices:OcrApi");
            string ocrBaseUrl = ocrConfig["BaseUrl"] ?? throw new Exception("OCR Base URL is missing!");
            services.AddHttpClient<IExternalApiClient, ExternalApiClient>(client =>
            {
                // Now, your client only needs to ask for "/process" (relative path).
                client.BaseAddress = new Uri(ocrBaseUrl);

                // Set a base address if you have one, or generic settings
                client.Timeout = TimeSpan.FromSeconds(30);
            });

           


            // --- Repositories ---
            services.AddScoped<IProcessingResultRepository, ProcessingResultRepository>();
            services.AddScoped<IExtractedResultRepository, ExtractedResultRepository>();

            // --- File Storage (Technically Infra) ---
            services.AddScoped<IPdfLoader, FileSystemPdfLoader>();

            return services;
        }

        // 2. REGISTER APPLICATION (Business Logic, Background Workers)
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            // --- Configuration ---

            // --- Business Logic Services ---
            services.AddScoped<IPdfProcessingHandler, PdfProcessingHandler>();

            // --- Background Workers ---
            services.AddHostedService<RabbitMqConsumerService>();

            return services;
        }
    }
}
