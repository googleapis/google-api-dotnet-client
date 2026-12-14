/*
Copyright 2026 Google LLC

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    https://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.AspNetCore3.Tests;

public class GoogleAuthProviderTests
{
    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task GetCredentialAsync_TokenRefresh3xx_FailsFastWithoutFollowing(int statusCode)
    {
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateRedirect(
                statusCode,
                "https://origin-b.example/token?k=v",
                "<html>Moved to https://origin-b.example/token?k=v</html>"));

        var now = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeSystemClock(now);
        var authService = new StubAuthenticationService(CreateExpiredAuthProperties(now));

        using var serviceProvider = BuildServiceProviderForAuthProvider(
            "https://origin-a.example", recordingHandler, clock, authService);
        var authProvider = serviceProvider.GetRequiredService<IGoogleAuthProvider>();

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => authProvider.GetCredentialAsync());

        Assert.IsType<HttpRequestException>(ex.InnerException);
        var request = Assert.Single(recordingHandler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("https://origin-a.example/token", request.RequestUri.AbsoluteUri);
        AssertRefreshFormBody(request.Content);

        string details = ex.ToString();
        Assert.DoesNotContain("origin-b.example", details);
        Assert.DoesNotContain("k=v", details);
        Assert.DoesNotContain("csec-val", details);
        Assert.DoesNotContain("refresh-tok-val", details);
        Assert.DoesNotContain("<html>", details);
        Assert.Empty(authService.SignInCalls);
    }

    [Fact]
    public async Task GetCredentialAsync_TokenRefresh200_UpdatesTokens()
    {
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateOkJson(
                "{\"access_token\":\"new-access-tok\",\"refresh_token\":\"new-refresh-tok\",\"expires_in\":\"3600\",\"id_token\":\"new-id-tok\"}"));

        var now = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeSystemClock(now);
        var authService = new StubAuthenticationService(CreateExpiredAuthProperties(now));

        using var serviceProvider = BuildServiceProviderForAuthProvider(
            "https://origin-a.example", recordingHandler, clock, authService);
        var authProvider = serviceProvider.GetRequiredService<IGoogleAuthProvider>();

        var credential = await authProvider.GetCredentialAsync();
        string token = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

        Assert.Equal("new-access-tok", token);
        var request = Assert.Single(recordingHandler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("https://origin-a.example/token", request.RequestUri.AbsoluteUri);
        AssertRefreshFormBody(request.Content);

        var signIn = Assert.Single(authService.SignInCalls);
        Assert.Equal("Cookies", signIn.Scheme);
        Assert.Equal("new-access-tok", signIn.Properties.GetTokenValue(OpenIdConnectParameterNames.AccessToken));
        Assert.Equal("new-refresh-tok", signIn.Properties.GetTokenValue(OpenIdConnectParameterNames.RefreshToken));
        Assert.Equal("new-id-tok", signIn.Properties.GetTokenValue(OpenIdConnectParameterNames.IdToken));
    }

    private static void AssertRefreshFormBody(string content)
    {
        Assert.NotNull(content);
        Assert.Contains("grant_type=refresh_token", content);
        Assert.Contains("client_id=cid", content);
        Assert.Contains("client_secret=csec-val", content);
        Assert.Contains("refresh_token=refresh-tok-val", content);
    }

#pragma warning disable CS0618 // GoogleAuthProvider uses ISystemClock on netcoreapp3.0.
    private static ServiceProvider BuildServiceProviderForAuthProvider(
        string originUrl,
        HttpMessageHandler backchannelHandler,
        ISystemClock clock,
        IAuthenticationService authService)
#pragma warning restore CS0618
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddSingleton(clock);
        services.AddSingleton(authService);
        services.AddAuthentication()
            .AddGoogleOpenIdConnect(o =>
            {
                o.ClientId = "cid";
                o.ClientSecret = "csec-val";
                o.SignInScheme = "Cookies";
                o.BackchannelHttpHandler = backchannelHandler;
                o.Configuration = new OpenIdConnectConfiguration
                {
                    TokenEndpoint = $"{originUrl}/token"
                };
            });

        var sp = services.BuildServiceProvider();
        var httpContext = new DefaultHttpContext { RequestServices = sp };
        sp.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;
        return sp;
    }

    private static AuthenticationProperties CreateExpiredAuthProperties(DateTimeOffset now)
    {
        var props = new AuthenticationProperties();
        props.StoreTokens(new[]
        {
            new AuthenticationToken { Name = OpenIdConnectParameterNames.AccessToken, Value = "initial-access-tok" },
            new AuthenticationToken { Name = OpenIdConnectParameterNames.RefreshToken, Value = "refresh-tok-val" },
            new AuthenticationToken { Name = OpenIdConnectParameterNames.IdToken, Value = "initial-id-tok" },
            new AuthenticationToken { Name = "expires_at", Value = now.AddMinutes(-10).ToString("o", CultureInfo.InvariantCulture) },
        });
        return props;
    }

#pragma warning disable CS0618 // GoogleAuthProvider uses ISystemClock on netcoreapp3.0.
    private sealed class FakeSystemClock : ISystemClock
#pragma warning restore CS0618
    {
        public DateTimeOffset UtcNow { get; }

        public FakeSystemClock(DateTimeOffset utcNow) => UtcNow = utcNow;
    }

    private sealed class SignInRecord
    {
        public string Scheme { get; set; }
        public AuthenticationProperties Properties { get; set; }
    }

    private sealed class StubAuthenticationService : IAuthenticationService
    {
        private readonly AuthenticateResult _result;

        public List<SignInRecord> SignInCalls { get; } = new List<SignInRecord>();

        public StubAuthenticationService(AuthenticationProperties properties)
        {
            var principal = new ClaimsPrincipal(new ClaimsIdentity("Test"));
            var ticket = new AuthenticationTicket(principal, properties, GoogleOpenIdConnectDefaults.AuthenticationScheme);
            _result = AuthenticateResult.Success(ticket);
        }

        public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string scheme) =>
            Task.FromResult(_result);

        public Task ChallengeAsync(HttpContext context, string scheme, AuthenticationProperties properties) =>
            Task.CompletedTask;

        public Task ForbidAsync(HttpContext context, string scheme, AuthenticationProperties properties) =>
            Task.CompletedTask;

        public Task SignInAsync(HttpContext context, string scheme, ClaimsPrincipal principal, AuthenticationProperties properties)
        {
            SignInCalls.Add(new SignInRecord { Scheme = scheme, Properties = properties });
            return Task.CompletedTask;
        }

        public Task SignOutAsync(HttpContext context, string scheme, AuthenticationProperties properties) =>
            Task.CompletedTask;
    }
}
