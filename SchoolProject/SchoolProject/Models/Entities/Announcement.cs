using FinanceHelper.Models.Entities;

namespace SchoolProject.Models.Entities;

public class Announcement
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    
    public int AuthorId { get; set; }
    public virtual User Author { get; set; }
    
    public bool IsUrgent { get; set; }
    public bool IsActive { get; set; }
    
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    
    public string? TargetGroups { get; set; } // JSON array
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}