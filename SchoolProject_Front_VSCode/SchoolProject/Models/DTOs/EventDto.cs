// DTOs/EventDto.cs
namespace SchoolProject.Models.DTOs;

public class EventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public int EventTypeId { get; set; }
    public string EventTypeName { get; set; } = string.Empty;
    public string? Image { get; set; }
    public List<string>? Gallery { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsAllDay { get; set; }
    public string? Location { get; set; }
    public string? OnlineLink { get; set; }
    
    public int? MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public bool IsRegistrationRequired { get; set; }
    public DateTime? RegistrationDeadline { get; set; }
    
    public decimal? Price { get; set; }
    public string? PriceDescription { get; set; }
    
    public int CreatorId { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // Planned, Ongoing, Completed, Cancelled
    public bool IsPublished { get; set; }
    
    public List<string>? TargetGroups { get; set; } // Students, Teachers, Parents
    public List<string>? Tags { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Для текущего пользователя
    public bool IsUserRegistered { get; set; }
    public bool IsUserAttended { get; set; }
}