using GymManagementSystem.Rules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GymManagementSystem.Helpers
{
    // The one place a broken rule becomes a response. Other exceptions stay 500.
    public class RuleExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not RuleException rule) return;

            context.Result = new ObjectResult(new { Success = false, rule.Message })
            {
                StatusCode = rule is ForbiddenException ? StatusCodes.Status403Forbidden : StatusCodes.Status400BadRequest
            };
            context.ExceptionHandled = true;
        }
    }
}
