using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Pipeline.Middleware.Components;

namespace PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Pipeline.Middleware.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionHandlerMiddleware>();
    }
}