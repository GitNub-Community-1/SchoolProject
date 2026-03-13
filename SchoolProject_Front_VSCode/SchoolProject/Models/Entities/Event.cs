using FinanceHelper.Models.Entities;

namespace SchoolProject.Models.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    
    public int EventTypeId { get; set; }
    public virtual EventType? EventType { get; set; }
    
    public string? Image { get; set; }
    public string? Gallery { get; set; } // JSON array
    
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
    
    public int CreatorId { get; set; }
    public virtual User? Creator { get; set; }
    
    public string Status { get; set; } = "Planned"; // Planned, Ongoing, Completed, Cancelled
    public bool IsPublished { get; set; } = true;
    
    public string? TargetGroups { get; set; } // JSON array: ["Students", "Teachers", "Parents"]
    public string? Tags { get; set; } // JSON array
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual List<EventParticipant>? Participants { get; set; }
}