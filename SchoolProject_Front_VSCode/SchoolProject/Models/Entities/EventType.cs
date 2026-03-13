namespace SchoolProject.Models.Entities;

public class EventType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string? Color { get; set; }
    
    // Navigation properties
    public virtual List<Event>? Events { get; set; }
}