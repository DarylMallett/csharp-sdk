using System.Text.Json.Serialization;

namespace Mailchk.Models;

/// <summary>
/// Represents the result of a bulk email validation request.
/// </summary>
public sealed class BulkValidationResult
{
    /// <summary>
    /// Gets or sets the total number of emails validated.
    /// </summary>
    [JsonPropertyName("total")]
    public int Total { get; set; }
    
    /// <summary>
    /// Gets or sets the number of valid emails.
    /// </summary>
    [JsonPropertyName("valid")]
    public int Valid { get; set; }
    
    /// <summary>
    /// Gets or sets the number of invalid emails.
    /// </summary>
    [JsonPropertyName("invalid")]
    public int Invalid { get; set; }
    
    /// <summary>
    /// Gets or sets the number of disposable emails.
    /// </summary>
    [JsonPropertyName("disposable")]
    public int Disposable { get; set; }
    
    /// <summary>
    /// Gets or sets the individual validation results.
    /// </summary>
    [JsonPropertyName("results")]
    public List<ValidationResult> Results { get; set; } = new();
    
    /// <summary>
    /// Initializes a new instance of the <see cref="BulkValidationResult"/> class.
    /// </summary>
    public BulkValidationResult()
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="BulkValidationResult"/> class.
    /// </summary>
    /// <param name="total">The total number of emails validated.</param>
    /// <param name="valid">The number of valid emails.</param>
    /// <param name="invalid">The number of invalid emails.</param>
    /// <param name="disposable">The number of disposable emails.</param>
    /// <param name="results">The individual validation results.</param>
    public BulkValidationResult(int total, int valid, int invalid, int disposable, List<ValidationResult> results)
    {
        Total = total;
        Valid = valid;
        Invalid = invalid;
        Disposable = disposable;
        Results = results ?? new List<ValidationResult>();
    }
    
    /// <summary>
    /// Gets the percentage of valid emails.
    /// </summary>
    /// <returns>Valid percentage (0.0 to 100.0).</returns>
    public double GetValidPercentage()
    {
        return Total > 0 ? (Valid * 100.0) / Total : 0.0;
    }
    
    /// <summary>
    /// Gets the percentage of disposable emails.
    /// </summary>
    /// <returns>Disposable percentage (0.0 to 100.0).</returns>
    public double GetDisposablePercentage()
    {
        return Total > 0 ? (Disposable * 100.0) / Total : 0.0;
    }
    
    /// <inheritdoc />
    public override string ToString()
    {
        return $"BulkValidationResult {{ Total = {Total}, Valid = {Valid}, Invalid = {Invalid}, Disposable = {Disposable}, ValidPercentage = {GetValidPercentage():F1}% }}";
    }
}