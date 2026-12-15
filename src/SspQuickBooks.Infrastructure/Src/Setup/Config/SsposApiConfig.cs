using System.ComponentModel.DataAnnotations;

namespace SspQuickBooks.Infrastructure.Src.Setup.Config;

public sealed class SsposApiConfig
{
    [Required]
    public string ApiKey { get; set; } = string.Empty;
    [Required]
    public string BaseUrl { get; set; } = "https://api.ssppos.com/api/plugin/v1/";
}
