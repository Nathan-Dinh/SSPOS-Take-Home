using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Dto.Webhooks;
using SspQuickBooks.Application.Src.Interfaces.Persistence;
using SspQuickBooks.Application.Src.Observables.Observers;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Observables.Observers.Installations;

internal sealed class InstallationRemovedObserver(IServiceScopeFactory scopeFactory)
    : WebhookEventObserver<InstallationRemovedDto>(scopeFactory)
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
