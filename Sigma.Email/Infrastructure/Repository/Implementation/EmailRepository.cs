using Microsoft.AspNetCore.SignalR;
using Sigma.Email.Infrastructure.Data.SQL;
using Sigma.Email.Infrastructure.Repository.Interfaces;
using Sigma.Suppliers.Infrastructure.Data.Models;

namespace Sigma.Email.Infrastructure.Repository.Implementation
{
    public class EmailRepository : IEmailRepository
    {
        private readonly AppDbContext _appDbContext;

        public EmailRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<bool> LogToDbAndEmail(EmailLogger emaillogger)
        {
            try
            {
                await _appDbContext.EmailLogger.AddAsync(emaillogger);
                await _appDbContext.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
