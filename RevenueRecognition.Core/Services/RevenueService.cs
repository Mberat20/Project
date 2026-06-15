using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;

namespace RevenueRecognition.Core.Services;

public class RevenueService
{
    private readonly AppDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;

    public RevenueService(AppDbContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<decimal> GetCurrentRevenueAsync(int? softwareId, string? currency)
    {
        var query = _context.Contracts.Where(c => c.IsSigned);

        if (softwareId.HasValue)
            query = query.Where(c => c.SoftwareId == softwareId.Value);

        decimal totalPln = await query.SumAsync(c => c.Price);

        return await ConvertAsync(totalPln, currency);
    }

    public async Task<decimal> GetPredictedRevenueAsync(int? softwareId, string? currency)
    {
        var query = _context.Contracts.AsQueryable();

        if (softwareId.HasValue)
            query = query.Where(c => c.SoftwareId == softwareId.Value);

        decimal totalPln = await query.SumAsync(c => c.Price);

        return await ConvertAsync(totalPln, currency);
    }

    private async Task<decimal> ConvertAsync(decimal amountInPln, string? currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.ToUpper() == "PLN")
            return amountInPln;

        var client = _httpClientFactory.CreateClient();
        var url = $"https://api.frankfurter.dev/v1/latest?base=PLN&symbols={currency.ToUpper()}";

        var response = await client.GetFromJsonAsync<FrankfurterResponse>(url);

        if (response == null || !response.Rates.ContainsKey(currency.ToUpper()))
            throw new Exception("Could not retrieve exchange rate for the requested currency");

        decimal rate = response.Rates[currency.ToUpper()];
        return Math.Round(amountInPln * rate, 2);
    }

    private class FrankfurterResponse
    {
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }
}