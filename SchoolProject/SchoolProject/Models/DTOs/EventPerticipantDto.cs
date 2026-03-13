namespace SchoolProject.Models.DTOs;
public class EventParticipantDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserClass { get; set; }
    public DateTime RegisteredAt { get; set; }
    public bool Attended { get; set; }
    public DateTime? AttendedAt { get; set; }
    public string? Notes { get; set; }
}
