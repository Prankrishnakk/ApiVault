using System.Security.Cryptography;
using System.Text;
using AzureVault.Data;
using AzureVault.Model;
using Microsoft.EntityFrameworkCore;

namespace AzureVault.Service
{
    public class ApiKeyRotationService : BackgroundService
    {
        private readonly ILogger<ApiKeyRotationService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public ApiKeyRotationService(ILogger<ApiKeyRotationService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    // Get all active keys due for rotation
                    var keysToRotate = await dbContext.MasterApiKeys
                        .Where(k => k.IsActive && DateTime.Now >= k.NextRotation)
                        .ToListAsync(stoppingToken);

                    if (!keysToRotate.Any())
                    {
                        _logger.LogInformation("No API keys to rotate at this time.");
                    }

                    foreach (var key in keysToRotate)
                    {
                        key.KeyValue = GenerateApiKey(key.KeyName);
                        key.LastRotated = DateTime.Now;
                        key.NextRotation = DateTime.Now.AddMinutes(key.RotationMinutes);

                        _logger.LogInformation($"Rotated API key '{key.KeyName}' for project '{key.ProjectName}' at {DateTime.UtcNow}. Next rotation at {key.NextRotation}.");
                    }

                    if (keysToRotate.Count > 0)
                    {
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error rotating API keys.");
                }

                await Task.Delay(TimeSpan.FromSeconds(40), stoppingToken);
            }
        }

        private string GenerateApiKey(string keyName)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(keyName + DateTime.UtcNow.Ticks));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()));
            return Convert.ToBase64String(hash);
        }
    }
}
