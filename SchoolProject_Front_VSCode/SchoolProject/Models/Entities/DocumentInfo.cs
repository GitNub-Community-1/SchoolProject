
namespace SchoolProject.Models.Entities;

public class DocumentInfo
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileHash { get; set; } = string.Empty;
    public DateTime LastProcessed { get; set; }
    public int ChunksCount { get; set; }
}