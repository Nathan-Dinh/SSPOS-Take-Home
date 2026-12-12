using SspQuickBooks.Application.Src.DependencyInjection;
using SspQuickBooks.Infrastructure.Src.Config;
using SspQuickBooks.Infrastructure.Src.DependencyInjection;
using SspQuickBooks.Presentation.Src.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddOptions<SsposApiConfig>()
    .Bind(builder.Configuration.GetSection("Ssp"))
    .ValidateOnStart()
    .ValidateDataAnnotations();

builder.Services.AddOptions<ConnectionStringConfig>()
    .Bind(builder.Configuration.GetSection("ConnectionStrings"))
    .ValidateOnStart()
    .ValidateDataAnnotations();

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddHostedService<InstallationEventsWorker>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
