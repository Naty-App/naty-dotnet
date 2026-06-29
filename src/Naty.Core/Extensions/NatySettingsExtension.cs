using Naty.Core.Models;
using System;

namespace Naty.Core.Extensions
{
    internal static class NatySettingsExtension
    {
        public static INatySettings EnsureValidSettings(this INatySettings settings)
        {
            if (settings is null)
            {
                throw new ArgumentNullException(nameof(NatySettings));
            }

            if (!Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out var uri))
            {
                throw new ArgumentException($"Invalid '{nameof(NatySettings.Name)}'");
            }

            if (string.IsNullOrWhiteSpace(settings.JwtToken))
            {
                throw new ArgumentNullException(nameof(NatySettings.JwtToken));
            }

            if (settings.MinMsgInterval >= settings.MaxMsgInterval)
            {
                throw new ArgumentException("The value of '{nameof(NatySettings.MinMsgInterval)}' must be granter than '{nameof(NatySettings.MaxMsgInterval)}.'");
            }

            return settings;
        }
    }
}
