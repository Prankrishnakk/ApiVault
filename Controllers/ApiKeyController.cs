using AzureVault.DTOs;
using AzureVault.Service.ApiKeys;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AzureVault.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiKeyController : ControllerBase
    {
        private readonly IApiKeyService _apiKeyService;

        public ApiKeyController(IApiKeyService apiKeyService)
        {
            _apiKeyService = apiKeyService;
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateApiKey([FromBody] CreateApiKeyRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.ProjectName) || string.IsNullOrWhiteSpace(request.KeyName))
                return BadRequest("ProjectName and KeyName are required.");

            try
            {
                var apiKeyDto = await _apiKeyService.CreateApiKey(request.ProjectName, request.KeyName);
                return Ok(apiKeyDto);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetApiKey(int id)
        {
            var apiKeyDto = await _apiKeyService.GetApiKeyById(id);

            if (apiKeyDto == null)
                return NotFound($"No API key found with ID '{id}'.");

            return Ok(apiKeyDto);
        }


    }
}
