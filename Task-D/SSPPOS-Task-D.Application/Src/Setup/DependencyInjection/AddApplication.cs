using Microsoft.Extensions.DependencyInjection;
using SSPPOS_Task_D.Application.Src.Interfaces;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;
using SSPPOS_Task_D.Application.Src.Observables;
using SSPPOS_Task_D.Application.Src.Observables.Observers.EndOfDaySummaries;
using SSPPOS_Task_D.Application.Src.Observables.Observers.Installations;
using SSPPOS_Task_D.Application.Src.UseCase;

namespace SSPPOS_Task_D.Application.Src.Setup.DependencyInjection;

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
