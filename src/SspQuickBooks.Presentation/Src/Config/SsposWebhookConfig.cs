using System.ComponentModel.DataAnnotations;

namespace SspQuickBooks.Presentation.Src.Config;

public sealed class SsposWebhookConfig
{
    [Required]
    public string Webhook { get; set; } = string.Empty;
}
