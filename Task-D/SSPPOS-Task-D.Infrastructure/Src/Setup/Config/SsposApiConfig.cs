using System.ComponentModel.DataAnnotations;

namespace SSPPOS_Task_D.Infrastructure.Src.Setup.Config;

public sealed class SsposApiConfig
{
    [Required]
    public string ApiKey { get; set; } = string.Empty;
    [Required]
    public string BaseUrl { get; set; } = "https://api.ssppos.com/api/plugin/v1/";
}
