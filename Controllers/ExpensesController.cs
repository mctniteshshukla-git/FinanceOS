using Finance.Api.Data;
using Finance.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        private readonly FinanceDbContext _context;

        public ExpensesController(FinanceDbContext context)
        {
            _context = context;
        }

        // GET: api/Expenses
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Expenses.ToList());
        }

        // POST: api/Expenses
        [HttpPost]
        public IActionResult CreateExpense(Expense expense)
        {
            _context.Expenses.Add(expense);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetAll), new { id = expense.Id }, expense);
        }
    }
}