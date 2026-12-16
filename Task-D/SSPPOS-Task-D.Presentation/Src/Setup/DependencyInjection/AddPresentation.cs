using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SSPPOS_Task_D.Presentation.Src.Setup.Config;

namespace SSPPOS_Task_D.Presentation.Src.Setup.DependencyInjection;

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
