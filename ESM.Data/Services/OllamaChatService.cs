using ESM.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace ESM.Data.Services
{
    public class OllamaChatService : IChatService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OllamaChatService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GetResponseAsync(
            string message,
            CancellationToken cancellationToken)
        {
            var model = _configuration["Ollama:Model"]
                        ?? "llama3.2:3b";

            var request = new
            {
                model,
                messages = new[]
                {
                new
                {
                    role = "system",
                    content = "You are a helpful assistant for the ESM student management system."
                },
                new
                {
                    role = "user",
                    content = message
                }
            },
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/chat",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
                cancellationToken: cancellationToken);

            return result?.Message?.Content
                   ?? "No response received from AI.";
        }

        private class OllamaChatResponse
        {
            public OllamaMessage? Message { get; set; }
        }

        private class OllamaMessage
        {
            public string? Content { get; set; }
        }
    }
}
