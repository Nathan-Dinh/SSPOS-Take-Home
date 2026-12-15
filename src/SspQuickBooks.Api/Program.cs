using SspQuickBooks.Api.Src.Workers;
using SspQuickBooks.Application.Src.Setup.DependencyInjection;
using SspQuickBooks.Infrastructure.Src.Setup.DependencyInjection;
using SspQuickBooks.Presentation.Src.Setup.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddPresentation(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<WebhookEventsWorker>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
