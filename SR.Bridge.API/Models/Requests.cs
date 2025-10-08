namespace SR.Bridge.API.Models;

public record EncryptionRequest
{
    public string Value { get; init; } = string.Empty;
    public bool UseHex { get; init; } = true;
}

public record QueryRequest
{
    public string BranchId { get; init; } = string.Empty;
    public string Query { get; init; } = string.Empty;
    public string[] EncryptedColumns { get; init; } = Array.Empty<string>();
    public bool UseHex { get; init; } = true;
}

public record BatchDecryptRequest
{
    public Dictionary<string, string> Values { get; init; } = new();
    public bool UseHex { get; init; } = true;
}
