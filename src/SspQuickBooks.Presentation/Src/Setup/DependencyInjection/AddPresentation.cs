using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Presentation.Src.Setup.Config;

namespace SspQuickBooks.Presentation.Src.Setup.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SsposWebhookConfig>()
            .Bind(configuration.GetSection("Ssp"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
