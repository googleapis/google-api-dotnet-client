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

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.AspNetCore3.Tests;

public class GoogleOpenIdConnectRedirectTests
{
    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task AddGoogleOpenIdConnect_DefaultBackchannel_DoesNotFollowRedirects(int statusCode)
    {
        using var originB = LoopbackHttpServer.Start(_ => new LoopbackHttpResponse(HttpStatusCode.OK, "OK", "{}"));
        using var originA = LoopbackHttpServer.Start(_ => LoopbackHttpResponse.Redirect(
            statusCode,
            $"{originB.OriginUrl}/token"));

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddAuthentication()
            .AddOpenIdConnect("other", o =>
            {
                o.Authority = "https://other.example";
                o.ClientId = "other-cid";
            })
            .AddGoogleOpenIdConnect(o =>
            {
                o.ClientId = "cid";
                o.ClientSecret = "csec-val";
            });

        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>();
        var options = monitor.Get(GoogleOpenIdConnectDefaults.AuthenticationScheme);

        var handler = Assert.IsType<HttpClientHandler>(options.BackchannelHttpHandler);
        Assert.False(handler.AllowAutoRedirect);

        using var response = await options.Backchannel.GetAsync($"{originA.OriginUrl}/token");

        Assert.Equal((HttpStatusCode)statusCode, response.StatusCode);
        Assert.Single(originA.Requests);
        Assert.Empty(originB.Requests);
    }

    [Fact]
    public void AddGoogleOpenIdConnect_CustomBackchannel_PreservedUntouched()
    {
        using var customBackchannel = new HttpClient();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddAuthentication()
            .AddGoogleOpenIdConnect(o =>
            {
                o.ClientId = "cid";
                o.ClientSecret = "csec-val";
                o.Backchannel = customBackchannel;
            });

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>()
            .Get(GoogleOpenIdConnectDefaults.AuthenticationScheme);

        Assert.Same(customBackchannel, options.Backchannel);
        Assert.Null(options.BackchannelHttpHandler);
    }

    [Fact]
    public void AddGoogleOpenIdConnect_CustomBackchannelHttpHandler_PreservedUntouched()
    {
        using var customHandler = new HttpClientHandler { AllowAutoRedirect = true };

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddAuthentication()
            .AddGoogleOpenIdConnect(o =>
            {
                o.ClientId = "cid";
                o.ClientSecret = "csec-val";
                o.BackchannelHttpHandler = customHandler;
            });

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>()
            .Get(GoogleOpenIdConnectDefaults.AuthenticationScheme);

        Assert.Same(customHandler, options.BackchannelHttpHandler);
        Assert.True(customHandler.AllowAutoRedirect);
    }

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task GoogleAuthProvider_GetCredentialAsync_TokenRefresh3xx_FailsFastWithoutFollowing(int statusCode)
    {
        using var originB = LoopbackHttpServer.Start(_ => LoopbackHttpResponse.OkJson(
            "{\"access_token\":\"b-tok\",\"refresh_token\":\"b-ref\",\"expires_in\":\"3600\"}"));
        using var originA = LoopbackHttpServer.Start(_ => LoopbackHttpResponse.Redirect(
            statusCode,
            $"{originB.OriginUrl}/token?k=v",
            $"<html>Moved to {originB.OriginUrl}/token?k=v</html>"));

        var now = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeSystemClock(now);
        var authService = new StubAuthenticationService(CreateExpiredAuthProperties(now));

        using var serviceProvider = BuildServiceProviderForAuthProvider(originA.OriginUrl, clock, authService);
        var authProvider = serviceProvider.GetRequiredService<IGoogleAuthProvider>();

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => authProvider.GetCredentialAsync());

