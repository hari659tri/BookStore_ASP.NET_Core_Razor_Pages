using BookStore.Models;

namespace BookStore.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync();

        Task<Order?> GetByIdAsync(int id);

        Task UpdateAsync(Order order);
    }
}