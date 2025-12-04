namespace CurrencyExchange.Models.DTOs
{
    public class ExchangeRequest
    {
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }   // USD, EUR
        public decimal Amount { get; set; }        // User wants to buy/sell
        public string Type { get; set; }           // BUY or SELL
    }
}
