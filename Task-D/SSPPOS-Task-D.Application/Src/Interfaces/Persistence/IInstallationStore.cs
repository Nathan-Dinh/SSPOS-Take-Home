namespace SSPPOS_Task_D.Application.Src.Interfaces.Persistence;

public sealed record NewInstallation(
    int InstallationId,
    int PluginId,
    int OrganizationId,
    int LocationId,
    bool IsTrial,
    DateTime? TrialEndsAtUtc
);

public interface IInstallationStore
{
    Task<bool> UpsertAsync(NewInstallation installation, CancellationToken cancellationToken);
    Task<bool> MarkRemovedAsync(int installationId, CancellationToken cancellationToken);
}
