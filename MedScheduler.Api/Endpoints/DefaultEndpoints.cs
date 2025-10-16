namespace MedScheduler.Api.Endpoints;

public static partial class DefaultEndpoints
{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        var apiMedScheduler = app.NewVersionedApi("MedScheduler");
        apiMedScheduler.MapEndpointsV1("v{version:apiVersion}", "");
    }
}