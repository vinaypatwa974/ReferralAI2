using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DocumentProcessingService_Api.Extensions
{
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddAppHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Get Connection Strings
            var pgConnectionString = configuration.GetConnectionString("DefaultConnection");

            // Construct RabbitMQ connection string from your section (or use a full string if you have it)
            var rabbitHost = configuration["RabbitMQ:HostName"] ?? "localhost";
            var rabbitUser = configuration["RabbitMQ:UserName"] ?? "guest";
            var port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672");
            var rabbitPass = configuration["RabbitMQ:Password"] ?? "guest";
            var rabbitConnectionStrings = $"amqp://{rabbitUser}:{rabbitPass}@{rabbitHost}:5672/";

            // 2. Register Checks
            services.AddHealthChecks()
                // --- LIVENESS (Am I alive?) ---
                // Just checks if the app can respond to a simple request
                .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" })

                // --- READINESS (Can I talk to dependencies?) ---
                // Check PostgreSQL
                .AddNpgSql(
                    connectionString: pgConnectionString!,
                    name: "postgresql",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "ready" })

                // Check RabbitMQ
                .AddCheck<RabbitMqHealthCheck>(
                  name: "rabbitmq",
                  failureStatus: HealthStatus.Unhealthy,
                  tags: new[] { "ready" });

            return services;
        }

        public static WebApplication MapAppHealthChecks(this WebApplication app)
        {
            // Endpoint 1: Liveness (/health/live)
            // Returns 200 OK if the app is running. Kubernetes uses this to know if it should restart the pod.
            app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = (check) => check.Tags.Contains("live"),
                ResponseWriter = WriteResponse // Use custom JSON writer
            });

            // Endpoint 2: Readiness (/health/ready)
            // Returns 200 OK only if DB and RabbitMQ are reachable. Kubernetes uses this to know if it should send traffic.
            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = (check) => check.Tags.Contains("ready"),
                ResponseWriter = WriteResponse
            });

            return app;
        }

        // Helper to format the health response as JSON (Readable for humans & tools)
        private static Task WriteResponse(HttpContext context, HealthReport result)
        {
            context.Response.ContentType = "application/json";

            var json = new
            {
                status = result.Status.ToString(),
                results = result.Entries.Select(e => new
                {
                    key = e.Key,
                    status = e.Value.Status.ToString(),
                    description = e.Value.Description,
                    data = e.Value.Data
                })
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(json));
        }
    }
}
