namespace WebApi.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static void RegisterServices(this WebApplicationBuilder builder)
    {
        // Registrar políticas de CORS
        builder.Services.AddCorsPolicies(builder.Configuration);

        // Configurar Rate Limiting
        builder.Services.AddRateLimiter(options =>
        {
            options.AddPolicy("per-ip", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromSeconds(10),
                        QueueLimit = 2,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                    }));

            options.OnRejected = async (context, token) =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                logger.LogWarning("Rate limit exceeded for IP: {IP}",
                    context.HttpContext.Connection.RemoteIpAddress);

                context.HttpContext.Response.StatusCode = 429;
                await context.HttpContext.Response.WriteAsync("Too many requests", token);
            };
        });

        // AutoMapper
        builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MapperConfig>());

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Serilog
        builder.Host.UseSerilog((ctx, config) =>
        {
            config.ReadFrom.Configuration(ctx.Configuration);
        });
    }

    public static void RegisterMiddlewares(this WebApplication app)
    {
        app.UseLoggingMiddleware();
        
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
            app.UseCors("AllowAll");
        else
            app.UseCors("AllowFrontend");

        app.UseSerilogRequestLogging();

        app.UseRateLimiter();
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "WEB API v1");
            c.RoutePrefix = "swagger";
        });

        app.Use(async (context, next) =>
        {
            if (context.Request.Path == "/")
            {
                context.Response.Redirect("/swagger");
                return;
            }
            await next();
        });

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.UseExceptionMiddleware();
    }
}