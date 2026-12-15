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
using System.Collections.Generic;

namespace Google.Apis.Util;

/// <summary>
/// URI and origin comparison helpers.
/// </summary>
public static class UriUtilities
{
    internal const string RedactedPlaceholder = "[REDACTED]";

    private static readonly char[] s_fragmentSeparator = { '#' };
    private static readonly char[] s_querySeparator = { '?' };

    private static readonly HashSet<string> s_sensitiveQueryParameters =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Credentials and API/session capabilities
            "key",
            "api_key",
            "apikey",
            "access_token",
            "oauth_token",
            "upload_id",
            // Signed URL parameters
            "X-Goog-Signature",
            "X-Goog-Credential",
            "Signature",
            "GoogleAccessId",
            "sig",
            "X-Amz-Signature",
            "X-Amz-Credential",
            "X-Amz-Security-Token",
            // OAuth / OIDC / STS flow parameters
            "code",
            "code_verifier",
            "code_challenge",
            "client_secret",
            "refresh_token",
            "id_token",
            "assertion",
            "subject_token",
            "actor_token",
            "token",
            "state",
            "nonce",
            "login_hint",
        };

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

        return uri.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped);
    }

    /// <summary>
    /// Formats a URI for logging by omitting user information and fragments and redacting values of
    /// sensitive query parameters.
    /// </summary>
    /// <param name="uri">The URI to redact. May be <c>null</c> or relative.</param>
    /// <returns>The redacted URI string, or <c>null</c> if <paramref name="uri"/> is <c>null</c>.</returns>
    public static string RedactForLogging(Uri uri)
    {
        if (uri == null)
        {
            return null;
        }

        if (!uri.IsAbsoluteUri)
        {
            return RedactRelativeUriString(uri.OriginalString);
        }

        string baseUri = uri.GetComponents(UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.UriEscaped);
        string query = uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped);
        return string.IsNullOrEmpty(query) ? baseUri : baseUri + "?" + RedactQueryString(query);
    }

    /// <summary>
    /// Formats a raw URI string (such as a <c>Location</c> or <c>Referer</c> header value) for logging,
    /// falling back to best-effort query and fragment redaction if the string cannot be parsed as a <see cref="Uri"/>.
    /// </summary>
    internal static string RedactUriString(string uriString)
    {
        if (string.IsNullOrEmpty(uriString))
        {
            return uriString;
        }

        return Uri.TryCreate(uriString.Trim(), UriKind.RelativeOrAbsolute, out Uri parsed)
            ? RedactForLogging(parsed)
            : RedactRelativeUriString(uriString);
    }

    private static string RedactRelativeUriString(string original)
    {
        string withoutFragment = original.Split(s_fragmentSeparator, 2)[0];
        string[] parts = withoutFragment.Split(s_querySeparator, 2);
        return parts.Length == 1 || parts[1].Length == 0
            ? parts[0]
            : parts[0] + "?" + RedactQueryString(parts[1]);
    }

    private static string RedactQueryString(string query)
    {
        string[] segments = query.Split('&');
        for (int i = 0; i < segments.Length; i++)
        {
            string segment = segments[i];
            int equalsIndex = segment.IndexOf('=');
            if (equalsIndex < 0)
            {
                continue;
            }

            string rawName = segment.Substring(0, equalsIndex);
            if (IsSensitiveQueryParameter(rawName))
            {
                segments[i] = rawName + "=" + RedactedPlaceholder;
            }
        }
        return string.Join("&", segments);
    }

    private static bool IsSensitiveQueryParameter(string rawName) =>
        s_sensitiveQueryParameters.Contains(Uri.UnescapeDataString(rawName));
}