        Assert.IsType<HttpRequestException>(ex.InnerException);
        Assert.Single(originA.Requests);
        Assert.Empty(originB.Requests);
        string details = ex.ToString();
        Assert.DoesNotContain(originB.OriginUrl, details);
        Assert.DoesNotContain("k=v", details);
        Assert.DoesNotContain("csec-val", details);
        Assert.DoesNotContain("refresh-tok-val", details);
        Assert.Empty(authService.SignInCalls);
    }

    [Fact]
    public async Task GoogleAuthProvider_GetCredentialAsync_TokenRefresh200_UpdatesTokens()
    {
        using var originA = LoopbackHttpServer.Start(_ => LoopbackHttpResponse.OkJson(
            "{\"access_token\":\"new-access-tok\",\"refresh_token\":\"new-refresh-tok\",\"expires_in\":\"3600\",\"id_token\":\"new-id-tok\"}"));

        var now = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeSystemClock(now);
        var authService = new StubAuthenticationService(CreateExpiredAuthProperties(now));

        using var serviceProvider = BuildServiceProviderForAuthProvider(originA.OriginUrl, clock, authService);
        var authProvider = serviceProvider.GetRequiredService<IGoogleAuthProvider>();

        var credential = await authProvider.GetCredentialAsync();
        string token = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

        Assert.Equal("new-access-tok", token);
        Assert.Single(originA.Requests);
        Assert.Single(authService.SignInCalls);
        var signIn = authService.SignInCalls[0];
        Assert.Equal("Cookies", signIn.Scheme);
        Assert.Equal("new-access-tok", signIn.Properties.GetTokenValue(OpenIdConnectParameterNames.AccessToken));
        Assert.Equal("new-refresh-tok", signIn.Properties.GetTokenValue(OpenIdConnectParameterNames.RefreshToken));
        Assert.Equal("new-id-tok", signIn.Properties.GetTokenValue(OpenIdConnectParameterNames.IdToken));
    }

#pragma warning disable CS0618 // GoogleAuthProvider uses ISystemClock on netcoreapp3.0.
    private static ServiceProvider BuildServiceProviderForAuthProvider(
        string originUrl,
        ISystemClock clock,
        IAuthenticationService authService)
#pragma warning restore CS0618
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddSingleton(clock);
        services.AddSingleton(authService);
        services.AddAuthentication()
            .AddGoogleOpenIdConnect(o =>
            {
                o.ClientId = "cid";
                o.ClientSecret = "csec-val";
                o.SignInScheme = "Cookies";
                o.Configuration = new OpenIdConnectConfiguration
                {
                    TokenEndpoint = $"{originUrl}/token"
                };
            });

        var sp = services.BuildServiceProvider();
        var httpContext = new DefaultHttpContext { RequestServices = sp };
        sp.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;
        return sp;
    }

    private static AuthenticationProperties CreateExpiredAuthProperties(DateTimeOffset now)
    {
        var props = new AuthenticationProperties();
        props.StoreTokens(new[]
        {
            new AuthenticationToken { Name = OpenIdConnectParameterNames.AccessToken, Value = "initial-access-tok" },
            new AuthenticationToken { Name = OpenIdConnectParameterNames.RefreshToken, Value = "refresh-tok-val" },
            new AuthenticationToken { Name = OpenIdConnectParameterNames.IdToken, Value = "initial-id-tok" },
            new AuthenticationToken { Name = "expires_at", Value = now.AddMinutes(-10).ToString("o", CultureInfo.InvariantCulture) },
        });
        return props;
    }

#pragma warning disable CS0618 // GoogleAuthProvider uses ISystemClock on netcoreapp3.0.
    private sealed class FakeSystemClock : ISystemClock
