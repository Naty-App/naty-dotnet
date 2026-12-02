using System.Threading;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.Interfaces
{
    public interface IWhatsappService
    {
        /// <summary>
        /// Lists all WhatsApp connections available for the company.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="WhatsappResponse"/> with the WhatsApp connection details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<WhatsappResponse>> ListAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Lists all WhatsApp connections available for the company with additional request options.
        /// </summary>
        /// <param name="options">Additional options for the request, such as filtering or pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="WhatsappResponse"/> with the WhatsApp connection details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<WhatsappResponse>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts a WhatsApp connection corresponding to the provided WhatsApp ID.
        /// </summary>
        /// <param name="whatsappId">The unique identifier of the WhatsApp connection to be started.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="StartWhatsappResponse"/> with the connection start status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<StartWhatsappResponse> StartConnectionAsync(System.Guid whatsappId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts a WhatsApp connection corresponding to the provided WhatsApp ID, with additional options for customization.
        /// </summary>
        /// <param name="whatsappId">The unique identifier of the WhatsApp connection to be started.</param>
        /// <param name="options">Additional options for the request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="StartWhatsappResponse"/> with the connection start status and details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<StartWhatsappResponse> StartConnectionAsync(System.Guid whatsappId, IRequestOptions options, CancellationToken cancellationToken = default);
    }
}
