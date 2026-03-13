namespace SchoolProject.Models.DTOs;

public class UpdateNewsDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? PreviewImage { get; set; }
    public List<string>? Images { get; set; }
    public int CategoryId { get; set; }
    public bool IsPublished { get; set; }
    public List<string>? Tags { get; set; }
}