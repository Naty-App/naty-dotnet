using System.Threading;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.Interfaces
{
    public interface ICampaignService
    {
        /// <summary>
        /// Creates a new campaign based on the provided campaign request.
        /// </summary>
        /// <param name="request">The campaign request containing details such as messages, scheduling, and target audience.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="CampaignResponse"/> with the campaign details and status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<CampaignResponse> CreateAsync(CampaignRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new campaign based on the provided campaign request and additional options.
        /// </summary>
        /// <param name="request">The campaign request containing details such as messages, scheduling, and target audience.</param>
        /// <param name="options">Additional options for the campaign request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="CampaignResponse"/> with the campaign details and status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<CampaignResponse> CreateAsync(CampaignRequest request, CampaignRequestOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a summary of the campaign corresponding to the provided campaign ID.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="CampaignSummaryResponse"/> with the campaign summary details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaignId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a summary of the campaign corresponding to the provided campaign ID, with additional options for customization.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign.</param>
        /// <param name="options">Additional options for the request, such as filtering or pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="CampaignSummaryResponse"/> with the campaign summary details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts a campaign corresponding to the provided campaign ID.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign to be started.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="StartCampaignResponse"/> with the campaign start status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<StartCampaignResponse> StartAsync(Guid campaignId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts a campaign corresponding to the provided campaign ID, with additional options for customization.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign to be started.</param>
        /// <param name="options">Additional options for the request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable of <see cref="CampaignSummaryResponse"/> with the campaign start status and details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<StartCampaignResponse> StartAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Suspends a campaign corresponding to the provided campaign ID.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign to be suspended.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="SuspendCampaignResponse"/> with the campaign suspension status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Suspends a campaign corresponding to the provided campaign ID, with additional options for customization.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign to be suspended.</param>
        /// <param name="options">Additional options for the request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="SuspendCampaignResponse"/> with the campaign suspension status and details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new campaign with instant delivery based on the provided campaign request.
        /// </summary>
        /// <param name="request">The campaign request containing details such as messages, scheduling, and target audience.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="CampaignResponse"/> with the campaign details and status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new campaign with instant delivery based on the provided campaign request and additional options.
        /// </summary>
        /// <param name="request">The campaign request containing details such as messages, scheduling, and target audience.</param>
        /// <param name="options">Additional options for the campaign request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="CampaignResponse"/> with the campaign details and status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CampaignRequestOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a campaign corresponding to the provided campaign ID.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign to be deleted.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="DeleteCampaignResponse"/> with the campaign deletion status.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a campaign corresponding to the provided campaign ID, with additional options for customization.
        /// </summary>
        /// <param name="campaignId">The unique identifier of the campaign to be deleted.</param>
        /// <param name="options">Additional options for the request, such as priority or custom settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="DeleteCampaignResponse"/> with the campaign deletion status and details.</returns>
        /// <exception cref="Naty.Core.Exceptions.MaxRequestPerHourException">Thrown when the maximum number of requests per hour is exceeded.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyHttpRequestException">Thrown when the API request fails due to an HTTP error.</exception>
        /// <exception cref="Naty.Core.Exceptions.SlowDownException">Thrown when the API requests are being made too quickly.</exception>
        /// <exception cref="Naty.Core.Exceptions.NatyValidationException">Thrown when the request validation fails.</exception>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default);
    }
}
