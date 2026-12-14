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
using Google.Apis.Http;
using Google.Apis.Tests.Mocks;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests.OAuth2;

public class AccessTokenCredentialCrossOriginTest
{
    private const string QuotaProjectHeaderName = "x-goog-user-project";

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AccessTokenCredential_InterceptAsync_RespectsHasCrossedOriginKey(bool? hasCrossedOrigin)
    {
        var credential = new AccessTokenCredential(
            "access-tok",
            new BearerToken.AuthorizationHeaderAccessMethod(),
            quotaProject: "quota-proj");

        using var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-b.example/resource");
        if (hasCrossedOrigin.HasValue)
        {
            request.SetOption(ConfigurableMessageHandler.HasCrossedOriginKey, hasCrossedOrigin.Value);
        }

        await credential.InterceptAsync(request, CancellationToken.None);

        if (hasCrossedOrigin == true)
        {
            Assert.Null(request.Headers.Authorization);
            Assert.False(request.Headers.Contains(QuotaProjectHeaderName));
        }
        else
        {
            Assert.Equal("Bearer access-tok", request.Headers.Authorization?.ToString());
            Assert.Equal("quota-proj", Assert.Single(request.Headers.GetValues(QuotaProjectHeaderName)));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AccessTokenCredential_CrossOrigin200_DoesNotAttachHeadersOnCrossOriginHop(bool registerAsCredential)
    {
        var credential = new AccessTokenCredential(
            "initial-tok",
            new BearerToken.AuthorizationHeaderAccessMethod(),
            quotaProject: "quota-proj");

        using var recordingHandler = new RecordingHttpMessageHandler(req =>
            req.RequestUri.Host == "origin-a.example"
                ? RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/resource")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));

        using var httpClient = CreateConfigurableClient(recordingHandler, credential, registerAsCredential);
        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("Bearer initial-tok", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[0].Headers[QuotaProjectHeaderName]);
        Assert.NotEqual(true, recordingHandler.Requests[0].HasCrossedOriginOption);
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey("Authorization"));
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey(QuotaProjectHeaderName));
        Assert.True(recordingHandler.Requests[1].HasCrossedOriginOption);
    }

    [Fact]
    public async Task GoogleCredentialFromAccessToken_CrossOrigin200_DoesNotAttachHeadersOnCrossOriginHop()
    {
        var googleCredential = GoogleCredential.FromAccessToken("initial-tok").CreateWithQuotaProject("quota-proj");

        using var recordingHandler = new RecordingHttpMessageHandler(req =>
            req.RequestUri.Host == "origin-a.example"
                ? RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/resource")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));

        using var httpClient = CreateConfigurableClient(recordingHandler, googleCredential, registerAsCredential: true);
        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("Bearer initial-tok", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[0].Headers[QuotaProjectHeaderName]);
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey("Authorization"));
        Assert.False(recordingHandler.Requests[1].Headers.ContainsKey(QuotaProjectHeaderName));
        Assert.True(recordingHandler.Requests[1].HasCrossedOriginOption);
    }

    [Fact]
    public async Task AccessTokenCredential_SameOrigin200_AttachesHeadersOnRedirectHop()
    {
        var credential = new AccessTokenCredential(
            "initial-tok",
            new BearerToken.AuthorizationHeaderAccessMethod(),
            quotaProject: "quota-proj");

        using var recordingHandler = new RecordingHttpMessageHandler(req =>
            req.RequestUri.AbsolutePath == "/start"
                ? RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-a.example/next")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));

        using var httpClient = CreateConfigurableClient(recordingHandler, credential, registerAsCredential: true);
        using var response = await httpClient.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, recordingHandler.Requests.Count);
        Assert.Equal("Bearer initial-tok", recordingHandler.Requests[0].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[0].Headers[QuotaProjectHeaderName]);
        Assert.Equal("Bearer initial-tok", recordingHandler.Requests[1].Headers["Authorization"]);
        Assert.Equal("quota-proj", recordingHandler.Requests[1].Headers[QuotaProjectHeaderName]);
        Assert.NotEqual(true, recordingHandler.Requests[1].HasCrossedOriginOption);
    }

    private static ConfigurableHttpClient CreateConfigurableClient(
        HttpMessageHandler innerHandler,
        IConfigurableHttpClientInitializer credentialInitializer,
        bool registerAsCredential)
    {
        var client = new MockHttpClientFactory(innerHandler).CreateHttpClient(new CreateHttpClientArgs());
        client.MessageHandler.FollowRedirect = true;
        client.MessageHandler.AllowCrossOriginRedirects = true;
        if (registerAsCredential)
        {
            credentialInitializer.Initialize(client);
        }
        else
        {
            client.MessageHandler.AddExecuteInterceptor((IHttpExecuteInterceptor)credentialInitializer);
        }
        return client;
    }
}
