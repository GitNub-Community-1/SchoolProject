namespace SchoolProject.Models.DTOs;

public class QuestionCreatDto
{
    public string Title { get; set; }
    public string QuestionText { get; set; }
    public string? Answer { get; set; }
    public int? UserId { get; set; }
    public Guid? UserGuid { get; set; }
    public bool IsAnswered { get; set; } = false;
}