using agentCS.Application.DTOs;
using agentCS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace agentCS.API.Controllers
{
    /// <summary>
    /// Restaurant management endpoints
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantsController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        /// <summary>
        /// Get all approved restaurants (public)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<RestaurantDto>>>> GetAllRestaurants()
        {
            var restaurants = await _restaurantService.GetAllApprovedRestaurantsAsync();
            return Ok(new ApiResponse<IEnumerable<RestaurantDto>>
            {
                Success = true,
                Message = "Restaurants retrieved successfully",
                Data = restaurants
            });
        }

        /// <summary>
        /// Get restaurant by ID (public)
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<RestaurantDto>>> GetRestaurantById(int id)
        {
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(id);
            if (restaurant == null)
                return NotFound(new ApiResponse { Success = false, Message = "Restaurant not found" });

            return Ok(new ApiResponse<RestaurantDto>
            {
                Success = true,
                Message = "Restaurant retrieved successfully",
                Data = restaurant
            });
        }

        /// <summary>
        /// Create a new restaurant (RestaurantOwner only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse<RestaurantDto>>> CreateRestaurant([FromBody] CreateRestaurantRequest request)
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message, restaurant) = await _restaurantService.CreateRestaurantAsync(ownerId, request);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return CreatedAtAction(nameof(GetRestaurantById), new { id = restaurant?.Id }, 
                new ApiResponse<RestaurantDto> { Success = true, Message = message, Data = restaurant });
        }

        /// <summary>
        /// Update restaurant (Owner only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse<RestaurantDto>>> UpdateRestaurant(int id, [FromBody] UpdateRestaurantRequest request)
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message, restaurant) = await _restaurantService.UpdateRestaurantAsync(id, ownerId, request);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse<RestaurantDto>
            {
                Success = true,
                Message = message,
                Data = restaurant
            });
        }

        /// <summary>
        /// Approve or reject restaurant (Admin only)
        /// </summary>
        [HttpPatch("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse>> ApproveRestaurant(int id, [FromBody] RestaurantApprovalRequest request)
        {
            var (success, message) = await _restaurantService.ApproveRestaurantAsync(id, request.IsApproved);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse { Success = true, Message = message });
        }

        /// <summary>
        /// Get restaurants owned by current user (RestaurantOwner only)
        /// </summary>
        [HttpGet("owner/my-restaurants")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse<IEnumerable<RestaurantDto>>>> GetMyRestaurants()
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var restaurants = await _restaurantService.GetRestaurantsByOwnerAsync(ownerId);

            return Ok(new ApiResponse<IEnumerable<RestaurantDto>>
            {
                Success = true,
                Message = "Your restaurants retrieved successfully",
                Data = restaurants
            });
        }
    }
}
