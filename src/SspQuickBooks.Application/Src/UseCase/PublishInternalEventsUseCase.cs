using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.Interfaces.Messaging;

namespace SspQuickBooks.Application.Src.UseCase;

public sealed record PublishInternalEventsRequest(IReadOnlyList<InternalEvent> Events);
internal sealed class PublishInternalEventsUseCase(
    IInternalEventObservable observable
) : IUseCase<PublishInternalEventsRequest>
{
    public Task ExecuteAsync(PublishInternalEventsRequest request, CancellationToken cancellationToken) =>
        observable.PublishAsync(request.Events, cancellationToken);
}
