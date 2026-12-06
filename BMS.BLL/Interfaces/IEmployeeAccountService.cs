using BMS.DAL.Models;

namespace BMS.BLL.Interfaces
{
    public interface IEmployeeAccountService
    {
        bool CreateEmployeeAccount(int employeeId, string email, string password);
        bool Login(string email, string password);
        bool ResetPassword(int employeeId, string newPassword);

        Employee? GetProfile(string email);

        bool UpdateProfile(
            string currentEmail,
            string name,
            string email,
            string department);
    }
}