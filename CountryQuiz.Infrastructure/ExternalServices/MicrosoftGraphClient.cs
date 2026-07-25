using CountryQuiz.Application.Interfaces;
using CountryQuizAPI.DTO.Helper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CountryQuiz.Infrastructure.ExternalServices
{
    public class MicrosoftGraphClient : IMicrosoftGraphClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MicrosoftGraphClient> _logger;

        public MicrosoftGraphClient(HttpClient httpClient, ILogger<MicrosoftGraphClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }
        public async Task<MicrosoftGraphUser> GetUserAsync(string acessToken, CancellationToken cancellationToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", acessToken);
            var response = await _httpClient.GetAsync("me", cancellationToken);
            if(!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("Graph API return {StatusCode}: {Error}", response.StatusCode, error);
                throw new HttpRequestException($"Graph API Error: {response.StatusCode}");
            }
            var json = await response.Content.ReadAsStringAsync( cancellationToken);
            return JsonSerializer.Deserialize<MicrosoftGraphUser>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidOperationException("Graph Response API is empty!");
        }
    }
}
