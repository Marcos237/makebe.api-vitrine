namespace Api.makebe.vitrine.Middleware;

public sealed class ApiSecurityOptions
{
    public const string SectionName = "ApiSecurity";

    public bool Enabled { get; set; }

    public string HeaderName { get; set; } = "ApiSecurity";

    public string ApiKey { get; set; } = string.Empty;

    public string SessionApiKey { get; set; } = string.Empty;
}