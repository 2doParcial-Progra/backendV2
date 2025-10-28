// Models/Order.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Models
{
    public enum OrderStatus { Nuevo = 0, Enviado = 1, Entregado = 2, Cancelado = 3 }

    public class Order
    {
        [Key] public int Id { get; set; }

        [Required] public int ClientId { get; set; }
        public User Client { get; set; } = null!;

        // Empresa dueña de los productos del pedido (asumimos un pedido por empresa)
        [Required] public int CompanyId { get; set; }
        public User Company { get; set; } = null!;

        [Required] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required] public OrderStatus Status { get; set; } = OrderStatus.Nuevo;

        public List<OrderItem> Items { get; set; } = new();
    }
}