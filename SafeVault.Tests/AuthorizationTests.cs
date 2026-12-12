
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SafeVault.Tests;

public class AuthorizationTests
    : IClassFixture<SafeVaultWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthorizationTests(SafeVaultWebApplicationFactory factory)
    {
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public async Task AnonymousUser_AccessingAdmin_IsRedirectedToLogin()
    {
        var response = await _client.GetAsync("/Admin");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task RegularUser_AccessingAdmin_IsRedirectedToAccessDenied()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/Admin");
        request.Headers.Add("X-Test-Role", "User");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith(
     "/AccessDenied",
     response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task AdminUser_AccessingAdmin_IsGrantedAccess()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/Admin");
        request.Headers.Add("X-Test-Role", "Admin");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedUser_AccessingWelcome_IsGrantedAccess()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/Welcome");
        request.Headers.Add("X-Test-Role", "User");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
