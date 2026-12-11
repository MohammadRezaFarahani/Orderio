using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using FluentValidation;

namespace Admin.BuildingBlocks.Application.Behaviors;

internal sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var validatorList = validators.ToArray();
        if (validatorList.Length == 0)
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(validatorList.Select(v => v.ValidateAsync(context, cancellationToken)));

        var errors = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .GroupBy(f => new { f.PropertyName, f.ErrorMessage })
            .Select(g => Error.Validation(g.Key.PropertyName, g.Key.ErrorMessage))
            .ToArray();

        return errors.Length == 0 ? await next() : CreateFailure(new ValidationError(errors));
    }

    private static TResponse CreateFailure(ValidationError error)
    {
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(error);
        }

        var failure = typeof(Result<>)
            .MakeGenericType(typeof(TResponse).GenericTypeArguments[0])
            .GetMethod(nameof(Result<object>.ValidationFailure))!
            .Invoke(null, [error])!;

        return (TResponse)failure;
    }
}
