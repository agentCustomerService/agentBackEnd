namespace agentCS.Domain.Entities
{
    public class PaymentRefund
    {
        public int Id { get; set; }
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string RefundedByAdminId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Payment Payment { get; set; } = null!;
    }
}
