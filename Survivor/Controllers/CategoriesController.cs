using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Survivor.Data;
using Survivor.Models;

namespace Survivor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly SurvivorDbContext _dbContext;

    public CategoriesController(SurvivorDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET /api/categories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetAll()
    {
        var categories = await _dbContext.Categories
            .AsNoTracking()
            .ToListAsync();
        return Ok(categories);
    }

    // GET /api/categories/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> GetById(int id)
    {
        var category = await _dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return NotFound(new { message = "Kategori bulunamadı." });
        }

        return Ok(category);
    }

    // POST /api/categories
    [HttpPost]
    public async Task<ActionResult<Category>> Create([FromBody] Category category)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        category.CreatedDate = DateTime.UtcNow;
        _dbContext.Categories.Add(category);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    // PUT /api/categories/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category update)
    {
        var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return NotFound(new { message = "Kategori bulunamadı." });
        }

        category.Name = update.Name;
        category.ModifiedDate = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/categories/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return NotFound(new { message = "Kategori bulunamadı." });
        }

        category.IsDeleted = true;
        category.ModifiedDate = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }
}


