namespace SchoolProject.Models.DTOs;

public class UpdateAnnouncementDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsUrgent { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public List<string>? TargetGroups { get; set; }
    public bool IsActive { get; set; }
}
