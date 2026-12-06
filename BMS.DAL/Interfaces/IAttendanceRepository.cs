using BMS.DAL.Models;

namespace BMS.DAL.Interfaces
{
    public interface IAttendanceRepository
    {
        List<Attendance> GetByEmployeeId(int employeeId);
        List<Attendance> GetAll();
        void Add(Attendance attendance);
        void Update(Attendance attendance);
    }
}