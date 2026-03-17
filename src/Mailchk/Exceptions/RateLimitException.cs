using System.Runtime.Serialization;

namespace Mailchk.Exceptions;

/// <summary>
/// Exception thrown when the API rate limit has been exceeded.
/// </summary>
[Serializable]
public sealed class RateLimitException : MailchkException
{
    /// <summary>
    /// Gets the number of seconds to wait before retrying the request.
    /// </summary>
    public int? RetryAfter { get; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="RateLimitException"/> class.
    /// </summary>
    public RateLimitException() 
        : base("Rate limit exceeded. Please try again later.", "RATE_LIMIT_EXCEEDED", 429)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="RateLimitException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public RateLimitException(string message) 
        : base(message, "RATE_LIMIT_EXCEEDED", 429)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="RateLimitException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="retryAfter">The number of seconds to wait before retrying.</param>
    public RateLimitException(string message, int? retryAfter) 
        : base(message, "RATE_LIMIT_EXCEEDED", 429)
    {
        RetryAfter = retryAfter;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="RateLimitException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="retryAfter">The number of seconds to wait before retrying.</param>
    /// <param name="innerException">The inner exception.</param>
    public RateLimitException(string message, int? retryAfter, Exception innerException) 
        : base(message, "RATE_LIMIT_EXCEEDED", 429, innerException)
    {
        RetryAfter = retryAfter;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="RateLimitException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The serialization info.</param>
    /// <param name="context">The streaming context.</param>
    private RateLimitException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
        RetryAfter = info.GetValue(nameof(RetryAfter), typeof(int?)) as int?;
    }
    
    /// <inheritdoc />
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue(nameof(RetryAfter), RetryAfter);
    }
    
    /// <inheritdoc />
    public override string ToString()
    {
        var result = base.ToString();
        if (RetryAfter.HasValue)
            result += $" Retry after {RetryAfter.Value} seconds.";
        return result;
    }
}