using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Application.Src.Handlers.Events;
using SspQuickBooks.Application.Src.Handlers.Events.Payments;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.UseCase;

namespace SspQuickBooks.Application.Src.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUseCase<HandleWebhookRequest, EnqueueResult>, HandleWebHookEventsUseCase>();
        services.AddScoped<IEventHandlerFactory, EventHandlerFactory>();
        services.AddKeyedScoped<IWebhookHandler, PaymentSucceededHandler>(EventType.PaymentSucceeded);
        services.AddKeyedScoped<IWebhookHandler, PaymentFailedHandler>(EventType.PaymentFailed);
        services.AddKeyedScoped<IWebhookHandler, PaymentRefundedHandler>(EventType.PaymentRefunded);

        return services;
    }
}
