using System.Net;
using System.Text.Json;

using AgricultureMarketplace.Application.Common.Responses;

namespace AgricultureMarketplace.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(
                context,
                ex
            );
        }
    }

    private static Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType =
            "application/json";

        context.Response.StatusCode =
            (int)HttpStatusCode.BadRequest;

        var response =
            ApiResponse<string>.FailResponse(
                exception.Message,
                context.Response.StatusCode
            );

        response.TraceId =
            context.TraceIdentifier;

        var json =
            JsonSerializer.Serialize(response);

        return context.Response.WriteAsync(json);
    }
}