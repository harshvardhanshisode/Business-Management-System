using BMS.DAL.Data;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BMS.DAL.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Order> GetAll()
        {

            return _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .ToList();
        }
        public List<Order> GetByCustomerId(int customerId)
        {
            return _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }

        public Order? GetById(int id)
        {
            return _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .FirstOrDefault(o => o.Id == id);
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }

        public void AddWithStockUpdate(Order order)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var product = _context.Products
                    .FirstOrDefault(p => p.Id == order.ProductId);

                if (product == null)
                    throw new Exception("Product not found.");

                if (product.Quantity < order.Quantity)
                    throw new Exception("Insufficient product stock.");

                product.Quantity -= order.Quantity;

                _context.Orders.Add(order);

                _context.SaveChanges();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void Update(Order order)
        {
            _context.Orders.Update(order);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var order = _context.Orders.Find(id);

            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
        }

        public void UpdateStatusWithStockRestore(int orderId, string status)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var order = _context.Orders
                    .Include(o => o.Product)
                    .FirstOrDefault(o => o.Id == orderId);

                if (order == null)
                    throw new Exception("Order not found.");

                if (order.Status == "Pending" && status == "Rejected")
                {
                    if (order.Product != null)
                    {
                        order.Product.Quantity += order.Quantity;
                    }
                }

                order.Status = status;

                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}