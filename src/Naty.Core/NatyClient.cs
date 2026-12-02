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
        {
            settings.EnsureValidSettings();
            _settings = settings;
            _logger = loggerFactory?.CreateLogger<NatyClient>();

            var httpClientLogger = loggerFactory?.CreateLogger<NatyHttpClient>();
            var serviceBaseLogger = loggerFactory?.CreateLogger<ServiceBase>();

            _client = new NatyHttpClient(
                new Uri(_settings.BaseUrl),
                _settings.JwtToken,
                httpClientLogger);

            _logger?.LogInformation("NatyClient initialized with API version {ApiVersion}", apiVersion);

            CampaignService = new CampaignServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            ChannelService = new ChannelService(apiVersion, _client, settings, serviceBaseLogger);
            MessageService = new MessageServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            QueueService = new QueueServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            UserService = new UserServiceFactory(apiVersion, _client, settings, serviceBaseLogger);
            WhatsappService = new WhatsappServiceFactory(apiVersion, _client, settings, serviceBaseLogger);

            LangchainConfigService = new Services.V2.LangchainConfigService(_client);

            var v3HttpClient = new V3HttpClient(
                new Uri(_settings.BaseUrl),
                _settings.JwtToken,
                loggerFactory?.CreateLogger<V3HttpClient>(),
                new V3HttpClientOptions { MaxRetries = Math.Max(0, _settings.Retry) });
            var v3ServiceLogger = loggerFactory?.CreateLogger<Services.V3.V3ServiceBase>();
            V3 = new NatyClientV3(v3HttpClient, v3ServiceLogger);

            Inside = new InsideIntegrationService(
                new Uri(_settings.BaseUrl),
                _settings.JwtToken,
                loggerFactory?.CreateLogger<InsideIntegrationService>());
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
