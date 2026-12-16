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



        return services;
    }
}

public partial class InfrastructureAssembly{}
