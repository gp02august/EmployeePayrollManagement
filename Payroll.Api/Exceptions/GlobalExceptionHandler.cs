using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Payroll.Api.Exceptions
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            RequestDelegate next,
            ILogger<GlobalExceptionHandler> logger)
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
            catch (Exception exception)
            {
                var traceId = context.TraceIdentifier;

                _logger.LogError(
                    exception,
                    "Request failed. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                    traceId,
                    context.Request.Method,
                    context.Request.Path);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();

                var (statusCode, message) = exception switch
                {
                    // Invalid input
                    ArgumentException =>
                        (StatusCodes.Status400BadRequest, exception.Message),

                    // PostgreSQL bussiness-rule exceptions
                    PostgresException postgresException
                        when postgresException.SqlState == "P0001"
                             && postgresException.MessageText.Contains(
                                 "Payroll already exists",
                                 StringComparison.OrdinalIgnoreCase) =>
                        (StatusCodes.Status409Conflict,
                         "Payroll already exists for the requested month and year."),

                    PostgresException postgresException
                       when postgresException.SqlState == "P0001"
                            && (postgresException.MessageText.Contains(
                                    "Invalid payroll month",
                                    StringComparison.OrdinalIgnoreCase)
                                || postgresException.MessageText.Contains(
                                    "Invalid payroll year",
                                    StringComparison.OrdinalIgnoreCase)) =>
                       (StatusCodes.Status400BadRequest, postgresException.MessageText),

                    PostgresException postgresException
                        when postgresException.SqlState == "P0001"
                             && (postgresException.MessageText.Contains(
                                     "No eligible active employees",
                                     StringComparison.OrdinalIgnoreCase)
                                 || postgresException.MessageText.Contains(
                                     "missing attendance",
                                     StringComparison.OrdinalIgnoreCase)
                                 || postgresException.MessageText.Contains(
                                     "No payroll details were generated",
                                     StringComparison.OrdinalIgnoreCase)) =>
                        (StatusCodes.Status422UnprocessableEntity, postgresException.MessageText),

                    // Unique constraint violation
                    PostgresException postgresException
                        when postgresException.SqlState == "23505" =>
                        (StatusCodes.Status409Conflict,
                         "A record with the same unique value already exists."),

                    // Unexpected errors
                    _ =>
                        (StatusCodes.Status500InternalServerError,
                         "An unexpected server error occurred.")
                };

                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/problem+json";

                var problemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = message
                };

                problemDetails.Extensions["traceId"] = traceId;

                await context.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken: context.RequestAborted);
            }
        }
    }
}
