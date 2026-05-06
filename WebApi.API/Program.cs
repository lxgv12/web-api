var builder = WebApplication.CreateBuilder(args);

// SERVICES
builder.Services.AddControllers();
builder.RegisterServices();

var app = builder.Build();

// MIDDLEWARES
app.RegisterMiddlewares();

try
{
    Log.Information("Starting host");
    app.Run();
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}