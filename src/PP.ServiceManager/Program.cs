using NLog;
using NLog.Web;
using PP.ServiceManager.Core.Interfaces;
using PP.ServiceManager.Domain.Services;

Logger logger = NLog.LogManager.Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    // Use NLog as the logging provider
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    builder.Host.UseWindowsService();

    // Register our service‑management logic
    builder.Services.AddScoped<IServiceManager, WindowsServiceManager>();
    builder.Services.AddScoped<IServiceControllerFactory, ServiceControllerFactory>();
    builder.Services.AddScoped<IWindowsServiceProvider, WindowsServiceProvider>();


    // Add services to the container.
    builder.Services.AddControllers();
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    WebApplication app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi("/openapi/PP.ServiceManager.json");
    }

    // Secure the API with a header key
    app.Use(async (context, next) =>
    {
        if (!context.Request.Headers.TryGetValue("X-Api-Key", out var headerValues) ||
            headerValues[0] != builder.Configuration["ApiKey"])
        {
            context.Response.StatusCode = 401; // Unauthorized
            await context.Response.WriteAsync("Invalid API Key.");
            return;
        }
        await next();
    });

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    await app.RunAsync();
}
catch (Exception ex)
{
    logger.Error(ex, "Application start-up failed.");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}