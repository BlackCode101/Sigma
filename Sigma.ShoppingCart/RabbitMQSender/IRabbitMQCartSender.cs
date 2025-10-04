namespace Sigma.Auth.Services.RabbitMQSender
{
    public interface IRabbitMQCartSender
    {
        Task<bool> SendMessage(object message, string queueName);
    }
}
