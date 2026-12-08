using Microsoft.EntityFrameworkCore;
using SspQuickBooks.Api.Src.Config;
using SspQuickBooks.Infrastructure.Src.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Binds the secrect keys to a object
builder.Services.AddOptions<SsposConfig>()
    .Bind(builder.Configuration.GetSection("Ssp"))
    .ValidateOnStart();


builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:Default"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
