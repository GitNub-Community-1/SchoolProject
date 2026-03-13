namespace SchoolProject.Models.DTOs;

public class PaymentResponseDto
{
    public string PaymentId { get; set; } = string.Empty;
    public string PaymentUrl { get; set; } = string.Empty; // Ссылка на оплату
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string QrCode { get; set; } = string.Empty; // Для СБП
}