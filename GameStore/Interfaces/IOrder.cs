using GameStore.Models;

namespace GameStore.Interfaces
{
    public interface IOrder
    {
        IEnumerable<Order> GetAllOrders();
        IEnumerable<Order> GetOrders(List<int> ids);
        Order GetOrder(int id);
        void AddOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(Order order);
    }
}
