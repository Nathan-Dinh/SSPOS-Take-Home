using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Application.Src.Extensions;

internal static class ServiceScopeExtensions
{
    internal static IWebhookEventStore GetWebhookEventStore(this IServiceScope scope) =>
        scope.ServiceProvider.GetRequiredService<IWebhookEventStore>();
}
