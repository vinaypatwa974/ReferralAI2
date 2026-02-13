using System.Text;
using System.Text.Json;
using DocumentProcessingService_Api.Logging;
using DocumentProcessingService_Application.Exceptions;
using DocumentProcessingService_Application.Interface;
using DocumentProcessingService_Dto;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace DocumentProcessingService_Api.Service
{
    public sealed class RabbitMqConsumerService : BackgroundService, IDisposable
    {
        private readonly ILogger<RabbitMqConsumerService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionFactory _connectionFactory;

        // V7 Change: IModel is removed. We use IChannel now.
        private IConnection? _connection;
        private IChannel? _channel;

        private const string QueueName = "pdf.processing";
        private const string DlqName = "pdf.processing.dlq";
        private const int MaxRabbitRetries = 5;

        public RabbitMqConsumerService(
            ILogger<RabbitMqConsumerService> logger,
            IServiceScopeFactory scopeFactory,
            IConnectionFactory connectionFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _connectionFactory = connectionFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                
                _connection = await _connectionFactory.CreateConnectionAsync(stoppingToken);

                _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

                await InitializeRabbitMqAsync(stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(_channel);

                consumer.ReceivedAsync += async (sender, ea) =>
                {
                        
                    await HandleMessageAsync(ea, stoppingToken);
                };

                await _channel.BasicConsumeAsync(
                    queue: QueueName,
                    autoAck: false,
                    consumer: consumer,
                    cancellationToken: stoppingToken);

                // Keep service alive
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Failed to start RabbitMQ Consumer.");
                throw;
            }
        }

        private async Task InitializeRabbitMqAsync(CancellationToken ct)
        {
            // V7 Change: QueueDeclare is Async
            await _channel!.QueueDeclareAsync(
                queue: DlqName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: ct);

            var args = new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", "" },
                { "x-dead-letter-routing-key", DlqName }
            };

            await _channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: args,
                cancellationToken: ct);

            // V7 Change: BasicQos is Async
            await _channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false,
                cancellationToken: ct);
        }

        private async Task HandleMessageAsync(BasicDeliverEventArgs ea, CancellationToken ct)
        {
            
            using var scope = _scopeFactory.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<IPdfProcessingHandler>();

            PdfReadyMessage? message = null;

            try
            {
                // V7 Change: Body is ReadOnlyMemory<byte>, strictly speaking .ToArray() works but Span is better.
                // For simplicity, .ToArray() is fine here.
                var body = Encoding.UTF8.GetString(ea.Body.ToArray());
                message = JsonSerializer.Deserialize<PdfReadyMessage>(body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Deserialization failed. Nacking (No Requeue).");
                // V7 Change: BasicNackAsync
                await _channel!.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, cancellationToken: ct);
                return;
            }
            using (_logger.BeginMessageScope(message!))
            { 

            // Note: If you don't have the logging extension, just remove the using block and keep the content
                try
                {
                    await handler.HandleAsync(message!, ct);

                    await _channel!.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: ct);
                }
                catch (RetryableException)
                {
                    await HandleRetryAsync(ea, message!, ct);
                }
                catch (PermanentException)
                {
                    _logger.LogError("Permanent failure. Nacking (No Requeue).");
                    await _channel!.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, cancellationToken: ct);
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, "Unexpected error. Nacking (No Requeue).");
                    await _channel!.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, cancellationToken: ct);
                }
            }
        }

        private async Task HandleRetryAsync(BasicDeliverEventArgs ea, PdfReadyMessage message, CancellationToken ct)
        {
            var headers = ea.BasicProperties.Headers ?? new Dictionary<string, object?>();
            int retryCount = 0;

            if (headers.TryGetValue("x-retry-count", out object? val) && val is int count)
            {
                retryCount = count;
            }

            if (retryCount >= MaxRabbitRetries)
            {
                _logger.LogError("Max retries reached. Nacking (No Requeue).");
                await _channel!.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, cancellationToken: ct);
            }
            else
            {
                retryCount++;
                _logger.LogWarning("Retry {Count}/{Max}. Re-publishing...", retryCount, MaxRabbitRetries);

                // V7 Change: Create BasicProperties directly
                var props = new BasicProperties
                {
                    Persistent = true,
                    Headers = new Dictionary<string, object?>
                    {
                        { "x-retry-count", retryCount }
                    }
                };

                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

                // V7 Change: BasicPublishAsync
                // Note: mandatory is a boolean, basicProperties is the object
                await _channel!.BasicPublishAsync(
                    exchange: "",
                    routingKey: QueueName,
                    mandatory: true,
                    basicProperties: props,
                    body: body,
                    cancellationToken: ct);

                // V7 Change: BasicAckAsync (Ack the OLD message)
                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: ct);
            }
        }

        public override void Dispose()
        {
            // V7 Change: CloseAsync / DisposeAsync is preferred, but Dispose() is still allowed for backward compat.
            // However, since we are in a sync Dispose, we can't await. 
            // Fire-and-forget close is acceptable here, or implement IAsyncDisposable.
            _channel?.CloseAsync().GetAwaiter().GetResult();
            _connection?.CloseAsync().GetAwaiter().GetResult();
            base.Dispose();
        }
    }
}