using System.Runtime.Serialization;

namespace Mailchk.Exceptions;

/// <summary>
/// Exception thrown when a general API error occurs (server errors, network issues, etc.).
/// </summary>
[Serializable]
public sealed class ApiException : MailchkException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public ApiException(string message) 
        : base(message, "API_ERROR")
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    public ApiException(string message, int statusCode) 
        : base(message, "API_ERROR", statusCode)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The error code.</param>
    public ApiException(string message, string errorCode) 
        : base(message, errorCode)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The error code.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    public ApiException(string message, string errorCode, int statusCode) 
        : base(message, errorCode, statusCode)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ApiException(string message, Exception innerException) 
        : base(message, "API_ERROR", 0, innerException)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The error code.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <param name="innerException">The inner exception.</param>
    public ApiException(string message, string errorCode, int statusCode, Exception innerException) 
        : base(message, errorCode, statusCode, innerException)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The serialization info.</param>
    /// <param name="context">The streaming context.</param>
    private ApiException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }
}