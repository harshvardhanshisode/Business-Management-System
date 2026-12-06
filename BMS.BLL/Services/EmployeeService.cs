using System.Net.Mail;
using System;
using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;

namespace BMS.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        //  Get All Employees
        public List<Employee> GetAllEmployees()
        {
            return _repository.GetAll();
        }

        //  Get Employee By ID
        public Employee? GetEmployeeById(int id)
        {
            return _repository.GetById(id);
        }

        //  Add Employee
        public void AddEmployee(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.Name))
                throw new Exception("Employee name is required.");

            if (string.IsNullOrWhiteSpace(employee.Email) ||
    !IsValidEmail(employee.Email))
            {
                throw new Exception("Please enter a valid email address.");
            }

            if (employee.Salary <= 0)
                throw new Exception("Salary must be greater than zero.");

            if (string.IsNullOrWhiteSpace(employee.Department))
                throw new Exception("Department is required.");

            _repository.Add(employee);
        }
        //  Update Employee
        public void UpdateEmployee(Employee employee)
        {
            if (employee.Id <= 0)
                throw new Exception("Invalid Employee ID.");

            if (string.IsNullOrWhiteSpace(employee.Name))
                throw new Exception("Employee name is required.");

            if (string.IsNullOrWhiteSpace(employee.Email) ||
     !IsValidEmail(employee.Email))
            {
                throw new Exception("Please enter a valid email address.");
            }

            if (employee.Salary <= 0)
                throw new Exception("Salary must be greater than zero.");

            if (string.IsNullOrWhiteSpace(employee.Department))
                throw new Exception("Department is required.");

            _repository.Update(employee);
        }

        // Delete Employee
        public void DeleteEmployee(int id)
        {
            _repository.Delete(id);
        }


        private bool IsValidEmail(string email)
        {
            try
            {
                var address = new MailAddress(email);
                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }

    }
}