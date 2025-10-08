using System.Reflection;

namespace SR.Bridge.API.Services;

public class SREncryptionService
{
    private readonly ILogger<SREncryptionService> _logger;
    private Assembly? _srAssembly;
    private Type? _encryptionType;
    private bool _isInitialized;

    public SREncryptionService(ILogger<SREncryptionService> logger)
    {
        _logger = logger;
        InitializeDll();
    }

    private void InitializeDll()
    {
        try
        {
            var dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lib", "SR.Encryption.dll");
            
            if (!File.Exists(dllPath))
            {
                _logger.LogWarning("DLL no encontrado en: {Path}. Modo de prueba activado.", dllPath);
                _isInitialized = false;
                return;
            }

            _srAssembly = Assembly.LoadFrom(dllPath);
            _encryptionType = _srAssembly.GetTypes()
                .FirstOrDefault(t => t.Name.Contains("Encriptacion"));

            if (_encryptionType == null)
            {
                _logger.LogWarning("No se encontró la clase de encriptación en el DLL");
                _isInitialized = false;
                return;
            }

            _isInitialized = true;
            _logger.LogInformation("✅ DLL cargado correctamente: {TypeName}", _encryptionType.FullName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error cargando DLL de SoftRestaurant");
            _isInitialized = false;
        }
    }

    public string Decrypt(string encryptedValue, bool useHex = true)
    {
        if (string.IsNullOrWhiteSpace(encryptedValue))
            return string.Empty;

        if (!_isInitialized)
        {
            _logger.LogWarning("DLL no inicializado. Retornando valor sin cambios (modo prueba)");
            return encryptedValue;
        }

        try
        {
            var instance = Activator.CreateInstance(_encryptionType!);
            var method = _encryptionType!.GetMethod("desencripta");
            
            if (method == null)
                throw new Exception("No se encontró el método 'desencripta'");

            object tccadena = encryptedValue.Trim();
            object temphex = useHex ? 0 : 1;
            object[] parameters = { tccadena, temphex };

            var result = method.Invoke(instance, parameters);
            return result?.ToString()?.Trim() ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error desencriptando valor");
            throw new Exception($"Error al desencriptar: {ex.Message}", ex);
        }
    }

    public string Encrypt(string plainValue, bool useHex = true)
    {
        if (string.IsNullOrWhiteSpace(plainValue))
            return string.Empty;

        if (!_isInitialized)
        {
            _logger.LogWarning("DLL no inicializado. Retornando valor sin cambios (modo prueba)");
            return plainValue;
        }

        try
        {
            var instance = Activator.CreateInstance(_encryptionType!);
            var method = _encryptionType!.GetMethod("encripta");
            
            if (method == null)
                throw new Exception("No se encontró el método 'encripta'");

            object tccadena = plainValue.Trim();
            object temphex = useHex ? 0 : 1;
            object[] parameters = { tccadena, temphex };

            var result = method.Invoke(instance, parameters);
            return result?.ToString()?.Trim() ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error encriptando valor");
            throw new Exception($"Error al encriptar: {ex.Message}", ex);
        }
    }

    public Dictionary<string, string> DecryptBatch(Dictionary<string, string> encryptedValues, bool useHex = true)
    {
        var decrypted = new Dictionary<string, string>();

        foreach (var kvp in encryptedValues)
        {
            try
            {
                decrypted[kvp.Key] = Decrypt(kvp.Value, useHex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error desencriptando clave: {Key}", kvp.Key);
                decrypted[kvp.Key] = string.Empty;
            }
        }

        return decrypted;
    }
}
