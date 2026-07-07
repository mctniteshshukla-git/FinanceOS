using Finance.Api.Data;
using Finance.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpenseCategoriesController : ControllerBase
{
    private readonly FinanceDbContext _context;

    public ExpenseCategoriesController(FinanceDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseCategory>>> Get()
    {
        return await _context.ExpenseCategories.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExpenseCategory>> Get(int id)
    {
        var item = await _context.ExpenseCategories.FindAsync(id);

        if (item == null)
            return NotFound();

        return item;
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseCategory>> Post(ExpenseCategory item)
    {
        _context.ExpenseCategories.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, ExpenseCategory item)
    {
        if (id != item.Id)
            return BadRequest();

        _context.Entry(item).State = EntityState.Modified;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.ExpenseCategories.FindAsync(id);

        if (item == null)
            return NotFound();

        _context.ExpenseCategories.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}