// Dto/Product/ProductDto.cs
namespace test2API.Dto.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public double? AvgRating { get; set; }
        public int ReviewsCount { get; set; }
    }
}