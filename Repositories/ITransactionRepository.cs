using CurrencyExchange.Models;

namespace CurrencyExchange.Repositories
{
    public interface ITransactionRepository
    {
        void Add(Transaction transaction);
        List<Transaction> GetUserTransactions(int userId);
        void Save();
    }
}
