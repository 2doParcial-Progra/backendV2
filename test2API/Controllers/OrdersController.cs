// Controllers/OrdersController.cs
using System.Security.Claims;
using test2API.Data;
using test2API.Dto.Order;
using test2API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace test2API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController(AppDbContext context) : ControllerBase
{
    // Cliente: crear pedido (descuenta stock si todo ok; si falta stock en cualquiera, no crea)
    [HttpPost]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> Create(OrderCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Validar que todos los productos existan, pertenezcan a esa empresa y tengan stock
        var productIds = dto.Items.Select(i => i.ProductId).ToList();
        var products = await context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        if (products.Count != productIds.Count)
            return BadRequest("Uno o más productos no existen.");

        if (products.Values.Any(p => p.CompanyId != dto.CompanyId))
            return BadRequest("Todos los productos del pedido deben pertenecer a la misma empresa.");

        // Chequear stock
        foreach (var item in dto.Items)
        {
            var p = products[item.ProductId];
            if (item.Quantity > p.Stock)
                return BadRequest($"Stock insuficiente para el producto {p.Name} (id {p.Id}).");
        }

        // Transacción: descontar stock + crear pedido + items
        using var trx = await context.Database.BeginTransactionAsync();
        try
        {
            foreach (var item in dto.Items)
            {
                var p = products[item.ProductId];
                p.Stock -= item.Quantity;
            }

            var order = new Order
            {
                ClientId = clientId,
                CompanyId = dto.CompanyId,
                Status = OrderStatus.Nuevo,
                CreatedAt = DateTime.UtcNow
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            var items = dto.Items.Select(i => new OrderItem
            {
                OrderId = order.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = products[i.ProductId].Price
            });

            context.OrderItems.AddRange(items);
            await context.SaveChangesAsync();

            await trx.CommitAsync();
            return Ok(new { orderId = order.Id });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    // Cliente: ver historial
    [HttpGet("my")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetMyOrders()
    {
        var clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var data = await context.Orders
            .Where(o => o.ClientId == clientId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                ClientId = o.ClientId,
                CompanyId = o.CompanyId,
                CreatedAt = o.CreatedAt,
                Status = o.Status,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            })
            .ToListAsync();

        return Ok(data);
    }

    // Empresa: ver pedidos recibidos
    [HttpGet("received")]
    [Authorize(Roles = "Empresa")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetReceived()
    {
        var companyId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var data = await context.Orders
            .Where(o => o.CompanyId == companyId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                ClientId = o.ClientId,
                CompanyId = o.CompanyId,
                CreatedAt = o.CreatedAt,
                Status = o.Status,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            })
            .ToListAsync();

        return Ok(data);
    }

    // Empresa: cambiar estado
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Empresa")]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatusUpdateDto dto)
    {
        var companyId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId);
        if (order is null) return NotFound();

        order.Status = dto.Status;
        await context.SaveChangesAsync();
        return Ok();
    }
}
