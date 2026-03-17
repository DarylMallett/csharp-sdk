using System.Text.Json.Serialization;

namespace Mailchk.Models;

/// <summary>
/// Represents API usage and quota information.
/// </summary>
public sealed class UsageInfo
{
    /// <summary>
    /// Gets or sets the current subscription plan.
    /// </summary>
    [JsonPropertyName("plan")]
    public string Plan { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the number of API calls used in the current billing cycle.
    /// </summary>
    [JsonPropertyName("used")]
    public int Used { get; set; }
    
    /// <summary>
    /// Gets or sets the total API calls allowed in the current billing cycle.
    /// </summary>
    [JsonPropertyName("limit")]
    public int Limit { get; set; }
    
    /// <summary>
    /// Gets or sets the number of API calls remaining in the current billing cycle.
    /// </summary>
    [JsonPropertyName("remaining")]
    public int Remaining { get; set; }
    
    /// <summary>
    /// Gets or sets the date when the usage quota resets.
    /// </summary>
    [JsonPropertyName("reset_date")]
    public string ResetDate { get; set; } = string.Empty;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="UsageInfo"/> class.
    /// </summary>
    public UsageInfo()
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="UsageInfo"/> class.
    /// </summary>
    /// <param name="plan">The subscription plan.</param>
    /// <param name="used">The number of API calls used.</param>
    /// <param name="limit">The total API calls allowed.</param>
    /// <param name="remaining">The number of API calls remaining.</param>
    /// <param name="resetDate">The date when the usage quota resets.</param>
    public UsageInfo(string plan, int used, int limit, int remaining, string resetDate)
    {
        Plan = plan ?? string.Empty;
        Used = used;
        Limit = limit;
        Remaining = remaining;
        ResetDate = resetDate ?? string.Empty;
    }
    
    /// <summary>
    /// Gets the percentage of quota used.
    /// </summary>
    /// <returns>Usage percentage (0.0 to 100.0).</returns>
    public double GetPercentageUsed()
    {
        return Limit > 0 ? (Used * 100.0) / Limit : 0.0;
    }
    
    /// <summary>
    /// Checks if the quota is nearly exhausted (>90% used).
    /// </summary>
    /// <returns>True if quota is nearly exhausted.</returns>
    public bool IsQuotaNearlyExhausted()
    {
        return GetPercentageUsed() > 90.0;
    }
    
    /// <summary>
    /// Checks if the quota is exhausted.
    /// </summary>
    /// <returns>True if quota is exhausted.</returns>
    public bool IsQuotaExhausted()
    {
        return Remaining <= 0;
    }
    
    /// <summary>
    /// Parses the reset date as a DateTime.
    /// </summary>
    /// <returns>DateTime or null if parsing fails.</returns>
    public DateTime? GetResetDateTime()
    {
        if (string.IsNullOrEmpty(ResetDate))
            return null;
        
        if (DateTime.TryParse(ResetDate, out var dateTime))
            return dateTime;
            
        return null;
    }
    
    /// <inheritdoc />
    public override string ToString()
    {
        return $"UsageInfo {{ Plan = \"{Plan}\", Used = {Used}, Limit = {Limit}, Remaining = {Remaining}, ResetDate = \"{ResetDate}\", PercentageUsed = {GetPercentageUsed():F1}% }}";
    }
}