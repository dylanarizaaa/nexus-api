using FluentValidation;
using Nexus.Application.Common.Exceptions;

namespace Nexus.Application.Common.Validation;

internal static class ValidatorExtensions
{
    /// <summary>Valida la entrada y lanza <see cref="ValidationFailedException"/> si no es válida.</summary>
    public static async Task EnsureValidAsync<T>(this IValidator<T> validator, T instance, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(instance, cancellationToken);

        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(failure => failure.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).Distinct().ToArray());

            throw new ValidationFailedException(errors);
        }
    }
}