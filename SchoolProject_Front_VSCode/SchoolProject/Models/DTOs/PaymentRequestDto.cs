using SchoolProject.Models.Enums;

namespace SchoolProject.Models.DTOs;

public class PaymentRequestDto
{
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "RUB";
    public string Description { get; set; } = string.Empty;
    public PaymentType Type { get; set; } // Питание, Кружки, Взносы и т.д.
    public string? OrderId { get; set; } // ID заказа в вашей системе
    public Dictionary<string, string>? Metadata { get; set; }
}