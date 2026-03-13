// Models/Entities/News.cs

using FinanceHelper.Models.Entities;

namespace SchoolProject.Models.Entities;

public class News
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? PreviewImage { get; set; }
    public string? Images { get; set; } // JSON array
    
    public int CategoryId { get; set; }
    public virtual NewsCategory Category { get; set; }
    
    public int AuthorId { get; set; }
    public virtual User Author { get; set; }
    
    public int Views { get; set; }
    public bool IsPinned { get; set; }
    public bool IsPublished { get; set; }
    public string? Tags { get; set; } // JSON array
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
}