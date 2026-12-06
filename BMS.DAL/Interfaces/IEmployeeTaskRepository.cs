using BMS.DAL.Models;

namespace BMS.DAL.Interfaces
{
    public interface IEmployeeTaskRepository
    {
        List<EmployeeTask> GetAll();
        List<EmployeeTask> GetByEmployeeId(int employeeId);
        EmployeeTask? GetById(int id);
        void Add(EmployeeTask employeeTask);
        void Update(EmployeeTask employeeTask);
    }
}