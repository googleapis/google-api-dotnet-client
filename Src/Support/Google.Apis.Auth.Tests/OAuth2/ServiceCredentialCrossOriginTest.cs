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
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Http;
using Google.Apis.Tests.Mocks;
using Google.Apis.Util;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests.OAuth2;

public class ServiceCredentialCrossOriginTest
{
    private const string QuotaProjectHeaderName = "x-goog-user-project";

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, "initial-tok")]
    [InlineData(true, "other-tok")]
    [InlineData(true, null)]
    public async Task ServiceCredential_HandleResponseAsync_HasCrossedOriginTrue_ReturnsFalseWithoutRefreshing(
        bool hasToken, string requestToken)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        var credential = new TestServiceCredential(clock);
        if (hasToken)
        {
            credential.Token = new TokenResponse
            {
                AccessToken = "initial-tok",
                ExpiresInSeconds = 3600,
                IssuedUtc = clock.UtcNow
            };
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-b.example/resource");
        if (requestToken != null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", requestToken);
        }
        using var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);

        bool shouldRetry = await credential.HandleResponseAsync(new HandleUnsuccessfulResponseArgs
        {
            Request = request,
            Response = response,
            TotalTries = 3,
            CurrentFailedTry = 1,
            HasCrossedOrigin = true,
            CancellationToken = CancellationToken.None
        });

        Assert.False(shouldRetry);
        Assert.Equal(0, credential.RefreshCalls);
    }

    [Fact]
    public async Task ServiceCredential_HandleResponseAsync_HasCrossedOriginFalse_RefreshesAndReturnsTrue()
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        var credential = new TestServiceCredential(clock)
        {
            Token = new TokenResponse
            {
                AccessToken = "initial-tok",
                ExpiresInSeconds = 3600,
                IssuedUtc = clock.UtcNow
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-a.example/resource");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "initial-tok");
        using var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);

        bool shouldRetry = await credential.HandleResponseAsync(new HandleUnsuccessfulResponseArgs
        {
            Request = request,
            Response = response,
            TotalTries = 3,
            CurrentFailedTry = 1,
            HasCrossedOrigin = false,
            CancellationToken = CancellationToken.None
        });

        Assert.True(shouldRetry);
        Assert.Equal(1, credential.RefreshCalls);
        Assert.Equal("refreshed-tok-1", credential.Token.AccessToken);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ServiceCredential_InterceptAsync_RespectsHasCrossedOriginKey(bool? hasCrossedOrigin)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        var credential = new TestServiceCredential(clock, quotaProject: "quota-proj");

        using var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-b.example/resource");
        if (hasCrossedOrigin.HasValue)
        {
            request.SetOption(ConfigurableMessageHandler.HasCrossedOriginKey, hasCrossedOrigin.Value);
        }

        await credential.InterceptAsync(request, CancellationToken.None);

        if (hasCrossedOrigin == true)
        {
            Assert.Equal(0, credential.RefreshCalls);
            Assert.Null(request.Headers.Authorization);
            Assert.False(request.Headers.Contains(QuotaProjectHeaderName));
        }
        else
        {
            Assert.Equal(1, credential.RefreshCalls);
            Assert.Equal("Bearer refreshed-tok-1", request.Headers.Authorization?.ToString());
            Assert.Equal("quota-proj", Assert.Single(request.Headers.GetValues(QuotaProjectHeaderName)));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ServiceCredential_CrossOrigin401_DoesNotRefreshOrRetry(bool registerAsCredential)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        var credential = new TestServiceCredential(clock, quotaProject: "quota-proj")
        {
            Token = new TokenResponse
            {
                AccessToken = "initial-tok",
                ExpiresInSeconds = 3600,
                IssuedUtc = clock.UtcNow
            }
        };

        int originBAttempts = 0;
        using var recordingHandler = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/resource");
            }
            originBAttempts++;
            return originBAttempts == 1
                ? RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.Unauthorized, "unauthorized")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok");
        });

        using var httpClient = CreateConfigurableClient(recordingHandler, credential, registerAsCredential);
        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(0, credential.RefreshCalls);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("origin-a.example", recordingHandler.Requests[0].RequestUri.Host);
        Assert.Equal("Bearer initial-tok", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[0].Headers[QuotaProjectHeaderName]);
        Assert.NotEqual(true, recordingHandler.Requests[0].HasCrossedOriginOption);
        Assert.Equal("origin-b.example", recordingHandler.Requests[1].RequestUri.Host);
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey("Authorization"));
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey(QuotaProjectHeaderName));
        Assert.True(recordingHandler.Requests[1].HasCrossedOriginOption);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ServiceCredential_CrossOrigin200_DoesNotInvokeRefreshOnCrossOriginHop(bool registerAsCredential)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        var credential = new TestServiceCredential(clock, quotaProject: "quota-proj");

        using var recordingHandler = new RecordingHttpMessageHandler(req =>
            req.RequestUri.Host == "origin-a.example"
                ? RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/resource")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));

        using var httpClient = CreateConfigurableClient(recordingHandler, credential, registerAsCredential);
        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, credential.RefreshCalls);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("Bearer refreshed-tok-1", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey("Authorization"));
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey(QuotaProjectHeaderName));
        Assert.True(recordingHandler.Requests[1].HasCrossedOriginOption);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ServiceCredential_SameOrigin401_RefreshesAndRetries(bool registerAsCredential)
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        var credential = new TestServiceCredential(clock)
        {
            Token = new TokenResponse
            {
                AccessToken = "initial-tok",
                ExpiresInSeconds = 3600,
                IssuedUtc = clock.UtcNow
            }
        };

        int attempts = 0;
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
        {
            attempts++;
            return attempts == 1
                ? RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.Unauthorized, "unauthorized")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok");
        });

        using var httpClient = CreateConfigurableClient(recordingHandler, credential, registerAsCredential);
        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, credential.RefreshCalls);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("Bearer initial-tok", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.Equal("Bearer refreshed-tok-1", recordingHandler.Requests[1].Headers["Authorization"]);
    }

    private static ConfigurableHttpClient CreateConfigurableClient(
        HttpMessageHandler innerHandler,
        ServiceCredential credential,
        bool registerAsCredential)
    {
        var client = new MockHttpClientFactory(innerHandler).CreateHttpClient(new CreateHttpClientArgs());
        client.MessageHandler.FollowRedirect = true;
        client.MessageHandler.AllowCrossOriginRedirects = true;
        if (registerAsCredential)
        {
            credential.Initialize(client);
        }
        else
        {
            client.MessageHandler.AddExecuteInterceptor(credential);
            client.MessageHandler.AddUnsuccessfulResponseHandler(credential);
        }
        return client;
    }

    private sealed class TestServiceCredential : ServiceCredential
    {
        private readonly IClock _clock;

        public int RefreshCalls { get; private set; }

        public TestServiceCredential(IClock clock, string quotaProject = null)
            : base(new Initializer("https://token.example/token") { Clock = clock, QuotaProject = quotaProject })
        {
            _clock = clock;
        }

        public override Task<bool> RequestAccessTokenAsync(CancellationToken taskCancellationToken)
        {
            RefreshCalls++;
            Token = new TokenResponse
            {
                AccessToken = $"refreshed-tok-{RefreshCalls}",
                ExpiresInSeconds = 3600,
                IssuedUtc = _clock.UtcNow
            };
            return Task.FromResult(true);
        }
    }
}
