using CurrencyExchange.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

public class ExchangeService : IExchangeService
{
    private readonly AppDbContext _db;
    private readonly HttpClient _http;

    public ExchangeService(AppDbContext db, HttpClient http)
    {
        _db = db;
        _http = http;
    }

    public async Task<decimal> GetCurrentRateAsync(string currencyCode)
    {
        var url = $"https://api.nbp.pl/api/exchangerates/rates/A/{currencyCode}/?format=json";
        var result = await _http.GetFromJsonAsync<NbpResponse>(url);

        return result.Rates.First().Mid;
    }

    public async Task<decimal> GetHistoricalRateAsync(string currencyCode, DateTime date)
    {
        var formatted = date.ToString("yyyy-MM-dd");
        var url = $"https://api.nbp.pl/api/exchangerates/rates/A/{currencyCode}/{formatted}/?format=json";
        var result = await _http.GetFromJsonAsync<NbpResponse>(url);

        return result.Rates.First().Mid;
    }

    public async Task<bool> BuyCurrencyAsync(int userId, string currency, decimal amount)
    {
        var rate = await GetCurrentRateAsync(currency);
        var cost = amount * rate;

        var user = await _db.Users.Include(x => x.Wallet).FirstOrDefaultAsync(x => x.Id == userId);
        if (user.Wallet.BaseBalance < cost) return false;

        user.Wallet.BaseBalance -= cost;
        user.Wallet.Add(currency, amount);

        _db.Transactions.Add(new Transaction
        {
            UserId = userId,
            Currency = currency,
            Amount = amount,
            Rate = rate,
            Type = "BUY"
        });

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SellCurrencyAsync(int userId, string currency, decimal amount)
    {
        var rate = await GetCurrentRateAsync(currency);
        var user = await _db.Users.Include(x => x.Wallet).FirstOrDefaultAsync(x => x.Id == userId);

        if (!user.Wallet.HasEnough(currency, amount)) return false;

        user.Wallet.Remove(currency, amount);
        user.Wallet.BaseBalance += amount * rate;

        _db.Transactions.Add(new Transaction
        {
            UserId = userId,
            Currency = currency,
            Amount = amount,
            Rate = rate,
            Type = "SELL"
        });

        await _db.SaveChangesAsync();
        return true;
    }
}
