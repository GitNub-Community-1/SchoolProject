using FinanceHelper.Models.Entities;

namespace SchoolProject.Models.Entities;

public class EventParticipant
{
    public int Id { get; set; }
    
    public int EventId { get; set; }
    public virtual Event? Event { get; set; }
    
    public int UserId { get; set; }
    public virtual User? User { get; set; }
    
    public DateTime RegisteredAt { get; set; }
    public bool IsWaitlist { get; set; } // В листе ожидания
    public bool Attended { get; set; }
    public DateTime? AttendedAt { get; set; }
    public string? Notes { get; set; }
}