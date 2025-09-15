using Microsoft.AspNetCore.Mvc.Filters;

namespace _1309.Filters
{
    public class TimestampFilter : Attribute, IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments["task"] is Models.Task task)
            {
                task.Timestamp = DateTime.Now;
            }
        }
    }

}
