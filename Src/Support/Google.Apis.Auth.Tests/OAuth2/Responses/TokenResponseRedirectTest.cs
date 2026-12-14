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

using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Logging;
using Google.Apis.Tests.Mocks;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests.OAuth2.Responses;

public class TokenResponseRedirectTest
{
    [Theory]
    [InlineData(300)]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(304)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task TokenResponse_FromHttpResponseAsync_3xx_ShortCircuitsWithoutReadingBody(int statusCode)
    {
        var locationUrl = "https://other.example/redirect?code=tok_query_val";
        var htmlBody = $"<html><body>Redirecting to <a href=\"{locationUrl}\">{locationUrl}</a></body></html>";
        using var response = new HttpResponseMessage((HttpStatusCode)statusCode)
        {
            Content = new StringContent(htmlBody, Encoding.UTF8, "text/html"),
            RequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://iamcredentials.googleapis.com/v1/projects/-/serviceAccounts/sa:generateAccessToken")
        };
        response.Headers.Location = new Uri(locationUrl);

        var logger = new MemoryLogger(LogLevel.All);
        var ex = await Assert.ThrowsAsync<TokenResponseException>(
            () => TokenResponse.FromHttpResponseAsync(response, new MockClock(DateTime.UtcNow), logger));

        Assert.Equal((HttpStatusCode)statusCode, ex.StatusCode);
        Assert.NotNull(ex.Error);
        Assert.Equal($"Unexpected HTTP status code {statusCode}.", ex.Error.Error);
        Assert.DoesNotContain("other.example", ex.Message);
        Assert.DoesNotContain("tok_query_val", ex.Message);
        Assert.DoesNotContain("<html>", ex.Message);
        foreach (var entry in logger.LogEntries)
        {
            Assert.DoesNotContain("other.example", entry);
            Assert.DoesNotContain("tok_query_val", entry);
            Assert.DoesNotContain("<html>", entry);
        }
    }

    [Fact]
    public async Task TokenResponse_FromHttpResponseAsync_3xx_DoesNotReadContentStream()
    {
        var throwingContent = new UnreadableHttpContent();
        using var response = new HttpResponseMessage(HttpStatusCode.Redirect)
        {
            Content = throwingContent
        };

        var ex = await Assert.ThrowsAsync<TokenResponseException>(
            () => TokenResponse.FromHttpResponseAsync(response, new MockClock(DateTime.UtcNow), new NullLogger()));

        Assert.Equal(HttpStatusCode.Redirect, ex.StatusCode);
        Assert.Equal("Unexpected HTTP status code 302.", ex.Error.Error);
        Assert.False(throwingContent.ReadAttempted);
    }

    [Fact]
    public async Task TokenResponse_FromHttpResponseAsync_3xxJsonAndNullContent_ShortCircuits()
    {
        using var json3xx = new HttpResponseMessage(HttpStatusCode.Found)
        {
            Content = new StringContent("{\"error\":\"invalid_grant\",\"error_description\":\"backend_detail\"}", Encoding.UTF8, "application/json")
        };
        var ex3xx = await Assert.ThrowsAsync<TokenResponseException>(
            () => TokenResponse.FromHttpResponseAsync(json3xx, new MockClock(DateTime.UtcNow), new NullLogger()));
        Assert.Equal(HttpStatusCode.Found, ex3xx.StatusCode);
        Assert.Equal("Unexpected HTTP status code 302.", ex3xx.Error.Error);
        Assert.DoesNotContain("backend_detail", ex3xx.Message);

        using var nullContent3xx = new HttpResponseMessage(HttpStatusCode.Redirect)
        {
            Content = null
        };
        var exNull = await Assert.ThrowsAsync<TokenResponseException>(
            () => TokenResponse.FromHttpResponseAsync(nullContent3xx, new MockClock(DateTime.UtcNow), new NullLogger()));
        Assert.Equal(HttpStatusCode.Redirect, exNull.StatusCode);
        Assert.Equal("Unexpected HTTP status code 302.", exNull.Error.Error);
    }

    [Fact]
    public async Task TokenResponse_FromHttpResponseAsync_400Json_PreservesDeserializedError()
    {
        using var json400 = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("{\"error\":\"invalid_grant\",\"error_description\":\"Token revoked\"}", Encoding.UTF8, "application/json")
        };

        var ex = await Assert.ThrowsAsync<TokenResponseException>(
            () => TokenResponse.FromHttpResponseAsync(json400, new MockClock(DateTime.UtcNow), new NullLogger()));

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Equal("invalid_grant", ex.Error.Error);
        Assert.Equal("Token revoked", ex.Error.ErrorDescription);
    }

    private sealed class UnreadableHttpContent : HttpContent
    {
        public bool ReadAttempted { get; private set; }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
        {
            ReadAttempted = true;
            throw new InvalidOperationException("Content should not be read.");
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}
