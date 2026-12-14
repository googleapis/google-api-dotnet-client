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
using System.Collections.Generic;
using System.Linq;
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
    private static readonly string[] SensitiveHeaders =
    {
        "Authorization",
        "Proxy-Authorization",
        "Cookie",
        "Referer",
        "Host",
        "X-HTTP-Method-Override",
        "x-goog-user-project",
        "x-goog-api-key",
        "x-goog-iam-authority-selector",
        "x-goog-iam-authorization-token",
        "Metadata-Flavor",
        "x-goog-encryption-key",
        "x-goog-encryption-key-sha256",
        "x-goog-copy-source-encryption-key",
        "x-aws-ec2-metadata-token",
        "If-Match",
        "If-None-Match",
        "If-Modified-Since",
        "If-Unmodified-Since",
        "If-Range",
    };

    [Fact]
    public void FollowRedirect_And_AllowCrossOriginRedirects_DefaultToFalse()
    {
        using var handler = new ConfigurableMessageHandler(new HttpClientHandler());
        Assert.False(handler.FollowRedirect);
        Assert.False(handler.AllowCrossOriginRedirects);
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

    [Fact]
    public async Task AllowCrossOriginRedirectsWithoutFollowRedirect_DoesNotFollow()
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/dest");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            AllowCrossOriginRedirects = true,
        };
        using var client = new HttpClient(configurable);
        using var response = await client.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Single(inner.Requests);
        Assert.Equal("origin-a.example", inner.Requests[0].RequestUri.Host);
    }

    [Theory]
    [CombinatorialData]
    public async Task AllowCrossOriginRedirects_GetAndHead_FollowsStripsSensitiveHeaders_AndRunsInterceptors(
        [CombinatorialValues(301, 302, 303, 307)] int statusCode,
        [CombinatorialValues("GET", "HEAD")] string method)
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(statusCode, "https://origin-b.example/dest");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        // Runs on every attempt, even cross-origin: non-sensitive headers stay, sensitive headers are stripped.
        var correlationInterceptor = new CustomHeaderInterceptor("X-Correlation-Id", "corr-1");
        // Cross-origin-aware interceptor skips sensitive attachment when HasCrossedOriginKey is true.
        var awareInterceptor = new CrossOriginAwareInterceptor("X-Aware-Auth", "aware-token");
        // Unaware credential interceptor re-adds Authorization + x-goog-api-key; SendAsync still strips them cross-origin.
        var unawareCredential = new CustomCredentialInterceptor("cred-bearer", "x-goog-api-key", "cred-api-key");

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
            Credential = unawareCredential,
        };
        configurable.AddExecuteInterceptor(correlationInterceptor);
        configurable.AddExecuteInterceptor(awareInterceptor);

        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(new HttpMethod(method), "https://origin-a.example/start");
        AddAllSensitiveHeaders(request);

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, inner.Requests.Count);

        var aReq = inner.Requests[0];
        var bReq = inner.Requests[1];
        Assert.Equal("origin-a.example", aReq.RequestUri.Host);
        Assert.Equal("origin-b.example", bReq.RequestUri.Host);
        Assert.Equal(method, bReq.Method.Method);

        Assert.Null(aReq.HasCrossedOriginOption);
        Assert.True(bReq.HasCrossedOriginOption);

        // Interceptors ran on both hops; aware interceptor observed HasCrossedOriginKey == true on hop 2.
        Assert.Equal(2, correlationInterceptor.Calls);
        Assert.Equal(2, unawareCredential.InterceptCalls);
        Assert.Equal(new[] { false, true }, awareInterceptor.HasCrossedOriginHistory);
        Assert.Equal(1, awareInterceptor.AttachedCalls);

        Assert.True(aReq.Headers.ContainsKey("X-Correlation-Id"));
        Assert.True(aReq.Headers.ContainsKey("X-Aware-Auth"));
        Assert.True(aReq.Headers.ContainsKey("Authorization"));

        foreach (var header in SensitiveHeaders)
        {
            Assert.False(bReq.Headers.ContainsKey(header), $"Expected cross-origin request not to contain '{header}'.");
        }
        Assert.Equal("corr-1", bReq.Headers["X-Correlation-Id"]);
    }

    [Fact]
    public async Task AllowCrossOriginRedirects_HasCrossedOriginKey_AbsentSameOrigin_StickyTrueAcrossBounceBack()
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example" && req.RequestUri.PathAndQuery == "/same-start")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "/same-end");
            }
            if (req.RequestUri.Host == "origin-a.example" && req.RequestUri.PathAndQuery == "/start")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/bounce");
            }
            if (req.RequestUri.Host == "origin-b.example" && req.RequestUri.PathAndQuery == "/bounce")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-a.example/final");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var correlationInterceptor = new CustomHeaderInterceptor("X-Correlation-Id", "corr-2");
        var awareInterceptor = new CrossOriginAwareInterceptor("X-Aware-Auth", "aware-token");

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
        };
        configurable.AddExecuteInterceptor(correlationInterceptor);
        configurable.AddExecuteInterceptor(awareInterceptor);

        using var client = new HttpClient(configurable);

        // Same-origin redirect leaves HasCrossedOriginKey unset/false on all hops.
        using (var sameResp = await client.GetAsync("https://origin-a.example/same-start"))
        {
            Assert.Equal(HttpStatusCode.OK, sameResp.StatusCode);
        }
        Assert.Equal(2, inner.Requests.Count);
        Assert.Null(inner.Requests[0].HasCrossedOriginOption);
        Assert.Null(inner.Requests[1].HasCrossedOriginOption);
        Assert.Equal(new[] { false, false }, awareInterceptor.HasCrossedOriginHistory);

        // Bounce A -> B -> A sets HasCrossedOriginKey == true on B and keeps it true on A/final.
        awareInterceptor.Reset();
        var bounceReq = new HttpRequestMessage(HttpMethod.Get, "https://origin-a.example/start");
        bounceReq.Headers.TryAddWithoutValidation("x-goog-api-key", "api-key-val");
        using (var bounceResp = await client.SendAsync(bounceReq))
        {
            Assert.Equal(HttpStatusCode.OK, bounceResp.StatusCode);
        }

        Assert.Equal(5, inner.Requests.Count);
        var hop1 = inner.Requests[2];
        var hop2 = inner.Requests[3];
        var hop3 = inner.Requests[4];

        Assert.Equal("https://origin-a.example/start", hop1.RequestUri.AbsoluteUri);
        Assert.Null(hop1.HasCrossedOriginOption);

        Assert.Equal("https://origin-b.example/bounce", hop2.RequestUri.AbsoluteUri);
        Assert.True(hop2.HasCrossedOriginOption);
        Assert.DoesNotContain("x-goog-api-key", hop2.Headers.Keys);
        Assert.Equal("corr-2", hop2.Headers["X-Correlation-Id"]);

        Assert.Equal("https://origin-a.example/final", hop3.RequestUri.AbsoluteUri);
        Assert.True(hop3.HasCrossedOriginOption);
        Assert.DoesNotContain("x-goog-api-key", hop3.Headers.Keys);
        Assert.Equal("corr-2", hop3.Headers["X-Correlation-Id"]);

        Assert.Equal(new[] { false, true, true }, awareInterceptor.HasCrossedOriginHistory);
        Assert.Equal(1, awareInterceptor.AttachedCalls);
    }

    [Fact]
    public async Task AllowCrossOriginRedirects_MaxUrlLengthInterceptor_DoesNotRewriteLongCrossOriginRedirectUrl()
    {
        var longTargetUrl = "https://origin-b.example/media?token=" + new string('a', 150);
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example" && req.RequestUri.PathAndQuery == "/short")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, longTargetUrl);
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
        };
        configurable.AddExecuteInterceptor(new MaxUrlLengthInterceptor(100));

        using var client = new HttpClient(configurable);
        using var response = await client.GetAsync("https://origin-a.example/short");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, inner.Requests.Count);

        var crossOriginReq = inner.Requests[1];
        Assert.Equal(HttpMethod.Get, crossOriginReq.Method);
        Assert.False(crossOriginReq.HasContent);
        Assert.DoesNotContain("X-HTTP-Method-Override", crossOriginReq.Headers.Keys);
        Assert.Equal(longTargetUrl, crossOriginReq.RequestUri.AbsoluteUri);
        Assert.True(crossOriginReq.HasCrossedOriginOption);

        // Verify same-origin long GET still triggers MaxUrlLengthInterceptor normally.
        var longSameOriginUrl = "https://origin-a.example/items?q=" + new string('b', 150);
        using var sameOriginResponse = await client.GetAsync(longSameOriginUrl);
        Assert.Equal(HttpStatusCode.OK, sameOriginResponse.StatusCode);
        Assert.Equal(3, inner.Requests.Count);

        var rewrittenReq = inner.Requests[2];
        Assert.Equal(HttpMethod.Post, rewrittenReq.Method);
        Assert.True(rewrittenReq.HasContent);
        Assert.Equal("GET", rewrittenReq.Headers["X-HTTP-Method-Override"]);
    }

    [Fact]
    public async Task AllowCrossOriginRedirects_BounceBackAnd401_StickyCrossOriginPropagatesHasCrossedOrigin()
    {
        int bUnauthCalls = 0;
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-b.example")
            {
                if (req.RequestUri.PathAndQuery == "/unauthorized")
                {
                    bUnauthCalls++;
                    return RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.Unauthorized);
                }
                return RecordingHttpMessageHandler.CreateRedirect(302, req.Headers["X-Bounce-Target"]);
            }

            if (req.RequestUri.PathAndQuery == "/start-same-origin-401")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "/same-origin-unauthorized");
            }
            if (req.RequestUri.PathAndQuery == "/same-origin-unauthorized" || req.RequestUri.PathAndQuery == "/bounce-unauthorized")
            {
                return RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.Unauthorized);
            }
            if (req.RequestUri.PathAndQuery == "/start-bounce-401")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/bounce");
            }
            if (req.RequestUri.PathAndQuery == "/start-401")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/unauthorized");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        var credential = new CustomCredentialInterceptor("cred-bearer", "X-Cred-Header", "cred-val");
        var unsuccessfulHandler = new RecordingUnsuccessfulResponseHandler(_ => false);

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
            Credential = credential,
            NumTries = 3,
        };
        configurable.AddUnsuccessfulResponseHandler(unsuccessfulHandler);

        using var client = new HttpClient(configurable);

        // Same-origin redirect (302 -> 401) receives HasCrossedOrigin == false on both handler and credential
        using (var sameOriginResp = await client.GetAsync("https://origin-a.example/start-same-origin-401"))
        {
            Assert.Equal(HttpStatusCode.Unauthorized, sameOriginResp.StatusCode);
        }
        Assert.Equal(
            new[] { Tuple.Create(HttpStatusCode.Found, false), Tuple.Create(HttpStatusCode.Unauthorized, false) },
            unsuccessfulHandler.Calls);
        Assert.Equal(1, credential.UnauthorizedHandleResponseCalls);
        Assert.Equal(
            new[] { Tuple.Create(HttpStatusCode.Found, false), Tuple.Create(HttpStatusCode.Unauthorized, false) },
            credential.HandleResponseCallsHistory);

        // Cross-origin 401 invokes both handler and credential with HasCrossedOrigin == true and stops retry when returning false
        credential.ResetCounts();
        unsuccessfulHandler.Reset();
        using (var unauthResp = await client.GetAsync("https://origin-a.example/start-401"))
        {
            Assert.Equal(HttpStatusCode.Unauthorized, unauthResp.StatusCode);
        }
        Assert.Equal(1, bUnauthCalls);
        Assert.Equal(
            new[] { Tuple.Create(HttpStatusCode.Found, false), Tuple.Create(HttpStatusCode.Unauthorized, true) },
            unsuccessfulHandler.Calls);
        Assert.Equal(1, credential.UnauthorizedHandleResponseCalls);
        Assert.Equal(
            new[] { Tuple.Create(HttpStatusCode.Found, false), Tuple.Create(HttpStatusCode.Unauthorized, true) },
            credential.HandleResponseCallsHistory);

        // Bounce-back A -> B -> A ending in 401 keeps HasCrossedOrigin == true on both handler and credential
        credential.ResetCounts();
        unsuccessfulHandler.Reset();
        var bounceUnauthReq = new HttpRequestMessage(HttpMethod.Get, "https://origin-a.example/start-bounce-401");
        bounceUnauthReq.Headers.TryAddWithoutValidation("X-Bounce-Target", "https://origin-a.example/bounce-unauthorized");
        using (var bounceUnauthResp = await client.SendAsync(bounceUnauthReq))
        {
            Assert.Equal(HttpStatusCode.Unauthorized, bounceUnauthResp.StatusCode);
        }
        Assert.Equal(
            new[]
            {
                Tuple.Create(HttpStatusCode.Found, false),
                Tuple.Create(HttpStatusCode.Found, true),
                Tuple.Create(HttpStatusCode.Unauthorized, true),
            },
            unsuccessfulHandler.Calls);
        Assert.Equal(1, credential.UnauthorizedHandleResponseCalls);
        Assert.Equal(
            new[]
            {
                Tuple.Create(HttpStatusCode.Found, false),
                Tuple.Create(HttpStatusCode.Found, true),
                Tuple.Create(HttpStatusCode.Unauthorized, true),
            },
            credential.HandleResponseCallsHistory);
    }

    [Fact]
    public async Task AllowCrossOriginRedirects_CrossOriginUnsuccessfulRetry_StripsSensitiveHeaders_PreservesNonSensitiveHeaders()
    {
        int bCalls = 0;
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/retry-target");
            }
            bCalls++;
            if (bCalls == 1)
            {
                return RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.ServiceUnavailable);
            }
            return RecordingHttpMessageHandler.CreateOkJson("{\"retried\":true}");
        });

        var correlationInterceptor = new CustomHeaderInterceptor("X-Correlation-Id", "corr-retry");
        var retryHandler = new RecordingUnsuccessfulResponseHandler(args =>
        {
            if (args.Response.StatusCode != HttpStatusCode.ServiceUnavailable)
            {
                return false;
            }
            args.Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "retry-bearer");
            args.Request.Headers.TryAddWithoutValidation("x-goog-api-key", "retry-api-key");
            args.Request.Headers.TryAddWithoutValidation("X-Retry-Header", "retry-val");
            return args.SupportsRetry;
        });

        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
            NumTries = 3,
        };
        configurable.AddExecuteInterceptor(correlationInterceptor);
        configurable.AddUnsuccessfulResponseHandler(retryHandler);

        using var client = new HttpClient(configurable);
        using var response = await client.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, inner.Requests.Count);
        Assert.Equal(
            new[] { Tuple.Create(HttpStatusCode.Found, false), Tuple.Create(HttpStatusCode.ServiceUnavailable, true) },
            retryHandler.Calls);

        var retriedReq = inner.Requests[2];
        Assert.Equal("origin-b.example", retriedReq.RequestUri.Host);
        Assert.True(retriedReq.HasCrossedOriginOption);
        Assert.DoesNotContain("Authorization", retriedReq.Headers.Keys);
        Assert.DoesNotContain("x-goog-api-key", retriedReq.Headers.Keys);
        Assert.Equal("retry-val", retriedReq.Headers["X-Retry-Header"]);
        Assert.Contains("corr-retry", retriedReq.Headers["X-Correlation-Id"]);
    }

    [Fact]
    public async Task AllowCrossOriginRedirects_ExceptionHandler_ReceivesHasCrossedOriginAndRetryStripsSensitiveHeaders()
    {
        // Same-origin redirect followed by an exception receives HasCrossedOrigin == false.
        var sameOriginInner = CreateRedirectThenThrowHandler("https://origin-a.example/step2");
        var sameOriginExHandler = new RecordingExceptionHandler(args => args.SupportsRetry);
        var sameOriginConfigurable = new ConfigurableMessageHandler(sameOriginInner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
            NumTries = 3,
        };
        sameOriginConfigurable.AddExceptionHandler(sameOriginExHandler);

        using (var sameOriginClient = new HttpClient(sameOriginConfigurable))
        {
            using var sameOriginResp = await sameOriginClient.GetAsync("https://origin-a.example/start");
            Assert.Equal(HttpStatusCode.OK, sameOriginResp.StatusCode);
        }
        Assert.Equal(new[] { false }, sameOriginExHandler.HasCrossedOriginHistory);
        Assert.Equal(3, sameOriginInner.Requests.Count);

        // Cross-origin redirect followed by an exception receives HasCrossedOrigin == true,
        // and any sensitive headers added during exception handling or interceptors are stripped on retry.
        var crossOriginInner = CreateRedirectThenThrowHandler("https://origin-b.example/step2");
        var crossOriginExHandler = new RecordingExceptionHandler(args =>
        {
            args.Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "exc-bearer");
            args.Request.Headers.TryAddWithoutValidation("x-goog-api-key", "exc-api-key");
            args.Request.Headers.TryAddWithoutValidation("X-Exc-Retry", "exc-val");
            return args.SupportsRetry;
        });
        var crossOriginConfigurable = new ConfigurableMessageHandler(crossOriginInner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
            NumTries = 3,
        };
        crossOriginConfigurable.AddExecuteInterceptor(new CustomHeaderInterceptor("X-Correlation-Id", "corr-exc"));
        crossOriginConfigurable.AddExceptionHandler(crossOriginExHandler);

        using (var crossOriginClient = new HttpClient(crossOriginConfigurable))
        {
            using var crossOriginResp = await crossOriginClient.GetAsync("https://origin-a.example/start");
            Assert.Equal(HttpStatusCode.OK, crossOriginResp.StatusCode);
        }
        Assert.Equal(new[] { true }, crossOriginExHandler.HasCrossedOriginHistory);
        Assert.Equal(3, crossOriginInner.Requests.Count);

        var retriedReq = crossOriginInner.Requests[2];
        Assert.True(retriedReq.HasCrossedOriginOption);
        Assert.DoesNotContain("Authorization", retriedReq.Headers.Keys);
        Assert.DoesNotContain("x-goog-api-key", retriedReq.Headers.Keys);
        Assert.Equal("exc-val", retriedReq.Headers["X-Exc-Retry"]);
        Assert.Contains("corr-exc", retriedReq.Headers["X-Correlation-Id"]);
    }

    [Theory]
    [CombinatorialData]
    public async Task AllowCrossOriginRedirects_NonGetHead_Refused(
        [CombinatorialValues(301, 302, 303, 307)] int statusCode,
        [CombinatorialValues("POST", "PUT", "PATCH", "DELETE")] string method)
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
            AllowCrossOriginRedirects = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(new HttpMethod(method), "https://origin-a.example/start")
        {
            Content = new StringContent("{\"body\":1}", Encoding.UTF8, "application/json")
        };

        using var response = await client.SendAsync(request);

        Assert.Equal((HttpStatusCode)statusCode, response.StatusCode);
        Assert.Single(inner.Requests);
        Assert.Equal("origin-a.example", inner.Requests[0].RequestUri.Host);
    }

    [Fact]
    public async Task AllowCrossOriginRedirects_GetWithContent_Refused()
    {
        var inner = new RecordingHttpMessageHandler(_ =>
            RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/dest"));
        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-a.example/start")
        {
            Content = new StringContent("body-content")
        };

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Single(inner.Requests);
    }

    [Fact]
    public async Task FollowRedirectEnabled_CloningDelegatingHandler_SameOriginPostRedirectsToGet()
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.PathAndQuery == "/start")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "/next");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });
        var cloningHandler = new CloningDelegatingHandler(inner);
        var configurable = new ConfigurableMessageHandler(cloningHandler)
        {
            FollowRedirect = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(HttpMethod.Post, "https://origin-a.example/start")
        {
            Content = new StringContent("payload", Encoding.UTF8, "text/plain")
        };

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, inner.Requests.Count);
        Assert.Equal(HttpMethod.Post, inner.Requests[0].Method);
        Assert.Equal(HttpMethod.Get, inner.Requests[1].Method);
        Assert.Equal("https://origin-a.example/next", inner.Requests[1].RequestUri.AbsoluteUri);
        Assert.False(inner.Requests[1].HasContent);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal("https://origin-a.example/next", request.RequestUri.AbsoluteUri);
        Assert.Null(request.Content);
        Assert.Equal(2, cloningHandler.ClonedRequests.Count);
        Assert.Equal(HttpMethod.Post, cloningHandler.ClonedRequests[0].Method);
        Assert.Equal("https://origin-a.example/start", cloningHandler.ClonedRequests[0].RequestUri.AbsoluteUri);
    }

    [Fact]
    public async Task AllowCrossOriginRedirects_CloningDelegatingHandler_StripsSensitiveHeadersAndSetsCrossedOriginOption()
    {
        var inner = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, "https://origin-b.example/dest");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });
        var cloningHandler = new CloningDelegatingHandler(inner);
        var configurable = new ConfigurableMessageHandler(cloningHandler)
        {
            FollowRedirect = true,
            AllowCrossOriginRedirects = true,
        };
        using var client = new HttpClient(configurable);
        var request = new HttpRequestMessage(HttpMethod.Get, "https://origin-a.example/start");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "bearer-tok");
        request.Headers.TryAddWithoutValidation("x-goog-api-key", "api-key-val");
        request.Headers.TryAddWithoutValidation("X-Custom", "keep");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, inner.Requests.Count);
        Assert.Equal("https://origin-b.example/dest", inner.Requests[1].RequestUri.AbsoluteUri);
        Assert.True(inner.Requests[1].HasCrossedOriginOption);
        Assert.DoesNotContain("Authorization", inner.Requests[1].Headers.Keys);
        Assert.DoesNotContain("x-goog-api-key", inner.Requests[1].Headers.Keys);
        Assert.Equal("keep", inner.Requests[1].Headers["X-Custom"]);
        Assert.Equal("https://origin-b.example/dest", request.RequestUri.AbsoluteUri);
        Assert.True(
            Google.Apis.Core.Util.HttpRequestMessageExtensions.TryGetOption(
                request, ConfigurableMessageHandler.HasCrossedOriginKey, out bool hasCrossedOrigin)
            && hasCrossedOrigin);
        Assert.Equal("https://origin-a.example/start", cloningHandler.ClonedRequests[0].RequestUri.AbsoluteUri);
    }

    [Fact]
    public async Task FollowRedirectEnabled_NullResponseRequestMessage_FollowsRedirectUsingRequest()
    {
        int calls = 0;
        var requests = new List<Uri>();
        var inner = new NullRequestMessageHandler(req =>
        {
            calls++;
            requests.Add(req.RequestUri);
            if (calls == 1)
            {
                var redirect = new HttpResponseMessage(HttpStatusCode.Found);
                redirect.Headers.Location = new Uri("/next", UriKind.Relative);
                return redirect;
            }
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var configurable = new ConfigurableMessageHandler(inner)
        {
            FollowRedirect = true,
        };
        using var client = new HttpClient(configurable);
        using var response = await client.GetAsync("https://origin-a.example/start");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, requests.Count);
        Assert.Equal("https://origin-a.example/start", requests[0].AbsoluteUri);
        Assert.Equal("https://origin-a.example/next", requests[1].AbsoluteUri);
    }

    private sealed class CloningDelegatingHandler : DelegatingHandler
    {
        public List<HttpRequestMessage> ClonedRequests { get; } = new List<HttpRequestMessage>();

        public CloningDelegatingHandler(HttpMessageHandler innerHandler)
            : base(innerHandler)
        {
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri);
            foreach (var header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
            if (request.Content != null)
            {
                var body = await request.Content.ReadAsStringAsync().ConfigureAwait(false);
                clone.Content = new StringContent(body, Encoding.UTF8, "text/plain");
            }
            if (Google.Apis.Core.Util.HttpRequestMessageExtensions.TryGetOption(
                request, ConfigurableMessageHandler.HasCrossedOriginKey, out bool crossed))
            {
                Google.Apis.Core.Util.HttpRequestMessageExtensions.SetOption(
                    clone, ConfigurableMessageHandler.HasCrossedOriginKey, crossed);
            }
            ClonedRequests.Add(clone);
            return await base.SendAsync(clone, cancellationToken).ConfigureAwait(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (var cloned in ClonedRequests)
                {
                    cloned.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }

    private sealed class NullRequestMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

        public NullRequestMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) =>
            _handler = handler;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_handler(request));
    }

    private static RecordingHttpMessageHandler CreateRedirectThenThrowHandler(string targetUrl)
    {
        int calls = 0;
        return new RecordingHttpMessageHandler(_ =>
        {
            calls++;
            if (calls == 1)
            {
                return RecordingHttpMessageHandler.CreateRedirect(302, targetUrl);
            }
            if (calls == 2)
            {
                throw new HttpRequestException("Simulated transport failure.");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });
    }

    private static void AddAllSensitiveHeaders(HttpRequestMessage request)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "bearer-tok");
        request.Headers.ProxyAuthorization = new AuthenticationHeaderValue("Basic", "cHJveHk=");
        request.Headers.TryAddWithoutValidation("Cookie", "session=abc");
        request.Headers.Referrer = new Uri("https://referrer.example/page");
        request.Headers.Host = "origin-a.example";
        request.Headers.TryAddWithoutValidation("X-HTTP-Method-Override", "DELETE");
        request.Headers.TryAddWithoutValidation("x-goog-user-project", "proj");
        request.Headers.TryAddWithoutValidation("x-goog-api-key", "apikey");
        request.Headers.TryAddWithoutValidation("x-goog-iam-authority-selector", "selector");
        request.Headers.TryAddWithoutValidation("x-goog-iam-authorization-token", "iamtok");
        request.Headers.TryAddWithoutValidation("Metadata-Flavor", "Google");
        request.Headers.TryAddWithoutValidation("x-goog-encryption-key", "enc1");
        request.Headers.TryAddWithoutValidation("x-goog-encryption-key-sha256", "enc2");
        request.Headers.TryAddWithoutValidation("x-goog-copy-source-encryption-key", "copyenc");
        request.Headers.TryAddWithoutValidation("x-aws-ec2-metadata-token", "awstok");
        request.Headers.IfMatch.Add(new EntityTagHeaderValue("\"e1\""));
        request.Headers.IfNoneMatch.Add(new EntityTagHeaderValue("\"e2\""));
        request.Headers.IfModifiedSince = DateTimeOffset.UtcNow;
        request.Headers.IfUnmodifiedSince = DateTimeOffset.UtcNow;
        request.Headers.TryAddWithoutValidation("If-Range", "\"r1\"");
    }

    private sealed class CustomHeaderInterceptor : IHttpExecuteInterceptor
    {
        private readonly string _name;
        private readonly string _value;
        public int Calls { get; private set; }

        public CustomHeaderInterceptor(string name, string value)
        {
            _name = name;
            _value = value;
        }

        public Task InterceptAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            request.Headers.Remove(_name);
            request.Headers.TryAddWithoutValidation(_name, _value);
            return Task.CompletedTask;
        }
    }

    private sealed class CrossOriginAwareInterceptor : IHttpExecuteInterceptor
    {
        private readonly string _name;
        private readonly string _value;

        public List<bool> HasCrossedOriginHistory { get; } = new List<bool>();
        public int AttachedCalls { get; private set; }

        public CrossOriginAwareInterceptor(string name, string value)
        {
            _name = name;
            _value = value;
        }

        public void Reset()
        {
            HasCrossedOriginHistory.Clear();
            AttachedCalls = 0;
        }

        public Task InterceptAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            bool crossed = Google.Apis.Core.Util.HttpRequestMessageExtensions.TryGetOption(
                request, ConfigurableMessageHandler.HasCrossedOriginKey, out bool val) && val;
            HasCrossedOriginHistory.Add(crossed);
            if (!crossed)
            {
                AttachedCalls++;
                request.Headers.TryAddWithoutValidation(_name, _value);
            }
            return Task.CompletedTask;
        }
    }

    private sealed class CustomCredentialInterceptor : IHttpExecuteInterceptor, IHttpUnsuccessfulResponseHandler
    {
        private readonly string _bearer;
        private readonly string _headerName;
        private readonly string _headerValue;

        public int InterceptCalls { get; private set; }
        public int HandleResponseCalls { get; private set; }
        public int UnauthorizedHandleResponseCalls { get; private set; }
        public List<Tuple<HttpStatusCode, bool>> HandleResponseCallsHistory { get; } =
            new List<Tuple<HttpStatusCode, bool>>();

        public void ResetCounts()
        {
            InterceptCalls = 0;
            HandleResponseCalls = 0;
            UnauthorizedHandleResponseCalls = 0;
            HandleResponseCallsHistory.Clear();
        }

        public CustomCredentialInterceptor(string bearer, string headerName, string headerValue)
        {
            _bearer = bearer;
            _headerName = headerName;
            _headerValue = headerValue;
        }

        public Task InterceptAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            InterceptCalls++;
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _bearer);
            request.Headers.TryAddWithoutValidation(_headerName, _headerValue);
            return Task.CompletedTask;
        }

        public Task<bool> HandleResponseAsync(HandleUnsuccessfulResponseArgs args)
        {
            HandleResponseCalls++;
            HandleResponseCallsHistory.Add(Tuple.Create(args.Response.StatusCode, args.HasCrossedOrigin));
            if (args.Response.StatusCode == HttpStatusCode.Unauthorized)
            {
                UnauthorizedHandleResponseCalls++;
            }
            return Task.FromResult(false);
        }
    }

    private sealed class RecordingUnsuccessfulResponseHandler : IHttpUnsuccessfulResponseHandler
    {
        private readonly Func<HandleUnsuccessfulResponseArgs, bool> _onHandle;

        public List<Tuple<HttpStatusCode, bool>> Calls { get; } =
            new List<Tuple<HttpStatusCode, bool>>();

        public RecordingUnsuccessfulResponseHandler(Func<HandleUnsuccessfulResponseArgs, bool> onHandle) =>
            _onHandle = onHandle;

        public void Reset() => Calls.Clear();

        public Task<bool> HandleResponseAsync(HandleUnsuccessfulResponseArgs args)
        {
            Calls.Add(Tuple.Create(args.Response.StatusCode, args.HasCrossedOrigin));
            return Task.FromResult(_onHandle(args));
        }
    }

    private sealed class RecordingExceptionHandler : IHttpExceptionHandler
    {
        private readonly Func<HandleExceptionArgs, bool> _onHandle;

        public List<bool> HasCrossedOriginHistory { get; } = new List<bool>();

        public RecordingExceptionHandler(Func<HandleExceptionArgs, bool> onHandle) =>
            _onHandle = onHandle;

        public Task<bool> HandleExceptionAsync(HandleExceptionArgs args)
        {
            HasCrossedOriginHistory.Add(args.HasCrossedOrigin);
            return Task.FromResult(_onHandle(args));
        }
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
