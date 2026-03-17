using Mailchk.Models;

namespace Mailchk.Http;

/// <summary>
/// Interface for the HTTP client used to make requests to the Mailchk API.
/// </summary>
public interface IMailchkHttpClient : IDisposable
{
    /// <summary>
    /// Makes an asynchronous POST request to the API.
    /// </summary>
    /// <typeparam name="TRequest">The request type.</typeparam>
    /// <typeparam name="TResponse">The response type.</typeparam>
    /// <param name="endpoint">The API endpoint.</param>
    /// <param name="request">The request object.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response object.</returns>
    Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest request, CancellationToken cancellationToken = default)
        where TRequest : class
        where TResponse : class;
    
    /// <summary>
    /// Makes an asynchronous GET request to the API.
    /// </summary>
    /// <typeparam name="TResponse">The response type.</typeparam>
    /// <param name="endpoint">The API endpoint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response object.</returns>
    Task<TResponse> GetAsync<TResponse>(string endpoint, CancellationToken cancellationToken = default)
        where TResponse : class;
}