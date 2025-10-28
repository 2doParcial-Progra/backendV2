// Models/Product.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace test2API.Models
{
    public class Product
    {
        [Key] public int Id { get; set; }

        [Required, MaxLength(120)] public string Name { get; set; } = null!;
        [Required, MaxLength(1000)] public string Description { get; set; } = null!;
        [Column(TypeName = "decimal(18,2)")] public decimal Price { get; set; }
        [Range(0, int.MaxValue)] public int Stock { get; set; }

        // Dueño del producto (Empresa)
        [Required] public int CompanyId { get; set; }
        public User Company { get; set; } = null!;

        public List<Review> Reviews { get; set; } = new();
    }
}