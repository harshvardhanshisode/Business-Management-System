
using BMS.DAL.Models;

namespace BMS.BLL.Interfaces
{
    public interface ICustomerAccountService
    {
        bool RegisterCustomer(string name, string email, string phone, string address, string password);

        bool Login(string email, string password);

        int? GetCustomerIdByEmail(string email);
    }
}
