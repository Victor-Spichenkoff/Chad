using Microsoft.OpenApi;

namespace Chad.API.Extensions;

public static class AddSwaggerExtension
{
    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {

        // API Versioning
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = new Asp.Versioning.UrlSegmentApiVersionReader();
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // Swagger
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo()
            {
                Title = "Chad API",
                Version = "v1",
                Description =
                    "API Genérica.\n\n" +
                    "Pode-se modificar como necessário para novos projetos\n" +
                    "Mais informações em README.md",
                Contact = new OpenApiContact { Name = "Victor Spichenkoff", Email = "victor.ss.jobs@gmail.com" },
                License = new OpenApiLicense { Name = "Propriedade Reservada VSS" }
            });

            // Novas versões:
            c.SwaggerDoc("v2", new OpenApiInfo
            {
                Title = "Chad API V2",
                Version = "v2",
                Description = "API Genérica (Nova Versão)",
                Contact = new OpenApiContact { Name = "Victor Spichenkoff", Email = "victor.ss.jobs@gmail.com" },
                License = new OpenApiLicense { Name = "Propriedade Reservada VSS" }
            });
        });

        return services;
    }
}
