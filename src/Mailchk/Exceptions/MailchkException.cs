using System.Runtime.Serialization;

namespace Mailchk.Exceptions;

/// <summary>
/// Base exception class for all Mailchk SDK errors.
/// </summary>
[Serializable]
public class MailchkException : Exception
{
    /// <summary>
    /// Gets the error code associated with this exception.
    /// </summary>
    public string? ErrorCode { get; }
    
    /// <summary>
    /// Gets the HTTP status code associated with this exception.
    /// </summary>
    public int StatusCode { get; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkException"/> class.
    /// </summary>
    public MailchkException() : base()
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public MailchkException(string message) : base(message)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The error code.</param>
    public MailchkException(string message, string? errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception.</param>
    public MailchkException(string message, Exception innerException) : base(message, innerException)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The error code.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    public MailchkException(string message, string? errorCode, int statusCode) : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The error code.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <param name="innerException">The inner exception.</param>
    public MailchkException(string message, string? errorCode, int statusCode, Exception innerException) 
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The serialization info.</param>
    /// <param name="context">The streaming context.</param>
    protected MailchkException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
        ErrorCode = info.GetString(nameof(ErrorCode));
        StatusCode = info.GetInt32(nameof(StatusCode));
    }
    
    /// <inheritdoc />
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue(nameof(ErrorCode), ErrorCode);
        info.AddValue(nameof(StatusCode), StatusCode);
    }
    
    /// <inheritdoc />
    public override string ToString()
    {
        var result = GetType().Name;
        
        if (!string.IsNullOrEmpty(ErrorCode))
            result += $" [{ErrorCode}]";
            
        if (StatusCode > 0)
            result += $" (HTTP {StatusCode})";
            
        result += $": {Message}";
        
        if (InnerException != null)
            result += $" ---> {InnerException}";
            
        return result;
    }
}