using AzureVault.Data;
using Microsoft.EntityFrameworkCore;

namespace AzureVault.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string HeaderName = "x-api-key";

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, AppDbContext dbContext)
        {
            var path = context.Request.Path.Value?.ToLower();

            // Skip API key check for specific paths (adjust as needed)
            if (path.Contains("/apikey/create") || path.Contains("/apikey"))
            {
                await _next(context);
                return;
            }

            var apiKeyHeader = context.Request.Headers[HeaderName].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(apiKeyHeader))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key is missing.");
                return;
            }

            // Check if provided API key matches any active key
            var key = await dbContext.MasterApiKeys
                .Where(k => k.IsActive && k.KeyValue == apiKeyHeader)
                .FirstOrDefaultAsync();

            if (key == null)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key.");
                return;
            }

            // Check expiration based on the key's rotation interval
            var elapsed = DateTime.UtcNow - key.LastRotated;
            if (elapsed.TotalMinutes > key.RotationMinutes)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key has expired.");
                return;
            }


            await _next(context);
        }
    }
}
