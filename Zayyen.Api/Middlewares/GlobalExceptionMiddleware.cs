using System.Net;
using FluentValidation;
using Zayyen.Api.Bases;

namespace Zayyen.Api.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var validationEx = FindValidationException(ex);

            if (validationEx is not null)
            {
                _logger.LogWarning(
                    validationEx,
                    "Validation failed. Path: {Path}",
                    context.Request.Path);

                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();

                var errors = validationEx.Errors
                    .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
                    .ToList();

                var response = ApiResponse.BadRequestResponse(
                    "فشل التحقق من صحة البيانات",
                    errors);

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(response);
                return;
            }

            _logger.LogError(
                ex,
                "Unhandled exception. Path: {Path}",
                context.Request.Path);

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();

            var fallback = ApiResponse.InternalServerErrorResponse(
                "حدث خطأ داخلي في الخادم");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(fallback);
        }
    }

    private static ValidationException? FindValidationException(Exception ex)
    {
        if (ex is ValidationException ve)
            return ve;

        if (ex is AggregateException agg)
        {
            foreach (var inner in agg.Flatten().InnerExceptions)
            {
                var found = FindValidationException(inner);
                if (found is not null)
                    return found;
            }
        }

        return ex.InnerException is not null
            ? FindValidationException(ex.InnerException)
            : null;
    }
}