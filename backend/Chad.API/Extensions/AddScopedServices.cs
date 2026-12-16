using Chad.Application.Interfaces.Services;
using Chad.Infrastructure;
using Chad.Infrastructure.Extensions;

namespace Chad.API.Extensions;

public static class AddScopedServices
{
        public static IServiceCollection AddAllScopedServicesWithInterface(this IServiceCollection services)
        {
            // Adicionar rapidamente todos os serviços
            var implementationAssembly = typeof(InfrastructureAssembly).Assembly;

            // Implementação, como UserService de todos que usam
            var implementations = implementationAssembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false }// Só pega as classes
                            && typeof(IScopedService).IsAssignableFrom(t));// classes que herdam IScopedService

            foreach (var impl in implementations)
            {
                // Adiciona apenas um I ao começo, se não existir, considera-se implementação apenas
                var contract = impl.GetInterfaces()
                    .FirstOrDefault(i => i.Name == "I" + impl.Name);

                if (contract is not null)
                    services.AddScoped(contract, impl);
                // ex: IUserService, UserService
                else
                    services.AddScoped(impl); // sem interface, registra a classe crua
                // ex: TesteIssoService
            }

            return services;
        }
}
