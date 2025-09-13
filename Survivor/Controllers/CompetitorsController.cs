using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Survivor.Data;
using Survivor.Models;

namespace Survivor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompetitorsController : ControllerBase
{
    private readonly SurvivorDbContext _dbContext;

    public CompetitorsController(SurvivorDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET /api/competitors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Competitor>>> GetAll()
    {
        var competitors = await _dbContext.Competitors
            .AsNoTracking()
            .Include(c => c.Category)
            .ToListAsync();
        return Ok(competitors);
    }

    // GET /api/competitors/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Competitor>> GetById(int id)
    {
        var competitor = await _dbContext.Competitors
            .AsNoTracking()
            .Include(c => c.Category)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (competitor is null)
        {
            return NotFound(new { message = "Yarışmacı bulunamadı." });
        }
        return Ok(competitor);
    }

    // GET /api/competitors/categories/{categoryId}
    [HttpGet("categories/{categoryId:int}")]
    public async Task<ActionResult<IEnumerable<Competitor>>> GetByCategoryId(int categoryId)
    {
        var exists = await _dbContext.Categories.AnyAsync(c => c.Id == categoryId);
        if (!exists)
        {
            return NotFound(new { message = "Kategori bulunamadı." });
        }

        var competitors = await _dbContext.Competitors
            .AsNoTracking()
            .Where(c => c.CategoryId == categoryId)
            .ToListAsync();
        return Ok(competitors);
    }

    // POST /api/competitors
    [HttpPost]
    public async Task<ActionResult<Competitor>> Create([FromBody] Competitor competitor)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var categoryExists = await _dbContext.Categories.AnyAsync(c => c.Id == competitor.CategoryId);
        if (!categoryExists)
        {
            return BadRequest(new { message = "Geçersiz kategori Id." });
        }

        competitor.CreatedDate = DateTime.UtcNow;
        _dbContext.Competitors.Add(competitor);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = competitor.Id }, competitor);
    }

    // PUT /api/competitors/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Competitor update)
    {
        var competitor = await _dbContext.Competitors.FirstOrDefaultAsync(c => c.Id == id);
        if (competitor is null)
        {
            return NotFound(new { message = "Yarışmacı bulunamadı." });
        }

        if (!await _dbContext.Categories.AnyAsync(c => c.Id == update.CategoryId))
        {
            return BadRequest(new { message = "Geçersiz kategori Id." });
        }

        competitor.FirstName = update.FirstName;
        competitor.LastName = update.LastName;
        competitor.CategoryId = update.CategoryId;
        competitor.ModifiedDate = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/competitors/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var competitor = await _dbContext.Competitors.FirstOrDefaultAsync(c => c.Id == id);
        if (competitor is null)
        {
            return NotFound(new { message = "Yarışmacı bulunamadı." });
        }

        competitor.IsDeleted = true;
        competitor.ModifiedDate = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }
}


