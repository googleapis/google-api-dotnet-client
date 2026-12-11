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
using Google.Apis.Logging;
using Google.Apis.Tests.Mocks;
using Google.Apis.Util;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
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

    [Fact]
    public async Task FollowRedirectEnabled_RefusesHttpsToHttpAndNonHttpSchemes()
    {
        foreach (var target in new[] { "http://origin-a.example/next", "ftp://origin-a.example/file", "file:///etc/hosts", "custom://host/path" })
        {
            var inner = new RecordingHttpMessageHandler(_ => RecordingHttpMessageHandler.CreateRedirect(302, target));
            var configurable = new ConfigurableMessageHandler(inner)
            {
                FollowRedirect = true,
            };
            using var client = new HttpClient(configurable);
            using var response = await client.GetAsync("https://origin-a.example/start");

            Assert.Equal(HttpStatusCode.Found, response.StatusCode);
            Assert.Single(inner.Requests);
        }
    }

    [Fact]
    public async Task FollowRedirectEnabled_RefusesPortZeroInLocation()
    {
        foreach (var target in new[] { "https://origin-a.example:0/next", "http://origin-a.example:0/next" })
        {
            var inner = new RecordingHttpMessageHandler(_ => RecordingHttpMessageHandler.CreateRedirect(302, target));
            var configurable = new ConfigurableMessageHandler(inner)
            {
                FollowRedirect = true,
            };
            using var client = new HttpClient(configurable);
            var startUri = target.StartsWith("https://", StringComparison.Ordinal)
                ? "https://origin-a.example/start"
                : "http://origin-a.example/start";
            using var response = await client.GetAsync(startUri);

            Assert.Equal(HttpStatusCode.Found, response.StatusCode);
            Assert.Single(inner.Requests);
        }
    }

    [Fact]
    public async Task FollowRedirectEnabled_RefusesUserInfoInLocation()
    {
        var cases = new[]
        {
            new { Start = "https://origin-a.example/start", Target = "https://user:pass@origin-a.example/next" },
            new { Start = "http://origin-a.example:8080/start", Target = "http://user:pass@origin-a.example:8080/next" },
        };

        foreach (var testCase in cases)
        {
            var inner = new RecordingHttpMessageHandler(_ => RecordingHttpMessageHandler.CreateRedirect(302, testCase.Target));
            var configurable = new ConfigurableMessageHandler(inner)
            {
                FollowRedirect = true,
            };
            using var client = new HttpClient(configurable);
            using var response = await client.GetAsync(testCase.Start);

            Assert.Equal(HttpStatusCode.Found, response.StatusCode);
            Assert.Single(inner.Requests);
        }
    }

    [Theory]
    [CombinatorialData]
    public async Task FollowRedirectEnabled_CrossOriginWithoutAllowCrossOriginRedirects_Refused(
        [CombinatorialValues(301, 302, 303, 307)] int statusCode,
        [CombinatorialValues("GET", "HEAD", "POST", "PUT", "PATCH", "DELETE")] string method)
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(statusCode, "https://origin-b.example/dest");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(new HttpMethod(method), "https://origin-a.example/start");
        if (method != "GET" && method != "HEAD")
        {
            request.Content = new StringContent("{\"body\":1}", Encoding.UTF8, "application/json");
        }

        using var response = await client.SendAsync(request);

        Assert.Equal((HttpStatusCode)statusCode, response.StatusCode);
        Assert.Single(inner.Requests);
        Assert.Equal("origin-a.example", inner.Requests[0].RequestUri.Host);
    }

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    public async Task FollowRedirectEnabled_SameOriginPost301_302_303_RewritesToGetAndDropsBody(int statusCode)
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.PathAndQuery == "/submit")
            {
                return RecordingHttpMessageHandler.CreateRedirect(statusCode, "/result");
            }
            return RecordingHttpMessageHandler.CreateOkJson("{\"ok\":true}");
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(HttpMethod.Post, "https://origin-a.example/submit")
        {
            Content = new StringContent("{\"payload\":42}", Encoding.UTF8, "application/json")
        };
        request.Headers.TryAddWithoutValidation("X-HTTP-Method-Override", "PUT");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, inner.Requests.Count);

        var second = inner.Requests[1];
        Assert.Equal(HttpMethod.Get, second.Method);
        Assert.Equal("/result", second.RequestUri.PathAndQuery);
        Assert.False(second.HasContent);
        Assert.Null(second.Content);
        Assert.DoesNotContain("X-HTTP-Method-Override", second.Headers.Keys);
        Assert.Null(request.Content);
    }

    [Theory]
    [CombinatorialData]
    public async Task FollowRedirectEnabled_SameOrigin301_302_PutPatchDelete_Refused(
        [CombinatorialValues(301, 302)] int statusCode,
        [CombinatorialValues("PUT", "PATCH", "DELETE")] string method)
    {
        var inner = new RecordingHttpMessageHandler(_ => RecordingHttpMessageHandler.CreateRedirect(statusCode, "/next"));
        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(new HttpMethod(method), "https://origin-a.example/item")
        {
            Content = new StringContent("item-body", Encoding.UTF8, "text/plain")
        };

        using var response = await client.SendAsync(request);

        Assert.Equal((HttpStatusCode)statusCode, response.StatusCode);
        Assert.Single(inner.Requests);
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    public async Task FollowRedirectEnabled_SameOrigin307_PreservesMethodAndBody(string method)
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.PathAndQuery == "/step1")
            {
                return RecordingHttpMessageHandler.CreateRedirect(307, "/step2");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(new HttpMethod(method), "https://origin-a.example/step1")
        {
            Content = new StringContent("preserved-payload", Encoding.UTF8, "text/plain")
        };

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, inner.Requests.Count);
        Assert.Equal(method, inner.Requests[1].Method.Method);
        Assert.Equal("/step2", inner.Requests[1].RequestUri.PathAndQuery);
        Assert.Equal("preserved-payload", inner.Requests[1].Content);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    public async Task FollowRedirectEnabled_308IsNotFollowedAsRedirect(string method)
    {
        var inner = new RecordingHttpMessageHandler(_ => RecordingHttpMessageHandler.CreateRedirect(308, "/next"));
        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(new HttpMethod(method), "https://origin-a.example/start");
        if (method == "POST")
        {
            request.Content = new StringContent("data", Encoding.UTF8, "text/plain");
        }

        using var response = await client.SendAsync(request);

        Assert.Equal((HttpStatusCode)308, response.StatusCode);
        Assert.Single(inner.Requests);
    }

    [Fact]
    public async Task FollowRedirectEnabled_ExhaustedNumRedirects_DoesNotMutateRequestOnFinalUnfollowedRedirect()
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.PathAndQuery == "/hop1")
            {
                return RecordingHttpMessageHandler.CreateRedirect(307, "/hop2");
            }
            return RecordingHttpMessageHandler.CreateRedirect(302, "/hop3");
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            NumRedirects = 1,
            Credential = new SimpleCredentialInterceptor("tok"),
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(HttpMethod.Post, "https://origin-a.example/hop1")
        {
            Content = new StringContent("keep-body", Encoding.UTF8, "text/plain")
        };

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal(2, inner.Requests.Count);
        Assert.Equal("https://origin-a.example/hop2", response.RequestMessage.RequestUri.AbsoluteUri);
        Assert.Equal(HttpMethod.Post, response.RequestMessage.Method);
        Assert.NotNull(response.RequestMessage.Content);
        Assert.NotNull(response.RequestMessage.Headers.Authorization);
    }

    [Fact]
    public async Task FollowRedirectEnabled_LogOmitsRedirectQueryString()
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.PathAndQuery == "/start")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "/path?token=sensitive_query_value");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var logger = new MemoryLogger(LogLevel.All, clock: new MockClock(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            LogEvents = ConfigurableMessageHandler.LogEventType.ResponseAbnormal,
            InstanceLogger = logger,
        };
        using var client = new HttpClient(configurable);
        using var response = await client.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var redirectLog = Assert.Single(logger.LogEntries, entry => entry.Contains("Redirect to "));
        Assert.Contains("https://origin-a.example", redirectLog);
        Assert.DoesNotContain("sensitive_query_value", redirectLog);
        Assert.DoesNotContain("/path", redirectLog);
    }

    private sealed class SimpleCredentialInterceptor : IHttpExecuteInterceptor
    {
        private readonly string _bearer;

        public SimpleCredentialInterceptor(string bearer) => _bearer = bearer;

        public Task InterceptAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _bearer);
            return Task.CompletedTask;
        }
    }
}
