using BMS.DAL.Models;

namespace BMS.BLL.Interfaces
{
    public interface IAttendanceService
    {
        List<Attendance> GetEmployeeAttendance(int employeeId);
        List<Attendance> GetAllAttendance();
    }
}