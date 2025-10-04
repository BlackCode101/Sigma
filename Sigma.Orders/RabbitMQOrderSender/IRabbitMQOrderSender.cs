namespace Sigma.Orders.RabbitMQOrderSender
{
    public interface IRabbitMQOrderSender
    {
        Task<bool> SendMessage(object message, string exchangeName);
    }
}
