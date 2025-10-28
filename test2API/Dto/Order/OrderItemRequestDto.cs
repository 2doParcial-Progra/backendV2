// Dto/Order/OrderItemRequestDto.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Dto.Order
{
    public class OrderItemRequestDto
    {
        [Required] public int ProductId { get; set; }
        [Range(1, int.MaxValue)] public int Quantity { get; set; }
    }
}