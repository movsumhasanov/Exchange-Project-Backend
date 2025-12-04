using CurrencyExchange.Data;
using Microsoft.EntityFrameworkCore;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _db;

    public TransactionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task SaveTransactionAsync(int userId, string currency, decimal amount, decimal rate, string type)
    {
        var tx = new Transaction
        {
            UserId = userId,
            Currency = currency,
            Amount = amount,
            Rate = rate,
            Type = type
        };

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<object>> GetUserTransactionsAsync(int userId)
    {
        return await _db.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Id)
            .ToListAsync();
    }
}
