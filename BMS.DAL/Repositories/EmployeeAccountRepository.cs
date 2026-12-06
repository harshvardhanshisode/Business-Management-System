using Microsoft.EntityFrameworkCore;
using BMS.DAL.Data;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System.Linq;

namespace BMS.DAL.Repositories
{
    public class EmployeeAccountRepository : IEmployeeAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeAccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public EmployeeAccount? GetByEmail(string email)
        {
            return _context.EmployeeAccounts
                .FirstOrDefault(a => a.Email == email);
        }

        public EmployeeAccount? GetByEmployeeId(int employeeId)
        {
            return _context.EmployeeAccounts
                .FirstOrDefault(a => a.EmployeeId == employeeId);
        }

        public void Add(EmployeeAccount account)
        {
            _context.EmployeeAccounts.Add(account);
            _context.SaveChanges();
        }
        public void Update(EmployeeAccount account)
        {
            _context.EmployeeAccounts.Update(account);
            _context.SaveChanges();
        }
    }
}
