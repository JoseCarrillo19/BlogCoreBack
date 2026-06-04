using BlogCoreBack.Application.Common.Exceptions;
using FluentValidation;
using FluentValidation.Results;

namespace BlogCoreBack.Application.Extensions;

public static class ValidationExtensions
{
    public static async Task ValidateAndThrowAsync<T>(
        this IValidator<T> validator,
        T instance,
        CancellationToken cancellationToken = default)
    {
        var result = await validator.ValidateAsync(instance, cancellationToken);
        if (!result.IsValid)
            throw new ApplicationValidationException(result.Errors);
    }
}

public sealed class ApplicationValidationException : AppException
{
    public IDictionary<string, string[]> Errors { get; }

    public ApplicationValidationException(IEnumerable<ValidationFailure> failures)
        : base("Uno o más errores de validación ocurrieron.")
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }
}
