
namespace SchoolProject.Models.Entities;

public class NewsCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    
    public virtual List<News> News { get; set; } = new();
}

