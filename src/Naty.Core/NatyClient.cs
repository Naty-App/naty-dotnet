using Microsoft.Extensions.Logging;
using Naty.Core.Enums;
using Naty.Core.Extensions;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Inside;
using Naty.Core.Services.Interfaces;
using Naty.Core.V3;
using Naty.Core.V2;
using System;
using System.Net.Http;

namespace Naty.Core
{
    public sealed class NatyClient : INatyClient
    {
        private readonly INatySettings _settings;
        private readonly INatyHttpClient _client;
        private readonly ILogger<NatyClient> _logger;

        public NatyClient(ApiVersion apiVersion, INatySettings settings)
            : this(apiVersion, settings, null)
        {
        }

        public NatyClient(ApiVersion apiVersion, INatySettings settings, ILoggerFactory loggerFactory)
            : this(apiVersion, settings, loggerFactory, null)
        {
        }

        /// <summary>
        /// Creates a client that sends every request (V2, V3 and Inside) through <paramref name="httpClient"/>,
        /// typically obtained from <c>IHttpClientFactory</c>. If the client has no <c>BaseAddress</c> or
        /// <c>Authorization</c> header they are taken from <paramref name="settings"/>. The client is never disposed by this SDK.
        /// </summary>
        public NatyClient(ApiVersion apiVersion, INatySettings settings, HttpClient httpClient, ILoggerFactory loggerFactory = null)
            : this(apiVersion, settings, loggerFactory, httpClient ?? throw new ArgumentNullException(nameof(httpClient)))
        {
        }

        private NatyClient(ApiVersion apiVersion, INatySettings settings, ILoggerFactory loggerFactory, HttpClient sharedHttpClient)
        {
            settings.EnsureValidSettings();
            _settings = settings;
            _logger = loggerFactory?.CreateLogger<NatyClient>();

            var httpClientLogger = loggerFactory?.CreateLogger<NatyHttpClient>();
            var serviceBaseLogger = loggerFactory?.CreateLogger<ServiceBase>();

            if (sharedHttpClient != null)
            {
                if (sharedHttpClient.BaseAddress == null)
                    sharedHttpClient.BaseAddress = new Uri(_settings.BaseUrl);
                if (sharedHttpClient.DefaultRequestHeaders.Authorization == null)
                    sharedHttpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _settings.JwtToken);
            }

            _client = sharedHttpClient != null
                ? new NatyHttpClient(sharedHttpClient, httpClientLogger)
                : new NatyHttpClient(new Uri(_settings.BaseUrl), _settings.JwtToken, httpClientLogger);

            _logger?.LogInformation("NatyClient initialized with API version {ApiVersion}", apiVersion);

            CampaignService = new CampaignServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            ChannelService = new ChannelService(apiVersion, _client, settings, serviceBaseLogger);
            MessageService = new MessageServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            QueueService = new QueueServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            UserService = new UserServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            WhatsappService = new WhatsappServiceFactory(apiVersion, _client, settings, serviceBaseLogger);

            LangchainConfigService = new Services.V2.LangchainConfigService(_client);

            var v3Options = new V3HttpClientOptions { MaxRetries = Math.Max(0, _settings.Retry) };
            var v3HttpClient = sharedHttpClient != null
                ? new V3HttpClient(sharedHttpClient, loggerFactory?.CreateLogger<V3HttpClient>(), v3Options)
                : new V3HttpClient(new Uri(_settings.BaseUrl), _settings.JwtToken, loggerFactory?.CreateLogger<V3HttpClient>(), v3Options);
            var v3ServiceLogger = loggerFactory?.CreateLogger<Services.V3.V3ServiceBase>();
            V3 = new NatyClientV3(v3HttpClient, v3ServiceLogger);

            Inside = sharedHttpClient != null
                ? new InsideIntegrationService(sharedHttpClient, loggerFactory?.CreateLogger<InsideIntegrationService>())
                : new InsideIntegrationService(new Uri(_settings.BaseUrl), _settings.JwtToken, loggerFactory?.CreateLogger<InsideIntegrationService>());
        }


        /// <inheritdoc/>
        public ICampaignService CampaignService { get; }

        /// <inheritdoc/>
        public IChannelService ChannelService { get; }

        /// <inheritdoc/>
        public IMessageService MessageService { get; }

        /// <inheritdoc/>
        public IQueueService QueueService { get; }

        /// <inheritdoc/>
        public IUserService UserService { get; }

        /// <inheritdoc/>
        public IWhatsappService WhatsappService { get; }

        /// <inheritdoc/>
        public ILangchainConfigService LangchainConfigService { get; }

        /// <inheritdoc/>
        public INatyClientV3 V3 { get; }

        /// <inheritdoc/>
        public IInsideIntegrationService Inside { get; }
    }
}
