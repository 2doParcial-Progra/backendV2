// Dto/Order/OrderCreateDto.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Dto.Order
{
    public class OrderCreateDto
    {
        // Todos los productos del pedido deben pertenecer a la misma Empresa
        [Required] public int CompanyId { get; set; }
        [Required] public List<OrderItemRequestDto> Items { get; set; } = new();
    }
}