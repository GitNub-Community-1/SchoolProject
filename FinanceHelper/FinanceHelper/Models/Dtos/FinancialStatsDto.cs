namespace FinanceHelper.Models.Dtos;

public class FinancialStatsDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal NetProfit => TotalIncome - TotalExpense;
    
    // Сравнение с прошлым месяцем (в процентах)
    public decimal ExpenseDiffPercent { get; set; } 
    public decimal IncomeDiffPercent { get; set; }

    public List<TransactionDto> TopExpenses { get; set; }
    public List<TransactionDto> TopIncomes { get; set; }
}