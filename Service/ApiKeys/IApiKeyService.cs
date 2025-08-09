using AzureVault.DTOs;

namespace AzureVault.Service.ApiKeys
{
    public interface IApiKeyService
    {
        Task<ApiKeyDto> CreateApiKey(string projectName, string keyName);
        Task<ApiKeyDto?> GetApiKeyById(int id);
    }
}
