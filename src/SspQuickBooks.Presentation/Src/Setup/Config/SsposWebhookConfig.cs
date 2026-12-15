using System.ComponentModel.DataAnnotations;

namespace SspQuickBooks.Presentation.Src.Setup.Config;

public sealed class SsposWebhookConfig
{
    [Required]
    public string Webhook { get; set; } = string.Empty;
}
