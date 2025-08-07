using FinanceTracker.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Infrastructure.Database;

public class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options)
        : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Salary", Type = "Income" },
            new Category { Id = 2, Name = "Freelancing", Type = "Income" },
            new Category { Id = 3, Name = "Groceries", Type = "Expense" },
            new Category { Id = 4, Name = "Utilities", Type = "Expense" }
        );

        modelBuilder.Entity<Transaction>().HasData(
            new Transaction
            {
                Id = 1,
                Amount = 50000,
                Date = DateTime.SpecifyKind(new DateTime(2025, 7, 1), DateTimeKind.Utc),
                Description = "Monthly Salary",
                CategoryId = 1
            },
            new Transaction
            {
                Id = 2,
                Amount = 15000,
                Date = DateTime.SpecifyKind(new DateTime(2025, 7, 5), DateTimeKind.Utc),
                Description = "Freelance project",
                CategoryId = 2
            },
            new Transaction
            {
                Id = 3,
                Amount = 3000,
                Date = DateTime.SpecifyKind(new DateTime(2025, 7, 6), DateTimeKind.Utc),
                Description = "Grocery shopping",
                CategoryId = 3
            },
            new Transaction
            {
                Id = 4,
                Amount = 1200,
                Date = DateTime.SpecifyKind(new DateTime(2025, 7, 7), DateTimeKind.Utc),
                Description = "Electric bill",
                CategoryId = 4
            }
        );
    }
}
