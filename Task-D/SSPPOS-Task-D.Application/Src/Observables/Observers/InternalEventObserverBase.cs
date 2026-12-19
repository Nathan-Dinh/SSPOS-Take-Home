using Microsoft.Extensions.DependencyInjection;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;
using SSPPOS_Task_D.Application.Src.Setup.Extensions;

namespace SSPPOS_Task_D.Application.Src.Observables.Observers;

internal abstract class InternalEventObserverBase<TData>(IServiceScopeFactory scopeFactory)
    : IInternalEventObserver where TData : class
{
    public abstract string EventType { get; }
    protected abstract Task HandleAsync(TData data, IServiceProvider services, CancellationToken cancellationToken);
    public async Task OnEventAsync(InternalEvent internalEvent, CancellationToken cancellationToken)
    {
        var data = internalEvent.Data as TData
            ?? throw new InvalidOperationException(
                $"{EventType} expected {typeof(TData).Name} but got {internalEvent.Data.GetType().Name}.");

        await scopeFactory.ExecuteInScopeAsync(services => HandleAsync(data, services, cancellationToken));
    }
}