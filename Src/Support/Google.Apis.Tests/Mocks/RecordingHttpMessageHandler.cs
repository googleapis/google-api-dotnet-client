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

using Google.Apis.Core.Util;
using Google.Apis.Http;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Tests.Mocks;

/// <summary>Snapshot of an HTTP request captured by <see cref="RecordingHttpMessageHandler"/>.</summary>
public sealed class CapturedHttpRequest
{
    public HttpMethod Method { get; set; }
    public Uri RequestUri { get; set; }
    public Dictionary<string, string> Headers { get; set; }
    public bool HasContent { get; set; }
    public string Content { get; set; }
    public bool? HasCrossedOriginOption { get; set; }
}

/// <summary>In-memory <see cref="HttpMessageHandler"/> that snapshots outgoing requests before returning responses.</summary>
public sealed class RecordingHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<CapturedHttpRequest, Task<HttpResponseMessage>> _handler;
    private readonly ConcurrentQueue<CapturedHttpRequest> _requests = new ConcurrentQueue<CapturedHttpRequest>();

    public IReadOnlyList<CapturedHttpRequest> Requests => _requests.ToArray();

    public RecordingHttpMessageHandler(Func<CapturedHttpRequest, HttpResponseMessage> handler)
        : this(req => Task.FromResult(handler(req)))
    {
    }

    public RecordingHttpMessageHandler(Func<CapturedHttpRequest, Task<HttpResponseMessage>> asyncHandler) =>
        _handler = asyncHandler ?? throw new ArgumentNullException(nameof(asyncHandler));

    public static HttpResponseMessage CreateRedirect(int statusCode, string location, string body = null) =>
        CreateRedirect((HttpStatusCode)statusCode, location, body);

    public static HttpResponseMessage CreateRedirect(HttpStatusCode statusCode, string location, string body = null)
    {
        var response = CreateResponse(statusCode, body, "text/html");
        if (location != null)
        {
            response.Headers.Location = new Uri(location, UriKind.RelativeOrAbsolute);
        }
        return response;
    }

    public static HttpResponseMessage CreateOkJson(string json = "{}") =>
        CreateResponse(HttpStatusCode.OK, json, "application/json");

    public static HttpResponseMessage CreateResponse(HttpStatusCode statusCode, string body = null, string contentType = "text/plain") =>
        new HttpResponseMessage(statusCode)
        {
            Content = body == null ? null : new StringContent(body, Encoding.UTF8, contentType),
        };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        CopyHeaders(request.Headers, headers);
        if (request.Content != null)
        {
            CopyHeaders(request.Content.Headers, headers);
        }

        string body = request.Content == null ? null : await request.Content.ReadAsStringAsync().ConfigureAwait(false);
        bool? hasCrossedOrigin = request.TryGetOption(ConfigurableMessageHandler.HasCrossedOriginKey, out bool crossed)
            ? crossed
            : (bool?)null;

        var captured = new CapturedHttpRequest
        {
            Method = request.Method,
            RequestUri = request.RequestUri,
            Headers = headers,
            HasContent = request.Content != null,
            Content = body,
            HasCrossedOriginOption = hasCrossedOrigin,
        };
        _requests.Enqueue(captured);

        var response = await _handler(captured).ConfigureAwait(false);
        response.RequestMessage ??= request;
        return response;
    }

    private static void CopyHeaders(IEnumerable<KeyValuePair<string, IEnumerable<string>>> source, Dictionary<string, string> destination)
    {
        foreach (var header in source)
        {
            var joined = string.Join(", ", header.Value);
            destination[header.Key] = destination.TryGetValue(header.Key, out var existing) ? $"{existing}, {joined}" : joined;
        }
    }
}
