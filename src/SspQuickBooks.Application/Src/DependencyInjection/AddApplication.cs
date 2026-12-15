using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Handlers.EndOfDaySummaries;
using SspQuickBooks.Application.Src.Handlers.Installations;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.Observables;
using SspQuickBooks.Application.Src.Signals;
using SspQuickBooks.Application.Src.UseCase;

namespace SspQuickBooks.Application.Src.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IWebhookEventSignal, WebhookEventSignal>();
        services.AddScoped<IUseCase<HandleWebhookRequest>, HandleWebHookEventsUseCase>();
        services.AddScoped<IUseCase<ProcessWebhookEventsRequest, int>, ProcessWebhookEventsUseCase>();
        services.AddSingleton<IWebhookEventObserver, InstallationCreatedHandler>();
        services.AddSingleton<IWebhookEventObserver, InstallationRemovedHandler>();
        services.AddSingleton<IWebhookEventObservable, WebhookEventObservable>();

        services.AddScoped<IUseCase<PublishInternalEventsRequest>, PublishInternalEventsUseCase>();
        services.AddSingleton<IInternalEventObserver, GenerateEndOfDaySummaryHandler>();
        services.AddSingleton<IInternalEventObservable, InternalEventObservable>();

        return services;
    }
}