#pragma warning restore CS0618
    {
        public DateTimeOffset UtcNow { get; }

        public FakeSystemClock(DateTimeOffset utcNow) => UtcNow = utcNow;
    }

    private sealed class SignInRecord
    {
        public string Scheme { get; set; }
        public AuthenticationProperties Properties { get; set; }
    }

    private sealed class StubAuthenticationService : IAuthenticationService
    {
        private readonly AuthenticateResult _result;

        public List<SignInRecord> SignInCalls { get; } = new List<SignInRecord>();

        public StubAuthenticationService(AuthenticationProperties properties)
        {
            var principal = new ClaimsPrincipal(new ClaimsIdentity("Test"));
            var ticket = new AuthenticationTicket(principal, properties, GoogleOpenIdConnectDefaults.AuthenticationScheme);
            _result = AuthenticateResult.Success(ticket);
        }

        public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string scheme) =>
            Task.FromResult(_result);

        public Task ChallengeAsync(HttpContext context, string scheme, AuthenticationProperties properties) =>
            Task.CompletedTask;

        public Task ForbidAsync(HttpContext context, string scheme, AuthenticationProperties properties) =>
            Task.CompletedTask;

        public Task SignInAsync(HttpContext context, string scheme, ClaimsPrincipal principal, AuthenticationProperties properties)
        {
            SignInCalls.Add(new SignInRecord { Scheme = scheme, Properties = properties });
            return Task.CompletedTask;
        }

        public Task SignOutAsync(HttpContext context, string scheme, AuthenticationProperties properties) =>
            Task.CompletedTask;
    }

    private sealed class CapturedLoopbackRequest
    {
        public string Method { get; set; }
        public string PathAndQuery { get; set; }
        public Dictionary<string, string> Headers { get; set; }
    }

    private sealed class LoopbackHttpResponse
    {
        public int StatusCode { get; }
        public string ReasonPhrase { get; }
        public List<KeyValuePair<string, string>> Headers { get; } = new List<KeyValuePair<string, string>>();
        public byte[] Body { get; }

        public LoopbackHttpResponse(HttpStatusCode statusCode, string reasonPhrase, string body = null, string contentType = "text/plain")
            : this((int)statusCode, reasonPhrase, body, contentType)
        {
        }

        public LoopbackHttpResponse(int statusCode, string reasonPhrase, string body = null, string contentType = "text/plain")
        {
            StatusCode = statusCode;
            ReasonPhrase = reasonPhrase;
            Body = body == null ? Array.Empty<byte>() : Encoding.UTF8.GetBytes(body);
            if (body != null)
            {
                Headers.Add(new KeyValuePair<string, string>("Content-Type", contentType));
            }
        }

        public static LoopbackHttpResponse OkJson(string json) =>
            new LoopbackHttpResponse(HttpStatusCode.OK, "OK", json, "application/json");

        public static LoopbackHttpResponse Redirect(int statusCode, string location, string body = null)
        {
            var resp = new LoopbackHttpResponse(statusCode, "Redirect", body, "text/html");
            resp.Headers.Add(new KeyValuePair<string, string>("Location", location));
            return resp;
        }
    }

    private sealed class LoopbackHttpServer : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly Func<CapturedLoopbackRequest, LoopbackHttpResponse> _handler;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private readonly Task _acceptLoop;
        private readonly ConcurrentQueue<CapturedLoopbackRequest> _requests = new ConcurrentQueue<CapturedLoopbackRequest>();
        private readonly ConcurrentDictionary<TcpClient, byte> _activeClients = new ConcurrentDictionary<TcpClient, byte>();
        private readonly ConcurrentBag<Task> _clientTasks = new ConcurrentBag<Task>();

        public int Port { get; }
        public string OriginUrl => $"http://127.0.0.1:{Port}";
        public IReadOnlyList<CapturedLoopbackRequest> Requests => _requests.ToArray();

        private LoopbackHttpServer(TcpListener listener, Func<CapturedLoopbackRequest, LoopbackHttpResponse> handler)
        {
            _listener = listener;
            _handler = handler;
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            _acceptLoop = Task.Run(AcceptLoopAsync);
        }

        public static LoopbackHttpServer Start(Func<CapturedLoopbackRequest, LoopbackHttpResponse> handler)
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            return new LoopbackHttpServer(listener, handler);
        }

        private async Task AcceptLoopAsync()
        {
            while (!_cts.IsCancellationRequested)
            {
                TcpClient client;
                try
                {
                    client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException)
                {
                    break;
                }

                _activeClients.TryAdd(client, 0);
                _clientTasks.Add(Task.Run(() => HandleClientAsync(client)));
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using (client)
                using (var stream = client.GetStream())
                {
                    var captured = await ReadRequestAsync(stream).ConfigureAwait(false);
                    if (captured == null)
                    {
                        return;
                    }
                    _requests.Enqueue(captured);
                    var response = _handler(captured);
                    await WriteResponseAsync(stream, response).ConfigureAwait(false);
                }
            }
            catch
            {
                // Ignore socket errors during teardown.
            }
            finally
            {
                _activeClients.TryRemove(client, out _);
            }
        }

        private static async Task<CapturedLoopbackRequest> ReadRequestAsync(NetworkStream stream)
        {
            var buffer = new List<byte>();
            var singleByte = new byte[1];
            int headerEndIndex = -1;
            while (true)
            {
                int read = await stream.ReadAsync(singleByte, 0, 1).ConfigureAwait(false);
                if (read == 0)
                {
                    return null;
                }
                buffer.Add(singleByte[0]);
                int count = buffer.Count;
                if (count >= 4 &&
                    buffer[count - 4] == '\r' && buffer[count - 3] == '\n' &&
                    buffer[count - 2] == '\r' && buffer[count - 1] == '\n')
                {
                    headerEndIndex = count;
                    break;
                }
            }

            var headerText = Encoding.ASCII.GetString(buffer.ToArray(), 0, headerEndIndex);
            var lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0)
            {
                return null;
            }

            var requestLineParts = lines[0].Split(' ');
            var method = requestLineParts.Length > 0 ? requestLineParts[0] : string.Empty;
            var pathAndQuery = requestLineParts.Length > 1 ? requestLineParts[1] : string.Empty;

            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 1; i < lines.Length; i++)
            {
                int colon = lines[i].IndexOf(':');
                if (colon > 0)
                {
                    var key = lines[i].Substring(0, colon).Trim();
                    var value = lines[i].Substring(colon + 1).Trim();
                    headers[key] = headers.TryGetValue(key, out var existing) ? $"{existing}, {value}" : value;
                }
            }

            if (headers.TryGetValue("Expect", out var expectValue) &&
                expectValue.IndexOf("100-continue", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                var continueBytes = Encoding.ASCII.GetBytes("HTTP/1.1 100 Continue\r\n\r\n");
                await stream.WriteAsync(continueBytes, 0, continueBytes.Length).ConfigureAwait(false);
            }

            if (headers.TryGetValue("Content-Length", out var clStr) &&
                int.TryParse(clStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int contentLength) &&
                contentLength > 0)
            {
                var discard = new byte[Math.Min(contentLength, 8192)];
                int remaining = contentLength;
                while (remaining > 0)
                {
                    int n = await stream.ReadAsync(discard, 0, Math.Min(discard.Length, remaining)).ConfigureAwait(false);
                    if (n == 0)
                    {
                        break;
                    }
                    remaining -= n;
                }
            }

            return new CapturedLoopbackRequest
            {
                Method = method,
                PathAndQuery = pathAndQuery,
                Headers = headers,
            };
        }

        private static async Task WriteResponseAsync(NetworkStream stream, LoopbackHttpResponse response)
        {
            var sb = new StringBuilder();
            sb.Append($"HTTP/1.1 {response.StatusCode} {response.ReasonPhrase}\r\n");
            foreach (var h in response.Headers)
            {
                sb.Append($"{h.Key}: {h.Value}\r\n");
            }
            sb.Append($"Content-Length: {response.Body.Length}\r\n");
            sb.Append("Connection: close\r\n\r\n");

            var headerBytes = Encoding.ASCII.GetBytes(sb.ToString());
            await stream.WriteAsync(headerBytes, 0, headerBytes.Length).ConfigureAwait(false);
            if (response.Body.Length > 0)
            {
                await stream.WriteAsync(response.Body, 0, response.Body.Length).ConfigureAwait(false);
            }
            await stream.FlushAsync().ConfigureAwait(false);
        }

        public void Dispose()
        {
            _cts.Cancel();
            try
            {
                _listener.Stop();
            }
            catch
            {
                // Ignore teardown errors.
            }
            foreach (var activeClient in _activeClients.Keys)
            {
                try
                {
                    activeClient.Close();
                }
                catch
                {
                    // Ignore teardown errors.
                }
            }
            try
            {
                Task.WhenAll(_clientTasks.Concat(new[] { _acceptLoop })).Wait(TimeSpan.FromSeconds(2));
            }
            catch
            {
                // Ignore teardown errors.
            }
            _cts.Dispose();
        }
    }
}
