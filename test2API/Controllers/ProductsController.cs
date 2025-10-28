using test2API.Data;
using test2API.Dto.Product;
using test2API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EcommerceAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(AppDbContext context) : ControllerBase
{
    // Público: listado con filtros
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] int? companyId, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice)
    {
        var q = context.Products
            .Select(p => new ProductDto
            {
                Id = p.Id,
                CompanyId = p.CompanyId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                AvgRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : null,
                ReviewsCount = p.Reviews.Count
            })
            .AsQueryable();

        if (companyId.HasValue) q = q.Where(p => p.CompanyId == companyId.Value);
        if (minPrice.HasValue) q = q.Where(p => p.Price >= minPrice.Value);
        if (maxPrice.HasValue) q = q.Where(p => p.Price <= maxPrice.Value);

        return Ok(await q.ToListAsync());
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var p = await context.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                CompanyId = p.CompanyId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                AvgRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : null,
                ReviewsCount = p.Reviews.Count
            })
            .FirstOrDefaultAsync();

        return p is null ? NotFound() : Ok(p);
    }

    // Crea producto: CompanyId se toma del usuario autenticado (NO del body)
    [HttpPost]
    [Authorize(Roles = "Empresa")]
    public async Task<ActionResult<ProductDto>> Create(ProductCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var companyId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var p = new Product
        {
            CompanyId = companyId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };

        context.Products.Add(p);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = p.Id }, new ProductDto
        {
            Id = p.Id,
            CompanyId = p.CompanyId,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            AvgRating = null,
            ReviewsCount = 0
        });
    }

    // Solo el dueño puede actualizar
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Empresa")]
    public async Task<IActionResult> Update(int id, ProductCreateDto dto)
    {
        var companyId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var p = await context.Products.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId);
        if (p is null) return NotFound();

        p.Name = dto.Name;
        p.Description = dto.Description;
        p.Price = dto.Price;
        p.Stock = dto.Stock;

        await context.SaveChangesAsync();
        return NoContent();
    }

    // Solo el dueño puede borrar
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Empresa")]
    public async Task<IActionResult> Delete(int id)
    {
        var companyId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var p = await context.Products.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId);
        if (p is null) return NotFound();

        context.Products.Remove(p);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
