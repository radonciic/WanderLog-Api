using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Net.Http.Json;
using WonderLog.Domain;
using WonderLog.Infrastructure;
using WonderLog.Infrastructure.Settings;

public class ExchangeRateCacheRepository : RepositoryBase<ExchangeRateCache>, IExchangeRateCacheRepository
{
    private readonly HttpClient _httpClient;

    public ExchangeRateCacheRepository(IOptions<MongoDbSettings> settings, HttpClient httpClient) : base(settings)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetOrFetchRateAsync(string fromCurrency, string toCurrency, DateTime date)
    {
        var dateOnly = date.Date;
        if (fromCurrency == toCurrency)
            return 1;

        var cached = await _collection
            .Find(x => x.FromCurrency == fromCurrency && x.ToCurrency == toCurrency && x.Date == dateOnly)
            .FirstOrDefaultAsync();
        if (cached != null)
            return cached.Rate;

        var url = $"https://api.frankfurter.dev/v2/rate/{fromCurrency}/{toCurrency}?date={dateOnly:yyyy-MM-dd}";
        var response = await _httpClient.GetFromJsonAsync<FrankfurterRateResponse>(url);

        if (response == null)
            throw new Exception($"Kurs nije pronađen za {fromCurrency} -> {toCurrency} na dan {dateOnly:yyyy-MM-dd}");

        await _collection.InsertOneAsync(new ExchangeRateCache
        {
            Id = Guid.NewGuid(),
            FromCurrency = fromCurrency,
            ToCurrency = toCurrency,
            Date = dateOnly,
            Rate = response.Rate
        });

        return response.Rate;
    }

    public class FrankfurterRateResponse
    {
        public string? Date { get; set; }
        public string? Base { get; set; }
        public string? Quote { get; set; }
        public decimal Rate { get; set; }
    }
}