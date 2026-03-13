namespace SchoolProject.Models.DTOs;

public class UpdateEventDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public int EventTypeId { get; set; }
    public string? Image { get; set; }
    public List<string>? Gallery { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsAllDay { get; set; }
    public string? Location { get; set; }
    public string? OnlineLink { get; set; }
    
    public int? MaxParticipants { get; set; }
    public bool IsRegistrationRequired { get; set; }
    public DateTime? RegistrationDeadline { get; set; }
    
    public decimal? Price { get; set; }
    public string? PriceDescription { get; set; }
    
    public List<string>? TargetGroups { get; set; }
    public List<string>? Tags { get; set; }
    public bool IsPublished { get; set; }
    public string Status { get; set; } = string.Empty;
}
