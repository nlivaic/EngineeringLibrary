using Microsoft.AspNetCore.Routing;

namespace EngineeringLibrary.Api.Helpers;

public interface IEndpoint
{
    public void Register(IEndpointRouteBuilder endpointRouteBuilder);
}
