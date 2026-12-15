using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.Interfaces.Messaging;
using SspQuickBooks.Application.Src.Observables;
using SspQuickBooks.Application.Src.Observables.Observers.EndOfDaySummaries;
using SspQuickBooks.Application.Src.Observables.Observers.Installations;
using SspQuickBooks.Application.Src.UseCase;

namespace SspQuickBooks.Application.Src.Setup.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IWebhookEventSignal, WebhookEventSignal>();
        services.AddScoped<IUseCase<HandleWebhookRequest>, HandleWebhookUseCase>();
        services.AddScoped<IUseCase<ProcessWebhookEventsRequest, int>, ProcessWebhookEventsUseCase>();
        services.AddSingleton<IWebhookEventObserver, InstallationCreatedObserver>();
        services.AddSingleton<IWebhookEventObserver, InstallationRemovedObserver>();
        services.AddSingleton<IWebhookEventObservable, WebhookEventObservable>();

        services.AddScoped<IUseCase<PublishInternalEventsRequest>, PublishInternalEventsUseCase>();
        services.AddSingleton<IInternalEventObserver, GenerateEndOfDaySummaryObserver>();
        services.AddSingleton<IInternalEventObservable, InternalEventObservable>();

        return services;
    }
}
