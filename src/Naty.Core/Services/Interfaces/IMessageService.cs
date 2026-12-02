using System.Threading;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.Interfaces
{
    public interface IMessageService
    {        
        /// <summary>
        /// Sends a message asynchronously using the provided message request.
        /// </summary>
        /// <param name="request">The message request containing details such as recipient, content, and scheduling options.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="MessageResponse"/> with the status and details of the sent message(s).</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<MessageResponse>> SendAsync(MessageRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sends a message asynchronously using the provided message request and additional options.
        /// </summary>
        /// <param name="request">The message request containing details such as recipient, content, and scheduling options.</param>
        /// <param name="options">Additional options for the request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="MessageResponse"/> with the status and details of the sent message(s).</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<MessageResponse>> SendAsync(MessageRequest request, IRequestOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sends multiple messages asynchronously using the provided collection of message requests.
        /// </summary>
        /// <param name="request">A collection of message requests to be sent.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="MessagesResponse"/> with the status and details of the sent messages.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<MessagesResponse>> BulkSendAsync(IEnumerable<MessageRequest> request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sends multiple messages asynchronously using the provided collection of message requests and additional options.
        /// </summary>
        /// <param name="request">A collection of message requests to be sent.</param>
        /// <param name="options">Additional options for the request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="MessagesResponse"/> with the status and details of the sent messages.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<MessagesResponse>> BulkSendAsync(IEnumerable<MessageRequest> request, IRequestOptions options, CancellationToken cancellationToken = default);
    }
}
