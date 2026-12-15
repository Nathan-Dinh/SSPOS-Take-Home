using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Handlers.Installations;

internal sealed class InstallationRemovedHandler(IServiceScopeFactory scopeFactory)
    : WebhookEventHandler<InstallationRemovedDto>(scopeFactory)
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
