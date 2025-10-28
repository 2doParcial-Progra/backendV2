// Dto/Order/OrderStatusUpdateDto.cs
using System.ComponentModel.DataAnnotations;
using test2API.Models;

namespace test2API.Dto.Order
{
    public class OrderStatusUpdateDto
    {
        [Required] public OrderStatus Status { get; set; }
    }
}