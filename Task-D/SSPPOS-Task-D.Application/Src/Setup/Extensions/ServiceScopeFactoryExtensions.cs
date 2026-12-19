using Microsoft.Extensions.DependencyInjection;

namespace SSPPOS_Task_D.Application.Src.Setup.Extensions;

public static class ServiceScopeFactoryExtensions
{
    public static async Task ExecuteInScopeAsync(
        this IServiceScopeFactory scopeFactory,
        Func<IServiceProvider, Task> action
    )
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        await action(scope.ServiceProvider);
    }

    public static async Task<TResult> ExecuteInScopeAsync<TResult>(
        this IServiceScopeFactory scopeFactory,
        Func<IServiceProvider, Task<TResult>> action
    )
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        return await action(scope.ServiceProvider);
    }
}
