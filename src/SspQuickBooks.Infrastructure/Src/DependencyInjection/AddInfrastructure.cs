using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Infrastructure.Src.Config;
using SspQuickBooks.Infrastructure.Src.Persistence;
using SspQuickBooks.Infrastructure.Src.Persistence.Stores;

namespace SspQuickBooks.Infrastructure.Src.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {

        services.AddDbContext<AppDbContext>((sp, o) =>
        {
            var connectionStrings = sp.GetRequiredService<IOptions<ConnectionStringConfig>>().Value;
            o.UseSqlite(connectionStrings.Default);
        });
        services.AddScoped<IWebhookEventStore, WebhookEventStore>();
        return services;
    }
}
