using BMS.DAL.Data;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BMS.DAL.Repositories
{
    public class EmployeeTaskRepository : IEmployeeTaskRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeTaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<EmployeeTask> GetAll()
        {
            return _context.EmployeeTasks
                .Include(t => t.Employee)
                .ToList();
        }

        public List<EmployeeTask> GetByEmployeeId(int employeeId)
        {
            return _context.EmployeeTasks
                .Where(t => t.EmployeeId == employeeId)
                .ToList();
        }

        public EmployeeTask? GetById(int id)
        {
            return _context.EmployeeTasks
                .FirstOrDefault(t => t.Id == id);
        }

        public void Add(EmployeeTask employeeTask)
        {
            _context.EmployeeTasks.Add(employeeTask);
            _context.SaveChanges();
        }

        public void Update(EmployeeTask employeeTask)
        {
            _context.EmployeeTasks.Update(employeeTask);
            _context.SaveChanges();
        }
    }
}