using TaskFlow.Api.Endpoints;

namespace TaskFlow.Api.Extensions;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapTaskFlowEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapUserEndpoints();
        return app;
    }
}
