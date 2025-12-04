using CurrencyExchange.Data;
using CurrencyExchange.Models;
using System.Linq;

namespace CurrencyExchange.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly ApplicationDbContext _context;

        public WalletRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Wallet GetUserCurrencyWallet(int userId, string currencyCode)
        {
            return _context.Wallets
                .FirstOrDefault(w => w.UserId == userId && w.CurrencyCode == currencyCode);
        }

        public void Add(Wallet wallet)
        {
            _context.Wallets.Add(wallet);
        }

        public void Update(Wallet wallet)
        {
            _context.Wallets.Update(wallet);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
