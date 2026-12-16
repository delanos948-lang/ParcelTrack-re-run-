using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ParcelTrack.Filters;

public class RequireClientAttribute : ActionFilterAttribute
{
    public RequireClientAttribute() { Order = -3000; }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var client = context.HttpContext.Request.Headers["X-Client"].ToString();
        if (string.IsNullOrWhiteSpace(client))
        {
            context.Result = new BadRequestObjectResult(new { message = "Say which program is calling: add an X-Client header" });
            return;
        }
        Console.WriteLine($"X-Client: {client} -> {context.ActionDescriptor.RouteValues["action"]}");
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine($"{context.ActionDescriptor.RouteValues["action"]} finished");
    }
}
