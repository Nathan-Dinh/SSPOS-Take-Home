namespace SSPPOS_Task_D.Infrastructure.Src.Http;

internal sealed class UrlBuilder(string baseUrl)
{
    private readonly Dictionary<string, string> query = [];

    public string GetUrl()
    {
        var parameters = query.Select(parameter =>
            $"{Uri.EscapeDataString(parameter.Key)}={Uri.EscapeDataString(parameter.Value)}");
        return query.Count == 0 ? baseUrl : $"{baseUrl}?{string.Join('&', parameters)}";
    }

    public UrlBuilder AddQuery(string key, string value)
    {
        query.Add(key, value);
        return this;
    }

    public UrlBuilder UpdateQuery(string key, string value)
    {
        if (!query.ContainsKey(key))
            throw new KeyNotFoundException($"Query parameter '{key}' has not been added.");

        query[key] = value;
        return this;
    }

    public UrlBuilder RemoveQuery(string key)
    {
        query.Remove(key);
        return this;
    }
}
