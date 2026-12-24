using Microsoft.Extensions.DependencyInjection;
using EngineeringLibrary.Common.Interfaces;
using EngineeringLibrary.Core.Interfaces;
using EngineeringLibrary.Data.Repositories;

namespace EngineeringLibrary.Data;

public static class ServiceCollectionExtensions
{
    public static void AddSpecificRepositories(this IServiceCollection services) =>
        services.AddScoped<IFooRepository, FooRepository>();

    public static void AddGenericRepository(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
    }
}
