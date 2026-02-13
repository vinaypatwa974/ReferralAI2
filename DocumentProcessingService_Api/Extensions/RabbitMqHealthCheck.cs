using Microsoft.Extensions.Diagnostics.HealthChecks;
using RabbitMQ.Client;

namespace DocumentProcessingService_Api.Extensions
{
    public class RabbitMqHealthCheck : IHealthCheck
    {
        private readonly IConnectionFactory _connectionFactory;

        // Inject the SAME ConnectionFactory your Consumer uses
        public RabbitMqHealthCheck(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // RabbitMQ v7 Native Async Check
                using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);

                // If we got here, we successfully connected!
                return HealthCheckResult.Healthy("RabbitMQ is reachable.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("RabbitMQ is down.", ex);
            }
        }
    }
}
