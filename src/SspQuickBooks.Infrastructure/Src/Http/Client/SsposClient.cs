using System.Text.Json.Serialization;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;
using static SspQuickBooks.Infrastructure.Src.Constants.SsposConstants;

namespace SspQuickBooks.Infrastructure.Src.Http.Client;

internal sealed class SsposResponse<T>
{
    [JsonPropertyName("data")]
    public T? Data { get; set; }
}

internal sealed class SsposClient(HttpClient httpClient) : HttpClientBase(httpClient), ISsposClient
{
    public Task<SsposInstallationDto?> GetInstallationAsync(CancellationToken cancellationToken) =>
        GetAsync<SsposInstallationDto>(new UrlBuilder("installation"), cancellationToken);

    public Task<LocationDto?> GetLocationAsync(int locationId, CancellationToken cancellationToken) =>
        GetAsync<LocationDto>(new UrlBuilder($"locations/{locationId}"), cancellationToken);

    public async Task<IReadOnlyList<OrderDto>> GetPaidOrdersAsync(
        int locationId,
        DateTimeOffset since,
        CancellationToken cancellationToken)
    {
        var url = new UrlBuilder("orders")
            .AddQuery("location_id", locationId.ToString())
            .AddQuery("status", PaidStatus)
            .AddQuery("limit", OrdersPageSize.ToString())
            .AddQuery("since", since.UtcDateTime.ToString("O"));

        var orders = new Dictionary<int, OrderDto>();
        int added;
        do
        {
            var page = await GetAsync<List<OrderDto>>(url, cancellationToken) ?? [];
            added = page.Count(order => orders.TryAdd(order.Id, order));
            if (added > 0)
                url.UpdateQuery("since", page.Max(order => order.CreatedAt).UtcDateTime.ToString("O"));
        }
        while (added > 0);

        return [.. orders.Values];
    }
}
