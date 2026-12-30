using Chad.Application.Interfaces;
using Chad.Infrastructure.Client;
using Chad.Infrastructure.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Chad.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ChadDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));


        // Criptografia
        var keysPath = configuration["DataProtection:KeysPath"]
                       ?? throw new InvalidOperationException("DataProtection:KeysPath não configurado");

        services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(keysPath))// assim não perde ao rescrever
            .SetApplicationName("ChadApi");

        services.AddSingleton<ISecretProtector, DataProtectionSecretProtector>();
        services.AddSingleton<IAiClient, OpenAiClient>();

        return services;
    }
}

public partial class InfrastructureAssembly{}
