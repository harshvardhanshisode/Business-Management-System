
using BMS.DAL.Models;

namespace BMS.BLL.Interfaces
{
    public interface IOrderService
    {
        List<Order> GetAllOrders();

        List<Order> GetOrdersByCustomerId(int customerId);

        Order? GetOrderById(int id);

        void AddOrder(Order order);

        void UpdateOrder(Order order);

        void DeleteOrder(int id);
        void UpdateOrderStatus(int id, string status);
    }
}
