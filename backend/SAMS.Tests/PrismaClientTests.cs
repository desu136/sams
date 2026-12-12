using System.Net;
using System.Text;
using SAMS.Application.DTOs;
using SAMS.Application.Exceptions;
using SAMS.Infrastructure.PrismaClient;
using Xunit;

namespace SAMS.Tests;

public sealed class PrismaClientTests
{
    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_responder(request));
        }
    }

    [Fact]
    public async Task PrismaApiClient_SendsServiceAuthHeader_AndUnwrapsData()
    {
        string? observedHeader = null;
        var handler = new StubHttpMessageHandler(req =>
        {
            if (req.Headers.TryGetValues("X-Service-Key", out var values))
            {
                observedHeader = values.FirstOrDefault();
            }

            const string json = """
                {
                  "success": true,
                  "message": "Roles retrieved successfully.",
                  "data": [
                    { "roleId": 1, "roleName": "System Administrator" }
                  ]
                }
                """;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://127.0.0.1:4001/")
        };
        httpClient.DefaultRequestHeaders.Add("X-Service-Key", "test-internal-key");

        var client = new PrismaApiClient(httpClient);
        var roles = await client.GetAsync<List<RoleDto>>("/internal/roles");

        Assert.Equal("test-internal-key", observedHeader);
        Assert.Single(roles);
        Assert.Equal("System Administrator", roles[0].RoleName);
    }

    [Fact]
    public async Task PrismaApiClient_TranslatesConflictResponse_ToPrismaServiceException()
    {
        var handler = new StubHttpMessageHandler(_ =>
        {
            const string json = """
                {
                  "success": false,
                  "message": "A record with the same unique key already exists.",
                  "errors": ["Unique constraint violation."]
                }
                """;
            return new HttpResponseMessage(HttpStatusCode.Conflict)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://127.0.0.1:4001/")
        };

        var client = new PrismaApiClient(httpClient);
        var ex = await Assert.ThrowsAsync<PrismaServiceException>(() =>
            client.GetAsync<RoleDto>("/internal/roles"));

        Assert.Equal(409, ex.StatusCode);
        Assert.Contains("Unique constraint violation.", ex.Errors);
    }
}

