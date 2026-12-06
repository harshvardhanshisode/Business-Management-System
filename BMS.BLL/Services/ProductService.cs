using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System;

namespace BMS.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public List<Product> GetAllProducts()
        {
            return _repository.GetAll();
        }

        public Product? GetProductById(int id)
        {
            return _repository.GetById(id);
        }

        public void AddProduct(Product product)
        {
            ValidateProduct(product);
            _repository.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            if (product.Id <= 0)
                throw new Exception("Invalid Product ID.");

            ValidateProduct(product);
            _repository.Update(product);
        }

        public void DeleteProduct(int id)
        {
            _repository.Delete(id);
        }

        private void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new Exception("Product name is required.");

            if (string.IsNullOrWhiteSpace(product.Category))
                throw new Exception("Product category is required.");

            if (product.Price <= 0)
                throw new Exception("Price must be greater than zero.");

            if (product.Quantity < 0)
                throw new Exception("Quantity cannot be negative.");

            if (string.IsNullOrWhiteSpace(product.Description))
                throw new Exception("Description is required.");
        }
    }
}