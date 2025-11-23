using OrderManagementAPI.Models;

namespace OrderManagementAPI.Interfaces
{
    public interface IOrderService
    {
        IEnumerable<Order> GetAllOrders();
        Order? GetOrderById(long Id);
        Order CreateOrder(Order order);
        Order? UpdateOrder(long Id, Order order);
        bool DeleteOrder(long Id);
        Order? Checkout(long Id);
    }
}
