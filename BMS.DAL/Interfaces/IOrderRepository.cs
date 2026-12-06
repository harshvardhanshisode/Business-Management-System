using BMS.DAL.Models;

namespace BMS.DAL.Interfaces
{
    public interface IOrderRepository
    {
        List<Order> GetAll();
        List<Order> GetByCustomerId(int customerId);
        Order? GetById(int id);
        void Add(Order order);
        void AddWithStockUpdate(Order order);
        void Update(Order order);
        void UpdateStatusWithStockRestore(int orderId, string status);
        void Delete(int id);
    }

}