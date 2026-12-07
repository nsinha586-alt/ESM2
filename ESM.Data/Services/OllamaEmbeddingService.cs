using System.Net.Http.Json;
using ESM.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ESM.Data.Services;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public OllamaEmbeddingService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken)
    {
        var model = _configuration["Ollama:EmbeddingModel"]
                    ?? "embeddinggemma";

        var request = new
        {
            model,
            input = text
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/embed",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaEmbeddingResponse>(
                cancellationToken: cancellationToken);

        return result?.Embeddings?.FirstOrDefault()
               ?? throw new InvalidOperationException(
                   "No embedding returned by Ollama.");
    }

    private class OllamaEmbeddingResponse
    {
        public float[][]? Embeddings { get; set; }
    }
}