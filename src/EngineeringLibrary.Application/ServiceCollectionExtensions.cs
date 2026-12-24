using Microsoft.Extensions.DependencyInjection;
using EngineeringLibrary.Application.Pipelines;

namespace EngineeringLibrary.Application;

public static class ServiceCollectionExtensions
{
    public static void AddEngineeringLibraryApplicationHandlers(this IServiceCollection services)
    {
        services.AddMediatR(config => config.RegisterServicesFromAssemblyContaining(typeof(ServiceCollectionExtensions)));
        services.AddPipelines();
        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);
    }
}
