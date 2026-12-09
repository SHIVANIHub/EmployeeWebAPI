using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeWebAPI.Filters;

/* --------------------------Phase4.2.1: Custom Action Filter for Validation--------------------------
 * Notice how in GetById(int id), DeleteById(int id), and PutReplace(int id, ....), you have to check if id <= 0 every time. Instead, let's build a Custom Action Filter that intercepts any endpoint with an "id" parameter before the controller method runs and rejects id <= 0 with 400 Bad Request.
 */

public class ValidatePositiveIdAttribute : ActionFilterAttribute
{
    // Runs BEFORE the controller action executes (after Model Binding!)
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if(context.ActionArguments.TryGetValue("id", out var value) && value is int id)
        {
            if(id <= 0)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Error = "Invalid ID",
                    Message = $"Employee ID must be greater than zero. But you sent: {id}"
                });
            }
        }
    }

    // Runs AFTER the controller action executes/finishes
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine($"[Filter Log] Finished executing {context.ActionDescriptor.DisplayName}");
    }
}
