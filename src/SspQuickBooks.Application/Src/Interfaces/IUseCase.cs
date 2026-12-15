namespace SspQuickBooks.Application.Src.Interfaces;

public interface IUseCase<TRequest, TResponse>
{
    Task<TResponse> ExecuteAsync(TRequest request, CancellationToken ct);
}

public interface IUseCase<TRequest>
{
    Task ExecuteAsync(TRequest request, CancellationToken ct);
}
