using BMS.DAL.Models;

namespace BMS.BLL.Interfaces
{
    public interface IEmployeeTaskService
    {
        List<EmployeeTask> GetAllTasks();
        List<EmployeeTask> GetEmployeeTasks(int employeeId);
        void AssignTask(EmployeeTask employeeTask);
        bool UpdateTaskStatus(int taskId, int employeeId, string status);
    }
}