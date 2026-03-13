namespace SchoolProject.Models.DTOs;

public class DocumentInfoDto
{
    public string FileName { get; set; } = string.Empty;
    public int ChunksCount { get; set; }
    public DateTime LastProcessed { get; set; }
    public string Status { get; set; } = string.Empty;
}