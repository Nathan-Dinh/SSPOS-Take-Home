using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Handlers.Installations;

internal sealed class InstallationCreatedHandler(IServiceScopeFactory scopeFactory) : WebhookEventHandler<InstallationCreatedDto>(scopeFactory)
{
    public override WebhookEventType EventType => WebhookEventType.InstallationCreated;
    protected override async Task HandleAsync(
        InstallationCreatedDto data,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var locationId = data.LocationId
            ?? throw new InvalidOperationException($"Installation {data.InstallationId} has no location_id.");
        var organizationId = data.OrganizationId
            ?? throw new InvalidOperationException($"Installation {data.InstallationId} has no organization_id.");

        var locationStore = services.GetRequiredService<ILocationStore>();
        if (!await locationStore.ExistsAsync(locationId, cancellationToken))
        {
            var location = await services.GetRequiredService<ISsposClient>()
                .GetLocationAsync(locationId, cancellationToken)
                ?? throw new InvalidOperationException($"Location {locationId} returned no data.");

            await locationStore.AddAsync(
                new NewLocation(
                    locationId,
                    location.OrganizationId,
                    location.TimeZone,
                    location.UpdatedAt.UtcDateTime),
                cancellationToken);
        }
        await services.GetRequiredService<IInstallationStore>().UpsertAsync(
            new NewInstallation(
                data.InstallationId,
                data.PluginId,
                organizationId,
                locationId,
                data.IsTrial,
                data.TrialEndsAt?.UtcDateTime
            ),
            cancellationToken
        );
    }
}
