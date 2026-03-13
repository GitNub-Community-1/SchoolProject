using FinanceHelper.Models.Dtos;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public interface ITransactionService
{
   
    Task<Response<PagedResult<TransactionDto>>> GetTransactionsAsync(TransactionFilters filters);
    
    Task<Response<TransactionDto>> GetTransactionByIdAsync(int id);
    
    Task<Response<TransactionDto>> AddTransactionAsync(TransactionCreateDto dto, int userId);

    Task<Response<string>> DeleteTransactionAsync(int id);
    
    Task<Response<TransactionDto>> UpdateTransactionAsync(TransactionDto dto);
}