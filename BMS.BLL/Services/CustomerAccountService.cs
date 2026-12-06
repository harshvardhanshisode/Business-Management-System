using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System.Net.Mail;
using System.Security.Cryptography;

namespace BMS.BLL.Services
{
    public class CustomerAccountService : ICustomerAccountService
    {
        private readonly ICustomerAccountRepository _repository;

        public CustomerAccountService(ICustomerAccountRepository repository)
        {
            _repository = repository;
        }

        public bool RegisterCustomer(string name, string email,
            string phone, string address, string password)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            try
            {
                _ = new MailAddress(email);
            }
            catch
            {
                return false;
            }

            if (password.Length < 8)
                return false;

            if (_repository.GetByEmail(email) != null)
                return false;

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            string passwordHash =
                Convert.ToBase64String(salt) + "." +
                Convert.ToBase64String(hash);

            var customer = new Customer
            {
                Name = name,
                Email = email,
                Phone = phone,
                Address = address
            };

            var account = new CustomerAccount
            {
                Email = email,
                PasswordHash = passwordHash,
                Customer = customer
            };

            _repository.Add(account);

            return true;
        }

        public bool Login(string email, string password)
        {
            var account = _repository.GetByEmail(email);

            if (account == null)
                return false;

            string[] parts = account.PasswordHash.Split('.');

            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedHash = Convert.FromBase64String(parts[1]);

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            return CryptographicOperations.FixedTimeEquals(
                storedHash, enteredHash
            );
        }
        public int? GetCustomerIdByEmail(string email)
        {
            var account = _repository.GetByEmail(email);
            return account?.CustomerId;
        }
    }
}