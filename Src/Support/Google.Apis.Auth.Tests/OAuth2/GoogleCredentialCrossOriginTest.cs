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

using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Http;
using Google.Apis.Tests.Mocks;
using Google.Apis.Util;
using Google.Apis.Util.Store;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests.OAuth2;

public class GoogleCredentialCrossOriginTest
{
    private const string QuotaProjectHeaderName = "x-goog-user-project";

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GoogleCredential_InterceptAsync_RespectsHasCrossedOriginKey(bool? hasCrossedOrigin)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        using var flow = new StubAuthorizationCodeFlow(clock);
        var userCredential = new UserCredential(flow, "user-1", CreateExpiredToken(clock), "quota-proj");
        IHttpExecuteInterceptor interceptor = new GoogleCredential(userCredential);

        using var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-b.example/resource");
        request.SetOption(GoogleAuthConsts.UniverseDomainKey, "other.universe.example");
        if (hasCrossedOrigin.HasValue)
        {
            request.SetOption(ConfigurableMessageHandler.HasCrossedOriginKey, hasCrossedOrigin.Value);
        }

        if (hasCrossedOrigin == true)
        {
            await interceptor.InterceptAsync(request, CancellationToken.None);
            Assert.Equal(0, flow.RefreshCalls);
            Assert.Null(request.Headers.Authorization);
            Assert.False(request.Headers.Contains(QuotaProjectHeaderName));
        }
        else
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => interceptor.InterceptAsync(request, CancellationToken.None));
            Assert.Equal(0, flow.RefreshCalls);
            Assert.Null(request.Headers.Authorization);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task GoogleCredential_CrossOrigin200_SkipsInterceptOnCrossOriginHop(bool registerAsCredential)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        // Return an already-expired token so any unexpected InterceptAsync invocation on hop 2 increments RefreshCalls.
        using var flow = new StubAuthorizationCodeFlow(clock, returnExpiredToken: true);
        var userCredential = new UserCredential(flow, "user-1", CreateExpiredToken(clock), "quota-proj");
        var googleCredential = new GoogleCredential(userCredential);

        using var recordingHandler = new RecordingHttpMessageHandler(req =>
            req.RequestUri.Host == "origin-a.example"
                ? RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/resource")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));

        using var httpClient = CreateConfigurableClient(recordingHandler, googleCredential, registerAsCredential);
        httpClient.MessageHandler.UniverseDomain = GoogleAuthConsts.DefaultUniverseDomain;

        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, flow.RefreshCalls);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("Bearer refreshed-tok-1", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[0].Headers[QuotaProjectHeaderName]);
        Assert.NotEqual(true, recordingHandler.Requests[0].HasCrossedOriginOption);
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey("Authorization"));
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey(QuotaProjectHeaderName));
        Assert.True(recordingHandler.Requests[1].HasCrossedOriginOption);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task GoogleCredential_SameOrigin200_AttachesHeadersOnRedirectHop(bool registerAsCredential)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        using var flow = new StubAuthorizationCodeFlow(clock, returnExpiredToken: false);
        var userCredential = new UserCredential(flow, "user-1", CreateExpiredToken(clock), "quota-proj");
        var googleCredential = new GoogleCredential(userCredential);

        using var recordingHandler = new RecordingHttpMessageHandler(req =>
            req.RequestUri.AbsolutePath == "/start"
                ? RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-a.example/next")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));

        using var httpClient = CreateConfigurableClient(recordingHandler, googleCredential, registerAsCredential);
        httpClient.MessageHandler.UniverseDomain = GoogleAuthConsts.DefaultUniverseDomain;

        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, flow.RefreshCalls);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("Bearer refreshed-tok-1", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[0].Headers[QuotaProjectHeaderName]);
        Assert.Equal("Bearer refreshed-tok-1", recordingHandler.Requests[1].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[1].Headers[QuotaProjectHeaderName]);
        Assert.NotEqual(true, recordingHandler.Requests[1].HasCrossedOriginOption);
    }

    private static TokenResponse CreateExpiredToken(IClock clock) =>
        new TokenResponse
        {
            AccessToken = "expired-tok",
            RefreshToken = "refresh-tok",
            ExpiresInSeconds = 3600,
            IssuedUtc = clock.UtcNow.AddHours(-2)
        };

    private static ConfigurableHttpClient CreateConfigurableClient(
        HttpMessageHandler innerHandler,
        GoogleCredential googleCredential,
        bool registerAsCredential)
    {
        var client = new MockHttpClientFactory(innerHandler).CreateHttpClient(new CreateHttpClientArgs());
        client.MessageHandler.FollowRedirect = true;
        client.MessageHandler.AllowCrossOriginRedirects = true;
        if (registerAsCredential)
        {
            client.MessageHandler.Credential = googleCredential;
        }
        else
        {
            client.MessageHandler.AddExecuteInterceptor(googleCredential);
        }
        return client;
    }

    private sealed class StubAuthorizationCodeFlow : IAuthorizationCodeFlow
    {
        private readonly bool _returnExpiredToken;

        public int RefreshCalls { get; private set; }

        public StubAuthorizationCodeFlow(IClock clock, bool returnExpiredToken = false)
        {
            Clock = clock;
            _returnExpiredToken = returnExpiredToken;
        }

        public IAccessMethod AccessMethod { get; } = new BearerToken.AuthorizationHeaderAccessMethod();

        public IClock Clock { get; }

        public IDataStore DataStore { get; } = new NullDataStore();

        public AuthorizationCodeRequestUrl CreateAuthorizationCodeRequest(string redirectUri) =>
            throw new NotImplementedException();

        public Task DeleteTokenAsync(string userId, CancellationToken taskCancellationToken) =>
            throw new NotImplementedException();

        public void Dispose()
        {
        }

        public Task<TokenResponse> ExchangeCodeForTokenAsync(string userId, string code, string redirectUri, CancellationToken taskCancellationToken) =>
            throw new NotImplementedException();

        public Task<TokenResponse> LoadTokenAsync(string userId, CancellationToken taskCancellationToken) =>
            throw new NotImplementedException();

        public Task<TokenResponse> RefreshTokenAsync(string userId, string refreshToken, CancellationToken taskCancellationToken)
        {
            RefreshCalls++;
            return Task.FromResult(new TokenResponse
            {
                AccessToken = $"refreshed-tok-{RefreshCalls}",
                RefreshToken = refreshToken,
                ExpiresInSeconds = 3600,
                IssuedUtc = _returnExpiredToken ? Clock.UtcNow.AddHours(-2) : Clock.UtcNow
            });
        }

        public Task RevokeTokenAsync(string userId, string token, CancellationToken taskCancellationToken) =>
            throw new NotImplementedException();

        public bool ShouldForceTokenRetrieval() => false;
    }
}
