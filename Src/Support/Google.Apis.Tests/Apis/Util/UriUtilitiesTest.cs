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

using Google.Apis.Util;
using System;
using Xunit;

namespace Google.Apis.Tests.Apis.Util;

public class UriUtilitiesTest
{
    [Theory]
    [InlineData("http://example.com/path", true)]
    [InlineData("https://example.com/path", true)]
    [InlineData("HTTPS://EXAMPLE.COM/path", true)]
    [InlineData("ftp://example.com/file", false)]
    [InlineData("file:///tmp/test", false)]
    [InlineData("custom://host/path", false)]
    public void IsHttpOrHttpsScheme_AbsoluteUris(string uriString, bool expected)
    {
        Assert.Equal(expected, UriUtilities.IsHttpOrHttpsScheme(new Uri(uriString, UriKind.Absolute)));
    }

    [Fact]
    public void IsHttpOrHttpsScheme_NullAndRelative_ReturnsFalse()
    {
        Assert.False(UriUtilities.IsHttpOrHttpsScheme(null));
        Assert.False(UriUtilities.IsHttpOrHttpsScheme(new Uri("/relative/path", UriKind.Relative)));
    }

    [Theory]
    [InlineData("https://example.com/a", "https://example.com:443/b", true)]
    [InlineData("http://EXAMPLE.COM/a", "http://example.com:80/b", true)]
    [InlineData("https://[::1]:8443/a", "https://[::1]:8443/b", true)]
    [InlineData("https://münchen.example/a", "https://xn--mnchen-3ya.example/b", true)]
    [InlineData("https://example.com/a", "http://example.com/a", false)]
    [InlineData("https://example.com/a", "https://other.example/a", false)]
    [InlineData("https://example.com/a", "https://example.com:8443/a", false)]
    [InlineData("https://example.com/a", "https://example.com:0/a", false)]
    [InlineData("http://127.0.0.1:8080/a", "http://localhost:8080/a", false)]
    [InlineData("ftp://example.com/a", "ftp://example.com/b", false)]
    public void AreSameOrigin(string first, string second, bool expected)
    {
        Assert.Equal(expected, UriUtilities.AreSameOrigin(new Uri(first), new Uri(second)));
    }

    [Fact]
    public void AreSameOrigin_NullAndRelative_ReturnsFalse()
    {
        var valid = new Uri("https://example.com/a");
        var relative = new Uri("/a", UriKind.Relative);

        Assert.False(UriUtilities.AreSameOrigin(null, valid));
        Assert.False(UriUtilities.AreSameOrigin(valid, null));
        Assert.False(UriUtilities.AreSameOrigin(relative, valid));
        Assert.False(UriUtilities.AreSameOrigin(valid, relative));
    }

    [Theory]
    [InlineData("https://user:pass@example.com/path?tok=1#frag", "https://example.com")]
    [InlineData("https://user:pass@example.com:443/path?tok=1#frag", "https://example.com")]
    [InlineData("https://user:pass@example.com:8443/path?tok=1#frag", "https://example.com:8443")]
    [InlineData("http://[::1]:8080/upload?id=2", "http://[::1]:8080")]
    [InlineData("http://[::1]:80/upload", "http://[::1]")]
    [InlineData("http://[::1]/upload", "http://[::1]")]
    [InlineData("mailto:user@example.com", "mailto:example.com")]
    public void FormatOrigin_StripsUserInfoPathQueryFragmentAndPreservesIpv6(string uriString, string expected)
    {
        Assert.Equal(expected, UriUtilities.FormatOrigin(new Uri(uriString)));
    }

