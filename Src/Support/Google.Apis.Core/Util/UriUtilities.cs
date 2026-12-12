/*
Copyright 2026 Google Inc

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using System;

namespace Google.Apis.Util;

/// <summary>
/// URI and origin comparison helpers.
/// </summary>
public static class UriUtilities
{
    /// <summary>
    /// Returns <c>true</c> if <paramref name="uri"/> is an absolute HTTP or HTTPS URI.
    /// </summary>
    /// <param name="uri">The URI to inspect. May be <c>null</c>.</param>
    /// <returns><c>true</c> if <paramref name="uri"/> is an absolute <c>http</c> or <c>https</c> URI; otherwise <c>false</c>.</returns>
    public static bool IsHttpOrHttpsScheme(Uri uri) =>
        uri != null &&
        uri.IsAbsoluteUri &&
        (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
         string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Returns <c>true</c> if <paramref name="first"/> and <paramref name="second"/> share the same
    /// HTTP/HTTPS scheme, canonical IDN host, and valid port.
    /// </summary>
    /// <param name="first">The first URI to compare. May be <c>null</c>.</param>
    /// <param name="second">The second URI to compare. May be <c>null</c>.</param>
    /// <returns><c>true</c> if both URIs are absolute HTTP/HTTPS URIs with the same scheme, IDN host, and positive port; otherwise <c>false</c>.</returns>
    public static bool AreSameOrigin(Uri first, Uri second) =>
        IsHttpOrHttpsScheme(first) &&
        IsHttpOrHttpsScheme(second) &&
        first.Port > 0 &&
        second.Port > 0 &&
        first.Port == second.Port &&
        string.Equals(first.Scheme, second.Scheme, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(first.IdnHost, second.IdnHost, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Formats an absolute URI as <c>scheme://host[:port]</c>, preserving IPv6 brackets and omitting
    /// user information, path, query, and fragment.
    /// </summary>
    /// <param name="uri">The absolute URI to format. Must not be <c>null</c>.</param>
    /// <returns>The formatted origin string without user information, path, query, or fragment.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="uri"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="uri"/> is not an absolute URI.</exception>
    public static string FormatOrigin(Uri uri)
    {
        uri.ThrowIfNull(nameof(uri));
        if (!uri.IsAbsoluteUri)
        {
            throw new ArgumentException("URI must be absolute.", nameof(uri));
        }

        // Uri.Host preserves IPv6 brackets (e.g. "[::1]"), unlike IdnHost/DnsSafeHost.
        return uri.IsDefaultPort || uri.Port < 0
            ? $"{uri.Scheme}://{uri.Host}"
            : $"{uri.Scheme}://{uri.Host}:{uri.Port}";
    }
}
