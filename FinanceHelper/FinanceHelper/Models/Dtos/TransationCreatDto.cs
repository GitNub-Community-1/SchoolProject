using System.ComponentModel.DataAnnotations;
using FinanceHelper.Models.Enums;

public class TransactionCreateDto
{
    [Required(ErrorMessage = "Сумма обязательна")]
    [Range(0.01, 1000000, ErrorMessage = "Сумма должна быть больше нуля")]
    public decimal Amount { get; set; }

    [StringLength(200, ErrorMessage = "Комментарий слишком длинный")]
    public string? Comment { get; set; }
    public DateTime Timestamp { get; set; }
    public CategoryType Type { get; set; }
    [Required(ErrorMessage = "Выберите кошелек")]
    public int WalletId { get; set; }
    public int UserId { get; set; }
    [Required(ErrorMessage = "Выберите категорию")]
    public int CategoryId { get; set; }
}