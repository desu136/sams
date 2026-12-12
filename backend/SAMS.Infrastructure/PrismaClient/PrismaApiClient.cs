using System.Net.Http.Json;
using System.Text.Json;
using SAMS.Application.Exceptions;
using SAMS.Application.Interfaces;

namespace SAMS.Infrastructure.PrismaClient;

public sealed class PrismaApiClient : IPrismaApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _httpClient;

    public PrismaApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TResponse> GetAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(relativePath, cancellationToken);
        return await UnwrapResponseAsync<TResponse>(response, cancellationToken);
    }

    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        string relativePath,
        TRequest payload,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(relativePath, payload, JsonOptions, cancellationToken);
        return await UnwrapResponseAsync<TResponse>(response, cancellationToken);
    }

    public async Task<TResponse> PutAsync<TRequest, TResponse>(
        string relativePath,
        TRequest payload,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync(relativePath, payload, JsonOptions, cancellationToken);
        return await UnwrapResponseAsync<TResponse>(response, cancellationToken);
    }

    public async Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync(relativePath, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    private static async Task<TResponse> UnwrapResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var envelope = await response.Content.ReadFromJsonAsync<PrismaResponseEnvelope<TResponse>>(
            JsonOptions,
            cancellationToken);

        if (envelope is null || !envelope.Success || envelope.Data is null)
        {
            throw new PrismaServiceException(
                envelope?.Message ?? "Invalid response received from internal Prisma service.",
                502,
                envelope?.Errors);
        }

        return envelope.Data;
    }

    private static async Task EnsureSuccessOrThrowAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        PrismaResponseEnvelope<object>? errorEnvelope = null;
        try
        {
            errorEnvelope = await response.Content.ReadFromJsonAsync<PrismaResponseEnvelope<object>>(
                JsonOptions,
                cancellationToken);
        }
        catch
        {
            // Downstream error body was not JSON; fall back to HTTP status phrase.
        }

        var statusCode = (int)response.StatusCode;
        var message = errorEnvelope?.Message ?? $"Internal data service returned HTTP {statusCode}.";
        throw new PrismaServiceException(message, statusCode, errorEnvelope?.Errors);
    }
}

