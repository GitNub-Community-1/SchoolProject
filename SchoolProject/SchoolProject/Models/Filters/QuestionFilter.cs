namespace SchoolProject.Models.Filters;

public class QuestionFilter
{
    public int? Id { get; set; }
    public string? Title { get; set; }
    public string? QuestionText { get; set; }
    public string? Answer { get; set; }
    public int? UserId { get; set; }
    public Guid? UserGuid { get; set; }
    public bool? IsAnswered { get; set; } = false;
}