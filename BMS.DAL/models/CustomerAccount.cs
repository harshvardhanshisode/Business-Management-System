namespace BMS.DAL.Models
{
    public class CustomerAccount
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public Customer? Customer { get; set; }
    }
}