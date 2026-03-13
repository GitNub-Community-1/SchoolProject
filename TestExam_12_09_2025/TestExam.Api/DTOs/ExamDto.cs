namespace TestExam.Api.DTOs
{
    public class ExamDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime Date { get; set; }
        public int MaxScore { get; set; }
    }
}
