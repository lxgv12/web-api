namespace WebApi.API.Middleware;

public class LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger, IHostEnvironment env)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<LoggingMiddleware> _logger = logger;
    private readonly IHostEnvironment _env = env;

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var startTime = DateTime.UtcNow;
        var Id = Guid.NewGuid().ToString();

        _logger.LogInformation("➡️ Request ({id}): {method} {path}", Id, request.Method, request.Path);

        // Guardar el stream original
        var originalBodyStream = context.Response.Body;

        if (_env.IsDevelopment())
        {
            // Usar un MemoryStream para capturar la respuesta
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            var elapsed = DateTime.UtcNow - startTime;

            _logger.LogInformation("⬅️ Response ({id}): {statusCode} en {elapsed} ms - Body: {body}",
                Id,
                context.Response.StatusCode,
                elapsed.TotalMilliseconds,
                responseText);

            // Copiar la respuesta al stream original
            await responseBody.CopyToAsync(originalBodyStream);
        }
        else
        {
            // En producción solo loguear lo básico
            await _next(context);
            var elapsed = DateTime.UtcNow - startTime;

            _logger.LogInformation("⬅️ Response ({id}): {statusCode} en {elapsed} ms",
                Id,
                context.Response.StatusCode,
                elapsed.TotalMilliseconds);
        }
    }
}

