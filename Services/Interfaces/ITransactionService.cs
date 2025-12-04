public interface ITransactionService
{
    Task SaveTransactionAsync(int userId, string currency, decimal amount, decimal rate, string type);
    Task<IEnumerable<object>> GetUserTransactionsAsync(int userId);
}
