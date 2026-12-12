namespace SAMS.Application.Interfaces;

public interface IPrismaApiClient
{
    Task<TResponse> GetAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default);
    Task<TResponse> PostAsync<TRequest, TResponse>(string relativePath, TRequest payload, CancellationToken cancellationToken = default);
    Task<TResponse> PutAsync<TRequest, TResponse>(string relativePath, TRequest payload, CancellationToken cancellationToken = default);
    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}

