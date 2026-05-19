using agentCS.Application.DTOs;
using agentCS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace agentCS.API.Controllers
{
    /// <summary>
    /// Menu item management endpoints
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;

        public MenuItemsController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        /// <summary>
        /// Get all menu items for a restaurant (public)
        /// </summary>
        [HttpGet("restaurant/{restaurantId}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<MenuItemDto>>>> GetMenuItemsByRestaurant(int restaurantId)
        {
            var items = await _menuItemService.GetMenuItemsByRestaurantAsync(restaurantId);
            return Ok(new ApiResponse<IEnumerable<MenuItemDto>>
            {
                Success = true,
                Message = "Menu items retrieved successfully",
                Data = items
            });
        }

        /// <summary>
        /// Get available menu items for a restaurant (public)
        /// </summary>
        [HttpGet("restaurant/{restaurantId}/available")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<MenuItemDto>>>> GetAvailableMenuItems(int restaurantId)
        {
            var items = await _menuItemService.GetAvailableMenuItemsAsync(restaurantId);
            return Ok(new ApiResponse<IEnumerable<MenuItemDto>>
            {
                Success = true,
                Message = "Available menu items retrieved successfully",
                Data = items
            });
        }

        /// <summary>
        /// Get menu item by ID (public)
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<MenuItemDto>>> GetMenuItemById(int id)
        {
            var item = await _menuItemService.GetMenuItemByIdAsync(id);
            if (item == null)
                return NotFound(new ApiResponse { Success = false, Message = "Menu item not found" });

            return Ok(new ApiResponse<MenuItemDto>
            {
                Success = true,
                Message = "Menu item retrieved successfully",
                Data = item
            });
        }

        /// <summary>
        /// Create menu item (RestaurantOwner only)
        /// </summary>
        [HttpPost("restaurant/{restaurantId}")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse<MenuItemDto>>> CreateMenuItem(int restaurantId, [FromBody] CreateMenuItemRequest request)
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message, item) = await _menuItemService.CreateMenuItemAsync(restaurantId, ownerId, request);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return CreatedAtAction(nameof(GetMenuItemById), new { id = item?.Id }, 
                new ApiResponse<MenuItemDto> { Success = true, Message = message, Data = item });
        }

        /// <summary>
        /// Update menu item (RestaurantOwner only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse<MenuItemDto>>> UpdateMenuItem(int id, [FromBody] UpdateMenuItemRequest request)
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message, item) = await _menuItemService.UpdateMenuItemAsync(id, ownerId, request);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse<MenuItemDto>
            {
                Success = true,
                Message = message,
                Data = item
            });
        }

        /// <summary>
        /// Delete menu item (RestaurantOwner only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse>> DeleteMenuItem(int id)
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message) = await _menuItemService.DeleteMenuItemAsync(id, ownerId);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse { Success = true, Message = message });
        }

        /// <summary>
        /// Update menu item availability (RestaurantOwner only)
        /// </summary>
        [HttpPatch("{id}/availability")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<ActionResult<ApiResponse>> UpdateMenuItemAvailability(int id, [FromBody] UpdateMenuItemAvailabilityRequest request)
        {
            var ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message) = await _menuItemService.UpdateAvailabilityAsync(id, ownerId, request.IsAvailable);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse { Success = true, Message = message });
        }
    }
}
