using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Sigma.Contracts;
using Sigma.Email.Infrastructure.Services.Interfaces;
using System.Text;

namespace Sigma.Email.RabbitMQConsumer
{
    public class RabbitMQOrderConsumer:BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;
        private IConnection _connection;
        private IChannel _channel;
        private ConnectionFactory _factory;
        private string ExchangeName = "";

        public RabbitMQOrderConsumer(IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
        {
            _configuration = configuration;
            _scopeFactory = serviceScopeFactory;

            _factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
             _connection = await _factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            ExchangeName = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic");
            await _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Fanout);

            var queueDeclare = await _channel.QueueDeclareAsync();
            string queueName = queueDeclare.QueueName;
            await _channel.QueueBindAsync(queue: queueName, exchange: ExchangeName, routingKey: "");

            stoppingToken.ThrowIfCancellationRequested();

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (ch, ea) =>
            {
                var content = Encoding.UTF8.GetString(ea.Body.ToArray());
                OrderDTO orderDto = JsonConvert.DeserializeObject<OrderDTO>(content)!;

                await HandleMessage(orderDto);
                await _channel.BasicAckAsync(ea.DeliveryTag, false);
            };
            await _channel.BasicConsumeAsync(queueName, false, consumer);
        }

        private async Task HandleMessage(OrderDTO orderDTO)
        {
            using var scope = _scopeFactory.CreateScope();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            await emailService.LogOrderPlaced(orderDTO);
        }

        public async ValueTask DisposeAsync()
        {
            if (_channel != null)
                await _channel.CloseAsync();
            if (_connection != null)
                await _connection.CloseAsync();
        }

    }
}
