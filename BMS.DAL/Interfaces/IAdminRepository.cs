using BMS.DAL.Models;

namespace BMS.DAL.Interfaces
{
    public interface IAdminRepository
    {
        Admin? GetByEmail(string email);
        void Add(Admin admin);
    }
}