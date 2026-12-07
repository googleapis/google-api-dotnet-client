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
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Auth.AspNetCore3.Tests;

public class GoogleOpenIdConnectHandlerTests
{
    /// <summary>
    /// A scope that only the authorization response (the callback that arrives through the browser) carries.
    /// The token endpoint never grants it, so it must never be stored.
    /// </summary>
    private const string CallbackOnlyScope = "https://www.googleapis.com/auth/callback.only";

    private const string ScopeKey = "scope";

    /// <summary>
    /// Creates the context that ASP.NET Core passes to the token response event.
    /// </summary>
    /// <param name="storedScope">Scopes already stored for the user; null for none.</param>
    /// <param name="tokenEndpointResponse">The token endpoint response; may be null.</param>
    private static TokenResponseReceivedContext CreateContext(string storedScope, OpenIdConnectMessage tokenEndpointResponse)
    {
        var properties = new AuthenticationProperties();
        if (storedScope != null)
        {
            properties.Items[ScopeKey] = storedScope;
        }
        var scheme = new AuthenticationScheme(
            GoogleOpenIdConnectDefaults.AuthenticationScheme, GoogleOpenIdConnectDefaults.DisplayName, typeof(GoogleOpenIdConnectHandler));
        return new TokenResponseReceivedContext(
            new DefaultHttpContext(), scheme, new OpenIdConnectOptions(), new ClaimsPrincipal(), properties)
        {
            // The authorization response always carries a scope that the token endpoint did not grant.
            ProtocolMessage = new OpenIdConnectMessage { Scope = $"openid {CallbackOnlyScope}" },
            TokenEndpointResponse = tokenEndpointResponse,
        };
    }

    private static Task NoUserHandler(TokenResponseReceivedContext ctx) => Task.CompletedTask;

    [Theory]
    // Stores token endpoint scopes and ignores CallbackOnlyScope in ProtocolMessage.Scope.
    [InlineData(null, "openid email profile", "openid email profile")]
    // Merges token endpoint scopes with already stored scopes without duplicates.
    [InlineData("openid email", "email profile", "openid email profile")]
    // Empty token endpoint scope does not fall back to ProtocolMessage.Scope.
    [InlineData("openid email", "", "openid email")]
    public async Task OnTokenResponseReceivedHandler_StoresTokenEndpointScopes(
        string storedScope, string tokenEndpointScope, string expectedScope)
    {
        var ctx = CreateContext(storedScope, new OpenIdConnectMessage { Scope = tokenEndpointScope });

        await GoogleOpenIdConnectHandler.OnTokenResponseReceivedHandler(ctx, NoUserHandler);

        Assert.Equal(expectedScope, ctx.Properties.Items[ScopeKey]);
    }

    [Fact]
    public async Task OnTokenResponseReceivedHandler_NoTokenEndpointResponse_KeepsStoredScopes()
    {
        var ctx = CreateContext("openid email", tokenEndpointResponse: null);

        await GoogleOpenIdConnectHandler.OnTokenResponseReceivedHandler(ctx, NoUserHandler);

        Assert.Equal("openid email", ctx.Properties.Items[ScopeKey]);
    }
}
