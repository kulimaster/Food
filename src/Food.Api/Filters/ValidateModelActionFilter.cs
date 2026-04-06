using Microsoft.AspNetCore.Mvc.Filters;

namespace Food.Api.Filters;

internal sealed class ValidateModelActionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            // todo replace with error repose
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
