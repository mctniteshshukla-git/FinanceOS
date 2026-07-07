using Finance.Api.Data;
using Finance.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncomeCategoriesController : ControllerBase
{
    private readonly FinanceDbContext _context;

    public IncomeCategoriesController(FinanceDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IncomeCategory>>> Get()
    {
        return await _context.IncomeCategories.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IncomeCategory>> Get(int id)
    {
        var item = await _context.IncomeCategories.FindAsync(id);

        if (item == null)
            return NotFound();

        return item;
    }

    [HttpPost]
    public async Task<ActionResult<IncomeCategory>> Post(IncomeCategory item)
    {
        _context.IncomeCategories.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, IncomeCategory item)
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
        var item = await _context.IncomeCategories.FindAsync(id);

        if (item == null)
            return NotFound();

        _context.IncomeCategories.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}