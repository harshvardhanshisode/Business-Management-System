using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;

namespace BMS.BLL.Services
{
    public class EmployeeTaskService : IEmployeeTaskService
    {
        private readonly IEmployeeTaskRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeTaskService(
            IEmployeeTaskRepository repository,
            IEmployeeRepository employeeRepository)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
        }

        public List<EmployeeTask> GetAllTasks()
        {
            return _repository.GetAll();
        }

        public List<EmployeeTask> GetEmployeeTasks(int employeeId)
        {
            return _repository.GetByEmployeeId(employeeId);
        }

        public void AssignTask(EmployeeTask employeeTask)
        {
            if (string.IsNullOrWhiteSpace(employeeTask.Title))
                throw new Exception("Task title is required.");

            if (employeeTask.EmployeeId <= 0 ||
                _employeeRepository.GetById(employeeTask.EmployeeId) == null)
                throw new Exception("Please select a valid employee.");

            if (employeeTask.DueDate.HasValue &&
                employeeTask.DueDate.Value.Date < DateTime.Today)
                throw new Exception("Due date cannot be in the past.");

            if (!new[] { "Low", "Medium", "High" }
                .Contains(employeeTask.Priority))
                throw new Exception("Invalid task priority.");

            employeeTask.Status = "Pending";
            employeeTask.AssignedDate = DateTime.Now;

            _repository.Add(employeeTask);
        }

        public bool UpdateTaskStatus(int taskId, int employeeId, string status)
        {
            var task = _repository.GetById(taskId);

            if (task == null || task.EmployeeId != employeeId)
                return false;

            if (!new[] { "Pending", "In Progress", "Completed" }
                .Contains(status))
                return false;

            task.Status = status;
            _repository.Update(task);

            return true;
        }
    }
}