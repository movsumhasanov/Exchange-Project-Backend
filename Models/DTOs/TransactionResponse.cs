using CurrencyExchange.Models.Enums;

namespace CurrencyExchange.Models.DTOs
{
    public class TransactionResponse
    {
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
        public decimal Rate { get; set; }
        public TransactionType Type { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
