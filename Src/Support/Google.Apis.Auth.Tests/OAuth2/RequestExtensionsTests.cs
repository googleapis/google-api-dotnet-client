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
using Google.Apis.Requests;
using Google.Apis.Services;
using Google.Apis.Tests.Mocks;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests.OAuth2;

public class RequestExtensionsTests
{
    [Fact]
    public void AddCredential_GoogleCredential_SetsGoogleCredentialOnRequest()
    {
        using var service = new MockClientService();
        var credential = GoogleCredential.FromAccessToken("call-tok");
        var request = new TestClientServiceRequest(service).AddCredential(credential);

        Assert.Same(credential, request.Credential);
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData("custom2.domain", "custom1.domain", "custom2.domain")]
    public async Task AddCredential_GoogleCredential_MatchingUniverseDomain_Succeeds(
        string clientUniverseDomain, string serviceCredentialUniverseDomain, string callCredentialUniverseDomain)
    {
        var serviceCredential = serviceCredentialUniverseDomain is null
            ? null
            : GoogleCredential.FromAccessToken("service-tok").CreateWithUniverseDomain(serviceCredentialUniverseDomain);
        var callCredential = GoogleCredential.FromAccessToken("call-tok")
            .CreateWithUniverseDomain(callCredentialUniverseDomain);
        using var handler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));
        using var service = CreateClientService(handler, serviceCredential, clientUniverseDomain);

        var result = await new TestClientServiceRequest(service).AddCredential(callCredential).ExecuteAsync();

        Assert.Equal("ok", result);
        Assert.Equal("Bearer call-tok", Assert.Single(handler.Requests).Headers["Authorization"]);
    }

    [Theory]
    [InlineData(null, null, "custom.domain")]
    [InlineData("custom1.domain", "custom1.domain", "custom2.domain")]
    public async Task AddCredential_GoogleCredential_MismatchedUniverseDomain_Throws(
        string clientUniverseDomain, string serviceCredentialUniverseDomain, string callCredentialUniverseDomain)
    {
        var serviceCredential = serviceCredentialUniverseDomain is null
            ? null
            : GoogleCredential.FromAccessToken("service-tok").CreateWithUniverseDomain(serviceCredentialUniverseDomain);
        var callCredential = GoogleCredential.FromAccessToken("call-tok")
            .CreateWithUniverseDomain(callCredentialUniverseDomain);
        using var handler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));
        using var service = CreateClientService(handler, serviceCredential, clientUniverseDomain);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new TestClientServiceRequest(service).AddCredential(callCredential).ExecuteAsync());
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task AddCredential_GoogleCredential_UnauthorizedResponse_RefreshesToken()
    {
        var clock = new MockClock(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        using var tokenHandler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateOkJson("{\"access_token\":\"refreshed-tok\",\"expires_in\":3600}"));
        var inner = new ServiceAccountCredential(new ServiceAccountCredential.Initializer("my.service.account.id")
        {
            Clock = clock,
            HttpClientFactory = new MockHttpClientFactory(tokenHandler),
            Scopes = new[] { "scope" }
        }.FromPrivateKey(ServiceAccountCredentialTests.PrivateKey))
        {
            Token = new TokenResponse { AccessToken = "initial-tok", ExpiresInSeconds = 3600, IssuedUtc = clock.UtcNow }
        };

        int attempts = 0;
        using var handler = new RecordingHttpMessageHandler(_ =>
            ++attempts == 1
                ? RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.Unauthorized, "unauthorized")
                : RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "ok"));
        using var service = CreateClientService(handler);

        var result = await new TestClientServiceRequest(service)
            .AddCredential(inner.ToGoogleCredential())
            .ExecuteAsync();

        Assert.Equal("ok", result);
        Assert.Single(tokenHandler.Requests);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal("Bearer initial-tok", handler.Requests[0].Headers["Authorization"]);
        Assert.Equal("Bearer refreshed-tok", handler.Requests[1].Headers["Authorization"]);
    }

    private static MockClientService CreateClientService(
        HttpMessageHandler handler,
        IConfigurableHttpClientInitializer initializer = null,
        string universeDomain = null) =>
        new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler),
            HttpClientInitializer = initializer,
            UniverseDomain = universeDomain
        });

    private sealed class TestClientServiceRequest : ClientServiceRequest<string>
    {
        public TestClientServiceRequest(IClientService service) : base(service) => InitParameters();

        public override string MethodName => "test";
        public override string RestPath => "test";
        public override string HttpMethod => HttpConsts.Get;
    }
}
