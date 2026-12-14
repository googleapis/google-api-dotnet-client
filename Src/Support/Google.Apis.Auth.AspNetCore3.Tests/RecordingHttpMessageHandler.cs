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

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Auth.AspNetCore3.Tests;

internal sealed class CapturedHttpRequest
{
    public HttpMethod Method { get; set; }
    public Uri RequestUri { get; set; }
    public Dictionary<string, string> Headers { get; set; }
    public string Content { get; set; }
}

internal sealed class RecordingHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<CapturedHttpRequest, HttpResponseMessage> _handler;
    private readonly ConcurrentQueue<CapturedHttpRequest> _requests = new ConcurrentQueue<CapturedHttpRequest>();

    public IReadOnlyList<CapturedHttpRequest> Requests => _requests.ToArray();

    public RecordingHttpMessageHandler(Func<CapturedHttpRequest, HttpResponseMessage> handler) =>
        _handler = handler ?? throw new ArgumentNullException(nameof(handler));

    public static HttpResponseMessage CreateRedirect(int statusCode, string location, string body = null)
    {
        var response = CreateResponse((HttpStatusCode)statusCode, body, "text/html");
        response.Headers.Location = new Uri(location, UriKind.RelativeOrAbsolute);
        return response;
    }

    public static HttpResponseMessage CreateOkJson(string json) =>
        CreateResponse(HttpStatusCode.OK, json, "application/json");

    private static HttpResponseMessage CreateResponse(HttpStatusCode statusCode, string body, string mediaType) =>
        new HttpResponseMessage(statusCode)
        {
            Content = body == null ? null : new StringContent(body, Encoding.UTF8, mediaType)
        };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var h in request.Headers)
        {
            headers[h.Key] = string.Join(", ", h.Value);
        }
        if (request.Content != null)
        {
            foreach (var h in request.Content.Headers)
            {
                headers[h.Key] = string.Join(", ", h.Value);
            }
        }
        var captured = new CapturedHttpRequest
        {
            Method = request.Method,
            RequestUri = request.RequestUri,
            Headers = headers,
            Content = request.Content == null ? null : await request.Content.ReadAsStringAsync().ConfigureAwait(false)
        };
        _requests.Enqueue(captured);
        var response = _handler(captured);
        response.RequestMessage ??= request;
        return response;
    }
}
