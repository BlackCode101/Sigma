using Microsoft.Extensions.Logging;
using Sigma.Contracts;
using Sigma.Email.Infrastructure.Repository.Interfaces;
using Sigma.Email.Infrastructure.Services.Interfaces;
using Sigma.Suppliers.Infrastructure.Data.Models;
using System.Text;

namespace Sigma.Email.Infrastructure.Services.Implementation
{
    public class EmailService : IEmailService
    {
        private IEmailRepository _emailRepository;
        public EmailService(IEmailRepository emailRepository)
        {
            _emailRepository = emailRepository;
        }

        public async Task<bool> EmailCartAndLogToDb(CartDetailsForUserDto cartDto)
        {
            StringBuilder message = new StringBuilder();
            message.AppendLine($"<br/>Cart Email Requested ");
            message.AppendLine($"<br/>Total " + cartDto.CartHeaderDto.CartTotal);
            message.AppendLine($"<br/>");
            message.AppendLine($"<ul>");
            foreach (var item in cartDto.CartDetailsWithProductDto)
            {
                message.AppendLine($"<li>");
                message.AppendLine(item.ProductDTO.Name + " x " + item.Count);
                message.AppendLine($"</li>");

            }
            message.AppendLine($"</ul>");

            EmailLogger logger = new EmailLogger()
            {
                Email = cartDto.CartHeaderDto.Email,
                Message = message.ToString()
            };

            return await _emailRepository.LogToDbAndEmail(logger);
        }

        public async Task<bool> NewUserRegistered(string email)
        {
            string message = $"User {email} has registered with us.";

            EmailLogger logger = new EmailLogger()
            {
                Email = "toadmin@somesite.com",
                Message = message
            };

            return await _emailRepository.LogToDbAndEmail(logger);
        }

        public async Task<bool> LogOrderPlaced(OrderDTO orderDTO)
        {
            string message = $"New order placed<br/> OrderId: {orderDTO.Id}";

            EmailLogger logger = new EmailLogger()
            {
                Email = "toadmin@somesite.com",
                Message = message
            };

            return await _emailRepository.LogToDbAndEmail(logger);
        }
    }
}
