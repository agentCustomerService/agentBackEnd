using agentCS.Application.DTOs;
using agentCS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace agentCS.API.Controllers
{
    /// <summary>
    /// Order management endpoints
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Get all orders - Customers see own orders, Admins see all
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetOrders()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");

            IEnumerable<OrderDto> orders;
            if (isAdmin)
            {
                orders = await _orderService.GetAllOrdersAsync();
            }
            else
            {
                orders = await _orderService.GetOrdersByCustomerAsync(userId);
            }

            return Ok(new ApiResponse<IEnumerable<OrderDto>>
            {
                Success = true,
                Message = "Orders retrieved successfully",
                Data = orders
            });
        }

        /// <summary>
        /// Get order by ID
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound(new ApiResponse { Success = false, Message = "Order not found" });

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");
            var isOwner = User.IsInRole("RestaurantOwner");

            // Verify access
            if (!isAdmin && order.CustomerId != userId && !isOwner)
                return Forbid();

            return Ok(new ApiResponse<OrderDto>
            {
                Success = true,
                Message = "Order retrieved successfully",
                Data = order
            });
        }

        /// <summary>
        /// Place a new order (Customer only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> PlaceOrder([FromBody] CreateOrderRequest request)
        {
            var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message, order) = await _orderService.PlaceOrderAsync(customerId, request);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return CreatedAtAction(nameof(GetOrderById), new { id = order?.Id }, 
                new ApiResponse<OrderDto> { Success = true, Message = message, Data = order });
        }

        /// <summary>
        /// Get orders for restaurant (RestaurantOwner only)
        /// </summary>
        [HttpGet("restaurant/{restaurantId}")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetRestaurantOrders(int restaurantId)
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var orders = await _orderService.GetOrdersByRestaurantAsync(restaurantId, ownerId);

            if (orders == null)
                return Forbid();

            return Ok(new ApiResponse<IEnumerable<OrderDto>>
            {
                Success = true,
                Message = "Restaurant orders retrieved successfully",
                Data = orders
            });
        }

        /// <summary>
        /// Update order status (RestaurantOwner or Admin)
        /// </summary>
        [HttpPut("{id}/status")]
        [Authorize(Roles = "RestaurantOwner,Admin")]
        public async Task<ActionResult<ApiResponse>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message) = await _orderService.UpdateOrderStatusAsync(id, userId, request);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse { Success = true, Message = message });
        }

        /// <summary>
        /// Cancel order (Customer only - can only cancel pending/accepted orders)
        /// </summary>
        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<ApiResponse>> CancelOrder(int id)
        {
            var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message) = await _orderService.CancelOrderAsync(id, customerId);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse { Success = true, Message = message });
        }
    }
}
