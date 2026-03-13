namespace SchoolProject.Models.Filters;

public class EventFilterDto
{
    public int? EventTypeId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SearchTerm { get; set; }
    public List<string>? TargetGroups { get; set; }
    public bool? OnlyUpcoming { get; set; }
    public bool? OnlyFree { get; set; }
    public string? Status { get; set; }
}