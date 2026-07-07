using Finance.Api.Models;
using Finance.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncomesController : ControllerBase
    {
        private readonly IIncomeService _incomeService;

        public IncomesController(IIncomeService incomeService)
        {
            _incomeService = incomeService;
        }

        // GET: api/Incomes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Income>>> GetIncomes()
        {
            var incomes = await _incomeService.GetAllAsync();
            return Ok(incomes);
        }

        // GET: api/Incomes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Income>> GetIncome(int id)
        {
            var income = await _incomeService.GetByIdAsync(id);

            if (income == null)
                return NotFound();

            return Ok(income);
        }

        // POST: api/Incomes
        [HttpPost]
        public async Task<ActionResult<Income>> PostIncome(Income income)
        {
            var createdIncome = await _incomeService.CreateAsync(income);

            return CreatedAtAction(
                nameof(GetIncome),
                new { id = createdIncome.Id },
                createdIncome);
        }

        // PUT: api/Incomes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIncome(int id, Income income)
        {
            if (id != income.Id)
                return BadRequest();

            var updated = await _incomeService.UpdateAsync(id, income);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/Incomes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIncome(int id)
        {
            var deleted = await _incomeService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}