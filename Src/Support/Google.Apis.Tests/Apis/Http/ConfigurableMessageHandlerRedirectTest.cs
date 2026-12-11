/*
Copyright 2026 Google Inc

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
using Google.Apis.Util;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Tests.Apis.Http;

public class ConfigurableMessageHandlerRedirectTest
{
    [Fact]
    public void FollowRedirect_DefaultsToFalse()
    {
        using var handler = new ConfigurableMessageHandler(new HttpClientHandler());
        Assert.False(handler.FollowRedirect);
    }

    [Theory]
    [CombinatorialData]
    public async Task DefaultFollowRedirectFalse_DoesNotFollowAndDoesNotRetry(
        [CombinatorialValues(301, 302, 303, 307, 308)] int statusCode,
        [CombinatorialValues("GET", "POST")] string method)
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(
                    statusCode,
                    "https://origin-b.example/target?token=tok123",
                    "<html><a href=\"https://origin-b.example/target?token=tok123\">Moved</a></html>");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            NumTries = 3,
        };
        configurable.AddUnsuccessfulResponseHandler(new MockBackOffHandler(new BackOffHandler.Initializer(new ExponentialBackOff())
        {
            HandleUnsuccessfulResponseFunc = r => r.StatusCode == HttpStatusCode.ServiceUnavailable
        }));

        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(new HttpMethod(method), "https://origin-a.example/resource");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "bearer-tok");
        request.Headers.TryAddWithoutValidation("x-goog-api-key", "api-key-val");
        request.Headers.TryAddWithoutValidation("x-goog-user-project", "proj-val");
        request.Headers.TryAddWithoutValidation("x-goog-encryption-key", "enc-val");
        if (method == "POST")
        {
            request.Content = new StringContent("{\"item\":\"value\"}", Encoding.UTF8, "application/json");
        }

        using var response = await client.SendAsync(request);

        Assert.Equal((HttpStatusCode)statusCode, response.StatusCode);
        Assert.Single(inner.Requests);
        Assert.Equal("origin-a.example", inner.Requests[0].RequestUri.Host);
    }

    [Fact]
    public async Task DefaultFollowRedirectFalse_RelativeLocation_DoesNotFollow()
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.PathAndQuery == "/start")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "/other");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var configurable = new ConfigurableMessageHandler(inner);
        using var client = new HttpClient(configurable);
        using var response = await client.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Single(inner.Requests);
        Assert.Equal("/start", inner.Requests[0].RequestUri.PathAndQuery);
    }

    [Fact]
    public async Task NotModified304_IsPreservedWithoutRedirectOrRetry()
    {
        var inner = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.NotModified));
        var configurable = new ConfigurableMessageHandler(inner)
        {
            NumTries = 3,
        };
        configurable.AddUnsuccessfulResponseHandler(new MockBackOffHandler(new BackOffHandler.Initializer(new ExponentialBackOff())
        {
            HandleUnsuccessfulResponseFunc = r => r.StatusCode == HttpStatusCode.ServiceUnavailable
        }));

        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-a.example/cached");
        request.Headers.IfNoneMatch.Add(new EntityTagHeaderValue("\"etag-1\""));

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotModified, response.StatusCode);
        Assert.Single(inner.Requests);
    }
}
