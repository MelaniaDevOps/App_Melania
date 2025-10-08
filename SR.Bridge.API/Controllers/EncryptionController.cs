using Microsoft.AspNetCore.Mvc;
using SR.Bridge.API.Services;
using SR.Bridge.API.Models;

namespace SR.Bridge.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EncryptionController : ControllerBase
{
    private readonly SREncryptionService _encryption;
    private readonly DatabaseService _database;
    private readonly ILogger<EncryptionController> _logger;

    public EncryptionController(
        SREncryptionService encryption,
        DatabaseService database,
        ILogger<EncryptionController> logger)
    {
        _encryption = encryption;
        _database = database;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { 
            message = "SR Bridge API funcionando", 
            version = "1.0.0",
            timestamp = DateTime.Now 
        });
    }

    [HttpPost("decrypt")]
    public IActionResult Decrypt([FromBody] EncryptionRequest request)
    {
        try
        {
            var decrypted = _encryption.Decrypt(request.Value, request.UseHex);
            return Ok(new { value = decrypted, success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error desencriptando valor");
            return StatusCode(500, new { error = ex.Message, success = false });
        }
    }

    [HttpPost("encrypt")]
    public IActionResult Encrypt([FromBody] EncryptionRequest request)
    {
        try
        {
            var encrypted = _encryption.Encrypt(request.Value, request.UseHex);
            return Ok(new { value = encrypted, success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error encriptando valor");
            return StatusCode(500, new { error = ex.Message, success = false });
        }
    }

    [HttpPost("decrypt-batch")]
    public IActionResult DecryptBatch([FromBody] BatchDecryptRequest request)
    {
        try
        {
            var decrypted = _encryption.DecryptBatch(request.Values, request.UseHex);
            return Ok(new { values = decrypted, success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error desencriptando lote");
            return StatusCode(500, new { error = ex.Message, success = false });
        }
    }

    [HttpPost("query")]
    public async Task<IActionResult> Query([FromBody] QueryRequest request)
    {
        try
        {
            var results = await _database.QueryWithDecryption(
                request.BranchId,
                request.Query,
                request.EncryptedColumns,
                request.UseHex
            );

            return Ok(new { data = results, count = results.Count, success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ejecutando query");
            return StatusCode(500, new { error = ex.Message, success = false });
        }
    }

    [HttpGet("test-connection/{branchId}")]
    public async Task<IActionResult> TestConnection(string branchId)
    {
        try
        {
            var connected = await _database.TestConnection(branchId);
            return Ok(new { connected, branchId, success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error probando conexión");
            return StatusCode(500, new { error = ex.Message, success = false });
        }
    }
}
