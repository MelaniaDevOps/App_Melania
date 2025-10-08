using Dapper;
using Microsoft.Data.SqlClient;

namespace SR.Bridge.API.Services;

public class DatabaseService
{
    private readonly IConfiguration _config;
    private readonly SREncryptionService _encryption;
    private readonly ILogger<DatabaseService> _logger;

    public DatabaseService(
        IConfiguration config, 
        SREncryptionService encryption,
        ILogger<DatabaseService> logger)
    {
        _config = config;
        _encryption = encryption;
        _logger = logger;
    }

    public async Task<List<Dictionary<string, object>>> QueryWithDecryption(
        string branchId,
        string query,
        string[] encryptedColumns,
        bool useHex = true)
    {
        var connectionString = _config.GetConnectionString(branchId);

        if (string.IsNullOrEmpty(connectionString))
            throw new Exception($"No se encontró configuración para sucursal: {branchId}");

        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        var results = await connection.QueryAsync(query);
        var processedResults = new List<Dictionary<string, object>>();

        foreach (var row in results)
        {
            var dict = (IDictionary<string, object>)row;
            var processed = new Dictionary<string, object>();

            foreach (var kvp in dict)
            {
                if (encryptedColumns.Contains(kvp.Key) && 
                    kvp.Value != null && 
                    kvp.Value != DBNull.Value)
                {
                    try
                    {
                        processed[kvp.Key] = _encryption.Decrypt(kvp.Value.ToString()!, useHex);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error desencriptando columna: {Column}", kvp.Key);
                        processed[kvp.Key] = kvp.Value;
                    }
                }
                else
                {
                    processed[kvp.Key] = kvp.Value;
                }
            }

            processedResults.Add(processed);
        }

        return processedResults;
    }

    public async Task<bool> TestConnection(string branchId)
    {
        try
        {
            var connectionString = _config.GetConnectionString(branchId);
            if (string.IsNullOrEmpty(connectionString))
                return false;

            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error probando conexión para: {BranchId}", branchId);
            return false;
        }
    }
}
