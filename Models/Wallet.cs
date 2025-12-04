namespace CurrencyExchange.Models
{
    public class Wallet
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string CurrencyCode { get; set; } // USD, EUR, PLN
        public decimal Amount { get; set; } = 0;
    }
}
