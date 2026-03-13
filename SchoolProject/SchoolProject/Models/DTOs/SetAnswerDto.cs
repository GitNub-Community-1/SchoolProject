namespace SchoolProject.Models.DTOs;

// DTO для объединенного метода ответа
public class SetAnswerDto
{
    public int QuestionId { get; set; }
    public string? AnswerText { get; set; }
    public bool MarkAsAnsweredWithoutText { get; set; }
}