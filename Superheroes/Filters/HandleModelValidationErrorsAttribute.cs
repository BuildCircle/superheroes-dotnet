using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using static Superheroes.Filters.HandleModelValidationErrorsAttribute;

namespace Superheroes.Filters
{
    internal class HandleModelValidationErrorsAttribute : TypeFilterAttribute<Filter>
    {
        internal class Filter(ProblemDetailsFactory problemDetailsFactory) : IActionFilter
        {
            void IActionFilter.OnActionExecuting(ActionExecutingContext context)
            {
                if (context.ModelState.IsValid)
                {
                    return;
                }

                var problemDetails = problemDetailsFactory.CreateValidationProblemDetails(context.HttpContext, context.ModelState);

                context.Result = new ObjectResult(problemDetails);
            }

            void IActionFilter.OnActionExecuted(ActionExecutedContext _)
            {
            }
        }
    }
}
