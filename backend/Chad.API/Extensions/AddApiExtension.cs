namespace Chad.API.Extensions;

public static class AddApiExtension
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddAllScopedServicesWithInterface();
        services.AddSwagger();

        services.AddCors(options =>
        {
            options.AddPolicy("DefaultPolicy", policy =>
            {
                policy.WithOrigins("http://localhost:3000")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                // .AllowCredentials() se precisar de cookies/auth
            });
        });

        return services;
    }
}
