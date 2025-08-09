using AzureVault.Data;
using AzureVault.DTOs;
using AzureVault.Model;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AzureVault.Service.ApiKeys
{
    public class ApiKeyService : IApiKeyService
    {
        private readonly AppDbContext _context;

        public ApiKeyService(AppDbContext context)
        {
            _context = context;
        }

  
        public async Task<ApiKeyDto> CreateApiKey(string projectName, string keyName)
        {
    
            if (await _context.MasterApiKeys.AnyAsync(x => x.ProjectName == projectName))
                throw new InvalidOperationException($"API key for project '{projectName}' already exists.");

            var newKey = new MasterApiKey
            {
                ProjectName = projectName,
                KeyName = keyName,
                KeyValue = GenerateApiKey(keyName),
                LastRotated = DateTime.Now,
                RotationMinutes = 1, 
                NextRotation = DateTime.Now.AddMinutes(1),
                IsActive = true
            };

            _context.MasterApiKeys.Add(newKey);
            await _context.SaveChangesAsync();

            return new ApiKeyDto
            {
                KeyValue = newKey.KeyValue,
      
            };
        }


        public async Task<ApiKeyDto?> GetApiKeyById(int id)
        {
            var key = await _context.MasterApiKeys
                .FirstOrDefaultAsync(x => x.ConfigId == id);

            if (key == null) return null;

            return new ApiKeyDto
            {
                KeyValue = key.KeyValue,
            };
        }


        private string GenerateApiKey(string keyName)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(keyName + DateTime.UtcNow.Ticks));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()));
            return Convert.ToBase64String(hash);
        }
    }
}
