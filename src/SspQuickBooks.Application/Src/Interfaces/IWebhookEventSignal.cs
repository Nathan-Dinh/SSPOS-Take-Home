namespace SspQuickBooks.Application.Src.Interfaces;

public interface IWebhookEventSignal
{
    void Notify();
    Task WaitAsync(TimeSpan timeout, CancellationToken cancellationToken);
}
