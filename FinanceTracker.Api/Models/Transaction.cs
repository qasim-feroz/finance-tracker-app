namespace FinanceTracker.Api.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
