namespace ExpenseTracker.API.DTO
{
    public class ExpenseDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime ExpenseDate { get; set; }
        public bool IsRecurring { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
