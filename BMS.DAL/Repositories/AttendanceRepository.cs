using BMS.DAL.Data;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BMS.DAL.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly ApplicationDbContext _context;

        public AttendanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Attendance> GetByEmployeeId(int employeeId)
        {
            return _context.Attendances
                .Where(a => a.EmployeeId == employeeId)
                .OrderByDescending(a => a.AttendanceDate)
                .ToList();
        }

        public List<Attendance> GetAll()
        {
            return _context.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.AttendanceDate)
                .ToList();
        }

        public void Add(Attendance attendance)
        {
            _context.Attendances.Add(attendance);
            _context.SaveChanges();
        }

        public void Update(Attendance attendance)
        {
            _context.Attendances.Update(attendance);
            _context.SaveChanges();
        }
    }
}