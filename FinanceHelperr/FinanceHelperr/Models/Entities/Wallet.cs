using FinanceHelper.Models.Enums;

namespace FinanceHelper.Models.Entities;

public class Wallet
{
    public  int Id { get; set; }
    public string Name { get; set; }
    public decimal Balance { get; set; }
    public Currency Currency { get; set; }
    public string ColorHex { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public List<Transaction> Transactions { get; set; }
}