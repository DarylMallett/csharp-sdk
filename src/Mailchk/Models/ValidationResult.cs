using System.Text.Json.Serialization;

namespace Mailchk.Models;

/// <summary>
/// Represents the result of an email validation request.
/// </summary>
public sealed class ValidationResult
{
    /// <summary>
    /// Gets or sets the validated email address.
    /// </summary>
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the domain part of the email.
    /// </summary>
    [JsonPropertyName("domain")]
    public string Domain { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets a value indicating whether the email is valid.
    /// </summary>
    [JsonPropertyName("valid")]
    public bool Valid { get; set; }
    
    /// <summary>
    /// Gets or sets a value indicating whether the email uses a disposable/temporary provider.
    /// </summary>
    [JsonPropertyName("disposable")]
    public bool Disposable { get; set; }
    
    /// <summary>
    /// Gets or sets a value indicating whether the domain is flagged as a scam domain.
    /// </summary>
    [JsonPropertyName("scam_domain")]
    public bool ScamDomain { get; set; }
    
    /// <summary>
    /// Gets or sets a value indicating whether the domain has MX records.
    /// </summary>
    [JsonPropertyName("mx_exists")]
    public bool MxExists { get; set; }
    
    /// <summary>
    /// Gets or sets the MX records for the domain.
    /// </summary>
    [JsonPropertyName("mx_records")]
    public List<MxRecord> MxRecords { get; set; } = new();
    
    /// <summary>
    /// Gets or sets a value indicating whether the MX servers are blacklisted.
    /// </summary>
    [JsonPropertyName("blacklisted_mx")]
    public bool BlacklistedMx { get; set; }
    
    /// <summary>
    /// Gets or sets a value indicating whether the email uses a free provider (Gmail, Yahoo, etc.).
    /// </summary>
    [JsonPropertyName("free_email")]
    public bool FreeEmail { get; set; }
    
    /// <summary>
    /// Gets or sets the suggested correction for domain typos.
    /// </summary>
    [JsonPropertyName("did_you_mean")]
    public string DidYouMean { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the risk score level.
    /// </summary>
    [JsonPropertyName("risk_score")]
    public string RiskScore { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the risk factors contributing to the risk score.
    /// </summary>
    [JsonPropertyName("risk_factors")]
    public List<string> RiskFactors { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the reason if the email is invalid.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
    
    /// <summary>
    /// Gets or sets the detected email provider name.
    /// </summary>
    [JsonPropertyName("email_provider")]
    public string? EmailProvider { get; set; }
    
    /// <summary>
    /// Gets or sets the deliverability score (0-100).
    /// </summary>
    [JsonPropertyName("deliverability_score")]
    public int DeliverabilityScore { get; set; }
    
    /// <summary>
    /// Gets or sets the SPF authentication status.
    /// </summary>
    [JsonPropertyName("spf")]
    public string Spf { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the DMARC policy status.
    /// </summary>
    [JsonPropertyName("dmarc")]
    public string Dmarc { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the normalized/canonical form of the email.
    /// </summary>
    [JsonPropertyName("normalized_email")]
    public string NormalizedEmail { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets a value indicating whether the email uses aliasing.
    /// </summary>
    [JsonPropertyName("is_aliased")]
    public bool IsAliased { get; set; }
    
    /// <summary>
    /// Gets or sets the type of aliasing used.
    /// </summary>
    [JsonPropertyName("alias_type")]
    public string? AliasType { get; set; }
    
    /// <summary>
    /// Checks if the email is safe to use (valid and low/medium risk).
    /// </summary>
    /// <returns>True if safe, false otherwise.</returns>
    public bool IsSafe()
    {
        return Valid && (RiskScore == "low" || RiskScore == "medium");
    }
    
    /// <summary>
    /// Checks if the email has high risk.
    /// </summary>
    /// <returns>True if high or critical risk, false otherwise.</returns>
    public bool IsHighRisk()
    {
        return RiskScore == "high" || RiskScore == "critical";
    }
    
    /// <summary>
    /// Checks if the email has good deliverability.
    /// </summary>
    /// <param name="threshold">Minimum deliverability score (default: 50).</param>
    /// <returns>True if deliverable, false otherwise.</returns>
    public bool IsDeliverable(int threshold = 50)
    {
        return DeliverabilityScore >= threshold;
    }
    
    /// <summary>
    /// Checks if the domain has valid SPF and DMARC authentication.
    /// </summary>
    /// <returns>True if both SPF and DMARC pass, false otherwise.</returns>
    public bool HasValidAuth()
    {
        return Spf == "pass" && Dmarc == "pass";
    }
    
    /// <inheritdoc />
    public override string ToString()
    {
        return $"ValidationResult {{ Email = \"{Email}\", Valid = {Valid}, Disposable = {Disposable}, RiskScore = \"{RiskScore}\", DeliverabilityScore = {DeliverabilityScore} }}";
    }
}