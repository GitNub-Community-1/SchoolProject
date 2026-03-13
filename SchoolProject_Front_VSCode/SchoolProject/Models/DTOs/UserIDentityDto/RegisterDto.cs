using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos;

public class RegisterDto
{
    [Required(ErrorMessage = "Имя обязательно")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Фамилия обязательна")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "Логин обязателен")]
    public string Username { get; set; }

    [Required(ErrorMessage = "Пароль обязателен")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "Подтверждение пароля обязательно")]
    [Compare("Password", ErrorMessage = "Пароли не совпадают")]
    public string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Некорректный Email")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Телефон обязателен")]
    public string PhoneNumber { get; set; }
    public string? TelegramUsername { get; set; }
}