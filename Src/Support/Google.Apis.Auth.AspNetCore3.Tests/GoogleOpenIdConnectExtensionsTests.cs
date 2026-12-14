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

using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net.Http;
using Xunit;

namespace Google.Apis.Auth.AspNetCore3.Tests;

public class GoogleOpenIdConnectExtensionsTests
{
    [Fact]
    public void CreateDefaultBackchannelHttpHandler_DisablesAllowAutoRedirect()
    {
        using var handler = GoogleOpenIdConnectExtensions.CreateDefaultBackchannelHttpHandler();

        Assert.NotNull(handler);
        if (handler.SupportsRedirectConfiguration)
        {
            Assert.False(handler.AllowAutoRedirect);
        }
    }

    [Fact]
    public void AddGoogleOpenIdConnect_DefaultBackchannel_DisablesAutoRedirectsAndIsolatesOtherSchemes()
    {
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

        Assert.Null(monitor.Get("other").BackchannelHttpHandler);

        var options = monitor.Get(GoogleOpenIdConnectDefaults.AuthenticationScheme);
        Assert.NotNull(options.Backchannel);
        var handler = Assert.IsType<HttpClientHandler>(options.BackchannelHttpHandler);
        if (handler.SupportsRedirectConfiguration)
        {
            Assert.False(handler.AllowAutoRedirect);
        }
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
}
