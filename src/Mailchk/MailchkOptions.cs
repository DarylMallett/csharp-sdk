namespace Mailchk;

/// <summary>
/// Configuration options for the Mailchk client.
/// </summary>
public sealed class MailchkOptions
{
    /// <summary>
    /// Gets or sets the Mailchk API key.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the base URL for the Mailchk API.
    /// </summary>
    public string BaseUrl { get; set; } = "https://api.mailchk.io/v1";
    
    /// <summary>
    /// Gets or sets the HTTP client timeout.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
    
    /// <summary>
    /// Gets or sets the HTTP client name to use with IHttpClientFactory.
    /// </summary>
    public string HttpClientName { get; set; } = "Mailchk";
    
    /// <summary>
    /// Validates the options.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when options are invalid.</exception>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ApiKey))
            throw new ArgumentException("API key is required", nameof(ApiKey));
        
        if (string.IsNullOrWhiteSpace(BaseUrl))
            throw new ArgumentException("Base URL is required", nameof(BaseUrl));
        
        if (!Uri.IsWellFormedUriString(BaseUrl, UriKind.Absolute))
            throw new ArgumentException("Base URL must be a valid absolute URI", nameof(BaseUrl));
        
        if (Timeout <= TimeSpan.Zero)
            throw new ArgumentException("Timeout must be positive", nameof(Timeout));
    }
}