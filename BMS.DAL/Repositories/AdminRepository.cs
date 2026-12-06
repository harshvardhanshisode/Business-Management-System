
using BMS.DAL.Data;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System.Linq;

namespace BMS.DAL.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Admin? GetByEmail(string email)
        {
            return _context.Admins
                .FirstOrDefault(a => a.Email == email);
        }

        public void Add(Admin admin)
        {
            _context.Admins.Add(admin);
            _context.SaveChanges();
        }
    }
}
