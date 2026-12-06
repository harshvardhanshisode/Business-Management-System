using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;

namespace BMS.BLL.Services
{
    public class EmployeeAccountService : IEmployeeAccountService
    {
        private readonly IEmployeeAccountRepository _accountRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeAccountService(
            IEmployeeAccountRepository accountRepository,
            IEmployeeRepository employeeRepository)
        {
            _accountRepository = accountRepository;
            _employeeRepository = employeeRepository;
        }

        public bool CreateEmployeeAccount(int employeeId, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
                return false;

            var employee = _employeeRepository.GetById(employeeId);

            if (employee == null ||
                !string.Equals(employee.Email.Trim(), email.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                return false;

            if (_accountRepository.GetByEmployeeId(employeeId) != null ||
                _accountRepository.GetByEmail(email.Trim().ToLowerInvariant()) != null)
                return false;

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, 100000, HashAlgorithmName.SHA256, 32);

            var account = new EmployeeAccount
            {
                EmployeeId = employeeId,
                Email = email.Trim().ToLowerInvariant(),
                PasswordHash = Convert.ToBase64String(salt) + "." +
                               Convert.ToBase64String(hash)
            };

            _accountRepository.Add(account);
            return true;
        }

        public bool Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            var account = _accountRepository.GetByEmail(
                email.Trim().ToLowerInvariant());

            if (account == null)
                return false;

            string[] parts = account.PasswordHash.Split('.');

            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedHash = Convert.FromBase64String(parts[1]);

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, 100000, HashAlgorithmName.SHA256, 32);

            return CryptographicOperations.FixedTimeEquals(
                storedHash, enteredHash);
        }

        public bool ResetPassword(int employeeId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) ||
                newPassword.Length < 8)
                return false;

            var account = _accountRepository.GetByEmployeeId(employeeId);

            if (account == null)
                return false;

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                newPassword, salt, 100000, HashAlgorithmName.SHA256, 32);

            account.PasswordHash = Convert.ToBase64String(salt) + "." +
                                   Convert.ToBase64String(hash);

            _accountRepository.Update(account);
            return true;
        }

        // Get logged-in employee profile
        public Employee? GetProfile(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var account = _accountRepository.GetByEmail(
                email.Trim().ToLowerInvariant());

            if (account == null)
                return null;

            return _employeeRepository.GetById(account.EmployeeId);
        }

        // Update logged-in employee profile
        public bool UpdateProfile(
            string currentEmail,
            string name,
            string email,
            string department)
        {
            if (string.IsNullOrWhiteSpace(currentEmail) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(department))
                return false;

            email = email.Trim().ToLowerInvariant();

            try
            {
                var mail = new MailAddress(email);

                if (mail.Address != email)
                    return false;
            }
            catch
            {
                return false;
            }

            var account = _accountRepository.GetByEmail(
                currentEmail.Trim().ToLowerInvariant());

            if (account == null)
                return false;

            var employee = _employeeRepository.GetById(account.EmployeeId);

            if (employee == null)
                return false;

            // Check duplicate employee email
            bool duplicateEmployee = _employeeRepository.GetAll()
                .Any(e => e.Id != employee.Id &&
                    e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            // Check duplicate account email
            var existingAccount = _accountRepository.GetByEmail(email);

            if (duplicateEmployee ||
                (existingAccount != null &&
                 existingAccount.EmployeeId != employee.Id))
                return false;

            employee.Name = name.Trim();
            employee.Email = email;
            employee.Department = department.Trim();

            // Salary is intentionally not modified
            _employeeRepository.Update(employee);

            // Keep login email synchronized
            account.Email = email;
            _accountRepository.Update(account);

            return true;
        }
    }
}