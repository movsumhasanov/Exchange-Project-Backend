namespace CurrencyExchange.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }
        public string PasswordHash { get; set; }

        // Main balance in PLN
        public decimal Balance { get; set; } = 0;

        public ICollection<Wallet> Wallets { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}
