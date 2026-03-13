using FinanceHelper.Models.Enums;

namespace FinanceHelper.Models.Dtos;

public class CreatCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public CategoryType  Type { get; set; }
    public bool IsSystem { get; set; }
    public string ColorHex  { get; set; } = string.Empty;
}