using Microsoft.Extensions.DependencyInjection;
using SSPPOS_Task_D.Application.Src.Dto.Webhooks;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;
using SSPPOS_Task_D.Application.Src.Observables.Observers;
using SSPPOS_Task_D.Domain.Src.Entities;

namespace SSPPOS_Task_D.Application.Src.Observables.Observers.Installations;

internal sealed class InstallationRemovedObserver(IServiceScopeFactory scopeFactory)
    : WebhookEventObserverBase<InstallationRemovedDto>(scopeFactory)
{
    public override WebhookEventType EventType => WebhookEventType.InstallationRemoved;

    protected override async Task HandleAsync(
        InstallationRemovedDto data,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        await services.GetRequiredService<IInstallationStore>()
            .MarkRemovedAsync(data.InstallationId, cancellationToken);
    }
}
