using FoodPantry.Contracts.Exceptions;

namespace FoodPantry.API.Middleware;

public class NotFoundResponseMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (NotFoundException notFound)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;

            context.Response.Clear();
            await context.Response.WriteAsync(notFound.Message);
        }
    }
}