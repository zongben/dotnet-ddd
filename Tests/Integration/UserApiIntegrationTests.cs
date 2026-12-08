using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace Tests.ApplicationLayer.Integration;

public sealed class UserApiIntegrationTests : IClassFixture<SqlServerWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UserApiIntegrationTests(SqlServerWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RegisterThenLoginShouldReturnToken()
    {
        var account = $"account-{Guid.NewGuid():N}";
        var password = "Password123!";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/User/register",
            new
            {
                Account = account,
                Password = password,
                UserName = "Integration User",
            }
        );

        var registerBody = await registerResponse.Content.ReadAsStringAsync();
        Assert.True(
            registerResponse.StatusCode == HttpStatusCode.OK,
            $"Expected 200 but got {(int)registerResponse.StatusCode}: {registerBody}"
        );

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/User/login",
            new { Account = account, Password = password }
        );
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        var loginErrorBody = await loginResponse.Content.ReadAsStringAsync();

        Assert.True(
            loginResponse.StatusCode == HttpStatusCode.OK,
            $"Expected 200 but got {(int)loginResponse.StatusCode}: {loginErrorBody}"
        );
        Assert.False(string.IsNullOrWhiteSpace(loginBody?.Data?.Token));
    }

    [Fact]
    public async Task RegisteringSameAccountShouldReturnConflict()
    {
        var account = $"account-{Guid.NewGuid():N}";
        var request = new
        {
            Account = account,
            Password = "Password123!",
            UserName = "Integration User",
        };

        var firstResponse = await _client.PostAsJsonAsync("/api/User/register", request);
        var secondResponse = await _client.PostAsJsonAsync("/api/User/register", request);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    private sealed record LoginResponse(LoginResponseData? Data);

    private sealed record LoginResponseData(string? Token);
}
