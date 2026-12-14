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
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Tests.Mocks;
using Google.Apis.Util.Store;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests.OAuth2.Flows;

public class GoogleAuthorizationCodeFlowRedirectTest
{
    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task GoogleAuthorizationCodeFlow_RevokeTokenAsync_3xx_ShortCircuitsWithoutReadingBody(int statusCode)
    {
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateRedirect(
                statusCode,
                "https://origin-b.example/revoke?extra=1",
                "<html>Moved to https://origin-b.example/revoke?extra=1</html>"));

        using var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets { ClientId = "cid", ClientSecret = "ccred-val" },
            RevokeTokenUrl = "https://origin-a.example/revoke",
            HttpClientFactory = new MockHttpClientFactory(recordingHandler),
            DataStore = new NullDataStore(),
        });

        var ex = await Assert.ThrowsAsync<TokenResponseException>(
            () => flow.RevokeTokenAsync("user-1", "revoke-tok-val", CancellationToken.None));

        Assert.Equal((HttpStatusCode)statusCode, ex.StatusCode);
        Assert.Equal($"Unexpected HTTP status code {statusCode}.", ex.Error.Error);
        Assert.Single(recordingHandler.Requests);
        Assert.Equal("https://origin-a.example/revoke?token=revoke-tok-val", recordingHandler.Requests[0].RequestUri.AbsoluteUri);
        Assert.DoesNotContain("extra=1", ex.Message);
        Assert.DoesNotContain("<html>", ex.Message);
        Assert.DoesNotContain("revoke-tok-val", ex.Message);
    }

    [Fact]
    public async Task GoogleAuthorizationCodeFlow_RevokeTokenAsync_NullContent3xx_ShortCircuits()
    {
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.Found));
        using var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets { ClientId = "cid", ClientSecret = "ccred-val" },
            RevokeTokenUrl = "https://origin-a.example/revoke",
            HttpClientFactory = new MockHttpClientFactory(recordingHandler),
            DataStore = new NullDataStore(),
        });

        var ex = await Assert.ThrowsAsync<TokenResponseException>(
            () => flow.RevokeTokenAsync("user-1", "revoke-tok-val", CancellationToken.None));

        Assert.Equal(HttpStatusCode.Found, ex.StatusCode);
        Assert.NotNull(ex.Error);
        Assert.Equal("Unexpected HTTP status code 302.", ex.Error.Error);
        Assert.Single(recordingHandler.Requests);
    }

    [Fact]
    public async Task GoogleAuthorizationCodeFlow_RevokeTokenAsync_400Json_PreservesDeserializedError()
    {
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("{\"error\":\"invalid_token\",\"error_description\":\"Token expired\"}", Encoding.UTF8, "application/json")
            });
        using var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets { ClientId = "cid", ClientSecret = "ccred-val" },
            RevokeTokenUrl = "https://origin-a.example/revoke",
            HttpClientFactory = new MockHttpClientFactory(recordingHandler),
            DataStore = new NullDataStore(),
        });

        var ex = await Assert.ThrowsAsync<TokenResponseException>(
            () => flow.RevokeTokenAsync("user-1", "revoke-tok-val", CancellationToken.None));

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Equal("invalid_token", ex.Error.Error);
        Assert.Equal("Token expired", ex.Error.ErrorDescription);
        Assert.Single(recordingHandler.Requests);
    }
}
