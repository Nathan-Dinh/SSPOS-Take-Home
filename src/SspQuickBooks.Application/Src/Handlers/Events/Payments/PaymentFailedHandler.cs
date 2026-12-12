using System.Text.Json;
using SspQuickBooks.Application.Src.Interfaces;
namespace SspQuickBooks.Application.Src.Handlers.Events.Payments;

public sealed class PaymentFailedHandler : IWebhookHandler
{
    public async Task HandleAsync(
        JsonElement data,
        CancellationToken cancellationToken)
    {
        // Handle failed payment
    }
}