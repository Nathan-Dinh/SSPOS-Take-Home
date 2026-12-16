using SSPPOS_Task_D.Application.Src.Interfaces;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;

namespace SSPPOS_Task_D.Application.Src.UseCase;

public sealed record PublishInternalEventsRequest(IReadOnlyList<InternalEvent> Events);
internal sealed class PublishInternalEventsUseCase(
    IInternalEventObservable observable
) : IUseCase<PublishInternalEventsRequest>
{
    public Task ExecuteAsync(PublishInternalEventsRequest request, CancellationToken cancellationToken) =>
        observable.PublishAsync(request.Events, cancellationToken);
}
