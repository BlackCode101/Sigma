using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace Sigma.Auth.Services.RabbitMQSender
{
    public class RabbitMQAuthMessageSender : IRabbitMQAuthMessageSender
    {
        private readonly string _userNmae;
        private readonly string _password;
        private readonly string _hostName;
        private IConnection _connection;

        public RabbitMQAuthMessageSender()
        {
            _userNmae = "guest";
            _password = "guest";
            _hostName = "localhost";
        }
        public async Task<bool> SendMessage(object message, string queueName)
        {
            try
            {
                if (ConnectionExists())
                {
                    using var channel = await _connection.CreateChannelAsync();
                    await channel.QueueDeclareAsync(queueName, false, false, false, null);

                    var json = JsonConvert.SerializeObject(message);
                    var body = Encoding.UTF8.GetBytes(json);

                    await channel.BasicPublishAsync(exchange: "", routingKey: queueName, body: body);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private async Task CreateConnection()
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _hostName,
                    UserName = _userNmae,
                    Password = _password,
                };

                _connection = await factory.CreateConnectionAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool ConnectionExists()
        {
            if (_connection != null)
            {
                return true;
            }

            CreateConnection().GetAwaiter().GetResult();
            return true;
        }
    }
}
