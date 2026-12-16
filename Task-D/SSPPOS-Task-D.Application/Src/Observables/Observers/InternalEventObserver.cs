using Microsoft.Extensions.DependencyInjection;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;

namespace SSPPOS_Task_D.Application.Src.Observables.Observers;

internal abstract class InternalEventObserver<TData>(IServiceScopeFactory scopeFactory) : IInternalEventObserver
    where TData : class
{
    public abstract string EventType { get; }
    protected abstract Task HandleAsync(TData data, IServiceProvider services, CancellationToken cancellationToken);
    public async Task OnEventAsync(InternalEvent internalEvent, CancellationToken cancellationToken)
    {
        var data = internalEvent.Data as TData
            ?? throw new InvalidOperationException(
                $"{EventType} expected {typeof(TData).Name} but got {internalEvent.Data.GetType().Name}.");

        using var scope = scopeFactory.CreateScope();
        await HandleAsync(data, scope.ServiceProvider, cancellationToken);
    }
}