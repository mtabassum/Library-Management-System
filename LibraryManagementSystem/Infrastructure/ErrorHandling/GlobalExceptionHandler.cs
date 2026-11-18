
using LibraryManagementSystem.Abstractions.Validation;
using LibraryManagementSystem.Infrastructure.Middleware;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.ErrorHandling;
    /// <summary>
    /// Catches anything that escapes a controller action, logs it once with the
    /// full stack trace, and returns a consistent ProblemDetails body carrying
    /// the request's correlation id.
    ///
    /// This handles UNEXPECTED failures only (bugs, database outages). Expected
    /// business failures are reported with Result&lt;T&gt; inside the handlers and
    /// never reach this class.
    ///
    /// </summary>
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var correlationId = ReadCorrelationId(httpContext);

            if (exception is ValidationException validationException)
            {
                return await HandleValidationAsync(
                    httpContext, validationException, correlationId, cancellationToken);
            }

           if (IsConflict(exception))
           {
               return await HandleConflictAsync(httpContext, correlationId, cancellationToken);
           }

        _logger.LogError(exception,
                "Unhandled exception on {Method} {Path}. CorrelationId: {CorrelationId}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                correlationId);

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Something went wrong. Please try again.",
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };

            problem.Extensions["correlationId"] = correlationId;

            if (_environment.IsDevelopment())
            {
                problem.Detail = exception.Message;
                problem.Extensions["exceptionType"] = exception.GetType().Name;
            }

            httpContext.Response.StatusCode = problem.Status.Value;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

            return true;
        }

        private async ValueTask<bool> HandleValidationAsync(
            HttpContext httpContext,
            ValidationException exception,
            string correlationId,
            CancellationToken cancellationToken)
        {
            _logger.LogWarning(
                "Validation failed on {Method} {Path}. CorrelationId: {CorrelationId}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                correlationId);

            // ValidationProblemDetails fills in its own Title and puts the
            // failures under "errors", keyed by property name, so the client can
            // show each message beside its own input.
            var problem = new ValidationProblemDetails(exception.Errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };

            problem.Extensions["correlationId"] = correlationId;

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

            return true;
        }
    /// <summary>
    /// True when two requests changed the same data at the same moment:
    ///   - DbUpdateConcurrencyException: the copy's RowVersion no longer
    ///     matched, because someone else saved first.
    ///   - SqlException 2601 / 2627: a unique index refused a duplicate row
    ///     (for example, a second active borrowing for the same copy).
    /// </summary>
    private static bool IsConflict(Exception exception) =>
        exception is DbUpdateConcurrencyException
        || exception is DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } };

    /// <summary>
    /// Returns a 409 in the same ProblemDetails shape as everything else,
    /// so the client shows the title to the librarian. Logged as a warning,
    /// not an error: it is a timing clash, not a bug.
    /// </summary>
    private async ValueTask<bool> HandleConflictAsync(
        HttpContext httpContext,
        string correlationId,
        CancellationToken cancellationToken)
    {
        _logger.LogWarning(
            "Conflicting update on {Method} {Path}. CorrelationId: {CorrelationId}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            correlationId);

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Someone else changed this record at the same time. Please refresh and try again.",
            Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
        };

        problem.Extensions["errorCode"] = "Concurrency.Conflict";
        problem.Extensions["correlationId"] = correlationId;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }

    /// <summary>
    /// Falls back to TraceIdentifier so the handler still works if
    /// CorrelationIdMiddleware is not registered or failed early.
    /// </summary>
    private static string ReadCorrelationId(HttpContext context) =>
            context.Items.TryGetValue(CorrelationIdMiddleware.ItemKey, out var value)
            && value is string id
                ? id
                : context.TraceIdentifier;
    }


