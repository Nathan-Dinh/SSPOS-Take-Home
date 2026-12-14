using System.Net.Http.Json;
using System.Text.Json.Serialization;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Infrastructure.Src.Http;

internal sealed class SsposResponse<T>
{
    [JsonPropertyName("data")]
    public T? Data { get; set; }
}
internal sealed class SsposClient(HttpClient httpClient) : ISsposClient
{
    public async Task<SsposInstallationDto?> GetInstallationAsync(CancellationToken cancellationToken) =>
        (await httpClient.GetFromJsonAsync<SsposResponse<SsposInstallationDto>>("installation", cancellationToken))?.Data;

    public async Task<LocationDto?> GetLocationAsync(int locationId, CancellationToken cancellationToken) =>
        (await httpClient.GetFromJsonAsync<SsposResponse<LocationDto>>($"locations/{locationId}", cancellationToken))?.Data;
}
