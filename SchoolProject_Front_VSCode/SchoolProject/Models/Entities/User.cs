using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace FinanceHelper.Models.Entities;
public class User : IdentityUser<int>
{
    [Required(ErrorMessage = "Введите ваше имя")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 50 символов")]
    public string Fullname { get; set; }
    public string? TelegramUsername { get; set; }
    public string Role { get; set; } = "User";
}