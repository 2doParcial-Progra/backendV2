// Dto/Review/ReviewCreateDto.cs
using System.ComponentModel.DataAnnotations;

namespace test2API.Dto.Review
{
    public class ReviewCreateDto
    {
        [Required] public int ProductId { get; set; }
        [Range(1,5)] public int Rating { get; set; }
        [MaxLength(1000)] public string? Comment { get; set; }
    }
}