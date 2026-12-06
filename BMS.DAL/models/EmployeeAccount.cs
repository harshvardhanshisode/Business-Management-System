
namespace BMS.DAL.Models
{
    public class EmployeeAccount
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public Employee? Employee { get; set; }
    }
}
