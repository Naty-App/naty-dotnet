using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Naty.Core.Services.V2
{
    internal sealed class WhatsappService : ServiceBase, IWhatsappService
    {
        public WhatsappService(
            INatyHttpClient client,
            INatySettings settings) : base(client, settings)
        {
        }

        public WhatsappService(
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase> logger) : base(client, settings, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<WhatsappResponse>> ListAsync(CancellationToken cancellationToken = default)
        {
            return await ListAsync(DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<WhatsappResponse>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync(ct => _client.ListWhatsappsAsync(ct), options, cancellationToken);

            return result.Select(x => new WhatsappResponse
            {
                Id = x.Id,
                Name = x.Name,
                Status = x.Status,
                ChannelId = x.ChannelId,
            });
        }

        /// <inheritdoc/>
        public async Task<StartWhatsappResponse> StartConnectionAsync(Guid whatsappId, CancellationToken cancellationToken = default)
        {
            return await StartConnectionAsync(whatsappId, DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<StartWhatsappResponse> StartConnectionAsync(Guid whatsappId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync((p, ct) => _client.StartWhatsappConnectionAsync(p, ct), whatsappId, options, cancellationToken);

            return new StartWhatsappResponse
            {
                Message = result.Message,
            };
        }
    }
}
