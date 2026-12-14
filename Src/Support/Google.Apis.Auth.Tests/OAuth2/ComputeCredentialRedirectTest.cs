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
using Google.Apis.Tests.Mocks;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.Tests.OAuth2;

public class ComputeCredentialRedirectTest
{
    [Fact]
    public void CreateMetadataHttpClientHandler_DisablesAllowAutoRedirect()
    {
        using var handler = ComputeCredential.CreateMetadataHttpClientHandler();
        if (handler.SupportsRedirectConfiguration)
        {
            Assert.False(handler.AllowAutoRedirect);
        }
    }

    [Fact]
    public void CreateMetadataHttpClient_ReturnsConfiguredClient()
    {
        using var client = ComputeCredential.CreateMetadataHttpClient();
        Assert.NotNull(client);
    }

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task IsMetadataServerAvailableAsync_3xxWithMetadataFlavor_ReturnsFalseWithoutRetrying(int statusCode)
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
        {
            var resp = RecordingHttpMessageHandler.CreateRedirect(statusCode, "https://origin-b.example/");
            resp.Headers.TryAddWithoutValidation("Metadata-Flavor", "Google");
            return resp;
        });

        bool available = await ComputeCredential.IsMetadataServerAvailableAsync(
            "https://origin-a.example/",
            () => new HttpClient(handler, disposeHandler: false));

        Assert.False(available);
        Assert.Single(handler.Requests);
        Assert.Equal("Google", handler.Requests[0].Headers["Metadata-Flavor"]);
    }

    [Fact]
    public async Task IsMetadataServerAvailableAsync_200WithMetadataFlavor_ReturnsTrue()
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
        {
            var ok = RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, string.Empty);
            ok.Headers.TryAddWithoutValidation("Metadata-Flavor", "Google");
            return ok;
        });

        bool available = await ComputeCredential.IsMetadataServerAvailableAsync(
            "https://origin-a.example/",
            () => new HttpClient(handler, disposeHandler: false));

        Assert.True(available);
        Assert.Single(handler.Requests);
        Assert.Equal("Google", handler.Requests[0].Headers["Metadata-Flavor"]);
    }

    [Fact]
    public async Task IsMetadataServerAvailableAsync_200WithoutMetadataFlavor_ReturnsFalseWithoutRetrying()
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, string.Empty));

        bool available = await ComputeCredential.IsMetadataServerAvailableAsync(
            "https://origin-a.example/",
            () => new HttpClient(handler, disposeHandler: false));

        Assert.False(available);
        Assert.Single(handler.Requests);
    }

    [Theory]
    [InlineData(404)]
    [InlineData(500)]
    public async Task IsMetadataServerAvailableAsync_NonSuccessWithMetadataFlavor_ReturnsFalseWithoutRetrying(int statusCode)
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
        {
            var resp = RecordingHttpMessageHandler.CreateResponse((HttpStatusCode)statusCode, string.Empty);
            resp.Headers.TryAddWithoutValidation("Metadata-Flavor", "Google");
            return resp;
        });

        bool available = await ComputeCredential.IsMetadataServerAvailableAsync(
            "https://origin-a.example/",
            () => new HttpClient(handler, disposeHandler: false));

        Assert.False(available);
        Assert.Single(handler.Requests);
    }

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task GetComputeEngineUniverseDomainUncachedAsync_3xx_FailsFastWithoutRetrying(int statusCode)
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateRedirect(statusCode, "https://origin-b.example/universe-domain"));

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            ComputeCredential.GetComputeEngineUniverseDomainUncachedAsync(
                "https://origin-a.example/universe-domain",
                () => new HttpClient(handler, disposeHandler: false)));

        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task GetComputeEngineUniverseDomainUncachedAsync_200_ReturnsUniverseDomain()
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.OK, "custom-universe.example"));

        string domain = await ComputeCredential.GetComputeEngineUniverseDomainUncachedAsync(
            "https://origin-a.example/universe-domain",
            () => new HttpClient(handler, disposeHandler: false));

        Assert.Equal("custom-universe.example", domain);
        Assert.Single(handler.Requests);
        Assert.Equal("Google", handler.Requests[0].Headers["Metadata-Flavor"]);
    }

    [Fact]
    public async Task GetComputeEngineUniverseDomainUncachedAsync_404_ReturnsDefaultUniverseDomain()
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.NotFound, string.Empty));

        string domain = await ComputeCredential.GetComputeEngineUniverseDomainUncachedAsync(
            "https://origin-a.example/universe-domain",
            () => new HttpClient(handler, disposeHandler: false));

        Assert.Equal(GoogleAuthConsts.DefaultUniverseDomain, domain);
        Assert.Single(handler.Requests);
    }
}
