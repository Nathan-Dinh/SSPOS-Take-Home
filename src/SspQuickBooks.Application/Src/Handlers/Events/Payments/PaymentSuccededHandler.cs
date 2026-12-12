using System.Text.Json;
using SspQuickBooks.Application.Src.Interfaces;
namespace SspQuickBooks.Application.Src.Handlers.Events.Payments;

public sealed class PaymentSucceededHandler : IWebhookHandler
{
    public async Task HandleAsync(
        JsonElement data,
        CancellationToken cancellationToken)
    {
        // Sync payment with QuickBooks
    }
}