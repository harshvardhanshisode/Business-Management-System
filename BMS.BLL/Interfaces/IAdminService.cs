namespace BMS.BLL.Interfaces
{
    public interface IAdminService
    {
        bool RegisterAdmin(string name, string email, string password);

        bool Login(string email, string password);
    }
}