using System.Threading;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.Interfaces
{
    public interface IUserService
    {
        /// <summary>
        /// Lists all users associated with the company.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="UserInfo"/> with the user details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<UserInfo>> ListAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Lists all users associated with the company with additional request options.
        /// </summary>
        /// <param name="options">Additional options for the request, such as filtering or pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="UserInfo"/> with the user details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<UserInfo>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default);        
    }
}
