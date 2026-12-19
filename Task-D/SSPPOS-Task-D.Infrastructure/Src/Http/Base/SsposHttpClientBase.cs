using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace SSPPOS_Task_D.Infrastructure.Src.Http.Base;

internal sealed class SsposResponse<T>
{
    [JsonPropertyName("data")]
    public required T Data { get; set; }
}
internal abstract class SsposHttpClientBase(HttpClient httpClient)
{
    protected async Task<T?> GetAsync<T>(UrlBuilder url, CancellationToken cancellationToken) where T : class
    {
        var fullUrl = url.GetUrl();
        var payload = await httpClient.GetFromJsonAsync<SsposResponse<T>>(fullUrl, cancellationToken);
        return payload!.Data;
    }
}
