using System.ComponentModel.DataAnnotations;

namespace SSPPOS_Task_D.Presentation.Src.Setup.Config;

internal sealed class SsposWebhookConfig
{
    [Required]
    public string Webhook { get; set; } = string.Empty;
}
