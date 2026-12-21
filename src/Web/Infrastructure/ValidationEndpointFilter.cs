using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
namespace CleanArchitecture.Infrastructure.Validation;

public sealed class ValidationEndpointFilter<TRequest> : IEndpointFilter where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();

        if (request is null)
            return Results.BadRequest("Request body is missing or invalid.");

        var validator = context.HttpContext.RequestServices
            .GetService<IValidator<TRequest>>();

        if (validator is null)
            return await next(context); // No validator registered

        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return Results.BadRequest(validationResult.ToString());

        return await next(context);
    }
}
