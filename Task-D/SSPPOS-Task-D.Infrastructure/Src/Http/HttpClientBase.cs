using System.Net.Http.Json;
using SSPPOS_Task_D.Infrastructure.Src.Http.Client;

namespace SSPPOS_Task_D.Infrastructure.Src.Http;

internal abstract class HttpClientBase(HttpClient httpClient)
{
    protected async Task<T?> GetAsync<T>(UrlBuilder url, CancellationToken cancellationToken) where T : class
    {
        var fullUrl = url.GetUrl();
        var payload = await httpClient.GetFromJsonAsync<SsposResponse<T>>(fullUrl, cancellationToken);
        return payload!.Data;
    }
}
