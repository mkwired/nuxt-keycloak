using System.Text.Json;
using System.Text.Json.Serialization;

namespace KeycloakImport;

public static class AspNetIdentityV2HashConverter
{
    private const byte AspNetIdentityV2FormatMarker = 0x00;
    private const int SaltLength = 16;
    private const int SubkeyLength = 32;
    private const int HashIterations = 1000;
    private const string KeycloakAlgorithm = "pbkdf2";

    public static KeycloakCredentialRepresentation ToKeycloakCredential(string aspNetIdentityPasswordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(aspNetIdentityPasswordHash);

        byte[] decodedHash;

        try
        {
            decodedHash = Convert.FromBase64String(aspNetIdentityPasswordHash);
        }
        catch (FormatException ex)
        {
            throw new ArgumentException("The ASP.NET Identity password hash is not valid Base64.", nameof(aspNetIdentityPasswordHash), ex);
        }

        if (decodedHash.Length != 1 + SaltLength + SubkeyLength)
        {
            throw new ArgumentException(
                $"Expected an ASP.NET Identity v2 hash payload of 49 bytes, but got {decodedHash.Length} bytes.",
                nameof(aspNetIdentityPasswordHash));
        }

        if (decodedHash[0] != AspNetIdentityV2FormatMarker)
        {
            throw new ArgumentException(
                $"Expected ASP.NET Identity v2 format marker 0x00, but got 0x{decodedHash[0]:X2}.",
                nameof(aspNetIdentityPasswordHash));
        }

        var salt = new byte[SaltLength];
        Buffer.BlockCopy(decodedHash, 1, salt, 0, salt.Length);

        var subkey = new byte[SubkeyLength];
        Buffer.BlockCopy(decodedHash, 1 + SaltLength, subkey, 0, subkey.Length);

        return new KeycloakCredentialRepresentation
        {
            Type = "password",
            Temporary = false,
            CredentialData = JsonSerializer.Serialize(new KeycloakCredentialData
            {
                Algorithm = KeycloakAlgorithm,
                HashIterations = HashIterations,
                AdditionalParameters = new Dictionary<string, string>()
            }),
            SecretData = JsonSerializer.Serialize(new KeycloakSecretData
            {
                Salt = Convert.ToBase64String(salt),
                Value = Convert.ToBase64String(subkey),
                AdditionalParameters = new Dictionary<string, string>()
            })
        };
    }
}

public sealed class KeycloakUserRepresentation
{
    [JsonPropertyName("username")]
    public required string Username { get; init; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; } = true;

    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonPropertyName("emailVerified")]
    public bool EmailVerified { get; init; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    [JsonPropertyName("attributes")]
    public Dictionary<string, string[]> Attributes { get; init; } = new();

    [JsonPropertyName("credentials")]
    public List<KeycloakCredentialRepresentation> Credentials { get; init; } = new();
}

public sealed class KeycloakCredentialRepresentation
{
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("temporary")]
    public bool Temporary { get; init; }

    [JsonPropertyName("credentialData")]
    public required string CredentialData { get; init; }

    [JsonPropertyName("secretData")]
    public required string SecretData { get; init; }
}

internal sealed class KeycloakCredentialData
{
    [JsonPropertyName("algorithm")]
    public required string Algorithm { get; init; }

    [JsonPropertyName("hashIterations")]
    public int HashIterations { get; init; }

    [JsonPropertyName("additionalParameters")]
    public Dictionary<string, string> AdditionalParameters { get; init; } = new();
}

internal sealed class KeycloakSecretData
{
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    [JsonPropertyName("salt")]
    public required string Salt { get; init; }

    [JsonPropertyName("additionalParameters")]
    public Dictionary<string, string> AdditionalParameters { get; init; } = new();
}
