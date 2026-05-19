using agentCS.Application.DTOs;
using agentCS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace agentCS.API.Controllers
{
    /// <summary>
    /// Admin payment management and refund endpoints
    /// </summary>
    [ApiController]
    [Route("api/admin/payments")]
    [Authorize(Roles = "Admin")]
    public class AdminPaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public AdminPaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        /// <summary>
        /// Get all payments in the system (Admin only)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<PaymentDto>>>> GetAllPayments()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(new ApiResponse<IEnumerable<PaymentDto>>
            {
                Success = true,
                Message = "Payments retrieved successfully",
                Data = payments
            });
        }

        /// <summary>
        /// Process full refund for a payment (Admin only)
        /// </summary>
        [HttpPost("{paymentId}/refund")]
        public async Task<ActionResult<ApiResponse<PaymentDto>>> RefundPayment(int paymentId, [FromBody] RefundRequest request)
        {
            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var (success, message, payment) = await _paymentService.RefundPaymentAsync(adminId, paymentId, request);
            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse<PaymentDto> { Success = true, Message = message, Data = payment });
        }

        /// <summary>
        /// Process partial refund for a payment (Admin only)
        /// </summary>
        [HttpPost("{paymentId}/partial-refund")]
        public async Task<ActionResult<ApiResponse<PaymentDto>>> PartialRefundPayment(int paymentId, [FromBody] PartialRefundRequest request)
        {
            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var (success, message, payment) = await _paymentService.PartialRefundPaymentAsync(adminId, paymentId, request);
            if (!success)
                return BadRequest(new ApiResponse { Success = false, Message = message });

            return Ok(new ApiResponse<PaymentDto> { Success = true, Message = message, Data = payment });
        }
    }
}
