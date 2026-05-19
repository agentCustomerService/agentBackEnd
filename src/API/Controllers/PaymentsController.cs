using agentCS.Application.DTOs;
using agentCS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace agentCS.API.Controllers
{
    /// <summary>
    /// Payment processing and tracking endpoints
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        /// <summary>
        /// Get payment by order ID (Customer or Admin)
        /// </summary>
        [HttpGet("order/{orderId}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<PaymentDto>>> GetPaymentByOrder(int orderId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");

            var (success, message, payment) = await _paymentService.GetPaymentByOrderAsync(userId, orderId, isAdmin);
            if (!success)
            {
                if (message.Contains("Unauthorized"))
                    return Forbid();

                if (message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound(new ApiResponse { Success = false, Message = message });

                return BadRequest(new ApiResponse { Success = false, Message = message });
            }

            return Ok(new ApiResponse<PaymentDto> { Success = true, Message = message, Data = payment });
        }

        /// <summary>
        /// Get payment by payment ID (Customer or Admin)
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<PaymentDto>>> GetPaymentById(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");

            var (success, message, payment) = await _paymentService.GetPaymentByIdAsync(userId, id, isAdmin);
            if (!success)
            {
                if (message.Contains("Unauthorized"))
                    return Forbid();

                if (message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound(new ApiResponse { Success = false, Message = message });

                return BadRequest(new ApiResponse { Success = false, Message = message });
            }

            return Ok(new ApiResponse<PaymentDto> { Success = true, Message = message, Data = payment });
        }

        /// <summary>
        /// Process payment for an order (Customer only)
        /// </summary>
        [HttpPost("{orderId}/pay")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<ApiResponse<PaymentDto>>> PayOrder(int orderId)
        {
            var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var (success, message, payment) = await _paymentService.ConfirmPaymentAsync(customerId, orderId);
            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse<PaymentDto> { Success = true, Message = message, Data = payment });
        }
    }
}
