namespace Chad.API.Extensions;

public static partial class DeveloperExtensions
{
    public static void ConfigureBuilder(WebApplicationBuilder builder)
    {
        ConfigureBuilderInternal(builder);
    }

    public static void ConfigureServices(IServiceCollection services)
    {
        ConfigureServicesInternal(services);
    }

    public static void ConfigureAppOnFirst(WebApplication app)
    {
        ConfigureAppFirstInternal(app);
    }
    public static void ConfigureAppBeforeRun(WebApplication app)
    {
        ConfigureAppBeforeRunInternal(app);
    }

    // Todos sem implementação, isso protege o repositório final. Sobrescrever apenas localmente
    static partial void ConfigureBuilderInternal(WebApplicationBuilder builder);

    static partial void ConfigureServicesInternal(IServiceCollection services);

    static partial void ConfigureAppFirstInternal(WebApplication app);
    static partial void ConfigureAppBeforeRunInternal(WebApplication app);
}
