namespace SspQuickBooks.Api.Src.Constants;

internal static class WorkerConstants
{
    internal const int BatchSize = 50;
    internal static readonly TimeSpan IdleDelay = TimeSpan.FromSeconds(5);
}
