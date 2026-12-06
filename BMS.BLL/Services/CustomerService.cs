using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System;
using System.Net.Mail;

namespace BMS.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public List<Customer> GetAllCustomers()
        {
            return _repository.GetAll();
        }

        public Customer? GetCustomerById(int id)
        {
            return _repository.GetById(id);
        }

        public void AddCustomer(Customer customer)
        {
            ValidateCustomer(customer);
            _repository.Add(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer.Id <= 0)
                throw new Exception("Invalid Customer ID.");

            ValidateCustomer(customer);
            _repository.Update(customer);
        }

        public void DeleteCustomer(int id)
        {
            _repository.Delete(id);
        }

        private void ValidateCustomer(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.Name))
                throw new Exception("Customer name is required.");

            if (string.IsNullOrWhiteSpace(customer.Email))
                throw new Exception("Email is required.");

            try
            {
                var address = new MailAddress(customer.Email);

                if (address.Address != customer.Email)
                    throw new Exception();
            }
            catch
            {
                throw new Exception("Please enter a valid email address.");
            }

            if (string.IsNullOrWhiteSpace(customer.Phone))
                throw new Exception("Phone number is required.");

            if (string.IsNullOrWhiteSpace(customer.Address))
                throw new Exception("Address is required.");
        }
    }
}