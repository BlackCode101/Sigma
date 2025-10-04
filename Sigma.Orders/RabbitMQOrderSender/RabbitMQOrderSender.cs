
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;
using System.Threading.Tasks;

namespace Sigma.Orders.RabbitMQOrderSender
{
    public class RabbitMQOrderSender : IRabbitMQOrderSender
    {
        private readonly string _userName;
        private readonly string _password;
        private readonly string _hostName;
        private IConnection _connection;
        public RabbitMQOrderSender()
        {
            _userName = "guest";
            _password = "guest";
            _hostName = "localhost";
        }

        public async Task<bool> SendMessage(object message, string exchangeName)
        {
            try
            {
                if (await ConnectionExists())
                {
                    using var channel = await _connection.CreateChannelAsync();
                    await channel.ExchangeDeclareAsync(exchangeName, ExchangeType.Fanout, durable: false);

                    var json = JsonConvert.SerializeObject(message);
                    var body = Encoding.UTF8.GetBytes(json);

                    await channel.BasicPublishAsync(exchange: exchangeName, "", body: body);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private async Task<bool> ConnectionExists()
        {
            if (_connection != null)
            {
                return true;
            }

            await CreateConnection();
            return true;
        }

        private async Task CreateConnection()
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _hostName,
                    UserName = _userName,
                    Password = _password
                };

                _connection = await factory.CreateConnectionAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
