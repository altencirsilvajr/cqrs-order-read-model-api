using System.Net.Http.Json;
using CqrsOrderReadModelApi.Dashboard.Configuration;
using CqrsOrderReadModelApi.Dashboard.Contracts;
using Microsoft.Extensions.Options;

namespace CqrsOrderReadModelApi.Dashboard.Services;

public sealed class OrderFlowApiClient
{
    private static readonly (string Name, decimal Amount, string Currency)[] DemoOrders =
    [
        ("Atlas Components", 128.40m, "USD"),
        ("Northwind Learning", 245.90m, "EUR"),
        ("Vale Verde Retail", 88.15m, "BRL"),
        ("Blue Harbor Labs", 512.75m, "USD")
    ];

    private readonly HttpClient _httpClient;

    public OrderFlowApiClient(HttpClient httpClient, IOptions<DashboardApiOptions> options)
    {
        _httpClient = httpClient;

        var baseUrl = options.Value.BaseUrl.Trim();
        if (!baseUrl.EndsWith("/", StringComparison.Ordinal))
        {
            baseUrl += "/";
        }

        _httpClient.BaseAddress = new Uri(baseUrl, UriKind.Absolute);
    }

    public async Task<OrderFlowOverviewResponse?> GetOverviewAsync(CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<OrderFlowOverviewResponse>(
            "api/observability/overview?take=8",
            cancellationToken);
    }

    public async Task<OrderFlowDetailResponse?> GetOrderFlowAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<OrderFlowDetailResponse>(
            $"api/observability/orders/{orderId}",
            cancellationToken);
    }

    public async Task<PlaceOrderResponse?> CreateDemoOrderAsync(CancellationToken cancellationToken)
    {
        var template = DemoOrders[Random.Shared.Next(DemoOrders.Length)];
        var request = new PlaceOrderRequest(
            $"{template.Name} {DateTime.UtcNow:HHmmss}",
            template.Amount,
            template.Currency);

        var response = await _httpClient.PostAsJsonAsync("api/orders", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PlaceOrderResponse>(cancellationToken);
    }
}
