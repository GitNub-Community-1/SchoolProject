
using FinanceHelper.Models.Entities;
using SchoolProject.Models.Enums;

namespace SchoolProject.Models.Entities;

public class Payment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public virtual User User { get; set; }
    
    public string OrderId { get; set; } = string.Empty;
    public string? ProviderPaymentId { get; set; }
    
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "RUB";
    
    public string Status { get; set; } = "PENDING"; // PENDING, PAID, CANCELLED, REFUNDED
    public PaymentType Type { get; set; }  // Meal, Club, ParentFee
    
    public string Description { get; set; } = string.Empty;
    public string? Metadata { get; set; } // JSON с доп. данными
    
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    
    public string? ReceiptUrl { get; set; }
}