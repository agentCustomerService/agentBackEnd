using agentCS.Domain.Entities;

namespace agentCS.Domain.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> FindByEmailAsync(string email);
        Task<User?> FindByUsernameAsync(string username);
        Task<IEnumerable<User>> GetByRoleAsync(string role);
        Task<bool> UserExistsByEmailAsync(string email);
    }

    public interface IRestaurantRepository : IRepository<Restaurant>
    {
        Task<IEnumerable<Restaurant>> GetByOwnerIdAsync(string ownerId);
        Task<IEnumerable<Restaurant>> GetApprovedAsync();
        Task<Restaurant?> GetWithMenuItemsAsync(int id);
    }

    public interface IMenuItemRepository : IRepository<MenuItem>
    {
        Task<IEnumerable<MenuItem>> GetByRestaurantIdAsync(int restaurantId);
        Task<IEnumerable<MenuItem>> GetAvailableItemsAsync(int restaurantId);
    }

    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetByCustomerIdAsync(string customerId);
        Task<IEnumerable<Order>> GetByRestaurantIdAsync(int restaurantId);
        Task<IEnumerable<Order>> GetByStatusAsync(string status);
        Task<Order?> GetWithItemsAsync(int id);
    }

    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<Payment?> GetByOrderIdAsync(int orderId);
    }

    public interface IPaymentRefundRepository : IRepository<PaymentRefund>
    {
    }
}
