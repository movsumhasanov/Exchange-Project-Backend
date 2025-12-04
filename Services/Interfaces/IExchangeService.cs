public interface IExchangeService
{
    Task<decimal> GetCurrentRateAsync(string currencyCode);
    Task<decimal> GetHistoricalRateAsync(string currencyCode, DateTime date);
    Task<bool> BuyCurrencyAsync(int userId, string currency, decimal amount);
    Task<bool> SellCurrencyAsync(int userId, string currency, decimal amount);
}
