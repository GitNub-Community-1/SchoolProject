namespace SchoolProject.Models.DTOs;

public class CreateNewsDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? PreviewImage { get; set; }
    public List<string>? Images { get; set; }
    public int CategoryId { get; set; }
    public bool IsPublished { get; set; } = true;
    public List<string>? Tags { get; set; }
}