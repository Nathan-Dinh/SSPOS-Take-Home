using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;


namespace SSPPOS_Task_D.Application.Src.Observables;

internal sealed class InternalEventObservable(IEnumerable<IInternalEventObserver> observers) : IInternalEventObservable
{
    private readonly ILookup<string, IInternalEventObserver> observersByType =
        observers.ToLookup(observer => observer.EventType);

    public IReadOnlyCollection<string> EventTypes
        => [.. observersByType.Select(group => group.Key)];
    public async Task PublishAsync(IReadOnlyList<InternalEvent> events, CancellationToken cancellationToken)
    {
        foreach (var internalEvent in events)
            foreach (var observer in observersByType[internalEvent.EventType])
                await observer.OnEventAsync(internalEvent, cancellationToken);
    }
}
