namespace SchoolProject.Models.DTOs;

public class AnnouncementDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public bool IsUrgent { get; set; }
    public bool IsActive { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public List<string>? TargetGroups { get; set; } // Ученики, Учителя, Родители
    public DateTime CreatedAt { get; set; }
}
