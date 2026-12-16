namespace SSPPOS_Task_D.Application.Src.Interfaces.Messaging;

public interface IWebhookEventSignal
{
    void Notify();
    Task WaitAsync(TimeSpan timeout, CancellationToken cancellationToken);
}
