namespace FinanceTracker.Api.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!; // e.g., "Income" or "Expense"

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
