using CurrencyExchange.Models;
using CurrencyExchange.Models.Enums;

namespace CurrencyExchange.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Users
            if (!context.Users.Any())
            {
                var user = new User
                {
                    Username = "testuser",
                    PasswordHash = PasswordHasher.Hash("password"),
                    Balance = 1000
                };
                context.Users.Add(user);
                context.SaveChanges();

                // Wallets
                var wallet = new Wallet
                {
                    UserId = user.Id,
                    CurrencyCode = "USD",
                    Amount = 0
                };
                context.Wallets.Add(wallet);
                context.SaveChanges();

                // Transactions
                context.Transactions.Add(new Transaction
                {
                    UserId = user.Id,
                    CurrencyCode = "USD",
                    Amount = 0,
                    Rate = 0,
                    Type = TransactionType.BUY
                });
                context.SaveChanges();
            }
        }
    }
}
