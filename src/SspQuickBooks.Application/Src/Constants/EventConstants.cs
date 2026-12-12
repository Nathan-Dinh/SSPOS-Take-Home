namespace SspQuickBooks.Application.Src.Constants;

internal enum EventType
{
    InstallationCreated,
    InstallationRemoved
}

public static class EventConstants
{
    public const string InstallationCreated = "installation.created";
    public const string InstallationRemoved = "installation.removed";

    internal static readonly Dictionary<string, EventType?> MapEventToType = new()
    {
        [InstallationCreated] = EventType.InstallationCreated,
        [InstallationRemoved] = EventType.InstallationRemoved,
    };
}