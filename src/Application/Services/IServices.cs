using agentCS.Application.DTOs;

namespace agentCS.Application.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, UserDto? User)> RegisterAsync(RegisterRequest request);
        Task<(bool Success, string Message, LoginResponse? Response)> LoginAsync(LoginRequest request);
        Task<bool> ValidateTokenAsync(string token);
        string GenerateToken(UserDto user, string[] roles);
    }

    public interface IUserService
    {
        Task<UserDto?> GetUserByIdAsync(string userId);
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<(bool Success, string Message)> DeactivateUserAsync(string userId);
        Task<(bool Success, string Message)> ReactivateUserAsync(string userId);
    }

    public interface IRestaurantService
    {
        Task<(bool Success, string Message, RestaurantDto? Data)> CreateRestaurantAsync(string ownerId, CreateRestaurantRequest request);
        Task<(bool Success, string Message, RestaurantDto? Data)> UpdateRestaurantAsync(int restaurantId, string ownerId, UpdateRestaurantRequest request);
        Task<(bool Success, string Message)> ApproveRestaurantAsync(int restaurantId, bool isApproved);
        Task<RestaurantDto?> GetRestaurantByIdAsync(int restaurantId);
        Task<IEnumerable<RestaurantDto>> GetAllApprovedRestaurantsAsync();
        Task<IEnumerable<RestaurantDto>> GetRestaurantsByOwnerAsync(string ownerId);
        Task<(bool Success, string Message)> DeleteRestaurantAsync(int restaurantId, string ownerId);
    }

    public interface IMenuItemService
    {
        Task<(bool Success, string Message, MenuItemDto? Data)> CreateMenuItemAsync(int restaurantId, string ownerId, CreateMenuItemRequest request);
        Task<(bool Success, string Message, MenuItemDto? Data)> UpdateMenuItemAsync(int menuItemId, string ownerId, UpdateMenuItemRequest request);
        Task<(bool Success, string Message)> DeleteMenuItemAsync(int menuItemId, string ownerId);
        Task<(bool Success, string Message)> UpdateAvailabilityAsync(int menuItemId, string ownerId, bool isAvailable);
        Task<MenuItemDto?> GetMenuItemByIdAsync(int menuItemId);
        Task<IEnumerable<MenuItemDto>> GetMenuItemsByRestaurantAsync(int restaurantId);
        Task<IEnumerable<MenuItemDto>> GetAvailableMenuItemsAsync(int restaurantId);
    }

    public interface IOrderService
    {
        Task<(bool Success, string Message, OrderDto? Data)> PlaceOrderAsync(string customerId, CreateOrderRequest request);
        Task<OrderDto?> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(string customerId);
        Task<IEnumerable<OrderDto>> GetOrdersByRestaurantAsync(int restaurantId, string ownerId);
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string ownerId, UpdateOrderStatusRequest request);
        Task<(bool Success, string Message)> CancelOrderAsync(int orderId, string customerId);
    }

    public interface IPaymentService
    {
        Task<(bool Success, string Message, PaymentDto? Data)> GetPaymentByOrderAsync(string userId, int orderId, bool isAdmin);
        Task<(bool Success, string Message, PaymentDto? Data)> GetPaymentByIdAsync(string userId, int paymentId, bool isAdmin);
        Task<(bool Success, string Message, PaymentDto? Data)> ConfirmPaymentAsync(string customerId, int orderId);
        Task<(bool Success, string Message, PaymentDto? Data)> RefundPaymentAsync(string adminId, int paymentId, RefundRequest request);
        Task<(bool Success, string Message, PaymentDto? Data)> PartialRefundPaymentAsync(string adminId, int paymentId, PartialRefundRequest request);
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
    }
}
