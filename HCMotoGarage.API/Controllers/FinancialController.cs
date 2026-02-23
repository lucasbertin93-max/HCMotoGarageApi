using HCMotoGarage.API.Data;
using HCMotoGarage.API.Domain;
using HCMotoGarage.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCMotoGarage.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinancialController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FinancialController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FinancialTransactionResponse>>> GetAll(
            [FromQuery] string? type = null,
            [FromQuery] string? category = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            var query = _context.FinancialTransactions.AsQueryable();

            if (!string.IsNullOrEmpty(type))
                query = query.Where(t => t.Type == type);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(t => t.Category == category);

            if (startDate.HasValue)
                query = query.Where(t => t.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.Date <= endDate.Value.AddDays(1));

            var transactions = await query
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .ToListAsync();

            return Ok(transactions.Select(MapToResponse));
        }

        [HttpGet("summary")]
        public async Task<ActionResult<FinancialSummaryResponse>> GetSummary(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            var query = _context.FinancialTransactions.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(t => t.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.Date <= endDate.Value.AddDays(1));

            var transactions = await query.ToListAsync();

            var totalIncome = transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
            var totalExpense = transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);
            var incomeCount = transactions.Count(t => t.Type == "income");

            return Ok(new FinancialSummaryResponse
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                NetProfit = totalIncome - totalExpense,
                TransactionCount = transactions.Count,
                AverageTicket = incomeCount > 0 ? totalIncome / incomeCount : 0
            });
        }

        [HttpPost]
        public async Task<ActionResult<FinancialTransactionResponse>> Create(CreateFinancialTransactionRequest request)
        {
            var transaction = new FinancialTransaction
            {
                Type = request.Type,
                Category = request.Category,
                Description = request.Description,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                ReferenceId = request.ReferenceId,
                ReferenceType = request.ReferenceType,
                Date = request.Date ?? DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _context.FinancialTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = transaction.Id }, MapToResponse(transaction));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _context.FinancialTransactions.FindAsync(id);
            if (transaction == null) return NotFound();

            // Don't allow deleting auto-generated OS transactions
            if (transaction.ReferenceType == "service_order")
                return BadRequest(new { message = "Não é possível excluir lançamentos automáticos de O.S." });

            _context.FinancialTransactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Lançamento excluído." });
        }

        private static FinancialTransactionResponse MapToResponse(FinancialTransaction t) => new()
        {
            Id = t.Id,
            Type = t.Type,
            Category = t.Category,
            Description = t.Description,
            Amount = t.Amount,
            PaymentMethod = t.PaymentMethod,
            ReferenceId = t.ReferenceId,
            ReferenceType = t.ReferenceType,
            Date = t.Date,
            CreatedAt = t.CreatedAt
        };
    }
}
