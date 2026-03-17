using System.Runtime.Serialization;

namespace Mailchk.Exceptions;

/// <summary>
/// Exception thrown when request validation fails due to invalid input parameters.
/// </summary>
[Serializable]
public sealed class ValidationException : MailchkException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public ValidationException(string message) 
        : base(message, "VALIDATION_ERROR", 400)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ValidationException(string message, Exception innerException) 
        : base(message, "VALIDATION_ERROR", 400, innerException)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The error code.</param>
    public ValidationException(string message, string errorCode) 
        : base(message, errorCode, 400)
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The serialization info.</param>
    /// <param name="context">The streaming context.</param>
    private ValidationException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }
}