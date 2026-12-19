using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SSPPOS_Task_D.Application.Src.Interfaces.External;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;
using SSPPOS_Task_D.Infrastructure.Src.Setup.Config;
using SSPPOS_Task_D.Infrastructure.Src.Http.Client;
using SSPPOS_Task_D.Infrastructure.Src.Persistence;
using SSPPOS_Task_D.Infrastructure.Src.Persistence.Stores;

namespace SSPPOS_Task_D.Infrastructure.Src.Setup.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SsposApiConfig>()
            .Bind(configuration.GetSection("Ssp"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<ConnectionStringConfig>()
            .Bind(configuration.GetSection("ConnectionStrings"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddDbContext<AppDbContext>((sp, o) =>
        {
            var connectionStrings = sp.GetRequiredService<IOptions<ConnectionStringConfig>>().Value;
            o.UseSqlite(connectionStrings.Default);
        });

        services.AddScoped<IWebhookEventStore, WebhookEventStore>();
        services.AddScoped<IInstallationStore, InstallationStore>();
        services.AddScoped<ILocationStore, LocationStore>();
        services.AddScoped<IEndOfDaySummaryStore, EndOfDaySummaryStore>();

        services.AddHttpClient<ISsposClient, SsposClient>((sp, client) =>
        {
            var ssposApi = sp.GetRequiredService<IOptions<SsposApiConfig>>().Value;
            client.BaseAddress = new Uri(ssposApi.BaseUrl.TrimEnd('/') + "/");
            client.DefaultRequestHeaders.Add("X-Plugin-Api-Key", ssposApi.ApiKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });
        return services;
    }
}
