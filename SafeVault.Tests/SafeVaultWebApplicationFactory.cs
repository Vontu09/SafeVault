
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace SafeVault.Tests;

public class SafeVaultWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services
                .AddAuthentication(options =>
                {
                    // Use the test handler to create the user identity.
                    options.DefaultAuthenticateScheme = "Test";

                    // Preserve the real cookie handler's redirects.
                    options.DefaultChallengeScheme =
                        CookieAuthenticationDefaults.AuthenticationScheme;

                    options.DefaultForbidScheme =
                        CookieAuthenticationDefaults.AuthenticationScheme;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    "Test",
                    options => { });
        });
    }
}
