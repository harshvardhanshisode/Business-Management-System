
using BMS.DAL.Models;

namespace BMS.DAL.Interfaces
{
    public interface IEmployeeAccountRepository
    {
        EmployeeAccount? GetByEmail(string email);

        EmployeeAccount? GetByEmployeeId(int employeeId);
        
        void Add(EmployeeAccount account);
        void Update(EmployeeAccount account);

    }
}
