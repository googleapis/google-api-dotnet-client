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

using Google.Apis.Http;
using Google.Apis.Tests.Mocks;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests;

public class SignedTokenVerificationRedirectTest
{
    [Fact]
    public void CertificateCache_DefaultHttpClientFactory_DisablesFollowRedirect()
    {
        using var client = SignedTokenVerification.CertificateCache.DefaultHttpClientFactory
            .CreateHttpClient(new CreateHttpClientArgs());

        Assert.NotNull(client.MessageHandler);
        Assert.False(client.MessageHandler.FollowRedirect);
    }

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task CertificateCache_DefaultFollowRedirect_3xx_DoesNotFollow(int statusCode)
    {
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateRedirect(
                statusCode,
                "https://origin-b.example/certs",
                "<html>Moved</html>"));

        var certCache = new SignedTokenVerification.CertificateCache();
        var options = new SignedTokenVerificationOptions
        {
            HttpClientFactory = new RecordingHttpClientFactory(recordingHandler)
        };

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            certCache.GetCertificatesAsync(
                "https://origin-a.example/certs",
                SignedTokenVerification.FromKeyToRsa,
                options,
                CancellationToken.None));

        Assert.Single(recordingHandler.Requests);
        Assert.Equal("https://origin-a.example/certs", recordingHandler.Requests[0].RequestUri.AbsoluteUri);
    }

    [Fact]
    public async Task CertificateCache_200_FetchesCertificates()
    {
        using var recordingHandler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateOkJson(FakeCertificateCache.GoogleCertsJson));

        var certCache = new SignedTokenVerification.CertificateCache();
        var options = new SignedTokenVerificationOptions
        {
            HttpClientFactory = new RecordingHttpClientFactory(recordingHandler)
        };

        var certs = await certCache.GetCertificatesAsync(
            "https://origin-a.example/certs",
            SignedTokenVerification.FromKeyToRsa,
            options,
            CancellationToken.None);

        Assert.Equal(4, certs.Count());
        Assert.Single(recordingHandler.Requests);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CertificateCache_CustomHttpClientFactory_RespectsFactoryConfiguration(bool followRedirect)
    {
        using var recordingHandler = new RecordingHttpMessageHandler(req =>
            req.RequestUri.AbsolutePath == "/certs-final"
                ? RecordingHttpMessageHandler.CreateOkJson(FakeCertificateCache.GoogleCertsJson)
                : RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-a.example/certs-final"));

        var countingFactory = new RedirectConfigurableHttpClientFactory(recordingHandler, followRedirect);
        var certCache = new SignedTokenVerification.CertificateCache();
        var options = new SignedTokenVerificationOptions
        {
            HttpClientFactory = countingFactory
        };

        if (followRedirect)
        {
            var certs = await certCache.GetCertificatesAsync(
                "https://origin-a.example/certs",
                SignedTokenVerification.FromKeyToRsa,
                options,
                CancellationToken.None);

            Assert.Equal(4, certs.Count());
            Assert.Equal(2, recordingHandler.Requests.Count);
            Assert.Equal("/certs", recordingHandler.Requests[0].RequestUri.AbsolutePath);
            Assert.Equal("/certs-final", recordingHandler.Requests[1].RequestUri.AbsolutePath);
        }
        else
        {
            await Assert.ThrowsAsync<HttpRequestException>(() =>
                certCache.GetCertificatesAsync(
                    "https://origin-a.example/certs",
                    SignedTokenVerification.FromKeyToRsa,
                    options,
                    CancellationToken.None));

            Assert.Single(recordingHandler.Requests);
            Assert.Equal("/certs", recordingHandler.Requests[0].RequestUri.AbsolutePath);
        }

        Assert.Equal(1, countingFactory.CreateCount);
    }

    private sealed class RecordingHttpClientFactory : HttpClientFactory
    {
        private readonly HttpMessageHandler _handler;

        public RecordingHttpClientFactory(HttpMessageHandler handler) => _handler = handler;

        protected override HttpMessageHandler CreateHandler(CreateHttpClientArgs args) => _handler;
    }

    private sealed class RedirectConfigurableHttpClientFactory : IHttpClientFactory
    {
        private readonly RecordingHttpClientFactory _inner;
        private readonly bool _followRedirect;

        public int CreateCount { get; private set; }

        public RedirectConfigurableHttpClientFactory(HttpMessageHandler handler, bool followRedirect)
        {
            _inner = new RecordingHttpClientFactory(handler);
            _followRedirect = followRedirect;
        }

        public ConfigurableHttpClient CreateHttpClient(CreateHttpClientArgs args)
        {
            CreateCount++;
            var client = _inner.CreateHttpClient(args);
            client.MessageHandler.FollowRedirect = _followRedirect;
            return client;
        }
    }
}
