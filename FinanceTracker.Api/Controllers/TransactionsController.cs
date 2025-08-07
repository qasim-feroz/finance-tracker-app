using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceTracker.Infrastructure.Database;
using FinanceTracker.Api.Models;

namespace FinanceTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly FinanceDbContext _context;

        public TransactionsController(FinanceDbContext context)
        {
            _context = context;
        }

        // GET: api/transactions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .ToListAsync();

            // Map from Entity to API Model
            var result = transactions.Select(t => new Transaction
            {
                Id = t.Id,
                Description = t.Description,
                Amount = t.Amount,
                Date = t.Date,
                CategoryId = t.CategoryId,
                Category = new Category
                {
                    Id = t.Category.Id,
                    Name = t.Category.Name
                }
            });

            return Ok(result);
        }

        // POST: api/transactions
        [HttpPost]
        public async Task<ActionResult<Transaction>> PostTransaction(Transaction transactionDto)
        {
            // You might want to validate if category exists here (optional)

            var entity = new Infrastructure.Entities.Transaction
            {
                Description = transactionDto.Description,
                Amount = transactionDto.Amount,
                Date = transactionDto.Date,
                CategoryId = transactionDto.CategoryId
            };

            _context.Transactions.Add(entity);
            await _context.SaveChangesAsync();

            // Manually map back to DTO for response
            transactionDto.Id = entity.Id;

            return CreatedAtAction(nameof(GetTransactions), new { id = entity.Id }, transactionDto);
        }
    }
}
