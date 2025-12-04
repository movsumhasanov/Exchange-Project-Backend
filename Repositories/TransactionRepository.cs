using CurrencyExchange.Data;
using CurrencyExchange.Models;
using System.Linq;

namespace CurrencyExchange.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
        }

        public List<Transaction> GetUserTransactions(int userId)
        {
            return _context.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
