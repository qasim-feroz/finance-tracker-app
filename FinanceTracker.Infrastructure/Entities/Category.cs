namespace FinanceTracker.Infrastructure.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // "Income" or "Expense"
    
    public List<Transaction> Transactions { get; set; } = new();
}
