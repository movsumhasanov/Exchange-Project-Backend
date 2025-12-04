using System.Net.Http.Json;
using CurrencyExchange.Models;

public class NbpApiClient
{
    private readonly HttpClient _http;

    public NbpApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<decimal> GetCurrentRateAsync(string currencyCode)
    {
        var url = $"https://api.nbp.pl/api/exchangerates/rates/A/{currencyCode}/?format=json";
        var response = await _http.GetFromJsonAsync<NbpResponse>(url);
        return response.Rates.First().Mid;
    }

    public async Task<decimal> GetHistoricalRateAsync(string currencyCode, DateTime date)
    {
        var formatted = date.ToString("yyyy-MM-dd");
        var url = $"https://api.nbp.pl/api/exchangerates/rates/A/{currencyCode}/{formatted}/?format=json";
        var response = await _http.GetFromJsonAsync<NbpResponse>(url);
        return response.Rates.First().Mid;
    }
}

// Helper class for deserialization
public class NbpResponse
{
    public string Table { get; set; }
    public string Currency { get; set; }
    public string Code { get; set; }
    public List<NbpRate> Rates { get; set; }
}

public class NbpRate
{
    public string No { get; set; }
    public DateTime EffectiveDate { get; set; }
    public decimal Mid { get; set; }
}
