using System.ComponentModel.DataAnnotations;

namespace TestExam.Api.DTOs
{
    public class CreateExamDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public DateTime Date { get; set; }

        [Range(0, 1000)]
        public int MaxScore { get; set; }
    }
}
