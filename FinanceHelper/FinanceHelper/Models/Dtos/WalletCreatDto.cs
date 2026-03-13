using System.ComponentModel.DataAnnotations;
using FinanceHelper.Models.Enums;
namespace FinanceHelper.Models.Dtos;
public class WalletCreateDto
{
    [Required(ErrorMessage = "Дайте название кошельку (например, 'Alif Visa')")]
    [StringLength(30, ErrorMessage = "Название слишком длинное")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите начальный баланс")]
    [Range(0, 1000000, ErrorMessage = "Баланс не может быть отрицательным или слишком огромным")]
    public decimal InitialBalance { get; set; }

    [Required(ErrorMessage = "Выберите валюту")]
    public Currency Currency { get; set; }

    [Required(ErrorMessage = "Выберите цвет для карты")]
    [RegularExpression("^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Некорректный формат цвета")]
    public string ColorHex { get; set; } = "#007AFF";
}