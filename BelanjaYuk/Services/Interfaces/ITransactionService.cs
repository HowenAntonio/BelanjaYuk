using BelanjaYuk.DTOs.Transaction;

namespace BelanjaYuk.Services.Interfaces;

public interface ITransactionService
{
    Task<TransactionDto> CheckoutAsync(string userId, CheckoutDto dto);

    Task<List<TransactionDto>> GetTransactionsAsync(string userId);
}