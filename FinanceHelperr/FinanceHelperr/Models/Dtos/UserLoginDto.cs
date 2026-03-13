using System.ComponentModel.DataAnnotations;

namespace FinanceHelper.Models.Dtos;

public class UserLoginDto
{
    [Required(ErrorMessage = "Введите ваш Email")]
    [EmailAddress(ErrorMessage = "Некорректный формат почты")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Введите пароль")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; } = false;
}