using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using SspQuickBooks.Application.Src.Dto.Sspos;
using SspQuickBooks.Application.Src.Interfaces.External;
using static SspQuickBooks.Infrastructure.Src.Constants.SsposConstants;

namespace SspQuickBooks.Infrastructure.Src.Http.Client;

internal sealed class SsposResponse<T>
{
    [JsonPropertyName("data")]
    public T Data { get; set; }
}

internal sealed class SsposClient(HttpClient httpClient, ILogger<SsposClient> logger) : HttpClientBase(httpClient), ISsposClient
{
    public Task<SsposInstallationDto?> GetInstallationAsync(CancellationToken cancellationToken) =>
        GetAsync<SsposInstallationDto>(new UrlBuilder("installation"), cancellationToken);

    public Task<LocationDto?> GetLocationAsync(int locationId, CancellationToken cancellationToken) =>
        GetAsync<LocationDto>(new UrlBuilder($"locations/{locationId}"), cancellationToken);

    public async Task<IReadOnlyList<OrderDto>> GetPaidOrdersAsync(
        int locationId,
        DateOnly since,
        CancellationToken cancellationToken)
    {
        var url = new UrlBuilder("orders")
            .AddQuery("location_id", locationId.ToString())
            .AddQuery("status", PaidStatus)
            .AddQuery("limit", OrdersPageSize.ToString())
            .AddQuery("since", since.ToString());

        var orders = new Dictionary<int, OrderDto>();
        int added;
        try
        {
            do
            {
                var page = await GetAsync<List<OrderDto>>(url, cancellationToken) ?? [];
                added = page.Count(order => orders.TryAdd(order.Id, order));
                if (added > 0)
                    url.UpdateQuery("since", page.Max(order => order.CreatedAt).UtcDateTime.ToString("O"));
            }
            while (added > 0);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch paid orders for location {LocationId} since {Since}", locationId, since);
            throw;
        }
        return [.. orders.Values];
    }
}