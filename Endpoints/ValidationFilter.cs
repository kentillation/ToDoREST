using System.ComponentModel.DataAnnotations;

namespace ToDoApi.Endpoints
{
    public sealed class ValidationFilter : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var errors = new Dictionary<string, string[]>();

            foreach (var argument in context.Arguments)
            {
                if (argument is null || argument is HttpContext || !ShouldValidate(argument))
                    continue;

                var validationContext = new ValidationContext(argument);
                var validationResults = new List<ValidationResult>();
                Validator.TryValidateObject(argument, validationContext, validationResults, validateAllProperties: true);

                foreach (var validationResult in validationResults)
                {
                    var memberNames = validationResult.MemberNames.Any()
                        ? validationResult.MemberNames
                        : [argument.GetType().Name];

                    foreach (var memberName in memberNames)
                    {
                        var existingErrors = errors.TryGetValue(memberName, out var currentErrors)
                            ? currentErrors
                            : [];

                        errors[memberName] = [.. existingErrors, validationResult.ErrorMessage ?? "Invalid value."];
                    }
                }
            }

            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            return await next(context);
        }

        private static bool ShouldValidate(object argument)
        {
            var argumentType = argument.GetType();
            return argumentType.Namespace == "ToDoApi.DTOs";
        }
    }
}