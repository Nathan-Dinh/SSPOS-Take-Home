using System.ComponentModel.DataAnnotations;

namespace SspQuickBooks.Presentation.Src.Config;

public sealed class SsposConfig
{
    [Required]
    public string ApiKey { get; set; } = string.Empty;
    [Required]
    public string Webhook { get; set; } = string.Empty;
}