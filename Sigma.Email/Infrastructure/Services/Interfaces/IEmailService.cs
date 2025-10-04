using Sigma.Contracts;

namespace Sigma.Email.Infrastructure.Services.Interfaces
{
    public interface IEmailService
    {
        Task<bool> NewUserRegistered(string email);

        Task<bool> EmailCartAndLogToDb(CartDetailsForUserDto cartDto);

        Task<bool> LogOrderPlaced(OrderDTO orderDTO);
    }
}
