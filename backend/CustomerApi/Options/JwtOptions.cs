namespace CustomerApi.Options;

/// <summary>
/// Bound from the "Jwt" configuration section. Defaults are DEVELOPMENT ONLY;
/// override with environment variables (Jwt__Key, Jwt__Issuer ...) or user-secrets in real use.
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "CustomerApi";
    public string Audience { get; set; } = "CustomerApp";
    public string Key { get; set; } = "DEV-ONLY-change-me-super-secret-key-at-least-32-chars!";
    public int ExpiryMinutes { get; set; } = 60;
}
