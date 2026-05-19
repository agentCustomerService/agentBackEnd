using agentCS.Domain.Enums;

namespace agentCS.Domain.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string PaymentMethod { get; set; } = "Unspecified";
        public string TransactionReference { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Foreign key
        public Order Order { get; set; } = null!;
        public ICollection<PaymentRefund> Refunds { get; set; } = new List<PaymentRefund>();
    }
}
