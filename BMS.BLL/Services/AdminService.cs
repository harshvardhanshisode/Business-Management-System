
using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System;
using System.Linq;
using System.Security.Cryptography;

namespace BMS.BLL.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public bool RegisterAdmin(string name, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
                return false;

            email = email.Trim().ToLowerInvariant();

            if (_adminRepository.GetByEmail(email) != null)
                return false;

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            string passwordHash =
                Convert.ToBase64String(salt) + "." +
                Convert.ToBase64String(hash);

            Admin admin = new Admin
            {
                Name = name.Trim(),
                Email = email,
                PasswordHash = passwordHash
            };

            _adminRepository.Add(admin);

            return true;
        }

        public bool Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            var admin = _adminRepository.GetByEmail(
                email.Trim().ToLowerInvariant());

            if (admin == null)
                return false;

            string[] parts = admin.PasswordHash.Split('.');

            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedHash = Convert.FromBase64String(parts[1]);

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            return CryptographicOperations.FixedTimeEquals(
                storedHash, enteredHash);
        }
    }
}
