using System.ComponentModel.DataAnnotations;

namespace TestExam.Api.Models
{
    public class Exam
    {
        public int Id { get; set; }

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
