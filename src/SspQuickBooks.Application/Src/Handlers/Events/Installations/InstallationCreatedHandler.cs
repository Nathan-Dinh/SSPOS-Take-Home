using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Application.Src.Handlers.Events.Installations;

internal sealed class InstallationCreatedHandler(IServiceScopeFactory scopeFactory)
    : WebhookEventHandler<InstallationCreatedDto>(scopeFactory)
{
    public override string EventType => EventConstants.InstallationCreated;
    protected override async Task HandleAsync(
        InstallationCreatedDto data,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var locationStore = services.GetRequiredService<ILocationStore>();
        if (!await locationStore.ExistsAsync(data.LocationId, cancellationToken))
        {
            var location = await services.GetRequiredService<ISsposClient>()
                .GetLocationAsync(data.LocationId, cancellationToken)
                ?? throw new InvalidOperationException($"Location {data.LocationId} returned no data.");

            await locationStore.AddAsync(
                new NewLocation(
                    data.LocationId,
                    location.OrganizationId,
                    location.TimeZone,
                    location.UpdatedAt.UtcDateTime),
                cancellationToken);
        }

        await services.GetRequiredService<IInstallationStore>().UpsertAsync(
            new NewInstallation(
                data.InstallationId,
                data.PluginId,
                data.OrganizationId,
                data.LocationId,
                data.IsTrial,
                data.TrialEndsAt?.UtcDateTime
            ),
            cancellationToken
        );
    }
}
