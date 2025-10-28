// Controllers/ReviewsController.cs
using System.Security.Claims;
using test2API.Data;
using test2API.Dto.Review;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test2API.Models;

namespace test2API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReviewsController(AppDbContext context) : ControllerBase
{
    // Cliente deja reseña si el producto fue comprado por él en un pedido ENTREGADO
    [HttpPost]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> Create(ReviewCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // ¿Existe producto?
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId);
        if (product is null) return NotFound("Producto no encontrado");

        // ¿Compró el cliente ese producto en un pedido ENTREGADO?
        var delivered = await context.Orders
            .Where(o => o.ClientId == clientId && o.Status == OrderStatus.Entregado)
            .AnyAsync(o => o.Items.Any(i => i.ProductId == dto.ProductId));

        if (!delivered) return BadRequest("Solo puedes reseñar productos comprados y entregados.");

        // ¿Ya existe reseña del mismo cliente para este producto?
        var exists = await context.Reviews.AnyAsync(r => r.ProductId == dto.ProductId && r.ClientId == clientId);
        if (exists) return BadRequest("Ya dejaste una reseña para este producto.");

        var r = new Review
        {
            ProductId = dto.ProductId,
            ClientId = clientId,
            Rating = dto.Rating,
            Comment = dto.Comment
        };

        context.Reviews.Add(r);
        await context.SaveChangesAsync();
        return Ok(new { reviewId = r.Id });
    }

    // Público: ver reseñas de un producto
    [HttpGet("product/{productId:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetByProduct(int productId)
    {
        var data = await context.Reviews
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ClientId = r.ClientId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(data);
    }
}
