using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using System;

namespace BMS.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
        }

        public List<Order> GetAllOrders()
        {
            return _orderRepository.GetAll();
        }
        public List<Order> GetOrdersByCustomerId(int customerId)
        {
            return _orderRepository.GetByCustomerId(customerId);
        }
        public Order? GetOrderById(int id)
        {
            return _orderRepository.GetById(id);
        }

        public void AddOrder(Order order)
        {
            if (order.Quantity <= 0)
                throw new Exception("Quantity must be greater than zero.");

            var customer = _customerRepository.GetById(order.CustomerId);

            if (customer == null)
                throw new Exception("Customer not found.");

            var product = _productRepository.GetById(order.ProductId);

            if (product == null)
                throw new Exception("Product not found.");

            if (product.Quantity < order.Quantity)
                throw new Exception("Insufficient product stock.");

            order.TotalAmount = product.Price * order.Quantity;
            order.OrderDate = DateTime.Now;
            order.Status = "Pending";

            _orderRepository.AddWithStockUpdate(order);
        }

        public void UpdateOrder(Order order)
        {
            throw new NotImplementedException(
                "Order editing will be implemented separately.");
        }

        public void DeleteOrder(int id)
        {
            throw new NotImplementedException(
                "Order cancellation and stock restoration will be implemented separately.");
        }
        public void UpdateOrderStatus(int id, string status)
        {
            var order = _orderRepository.GetById(id);

            if (order == null)
                throw new Exception("Order not found.");

            bool validTransition =
                (order.Status == "Pending" &&
                    (status == "Approved" || status == "Rejected"))
                ||
                (order.Status == "Approved" && status == "Delivered");

            if (!validTransition)
                throw new Exception("Invalid order status update.");

            _orderRepository.UpdateStatusWithStockRestore(id, status);
        }
    }
}