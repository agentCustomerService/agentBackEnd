using agentCS.Application.DTOs;
using agentCS.Domain.Entities;
using agentCS.Domain.Enums;
using agentCS.Domain.Interfaces;
using agentCS.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace agentCS.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRefundRepository _paymentRefundRepository;
        private readonly FoodOrderingDbContext _context;
        private readonly IMapper _mapper;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IOrderRepository orderRepository,
            IPaymentRefundRepository paymentRefundRepository,
            FoodOrderingDbContext context,
            IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _orderRepository = orderRepository;
            _paymentRefundRepository = paymentRefundRepository;
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            var payments = await _paymentRepository.GetAllAsync();
            return _mapper.Map<List<PaymentDto>>(payments);
        }

        public async Task<(bool Success, string Message, PaymentDto? Data)> GetPaymentByOrderAsync(
            string userId, int orderId, bool isAdmin)
        {
            var payment = await _paymentRepository.GetByOrderIdAsync(orderId);
            if (payment == null)
                return (false, "Payment not found", null);

            if (!isAdmin && payment.UserId != userId)
                return (false, "Unauthorized: You can only view your own payments", null);

            return (true, "Payment retrieved successfully", _mapper.Map<PaymentDto>(payment));
        }

        public async Task<(bool Success, string Message, PaymentDto? Data)> GetPaymentByIdAsync(
            string userId, int paymentId, bool isAdmin)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return (false, "Payment not found", null);

            if (!isAdmin && payment.UserId != userId)
                return (false, "Unauthorized: You can only view your own payments", null);

            return (true, "Payment retrieved successfully", _mapper.Map<PaymentDto>(payment));
        }

        public async Task<(bool Success, string Message, PaymentDto? Data)> ConfirmPaymentAsync(
            string customerId, int orderId)
        {
            var payment = await _paymentRepository.GetByOrderIdAsync(orderId);
            if (payment == null)
                return (false, "Payment not found", null);

            if (payment.UserId != customerId)
                return (false, "Unauthorized: You can only pay your own order", null);

            if (payment.Status == PaymentStatus.Paid)
                return (true, "Payment already completed", _mapper.Map<PaymentDto>(payment));

            if (payment.Status == PaymentStatus.Refunded || payment.Status == PaymentStatus.PartiallyRefunded)
                return (false, "Payment cannot be completed because it has already been refunded", null);

            var order = await _orderRepository.GetWithItemsAsync(payment.OrderId);
            if (order == null)
                return (false, "Order not found", null);

            if (order.Status == OrderStatus.Cancelled)
                return (false, "Cannot complete payment for a cancelled order", null);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                payment.Status = PaymentStatus.Paid;
                payment.PaymentMethod = "Card";
                payment.TransactionReference = Guid.NewGuid().ToString();
                payment.UpdatedAt = DateTime.UtcNow;

                await _paymentRepository.UpdateAsync(payment);

                if (order.Status == OrderStatus.Pending)
                {
                    order.Status = OrderStatus.Accepted;
                    order.UpdatedDate = DateTime.UtcNow;
                    await _orderRepository.UpdateAsync(order);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return (true, "Payment completed successfully", _mapper.Map<PaymentDto>(payment));
        }

        public async Task<(bool Success, string Message, PaymentDto? Data)> RefundPaymentAsync(
            string adminId, int paymentId, RefundRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
                return (false, "Refund reason is required", null);

            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return (false, "Payment not found", null);

            if (payment.Status != PaymentStatus.Paid)
                return (false, "Only paid payments can be refunded in full", null);

            var order = await _orderRepository.GetWithItemsAsync(payment.OrderId);
            if (order == null)
                return (false, "Order not found", null);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var refund = new PaymentRefund
                {
                    PaymentId = payment.Id,
                    Amount = payment.Amount,
                    Reason = request.Reason,
                    RefundedByAdminId = adminId,
                    CreatedAt = DateTime.UtcNow
                };

                await _paymentRefundRepository.AddAsync(refund);

                payment.Status = PaymentStatus.Refunded;
                payment.UpdatedAt = DateTime.UtcNow;
                await _paymentRepository.UpdateAsync(payment);

                if (order.Status != OrderStatus.Cancelled && order.Status != OrderStatus.Delivered)
                {
                    order.Status = OrderStatus.Cancelled;
                    order.UpdatedDate = DateTime.UtcNow;
                    await _orderRepository.UpdateAsync(order);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return (true, "Payment refunded successfully", _mapper.Map<PaymentDto>(payment));
        }

        public async Task<(bool Success, string Message, PaymentDto? Data)> PartialRefundPaymentAsync(
            string adminId, int paymentId, PartialRefundRequest request)
        {
            if (request.Amount <= 0)
                return (false, "Refund amount must be greater than zero", null);

            if (string.IsNullOrWhiteSpace(request.Reason))
                return (false, "Refund reason is required", null);

            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return (false, "Payment not found", null);

            if (payment.Status == PaymentStatus.Refunded)
                return (false, "Payment has already been fully refunded", null);

            if (payment.Status != PaymentStatus.Paid && payment.Status != PaymentStatus.PartiallyRefunded)
                return (false, "Only paid payments can be partially refunded", null);

            var refundedTotal = payment.Refunds?.Sum(r => r.Amount) ?? 0m;
            var remainingAmount = payment.Amount - refundedTotal;

            if (request.Amount > remainingAmount)
                return (false, "Refund amount cannot exceed the remaining payment amount", null);

            var order = await _orderRepository.GetWithItemsAsync(payment.OrderId);
            if (order == null)
                return (false, "Order not found", null);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var refund = new PaymentRefund
                {
                    PaymentId = payment.Id,
                    Amount = request.Amount,
                    Reason = request.Reason,
                    RefundedByAdminId = adminId,
                    CreatedAt = DateTime.UtcNow
                };

                await _paymentRefundRepository.AddAsync(refund);

                if (request.Amount == remainingAmount)
                {
                    payment.Status = PaymentStatus.Refunded;
                }
                else
                {
                    payment.Status = PaymentStatus.PartiallyRefunded;
                }

                payment.UpdatedAt = DateTime.UtcNow;
                await _paymentRepository.UpdateAsync(payment);

                if (order.Status != OrderStatus.Cancelled && order.Status != OrderStatus.Delivered)
                {
                    order.Status = OrderStatus.Cancelled;
                    order.UpdatedDate = DateTime.UtcNow;
                    await _orderRepository.UpdateAsync(order);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return (true, "Partial refund processed successfully", _mapper.Map<PaymentDto>(payment));
        }
    }
}
