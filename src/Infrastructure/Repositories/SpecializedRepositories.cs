using agentCS.Domain.Entities;
using agentCS.Domain.Interfaces;
using agentCS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace agentCS.Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(FoodOrderingDbContext context) : base(context)
        {
        }

        public async Task<User?> FindByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> FindByUsernameAsync(string username)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<IEnumerable<User>> GetByRoleAsync(string role)
        {
            // This method requires UserManager to check roles properly
            // For now, return empty - role checking is done through UserManager
            return await _dbSet.ToListAsync();
        }

        public async Task<bool> UserExistsByEmailAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }
    }

    public class RestaurantRepository : Repository<Restaurant>, IRestaurantRepository
    {
        public RestaurantRepository(FoodOrderingDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Restaurant>> GetByOwnerIdAsync(string ownerId)
        {
            return await _dbSet
                .Where(r => r.OwnerId == ownerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Restaurant>> GetApprovedAsync()
        {
            return await _dbSet
                .Where(r => r.IsApproved && r.IsActive)
                .ToListAsync();
        }

        public async Task<Restaurant?> GetWithMenuItemsAsync(int id)
        {
            return await _dbSet
                .Include(r => r.MenuItems)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }

    public class MenuItemRepository : Repository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(FoodOrderingDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MenuItem>> GetByRestaurantIdAsync(int restaurantId)
        {
            return await _dbSet
                .Where(m => m.RestaurantId == restaurantId)
                .ToListAsync();
        }

        public async Task<IEnumerable<MenuItem>> GetAvailableItemsAsync(int restaurantId)
        {
            return await _dbSet
                .Where(m => m.RestaurantId == restaurantId && m.IsAvailable)
                .ToListAsync();
        }
    }

    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(FoodOrderingDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetByCustomerIdAsync(string customerId)
        {
            return await _dbSet
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Payment)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByRestaurantIdAsync(int restaurantId)
        {
            return await _dbSet
                .Where(o => o.RestaurantId == restaurantId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Payment)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .Where(o => o.Status.ToString() == status)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Payment)
                .ToListAsync();
        }

        public async Task<Order?> GetWithItemsAsync(int id)
        {
            return await _dbSet
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Customer)
                .Include(o => o.Restaurant)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }

    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(FoodOrderingDbContext context) : base(context)
        {
        }

        public override async Task<Payment?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Refunds)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Payment?> GetByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .Include(p => p.Refunds)
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }
    }

    public class PaymentRefundRepository : Repository<PaymentRefund>, IPaymentRefundRepository
    {
        public PaymentRefundRepository(FoodOrderingDbContext context) : base(context)
        {
        }
    }
}
