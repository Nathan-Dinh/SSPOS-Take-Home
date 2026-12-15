using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Constants;

public static class EventConstants
{
    public const string InstallationCreated = "installation.created";
    public const string InstallationRemoved = "installation.removed";
    public const string GenerateEndOfDaySummary = "end_of_day_summary.generate";

    internal static readonly Dictionary<string, WebhookEventType> MapEventToType = new()
    {
        [InstallationCreated] = WebhookEventType.InstallationCreated,
        [InstallationRemoved] = WebhookEventType.InstallationRemoved,
    };
}
