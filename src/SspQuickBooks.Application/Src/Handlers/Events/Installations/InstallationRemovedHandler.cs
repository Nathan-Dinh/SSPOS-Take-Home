using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Application.Src.Handlers.Events.Installations;

internal sealed class InstallationRemovedHandler(IServiceScopeFactory scopeFactory)
    : WebhookEventHandler<InstallationRemovedDto>(scopeFactory)
{
    public override string EventType => EventConstants.InstallationRemoved;

    protected override async Task HandleAsync(
        InstallationRemovedDto data,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        await services.GetRequiredService<IInstallationStore>()
            .MarkRemovedAsync(data.InstallationId, cancellationToken);
    }
}
