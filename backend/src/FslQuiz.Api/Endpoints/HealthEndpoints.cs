namespace FslQuiz.Api.Endpoints;

public static class HealthEndpoints
{
    public const string ServiceName = "FslQuiz.Api";

    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health", () => Results.Ok(new HealthResponse("Healthy", ServiceName)));
        return endpoints;
    }

    public sealed record HealthResponse(string Status, string Service);
}
