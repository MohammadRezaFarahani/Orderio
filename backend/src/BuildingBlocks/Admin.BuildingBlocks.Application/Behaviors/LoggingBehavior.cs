using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Microsoft.Extensions.Logging;

namespace Admin.BuildingBlocks.Application.Behaviors;

internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        logger.LogInformation("Processing request {RequestName}", name);

        var result = await next();

        if (result.IsSuccess)
        {
            logger.LogInformation("Completed request {RequestName}", name);
        }
        else
        {
            logger.LogWarning("Request {RequestName} failed with {ErrorCode} ({ErrorType})", name, result.Error.Code, result.Error.Type);
        }

        return result;
    }
}
