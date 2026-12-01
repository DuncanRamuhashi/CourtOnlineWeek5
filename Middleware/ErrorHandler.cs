using Microsoft.AspNetCore.Mvc;

namespace CourtOnlineWeek5.Generic
{
    public static class ErrorHandler
    {
        public static async Task<IActionResult> ExecuteAsync(Func<Task<IActionResult>> action,ILogger? logger = null)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occurred while processing a request.");

                var isDevelopment = string.Equals(
                    Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                    Environments.Development,
                    StringComparison.OrdinalIgnoreCase);

                return new ObjectResult(isDevelopment
                    ? $"An error occurred while processing your request.\n\n{ex}"
                    : "An error occurred while processing your request.")
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}