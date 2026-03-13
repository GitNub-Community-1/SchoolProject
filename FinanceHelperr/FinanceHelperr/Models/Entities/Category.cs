using FinanceHelper.Models.Enums;

namespace FinanceHelper.Models.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Icon  { get; set; } 
    public CategoryType Type { get; set; }
    public bool IsSystem { get; set; }
}
