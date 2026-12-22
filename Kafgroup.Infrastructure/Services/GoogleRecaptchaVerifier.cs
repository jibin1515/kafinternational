using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Kafgroup.Application.Common;
using Kafgroup.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace Kafgroup.Infrastructure.Services
{
    public class GoogleRecaptchaVerifier : IRecaptchaVerifier
    {
        private readonly HttpClient _httpClient;
        private readonly RecaptchaOptions _options;

        public GoogleRecaptchaVerifier(HttpClient httpClient, IOptions<RecaptchaOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<bool> VerifyTokenAsync(string? token, string? remoteIp, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_options.SecretKey) || string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            var payload = new Dictionary<string, string>
            {
                ["secret"] = _options.SecretKey,
                ["response"] = token
            };

            if (!string.IsNullOrWhiteSpace(remoteIp))
            {
                payload["remoteip"] = remoteIp;
            }

            using var content = new FormUrlEncodedContent(payload);
            using var response = await _httpClient.PostAsync("https://www.google.com/recaptcha/api/siteverify", content, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<RecaptchaVerifyResponse>(cancellationToken: cancellationToken);
            return result?.Success == true;
        }

        private sealed class RecaptchaVerifyResponse
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }
        }
    }
}