    [Fact]
    public void FormatOrigin_InvalidInputs_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => UriUtilities.FormatOrigin(null));
        Assert.Throws<ArgumentException>(() => UriUtilities.FormatOrigin(new Uri("/relative", UriKind.Relative)));
    }

    [Fact]
    public void RedactForLogging_Null_ReturnsNull()
    {
        Assert.Null(UriUtilities.RedactForLogging(null));
    }

    [Theory]
    [InlineData("https://test-host/", "https://test-host/")]
    [InlineData("https://example.com/storage/v1/b/bucket/o?alt=media&fields=name", "https://example.com/storage/v1/b/bucket/o?alt=media&fields=name")]
    [InlineData("https://example.com:8443/path/to/object", "https://example.com:8443/path/to/object")]
    [InlineData("http://[::1]:8080/upload?uploadType=resumable", "http://[::1]:8080/upload?uploadType=resumable")]
    public void RedactForLogging_NonSensitiveUri_PreservesComponents(string uriString, string expected)
    {
        Assert.Equal(expected, UriUtilities.RedactForLogging(new Uri(uriString)));
    }

    [Theory]
    [InlineData("https://user:secret@example.com/path?alt=json", "https://example.com/path?alt=json")]
    [InlineData("https://user:secret@example.com:8443/path", "https://example.com:8443/path")]
    public void RedactForLogging_AbsoluteUri_StripsUserInfo(string uriString, string expected)
    {
        Assert.Equal(expected, UriUtilities.RedactForLogging(new Uri(uriString)));
    }

    [Theory]
    [InlineData("https://example.com/callback#access_token=secret&state=xyz", "https://example.com/callback")]
    [InlineData("https://example.com/path?alt=json#fragment", "https://example.com/path?alt=json")]
    public void RedactForLogging_AbsoluteUri_StripsFragment(string uriString, string expected)
    {
        Assert.Equal(expected, UriUtilities.RedactForLogging(new Uri(uriString)));
    }

    [Theory]
    [InlineData("key")]
    [InlineData("api_key")]
    [InlineData("apikey")]
    [InlineData("access_token")]
    [InlineData("oauth_token")]
    [InlineData("upload_id")]
    [InlineData("UPLOAD_ID")]
    [InlineData("X-Goog-Signature")]
    [InlineData("x-goog-signature")]
    [InlineData("X-Goog-Credential")]
    [InlineData("Signature")]
    [InlineData("GoogleAccessId")]
    [InlineData("sig")]
    [InlineData("X-Amz-Signature")]
    [InlineData("X-Amz-Credential")]
    [InlineData("X-Amz-Security-Token")]
    [InlineData("code")]
    [InlineData("code_verifier")]
    [InlineData("code_challenge")]
    [InlineData("client_secret")]
    [InlineData("refresh_token")]
    [InlineData("id_token")]
    [InlineData("assertion")]
    [InlineData("subject_token")]
    [InlineData("actor_token")]
    [InlineData("token")]
    [InlineData("state")]
    [InlineData("nonce")]
    [InlineData("login_hint")]
    public void RedactForLogging_SensitiveQueryParameter_RedactsValue(string parameterName)
    {
        var uri = new Uri($"https://example.com/upload?uploadType=resumable&{parameterName}=super-secret==&name=obj");
        Assert.Equal(
            $"https://example.com/upload?uploadType=resumable&{parameterName}=[REDACTED]&name=obj",
            UriUtilities.RedactForLogging(uri));
    }

    [Theory]
    [InlineData("https://example.com/upload?upload%5Fid=secret-id&alt=json", UriKind.Absolute, "https://example.com/upload?upload_id=[REDACTED]&alt=json")]
    [InlineData("https://example.com/upload?%6bey=synthetic-api-key", UriKind.Absolute, "https://example.com/upload?key=[REDACTED]")]
    [InlineData("/upload?upload%5Fid=secret-id&alt=json", UriKind.Relative, "/upload?upload%5Fid=[REDACTED]&alt=json")]
    [InlineData("/upload?%6bey=synthetic-api-key", UriKind.Relative, "/upload?%6bey=[REDACTED]")]
    public void RedactForLogging_PercentEncodedSensitiveQueryParameter_RedactsValue(string uriString, UriKind uriKind, string expected)
    {
        Assert.Equal(expected, UriUtilities.RedactForLogging(new Uri(uriString, uriKind)));
    }

    [Theory]
    [InlineData("/upload/v1/b/bucket/o?uploadType=resumable&upload_id=secret123#frag", "/upload/v1/b/bucket/o?uploadType=resumable&upload_id=[REDACTED]")]
    [InlineData("/simple/path", "/simple/path")]
    [InlineData("/path?", "/path")]
    [InlineData("?key=secret&alt=json#frag", "?key=[REDACTED]&alt=json")]
    public void RedactForLogging_RelativeUri_RedactsSensitiveData(string uriString, string expected)
    {
        Assert.Equal(expected, UriUtilities.RedactForLogging(new Uri(uriString, UriKind.Relative)));
    }

    [Theory]
    [InlineData("https://storage.googleapis.com/upload?uploadType=resumable&upload_id=synthetic-upload-id", "https://storage.googleapis.com/upload?uploadType=resumable&upload_id=[REDACTED]")]
    [InlineData("https://referrer/", "https://referrer/")]
    [InlineData("/upload?upload_id=secret", "/upload?upload_id=[REDACTED]")]
    public void RedactUriString_ValidUri_RedactsSensitiveData(string input, string expected)
    {
        Assert.Equal(expected, UriUtilities.RedactUriString(input));
    }

    [Theory]
    [InlineData("http://[invalid-host/path?key=secret#frag", "http://[invalid-host/path?key=[REDACTED]")]
    [InlineData("http://[invalid-host/path?key=secret&invalid%XX=value&trailing%=v", "http://[invalid-host/path?key=[REDACTED]&invalid%XX=value&trailing%=v")]
    [InlineData("http://exa mple.com:notaport/?token=abc&alt=json", "http://exa mple.com:notaport/?token=[REDACTED]&alt=json")]
    [InlineData("not a uri at all", "not a uri at all")]
    public void RedactUriString_MalformedUri_RedactsQueryAndFragment(string input, string expected)
    {
        Assert.Equal(expected, UriUtilities.RedactUriString(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void RedactUriString_NullOrEmpty_ReturnsInput(string input)
    {
        Assert.Equal(input, UriUtilities.RedactUriString(input));
    }
}
