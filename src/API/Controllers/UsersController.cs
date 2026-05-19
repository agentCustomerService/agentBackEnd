using agentCS.Application.DTOs;
using agentCS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace agentCS.API.Controllers
{
    /// <summary>
    /// Admin user management endpoints
    /// </summary>
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Get all users (Admin only)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(new ApiResponse<IEnumerable<UserDto>>
            {
                Success = true,
                Message = "Users retrieved successfully",
                Data = users
            });
        }

        /// <summary>
        /// Get user by ID (Admin only)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new ApiResponse { Success = false, Message = "User not found" });

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Message = "User retrieved successfully",
                Data = user
            });
        }

        /// <summary>
        /// Deactivate user (Admin only)
        /// </summary>
        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult<ApiResponse>> DeactivateUser(string id)
        {
            var (success, message) = await _userService.DeactivateUserAsync(id);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse { Success = true, Message = message });
        }

        /// <summary>
        /// Reactivate user (Admin only)
        /// </summary>
        [HttpPatch("{id}/reactivate")]
        public async Task<ActionResult<ApiResponse>> ReactivateUser(string id)
        {
            var (success, message) = await _userService.ReactivateUserAsync(id);

            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse { Success = true, Message = message });
        }
    }
}
