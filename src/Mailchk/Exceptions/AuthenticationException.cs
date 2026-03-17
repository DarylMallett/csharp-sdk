using System.Runtime.Serialization;

namespace Mailchk.Exceptions;

/// <summary>
/// Exception thrown when authentication fails due to invalid API key or unauthorized access.
/// </summary>
[Serializable]
public sealed class AuthenticationException : MailchkException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationException"/> class.
    /// </summary>
    public AuthenticationException() 
        : base("Authentication failed. Please check your API key.", "AUTHENTICATION_FAILED", 401)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public AuthenticationException(string message) 
        : base(message, "AUTHENTICATION_FAILED", 401)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception.</param>
    public AuthenticationException(string message, Exception innerException) 
        : base(message, "AUTHENTICATION_FAILED", 401, innerException)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The serialization info.</param>
    /// <param name="context">The streaming context.</param>
    private AuthenticationException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }
}