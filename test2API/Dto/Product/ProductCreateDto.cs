// Dto/Product/ProductCreateDto.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Dto.Product
{
    public class ProductCreateDto
    {
        [Required, MaxLength(120)] public string Name { get; set; } = null!;
        [Required, MaxLength(1000)] public string Description { get; set; } = null!;
        [Range(0, double.MaxValue)] public decimal Price { get; set; }
        [Range(0, int.MaxValue)] public int Stock { get; set; }
    }
}