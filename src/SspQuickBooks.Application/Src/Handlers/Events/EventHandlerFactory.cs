using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Application.Src.Handlers.Events;

internal sealed class EventHandlerFactory(IServiceProvider serviceProvider) : IEventHandlerFactory
{
    public bool TryGetHandler(EventType eventType, [NotNullWhen(true)] out IWebhookHandler? handler)
    {
        handler = serviceProvider.GetKeyedService<IWebhookHandler>(eventType);
        return handler is not null;
    }
}
