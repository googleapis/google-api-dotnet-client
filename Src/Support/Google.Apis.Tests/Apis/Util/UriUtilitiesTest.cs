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
}
