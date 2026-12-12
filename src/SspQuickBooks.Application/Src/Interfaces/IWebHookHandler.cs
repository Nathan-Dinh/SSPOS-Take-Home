using System.Text.Json;

namespace SspQuickBooks.Application.Src.Interfaces;

public interface IWebhookHandler
{
    Task HandleAsync(
        JsonElement data,
        CancellationToken cancellationToken
    );
}