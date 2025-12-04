using CurrencyExchange.Models;

namespace CurrencyExchange.Repositories
{
    public interface IWalletRepository
    {
        Wallet GetUserCurrencyWallet(int userId, string currencyCode);
        void Add(Wallet wallet);
        void Update(Wallet wallet);
        void Save();
    }
}
