using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class SecretsController : ControllerBase
{
    private readonly KeyVaultService _keyVaultService;

    public SecretsController(KeyVaultService keyVaultService)
    {
        _keyVaultService = keyVaultService;
    }

    [HttpGet("{secretName}")]
    public async Task<IActionResult> GetSecret(string secretName)
    {
        var secretValue = await _keyVaultService.GetSecretAsync(secretName);
        return Ok(secretValue);
    }
}
