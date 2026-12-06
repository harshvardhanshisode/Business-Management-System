using BMS.DAL.Models;

namespace BMS.DAL.Interfaces
{
    public interface ICustomerAccountRepository
    {
        CustomerAccount? GetByEmail(string email);

        CustomerAccount? GetByCustomerId(int customerId);

        void Add(CustomerAccount account);
    }
}