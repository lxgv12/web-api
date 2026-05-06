namespace WebApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetUsersUseCase>();
        services.AddScoped<GetUserByIdUseCase>();

        return services;
    }
}