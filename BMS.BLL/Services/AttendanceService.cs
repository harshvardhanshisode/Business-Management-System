using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;

namespace BMS.BLL.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repository;

        public AttendanceService(IAttendanceRepository repository)
        {
            _repository = repository;
        }

        public List<Attendance> GetEmployeeAttendance(int employeeId)
        {
            return _repository.GetByEmployeeId(employeeId);
        }

        public List<Attendance> GetAllAttendance()
        {
            return _repository.GetAll();
        }
    }
}