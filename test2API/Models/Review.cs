// Models/Review.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Models
{
    public class Review
    {
        [Key] public int Id { get; set; }

        [Required] public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required] public int ClientId { get; set; }
        public User Client { get; set; } = null!;

        [Range(1,5)] public int Rating { get; set; }
        [MaxLength(1000)] public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}