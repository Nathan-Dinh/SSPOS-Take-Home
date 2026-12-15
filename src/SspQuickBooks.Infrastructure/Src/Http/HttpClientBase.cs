using System.Net.Http.Json;
using SspQuickBooks.Infrastructure.Src.Http.Client;

namespace SspQuickBooks.Infrastructure.Src.Http;

internal abstract class HttpClientBase(HttpClient httpClient)
{
    protected async Task<T?> GetAsync<T>(UrlBuilder url, CancellationToken cancellationToken) where T : class
    {
        var fullUrl = url.GetUrl();
        var payload = await httpClient.GetFromJsonAsync<SsposResponse<T>>(fullUrl, cancellationToken);
        return payload.Data;
    }
}
