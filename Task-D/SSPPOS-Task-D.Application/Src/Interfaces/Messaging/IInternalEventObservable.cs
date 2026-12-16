namespace SSPPOS_Task_D.Application.Src.Interfaces.Messaging;

public sealed record InternalEvent(string EventType, object Data);

public interface IInternalEventObserver
{
    string EventType { get; }
    Task OnEventAsync(InternalEvent internalEvent, CancellationToken cancellationToken);
}

public interface IInternalEventObservable
{
    IReadOnlyCollection<string> EventTypes { get; }

    Task PublishAsync(IReadOnlyList<InternalEvent> events, CancellationToken cancellationToken);
}
