using System.Diagnostics.CodeAnalysis;
using SspQuickBooks.Application.Src.Constants;

namespace SspQuickBooks.Application.Src.Interfaces;

internal interface IEventHandlerFactory
{
    bool TryGetHandler(EventType eventType, [NotNullWhen(true)] out IWebhookHandler? handler);
}
