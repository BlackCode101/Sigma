namespace Sigma.Auth.Services.RabbitMQSender
{
    public interface IRabbitMQAuthMessageSender
    {
        Task<bool> SendMessage(object message, string queueName);
    }
}
