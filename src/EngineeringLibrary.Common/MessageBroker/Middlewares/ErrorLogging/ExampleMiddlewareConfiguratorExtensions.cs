using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace EngineeringLibrary.Common.MessageBroker.Middlewares.ErrorLogging;

public static class ExampleMiddlewareConfiguratorExtensions
{
    public static void UseExceptionLogger<T>(this IPipeConfigurator<T> configurator, IServiceCollection serviceCollection)
        where T : class, PipeContext => configurator.AddPipeSpecification(new ExceptionLoggerSpecification<T>(serviceCollection));
}
