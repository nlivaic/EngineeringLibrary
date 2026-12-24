using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.Logging;
using EngineeringLibrary.Core.Events;

namespace EngineeringLibrary.WorkerServices.FooService;

public class FooConsumer(ILogger<FooConsumer> Logger) : IConsumer<IFooEvent>
{
    public Task Consume(ConsumeContext<IFooEvent> context)
    {
        Logger.LogInformation("Talking from FooConsumer.");
        return Task.CompletedTask;
    }
}
