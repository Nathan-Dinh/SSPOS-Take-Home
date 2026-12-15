using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Constants;

public static class WebhookEventNames
{
    public const string InstallationCreated = "installation.created";
    public const string InstallationRemoved = "installation.removed";

    internal static readonly Dictionary<string, WebhookEventType?> MapEventToType = new()
    {
        [InstallationCreated] = WebhookEventType.InstallationCreated,
        [InstallationRemoved] = WebhookEventType.InstallationRemoved,
    };
}
