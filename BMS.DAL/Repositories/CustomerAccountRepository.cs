using BMS.DAL.Data;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;

namespace BMS.DAL.Repositories
{
    public class CustomerAccountRepository : ICustomerAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerAccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public CustomerAccount? GetByEmail(string email)
        {
            return _context.CustomerAccounts
                .FirstOrDefault(c => c.Email == email);
        }

        public CustomerAccount? GetByCustomerId(int customerId)
        {
            return _context.CustomerAccounts
                .FirstOrDefault(c => c.CustomerId == customerId);
        }

        public void Add(CustomerAccount account)
        {
            _context.CustomerAccounts.Add(account);
            _context.SaveChanges();
        }
    }
}