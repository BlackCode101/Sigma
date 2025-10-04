using Sigma.Suppliers.Infrastructure.Data.Models;

namespace Sigma.Email.Infrastructure.Repository.Interfaces
{
    public interface IEmailRepository
    {
        Task<bool> LogToDbAndEmail(EmailLogger emaillogger);
    }
}
