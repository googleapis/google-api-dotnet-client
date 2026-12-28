// Copyright 2026 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     https://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

// Generated code. DO NOT EDIT!

namespace Google.Apis.DeveloperConnect.v1
{
    /// <summary>The DeveloperConnect Service.</summary>
    public class DeveloperConnectService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public DeveloperConnectService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public DeveloperConnectService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://developerconnect.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://developerconnect.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "developerconnect";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Developer Connect API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";

            /// <summary>
            /// See your Google Cloud Developer Connect data and the email address of your Google Account
            /// </summary>
            public static string DeveloperconnectReadOnly = "https://www.googleapis.com/auth/developerconnect.read-only";

            /// <summary>
            /// See, edit, configure, and delete your Google Cloud Developer Connect data and see the email address for
            /// your Google Account
            /// </summary>
            public static string DeveloperconnectReadWrite = "https://www.googleapis.com/auth/developerconnect.read-write";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Developer Connect API.</summary>
        public static class ScopeConstants
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public const string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";

            /// <summary>
            /// See your Google Cloud Developer Connect data and the email address of your Google Account
            /// </summary>
            public const string DeveloperconnectReadOnly = "https://www.googleapis.com/auth/developerconnect.read-only";

            /// <summary>
            /// See, edit, configure, and delete your Google Cloud Developer Connect data and see the email address for
            /// your Google Account
            /// </summary>
            public const string DeveloperconnectReadWrite = "https://www.googleapis.com/auth/developerconnect.read-write";
        }

        /// <summary>Gets the Projects resource.</summary>
        public virtual ProjectsResource Projects { get; }
    }

    /// <summary>A base abstract class for DeveloperConnect requests.</summary>
    public abstract class DeveloperConnectBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new DeveloperConnectBaseServiceRequest instance.</summary>
        protected DeveloperConnectBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
        {
        }

        /// <summary>V1 error format.</summary>
        [Google.Apis.Util.RequestParameterAttribute("$.xgafv", Google.Apis.Util.RequestParameterType.Query)]
        public virtual System.Nullable<XgafvEnum> Xgafv { get; set; }

        /// <summary>V1 error format.</summary>
        public enum XgafvEnum
        {
            /// <summary>v1 error format</summary>
            [Google.Apis.Util.StringValueAttribute("1")]
            Value1 = 0,

            /// <summary>v2 error format</summary>
            [Google.Apis.Util.StringValueAttribute("2")]
            Value2 = 1,
        }

        /// <summary>OAuth access token.</summary>
        [Google.Apis.Util.RequestParameterAttribute("access_token", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string AccessToken { get; set; }

        /// <summary>Data format for response.</summary>
        [Google.Apis.Util.RequestParameterAttribute("alt", Google.Apis.Util.RequestParameterType.Query)]
        public virtual System.Nullable<AltEnum> Alt { get; set; }

        /// <summary>Data format for response.</summary>
        public enum AltEnum
        {
            /// <summary>Responses with Content-Type of application/json</summary>
            [Google.Apis.Util.StringValueAttribute("json")]
            Json = 0,

            /// <summary>Media download with context-dependent Content-Type</summary>
            [Google.Apis.Util.StringValueAttribute("media")]
            Media = 1,

            /// <summary>Responses with Content-Type of application/x-protobuf</summary>
            [Google.Apis.Util.StringValueAttribute("proto")]
            Proto = 2,
        }

        /// <summary>JSONP</summary>
        [Google.Apis.Util.RequestParameterAttribute("callback", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string Callback { get; set; }

        /// <summary>Selector specifying which fields to include in a partial response.</summary>
        [Google.Apis.Util.RequestParameterAttribute("fields", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string Fields { get; set; }

        /// <summary>
        /// API key. Your API key identifies your project and provides you with API access, quota, and reports. Required
        /// unless you provide an OAuth 2.0 token.
        /// </summary>
        [Google.Apis.Util.RequestParameterAttribute("key", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string Key { get; set; }

        /// <summary>OAuth 2.0 token for the current user.</summary>
        [Google.Apis.Util.RequestParameterAttribute("oauth_token", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string OauthToken { get; set; }

        /// <summary>Returns response with indentations and line breaks.</summary>
        [Google.Apis.Util.RequestParameterAttribute("prettyPrint", Google.Apis.Util.RequestParameterType.Query)]
        public virtual System.Nullable<bool> PrettyPrint { get; set; }

        /// <summary>
        /// Available to use for quota purposes for server-side applications. Can be any arbitrary string assigned to a
        /// user, but should not exceed 40 characters.
        /// </summary>
        [Google.Apis.Util.RequestParameterAttribute("quotaUser", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string QuotaUser { get; set; }

        /// <summary>Legacy upload protocol for media (e.g. "media", "multipart").</summary>
        [Google.Apis.Util.RequestParameterAttribute("uploadType", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string UploadType { get; set; }

        /// <summary>Upload protocol for media (e.g. "raw", "multipart").</summary>
        [Google.Apis.Util.RequestParameterAttribute("upload_protocol", Google.Apis.Util.RequestParameterType.Query)]
        public virtual string UploadProtocol { get; set; }

        /// <summary>Initializes DeveloperConnect parameter list.</summary>
        protected override void InitParameters()
        {
            base.InitParameters();
            RequestParameters.Add("$.xgafv", new Google.Apis.Discovery.Parameter
            {
                Name = "$.xgafv",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("access_token", new Google.Apis.Discovery.Parameter
            {
                Name = "access_token",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("alt", new Google.Apis.Discovery.Parameter
            {
                Name = "alt",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = "json",
                Pattern = null,
            });
            RequestParameters.Add("callback", new Google.Apis.Discovery.Parameter
            {
                Name = "callback",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("fields", new Google.Apis.Discovery.Parameter
            {
                Name = "fields",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("key", new Google.Apis.Discovery.Parameter
            {
                Name = "key",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("oauth_token", new Google.Apis.Discovery.Parameter
            {
                Name = "oauth_token",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("prettyPrint", new Google.Apis.Discovery.Parameter
            {
                Name = "prettyPrint",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = "true",
                Pattern = null,
            });
            RequestParameters.Add("quotaUser", new Google.Apis.Discovery.Parameter
            {
                Name = "quotaUser",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("uploadType", new Google.Apis.Discovery.Parameter
            {
                Name = "uploadType",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
            RequestParameters.Add("upload_protocol", new Google.Apis.Discovery.Parameter
            {
                Name = "upload_protocol",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null,
            });
        }
    }

    /// <summary>The "projects" collection of methods.</summary>
    public class ProjectsResource
    {
        private const string Resource = "projects";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public ProjectsResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
            Locations = new LocationsResource(service);
        }

        /// <summary>Gets the Locations resource.</summary>
        public virtual LocationsResource Locations { get; }

        /// <summary>The "locations" collection of methods.</summary>
        public class LocationsResource
        {
            private const string Resource = "locations";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public LocationsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                AccountConnectors = new AccountConnectorsResource(service);
                Connections = new ConnectionsResource(service);
                InsightsConfigs = new InsightsConfigsResource(service);
                Operations = new OperationsResource(service);
            }

            /// <summary>Gets the AccountConnectors resource.</summary>
            public virtual AccountConnectorsResource AccountConnectors { get; }

            /// <summary>The "accountConnectors" collection of methods.</summary>
            public class AccountConnectorsResource
            {
                private const string Resource = "accountConnectors";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public AccountConnectorsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    Users = new UsersResource(service);
                }

                /// <summary>Gets the Users resource.</summary>
                public virtual UsersResource Users { get; }

                /// <summary>The "users" collection of methods.</summary>
                public class UsersResource
                {
                    private const string Resource = "users";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public UsersResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Deletes a single User.</summary>
                    /// <param name="name">Required. Name of the resource</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single User.</summary>
                    public class DeleteRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. Name of the resource</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. This checksum is computed by the server based on the value of other fields, and
                        /// may be sent on update and delete requests to ensure the client has an up-to-date value
                        /// before proceeding.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Etag { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server will know to ignore the request if it has already
                        /// been completed. The server will guarantee that for at least 60 minutes after the first
                        /// request. For example, consider a situation where you make an initial request and the request
                        /// times out. If you make the request again with the same request ID, the server can check if
                        /// original operation with the same request ID was received, and if so, will ignore the second
                        /// request. This prevents clients from accidentally creating duplicate commitments. The request
                        /// ID must be a valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}";

                        /// <summary>Initializes Delete parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+/users/[^/]+$",
                            });
                            RequestParameters.Add("etag", new Google.Apis.Discovery.Parameter
                            {
                                Name = "etag",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "requestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                            {
                                Name = "validateOnly",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Delete the User based on the user credentials.</summary>
                    /// <param name="name">Required. Name of the AccountConnector resource</param>
                    public virtual DeleteSelfRequest DeleteSelf(string name)
                    {
                        return new DeleteSelfRequest(this.service, name);
                    }

                    /// <summary>Delete the User based on the user credentials.</summary>
                    public class DeleteSelfRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new DeleteSelf request.</summary>
                        public DeleteSelfRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. Name of the AccountConnector resource</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "deleteSelf";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}/users:deleteSelf";

                        /// <summary>Initializes DeleteSelf parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches OAuth access token based on end user credentials.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="accountConnector">
                    /// Required. The resource name of the AccountConnector in the format
                    /// `projects/*/locations/*/accountConnectors/*`.
                    /// </param>
                    public virtual FetchAccessTokenRequest FetchAccessToken(Google.Apis.DeveloperConnect.v1.Data.FetchAccessTokenRequest body, string accountConnector)
                    {
                        return new FetchAccessTokenRequest(this.service, body, accountConnector);
                    }

                    /// <summary>Fetches OAuth access token based on end user credentials.</summary>
                    public class FetchAccessTokenRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchAccessTokenResponse>
                    {
                        /// <summary>Constructs a new FetchAccessToken request.</summary>
                        public FetchAccessTokenRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.FetchAccessTokenRequest body, string accountConnector) : base(service)
                        {
                            AccountConnector = accountConnector;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the AccountConnector in the format
                        /// `projects/*/locations/*/accountConnectors/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("accountConnector", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string AccountConnector { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.FetchAccessTokenRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchAccessToken";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+accountConnector}/users:fetchAccessToken";

                        /// <summary>Initializes FetchAccessToken parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("accountConnector", new Google.Apis.Discovery.Parameter
                            {
                                Name = "accountConnector",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetch the User based on the user credentials.</summary>
                    /// <param name="name">Required. Name of the AccountConnector resource</param>
                    public virtual FetchSelfRequest FetchSelf(string name)
                    {
                        return new FetchSelfRequest(this.service, name);
                    }

                    /// <summary>Fetch the User based on the user credentials.</summary>
                    public class FetchSelfRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.User>
                    {
                        /// <summary>Constructs a new FetchSelf request.</summary>
                        public FetchSelfRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. Name of the AccountConnector resource</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchSelf";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}/users:fetchSelf";

                        /// <summary>Initializes FetchSelf parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Finishes OAuth flow for an account connector.</summary>
                    /// <param name="accountConnector">
                    /// Required. The resource name of the AccountConnector in the format
                    /// `projects/*/locations/*/accountConnectors/*`.
                    /// </param>
                    public virtual FinishOAuthFlowRequest FinishOAuthFlow(string accountConnector)
                    {
                        return new FinishOAuthFlowRequest(this.service, accountConnector);
                    }

                    /// <summary>Finishes OAuth flow for an account connector.</summary>
                    public class FinishOAuthFlowRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FinishOAuthResponse>
                    {
                        /// <summary>Constructs a new FinishOAuthFlow request.</summary>
                        public FinishOAuthFlowRequest(Google.Apis.Services.IClientService service, string accountConnector) : base(service)
                        {
                            AccountConnector = accountConnector;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the AccountConnector in the format
                        /// `projects/*/locations/*/accountConnectors/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("accountConnector", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string AccountConnector { get; private set; }

                        /// <summary>Required. The scopes returned by Google OAuth flow.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("googleOauthParams.scopes", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual Google.Apis.Util.Repeatable<string> GoogleOauthParamsScopes { get; set; }

                        /// <summary>
                        /// Required. The ticket to be used for post processing the callback from Google OAuth flow.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("googleOauthParams.ticket", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string GoogleOauthParamsTicket { get; set; }

                        /// <summary>Optional. The version info returned by Google OAuth flow.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("googleOauthParams.versionInfo", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string GoogleOauthParamsVersionInfo { get; set; }

                        /// <summary>Required. The code to be used for getting the token from SCM provider.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("oauthParams.code", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OauthParamsCode { get; set; }

                        /// <summary>
                        /// Required. The ticket to be used for post processing the callback from SCM provider.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("oauthParams.ticket", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OauthParamsTicket { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "finishOAuthFlow";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+accountConnector}/users:finishOAuthFlow";

                        /// <summary>Initializes FinishOAuthFlow parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("accountConnector", new Google.Apis.Discovery.Parameter
                            {
                                Name = "accountConnector",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                            });
                            RequestParameters.Add("googleOauthParams.scopes", new Google.Apis.Discovery.Parameter
                            {
                                Name = "googleOauthParams.scopes",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("googleOauthParams.ticket", new Google.Apis.Discovery.Parameter
                            {
                                Name = "googleOauthParams.ticket",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("googleOauthParams.versionInfo", new Google.Apis.Discovery.Parameter
                            {
                                Name = "googleOauthParams.versionInfo",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("oauthParams.code", new Google.Apis.Discovery.Parameter
                            {
                                Name = "oauthParams.code",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("oauthParams.ticket", new Google.Apis.Discovery.Parameter
                            {
                                Name = "oauthParams.ticket",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Lists Users in a given project, location, and account_connector.</summary>
                    /// <param name="parent">Required. Parent value for ListUsersRequest</param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists Users in a given project, location, and account_connector.</summary>
                    public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListUsersResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>Required. Parent value for ListUsersRequest</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Filtering results.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>Optional. Hint for how to order the results.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                        /// server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>Optional. A token identifying a page of results the server should return.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/users";

                        /// <summary>Initializes List parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                            });
                            RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                            {
                                Name = "filter",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                            {
                                Name = "orderBy",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageSize",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageToken",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Starts OAuth flow for an account connector.</summary>
                    /// <param name="accountConnector">
                    /// Required. The resource name of the AccountConnector in the format
                    /// `projects/*/locations/*/accountConnectors/*`.
                    /// </param>
                    public virtual StartOAuthFlowRequest StartOAuthFlow(string accountConnector)
                    {
                        return new StartOAuthFlowRequest(this.service, accountConnector);
                    }

                    /// <summary>Starts OAuth flow for an account connector.</summary>
                    public class StartOAuthFlowRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.StartOAuthResponse>
                    {
                        /// <summary>Constructs a new StartOAuthFlow request.</summary>
                        public StartOAuthFlowRequest(Google.Apis.Services.IClientService service, string accountConnector) : base(service)
                        {
                            AccountConnector = accountConnector;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the AccountConnector in the format
                        /// `projects/*/locations/*/accountConnectors/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("accountConnector", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string AccountConnector { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "startOAuthFlow";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+accountConnector}/users:startOAuthFlow";

                        /// <summary>Initializes StartOAuthFlow parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("accountConnector", new Google.Apis.Discovery.Parameter
                            {
                                Name = "accountConnector",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                            });
                        }
                    }
                }

                /// <summary>Creates a new AccountConnector in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. Location resource name as the account_connector’s parent.</param>
                public virtual CreateRequest Create(Google.Apis.DeveloperConnect.v1.Data.AccountConnector body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new AccountConnector in a given project and location.</summary>
                public class CreateRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.AccountConnector body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. Location resource name as the account_connector’s parent.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Required. The ID to use for the AccountConnector, which will become the final component of the
                    /// AccountConnector's resource name. Its format should adhere to
                    /// https://google.aip.dev/122#resource-id-segments Names must be unique per-project per-location.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("accountConnectorId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string AccountConnectorId { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes since the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.AccountConnector Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/accountConnectors";

                    /// <summary>Initializes Create parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("accountConnectorId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "accountConnectorId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a single AccountConnector.</summary>
                /// <param name="name">Required. Name of the resource</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single AccountConnector.</summary>
                public class DeleteRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Name of the resource</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The current etag of the AccountConnectorn. If an etag is provided and does not match
                    /// the current etag of the AccountConnector, deletion will be blocked and an ABORTED error will be
                    /// returned.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Etag { get; set; }

                    /// <summary>
                    /// Optional. If set to true, any Users from this AccountConnector will also be deleted. (Otherwise,
                    /// the request will only work if the AccountConnector has no Users.)
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes after the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Delete parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                        });
                        RequestParameters.Add("etag", new Google.Apis.Discovery.Parameter
                        {
                            Name = "etag",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("force", new Google.Apis.Discovery.Parameter
                        {
                            Name = "force",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// FetchUserRepositories returns a list of UserRepos that are available for an account connector
                /// resource.
                /// </summary>
                /// <param name="accountConnector">
                /// Required. The name of the Account Connector resource in the format:
                /// `projects/*/locations/*/accountConnectors/*`.
                /// </param>
                public virtual FetchUserRepositoriesRequest FetchUserRepositories(string accountConnector)
                {
                    return new FetchUserRepositoriesRequest(this.service, accountConnector);
                }

                /// <summary>
                /// FetchUserRepositories returns a list of UserRepos that are available for an account connector
                /// resource.
                /// </summary>
                public class FetchUserRepositoriesRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchUserRepositoriesResponse>
                {
                    /// <summary>Constructs a new FetchUserRepositories request.</summary>
                    public FetchUserRepositoriesRequest(Google.Apis.Services.IClientService service, string accountConnector) : base(service)
                    {
                        AccountConnector = accountConnector;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the Account Connector resource in the format:
                    /// `projects/*/locations/*/accountConnectors/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("accountConnector", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string AccountConnector { get; private set; }

                    /// <summary>Optional. Number of results to return in the list. Defaults to 20.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. Page start.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// Optional. The name of the repository. When specified, only the UserRepository with this name
                    /// will be returned if the repository is accessible under this Account Connector for the calling
                    /// user.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("repository", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Repository { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "fetchUserRepositories";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+accountConnector}:fetchUserRepositories";

                    /// <summary>Initializes FetchUserRepositories parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("accountConnector", new Google.Apis.Discovery.Parameter
                        {
                            Name = "accountConnector",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                        });
                        RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageSize",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageToken",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("repository", new Google.Apis.Discovery.Parameter
                        {
                            Name = "repository",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets details of a single AccountConnector.</summary>
                /// <param name="name">Required. Name of the resource</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets details of a single AccountConnector.</summary>
                public class GetRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.AccountConnector>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Name of the resource</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Get parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists AccountConnectors in a given project and location.</summary>
                /// <param name="parent">Required. Parent value for ListAccountConnectorsRequest</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists AccountConnectors in a given project and location.</summary>
                public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListAccountConnectorsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. Parent value for ListAccountConnectorsRequest</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Filtering results.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Hint for how to order the results.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                    /// server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. A token identifying a page of results the server should return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/accountConnectors";

                    /// <summary>Initializes List parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                        {
                            Name = "filter",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                        {
                            Name = "orderBy",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageSize",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageToken",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Updates the parameters of a single AccountConnector.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Identifier. The resource name of the accountConnector, in the format
                /// `projects/{project}/locations/{location}/accountConnectors/{account_connector_id}`.
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.DeveloperConnect.v1.Data.AccountConnector body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates the parameters of a single AccountConnector.</summary>
                public class PatchRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.AccountConnector body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Identifier. The resource name of the accountConnector, in the format
                    /// `projects/{project}/locations/{location}/accountConnectors/{account_connector_id}`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, and the accountConnector is not found a new accountConnector will be
                    /// created. In this situation `update_mask` is ignored. The creation will succeed only if the input
                    /// accountConnector has all the necessary
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> AllowMissing { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes since the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Optional. The list of fields to be updated.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.AccountConnector Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Patch parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/accountConnectors/[^/]+$",
                        });
                        RequestParameters.Add("allowMissing", new Google.Apis.Discovery.Parameter
                        {
                            Name = "allowMissing",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("updateMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "updateMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }

            /// <summary>Gets the Connections resource.</summary>
            public virtual ConnectionsResource Connections { get; }

            /// <summary>The "connections" collection of methods.</summary>
            public class ConnectionsResource
            {
                private const string Resource = "connections";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public ConnectionsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    GitRepositoryLinks = new GitRepositoryLinksResource(service);
                }

                /// <summary>Gets the GitRepositoryLinks resource.</summary>
                public virtual GitRepositoryLinksResource GitRepositoryLinks { get; }

                /// <summary>The "gitRepositoryLinks" collection of methods.</summary>
                public class GitRepositoryLinksResource
                {
                    private const string Resource = "gitRepositoryLinks";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public GitRepositoryLinksResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Add a comment to a Pull Request.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The resource name of the GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual AddPullRequestCommentRequest AddPullRequestComment(Google.Apis.DeveloperConnect.v1.Data.AddGitRepositoryLinkPullRequestCommentRequest body, string name)
                    {
                        return new AddPullRequestCommentRequest(this.service, body, name);
                    }

                    /// <summary>Add a comment to a Pull Request.</summary>
                    public class AddPullRequestCommentRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.PullRequestComment>
                    {
                        /// <summary>Constructs a new AddPullRequestComment request.</summary>
                        public AddPullRequestCommentRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.AddGitRepositoryLinkPullRequestCommentRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.AddGitRepositoryLinkPullRequestCommentRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "addPullRequestComment";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:addPullRequestComment";

                        /// <summary>Initializes AddPullRequestComment parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Add a review comment (inline on diff) to a Pull Request.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The resource name of the GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual AddPullRequestReviewCommentRequest AddPullRequestReviewComment(Google.Apis.DeveloperConnect.v1.Data.AddGitRepositoryLinkPullRequestReviewCommentRequest body, string name)
                    {
                        return new AddPullRequestReviewCommentRequest(this.service, body, name);
                    }

                    /// <summary>Add a review comment (inline on diff) to a Pull Request.</summary>
                    public class AddPullRequestReviewCommentRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.PullRequestReviewComment>
                    {
                        /// <summary>Constructs a new AddPullRequestReviewComment request.</summary>
                        public AddPullRequestReviewCommentRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.AddGitRepositoryLinkPullRequestReviewCommentRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.AddGitRepositoryLinkPullRequestReviewCommentRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "addPullRequestReviewComment";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:addPullRequestReviewComment";

                        /// <summary>Initializes AddPullRequestReviewComment parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Creates a GitRepositoryLink. Upon linking a Git Repository, Developer Connect will configure the
                    /// Git Repository to send webhook events to Developer Connect. Connections that use Firebase GitHub
                    /// Application will have events forwarded to the Firebase service. Connections that use Gemini Code
                    /// Assist will have events forwarded to Gemini Code Assist service. All other Connections will have
                    /// events forwarded to Cloud Build.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">Required. Value for parent.</param>
                    public virtual CreateRequest Create(Google.Apis.DeveloperConnect.v1.Data.GitRepositoryLink body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>
                    /// Creates a GitRepositoryLink. Upon linking a Git Repository, Developer Connect will configure the
                    /// Git Repository to send webhook events to Developer Connect. Connections that use Firebase GitHub
                    /// Application will have events forwarded to the Firebase service. Connections that use Gemini Code
                    /// Assist will have events forwarded to Gemini Code Assist service. All other Connections will have
                    /// events forwarded to Cloud Build.
                    /// </summary>
                    public class CreateRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.GitRepositoryLink body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. Value for parent.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Required. The ID to use for the repository, which will become the final component of the
                        /// repository's resource name. This ID should be unique in the connection. Allows alphanumeric
                        /// characters and any of -._~%!$&amp;amp;'()*+,;=@.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("gitRepositoryLinkId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string GitRepositoryLinkId { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server will know to ignore the request if it has already
                        /// been completed. The server will guarantee that for at least 60 minutes since the first
                        /// request. For example, consider a situation where you make an initial request and the request
                        /// times out. If you make the request again with the same request ID, the server can check if
                        /// original operation with the same request ID was received, and if so, will ignore the second
                        /// request. This prevents clients from accidentally creating duplicate commitments. The request
                        /// ID must be a valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.GitRepositoryLink Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/gitRepositoryLinks";

                        /// <summary>Initializes Create parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+$",
                            });
                            RequestParameters.Add("gitRepositoryLinkId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "gitRepositoryLinkId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "requestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                            {
                                Name = "validateOnly",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Deletes a single GitRepositoryLink.</summary>
                    /// <param name="name">Required. Name of the resource</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single GitRepositoryLink.</summary>
                    public class DeleteRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. Name of the resource</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. This checksum is computed by the server based on the value of other fields, and
                        /// may be sent on update and delete requests to ensure the client has an up-to-date value
                        /// before proceeding.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Etag { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server will know to ignore the request if it has already
                        /// been completed. The server will guarantee that for at least 60 minutes after the first
                        /// request. For example, consider a situation where you make an initial request and the request
                        /// times out. If you make the request again with the same request ID, the server can check if
                        /// original operation with the same request ID was received, and if so, will ignore the second
                        /// request. This prevents clients from accidentally creating duplicate commitments. The request
                        /// ID must be a valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}";

                        /// <summary>Initializes Delete parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("etag", new Google.Apis.Discovery.Parameter
                            {
                                Name = "etag",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "requestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                            {
                                Name = "validateOnly",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Diff commits for a GitRepositoryLink.</summary>
                    /// <param name="name">
                    /// Required. The resource name of the GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual DiffCommitRequest DiffCommit(string name)
                    {
                        return new DiffCommitRequest(this.service, name);
                    }

                    /// <summary>Diff commits for a GitRepositoryLink.</summary>
                    public class DiffCommitRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.DiffGitRepositoryLinkCommitResponse>
                    {
                        /// <summary>Constructs a new DiffCommit request.</summary>
                        public DiffCommitRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Required. The base commit SHA or ref.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("baseSha", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string BaseSha { get; set; }

                        /// <summary>Required. The head commit SHA or ref.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("headSha", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string HeadSha { get; set; }

                        /// <summary>
                        /// Optional. Path patterns or exact paths to filter returned files. When `path_filters` is
                        /// specified, `FileDiff.patch` is populated for all matching files (use `["**"]` to include
                        /// patches for all changed files). When `path_filters` is omitted or empty, the full list of
                        /// `FileDiff` is returned without patch diffs (`FileDiff.patch` is empty).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pathFilters", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual Google.Apis.Util.Repeatable<string> PathFilters { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "diffCommit";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:diffCommit";

                        /// <summary>Initializes DiffCommit parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("baseSha", new Google.Apis.Discovery.Parameter
                            {
                                Name = "baseSha",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("headSha", new Google.Apis.Discovery.Parameter
                            {
                                Name = "headSha",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pathFilters", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pathFilters",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetch Commit details from a Git repository link.</summary>
                    /// <param name="name">
                    /// Required. The resource name of the GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchCommitRequest FetchCommit(string name)
                    {
                        return new FetchCommitRequest(this.service, name);
                    }

                    /// <summary>Fetch Commit details from a Git repository link.</summary>
                    public class FetchCommitRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchGitRepositoryLinkCommitResponse>
                    {
                        /// <summary>Constructs a new FetchCommit request.</summary>
                        public FetchCommitRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Required. The commit SHA, or symbolic revision (for example, branch name, tag, or Git
                        /// reference).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("commitSha", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string CommitSha { get; set; }

                        /// <summary>
                        /// Optional. Path patterns or exact paths to filter returned files (only applicable in `FULL`
                        /// view). When `path_filters` is specified, `FileDiff.patch` is populated for all matching
                        /// files (use `["**"]` to include patches for all changed files). When `path_filters` is
                        /// omitted or empty, the full list of `FileDiff` is returned without patch diffs
                        /// (`FileDiff.patch` is empty).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pathFilters", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual Google.Apis.Util.Repeatable<string> PathFilters { get; set; }

                        /// <summary>
                        /// Optional. The level of commit details to return in the response. Defaults to `FULL` if
                        /// unspecified. In `FULL` view, `files` metadata (paths and statuses) are returned;
                        /// `path_filters` must also be specified to populate line patch hunks.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("view", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<ViewEnum> View { get; set; }

                        /// <summary>
                        /// Optional. The level of commit details to return in the response. Defaults to `FULL` if
                        /// unspecified. In `FULL` view, `files` metadata (paths and statuses) are returned;
                        /// `path_filters` must also be specified to populate line patch hunks.
                        /// </summary>
                        public enum ViewEnum
                        {
                            /// <summary>Unspecified, defaults to BASIC.</summary>
                            [Google.Apis.Util.StringValueAttribute("COMMIT_VIEW_UNSPECIFIED")]
                            COMMITVIEWUNSPECIFIED = 0,

                            /// <summary>Basic view, returns commit metadata but no file diffs.</summary>
                            [Google.Apis.Util.StringValueAttribute("BASIC")]
                            BASIC = 1,

                            /// <summary>Full view, returns commit metadata and file diffs.</summary>
                            [Google.Apis.Util.StringValueAttribute("FULL")]
                            FULL = 2,
                        }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchCommit";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:fetchCommit";

                        /// <summary>Initializes FetchCommit parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("commitSha", new Google.Apis.Discovery.Parameter
                            {
                                Name = "commitSha",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pathFilters", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pathFilters",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("view", new Google.Apis.Discovery.Parameter
                            {
                                Name = "view",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetch a list of Commits from a Git repository link.</summary>
                    /// <param name="name">
                    /// Required. The resource name of the GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchCommitListRequest FetchCommitList(string name)
                    {
                        return new FetchCommitListRequest(this.service, name);
                    }

                    /// <summary>Fetch a list of Commits from a Git repository link.</summary>
                    public class FetchCommitListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchGitRepositoryLinkCommitListResponse>
                    {
                        /// <summary>Constructs a new FetchCommitList request.</summary>
                        public FetchCommitListRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. Number of results to return in the list. Default is 50. Max is 100.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. A page token, received from a previous `FetchGitRepositoryLinkCommitList` call.
                        /// Provide this to retrieve the subsequent page. When paginating, all other parameters provided
                        /// to `FetchGitRepositoryLinkCommitList` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>
                        /// Optional. The commit SHA, or symbolic revision (for example, branch name, tag, or Git
                        /// reference) from which to start listing commits.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("ref", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Ref { get; set; }

                        /// <summary>
                        /// Optional. The level of commit details to return in the response. Only `BASIC` is supported;
                        /// `FULL` returns `INVALID_ARGUMENT`. Defaults to `BASIC` if unspecified. Use
                        /// `FetchGitRepositoryLinkCommit` to get file diffs for a single commit.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("view", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<ViewEnum> View { get; set; }

                        /// <summary>
                        /// Optional. The level of commit details to return in the response. Only `BASIC` is supported;
                        /// `FULL` returns `INVALID_ARGUMENT`. Defaults to `BASIC` if unspecified. Use
                        /// `FetchGitRepositoryLinkCommit` to get file diffs for a single commit.
                        /// </summary>
                        public enum ViewEnum
                        {
                            /// <summary>Unspecified, defaults to BASIC.</summary>
                            [Google.Apis.Util.StringValueAttribute("COMMIT_VIEW_UNSPECIFIED")]
                            COMMITVIEWUNSPECIFIED = 0,

                            /// <summary>Basic view, returns commit metadata but no file diffs.</summary>
                            [Google.Apis.Util.StringValueAttribute("BASIC")]
                            BASIC = 1,

                            /// <summary>Full view, returns commit metadata and file diffs.</summary>
                            [Google.Apis.Util.StringValueAttribute("FULL")]
                            FULL = 2,
                        }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchCommitList";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:fetchCommitList";

                        /// <summary>Initializes FetchCommitList parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageSize",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageToken",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("ref", new Google.Apis.Discovery.Parameter
                            {
                                Name = "ref",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("view", new Google.Apis.Discovery.Parameter
                            {
                                Name = "view",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetches blame information for a file or line range in a file.</summary>
                    /// <param name="name">
                    /// Required. The resource name of the GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchFileBlameRequest FetchFileBlame(string name)
                    {
                        return new FetchFileBlameRequest(this.service, name);
                    }

                    /// <summary>Fetches blame information for a file or line range in a file.</summary>
                    public class FetchFileBlameRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchGitRepositoryLinkFileBlameResponse>
                    {
                        /// <summary>Constructs a new FetchFileBlame request.</summary>
                        public FetchFileBlameRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. The 1-indexed starting line number of the range to blame (inclusive). If not
                        /// specified, blame begins at line 1.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("firstLine", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> FirstLine { get; set; }

                        /// <summary>
                        /// Optional. The 1-indexed ending line number of the range to blame (inclusive). If not
                        /// specified, blame extends to the end of the file.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("lastLine", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> LastLine { get; set; }

                        /// <summary>Required. The file path within the repository.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("path", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Path { get; set; }

                        /// <summary>
                        /// Required. The SCM commit SHA, or symbolic revision (for example, branch name, tag) from
                        /// which to fetch the blame.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("ref", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Ref { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchFileBlame";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:fetchFileBlame";

                        /// <summary>Initializes FetchFileBlame parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("firstLine", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firstLine",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("lastLine", new Google.Apis.Discovery.Parameter
                            {
                                Name = "lastLine",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("path", new Google.Apis.Discovery.Parameter
                            {
                                Name = "path",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("ref", new Google.Apis.Discovery.Parameter
                            {
                                Name = "ref",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetch the list of branches or tags for a given repository.</summary>
                    /// <param name="gitRepositoryLink">
                    /// Required. The resource name of GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchGitRefsRequest FetchGitRefs(string gitRepositoryLink)
                    {
                        return new FetchGitRefsRequest(this.service, gitRepositoryLink);
                    }

                    /// <summary>Fetch the list of branches or tags for a given repository.</summary>
                    public class FetchGitRefsRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchGitRefsResponse>
                    {
                        /// <summary>Constructs a new FetchGitRefs request.</summary>
                        public FetchGitRefsRequest(Google.Apis.Services.IClientService service, string gitRepositoryLink) : base(service)
                        {
                            GitRepositoryLink = gitRepositoryLink;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("gitRepositoryLink", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string GitRepositoryLink { get; private set; }

                        /// <summary>Optional. Number of results to return in the list. Default to 20.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>Optional. Page start.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Required. Type of refs to fetch.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("refType", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<RefTypeEnum> RefType { get; set; }

                        /// <summary>Required. Type of refs to fetch.</summary>
                        public enum RefTypeEnum
                        {
                            /// <summary>No type specified.</summary>
                            [Google.Apis.Util.StringValueAttribute("REF_TYPE_UNSPECIFIED")]
                            REFTYPEUNSPECIFIED = 0,

                            /// <summary>To fetch tags.</summary>
                            [Google.Apis.Util.StringValueAttribute("TAG")]
                            TAG = 1,

                            /// <summary>To fetch branches.</summary>
                            [Google.Apis.Util.StringValueAttribute("BRANCH")]
                            BRANCH = 2,
                        }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchGitRefs";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+gitRepositoryLink}:fetchGitRefs";

                        /// <summary>Initializes FetchGitRefs parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("gitRepositoryLink", new Google.Apis.Discovery.Parameter
                            {
                                Name = "gitRepositoryLink",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageSize",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageToken",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("refType", new Google.Apis.Discovery.Parameter
                            {
                                Name = "refType",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetch Pull Request details from a Git repository link.</summary>
                    /// <param name="name">
                    /// Required. The resource name of the GitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchPullRequestRequest FetchPullRequest(string name)
                    {
                        return new FetchPullRequestRequest(this.service, name);
                    }

                    /// <summary>Fetch Pull Request details from a Git repository link.</summary>
                    public class FetchPullRequestRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.PullRequest>
                    {
                        /// <summary>Constructs a new FetchPullRequest request.</summary>
                        public FetchPullRequestRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the GitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Required. The ID of the Pull Request.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("pullRequestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PullRequestId { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchPullRequest";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:fetchPullRequest";

                        /// <summary>Initializes FetchPullRequest parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("pullRequestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pullRequestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetches a list of Pull Requests from the remote repository.</summary>
                    /// <param name="name">
                    /// Required. The GitRepositoryLink resource name in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchPullRequestListRequest FetchPullRequestList(string name)
                    {
                        return new FetchPullRequestListRequest(this.service, name);
                    }

                    /// <summary>Fetches a list of Pull Requests from the remote repository.</summary>
                    public class FetchPullRequestListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchGitRepositoryLinkPullRequestListResponse>
                    {
                        /// <summary>Constructs a new FetchPullRequestList request.</summary>
                        public FetchPullRequestListRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The GitRepositoryLink resource name in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. A filter expression that filters the pull requests returned in the response. Only
                        /// a single equality comparison on `state` is supported, for example `state = "OPEN"`.
                        /// Supported values are `OPEN`, `CLOSED`, and `MERGED`. `DECLINED` is only supported for SCM
                        /// providers that support declining pull requests, and returns `INVALID_ARGUMENT` for GitHub,
                        /// GitHub Enterprise, GitLab, and GitLab Enterprise. Other values or expressions return
                        /// `INVALID_ARGUMENT`. Defaults to `state = "OPEN"` if unspecified.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>
                        /// Optional. Number of results to return in the list. Default is 20. Max is 100. A page may
                        /// contain fewer than `page_size` results even when more results are available; use
                        /// `next_page_token` to check for more pages.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. A page token, received from a previous `FetchGitRepositoryLinkPullRequestList`
                        /// call. Provide this to retrieve the subsequent page.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchPullRequestList";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:fetchPullRequestList";

                        /// <summary>Initializes FetchPullRequestList parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                            RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                            {
                                Name = "filter",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageSize",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageToken",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetches read token of a given gitRepositoryLink.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="gitRepositoryLink">
                    /// Required. The resource name of the gitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchReadTokenRequest FetchReadToken(Google.Apis.DeveloperConnect.v1.Data.FetchReadTokenRequest body, string gitRepositoryLink)
                    {
                        return new FetchReadTokenRequest(this.service, body, gitRepositoryLink);
                    }

                    /// <summary>Fetches read token of a given gitRepositoryLink.</summary>
                    public class FetchReadTokenRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchReadTokenResponse>
                    {
                        /// <summary>Constructs a new FetchReadToken request.</summary>
                        public FetchReadTokenRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.FetchReadTokenRequest body, string gitRepositoryLink) : base(service)
                        {
                            GitRepositoryLink = gitRepositoryLink;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the gitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("gitRepositoryLink", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string GitRepositoryLink { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.FetchReadTokenRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchReadToken";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+gitRepositoryLink}:fetchReadToken";

                        /// <summary>Initializes FetchReadToken parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("gitRepositoryLink", new Google.Apis.Discovery.Parameter
                            {
                                Name = "gitRepositoryLink",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches read/write token of a given gitRepositoryLink.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="gitRepositoryLink">
                    /// Required. The resource name of the gitRepositoryLink in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual FetchReadWriteTokenRequest FetchReadWriteToken(Google.Apis.DeveloperConnect.v1.Data.FetchReadWriteTokenRequest body, string gitRepositoryLink)
                    {
                        return new FetchReadWriteTokenRequest(this.service, body, gitRepositoryLink);
                    }

                    /// <summary>Fetches read/write token of a given gitRepositoryLink.</summary>
                    public class FetchReadWriteTokenRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchReadWriteTokenResponse>
                    {
                        /// <summary>Constructs a new FetchReadWriteToken request.</summary>
                        public FetchReadWriteTokenRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.FetchReadWriteTokenRequest body, string gitRepositoryLink) : base(service)
                        {
                            GitRepositoryLink = gitRepositoryLink;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the gitRepositoryLink in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("gitRepositoryLink", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string GitRepositoryLink { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.FetchReadWriteTokenRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchReadWriteToken";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+gitRepositoryLink}:fetchReadWriteToken";

                        /// <summary>Initializes FetchReadWriteToken parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("gitRepositoryLink", new Google.Apis.Discovery.Parameter
                            {
                                Name = "gitRepositoryLink",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Gets details of a single GitRepositoryLink.</summary>
                    /// <param name="name">Required. Name of the resource</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets details of a single GitRepositoryLink.</summary>
                    public class GetRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.GitRepositoryLink>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. Name of the resource</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}";

                        /// <summary>Initializes Get parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists GitRepositoryLinks in a given project, location, and connection.</summary>
                    /// <param name="parent">Required. Parent value for ListGitRepositoryLinksRequest.</param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists GitRepositoryLinks in a given project, location, and connection.</summary>
                    public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListGitRepositoryLinksResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>Required. Parent value for ListGitRepositoryLinksRequest.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Filtering results.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>Optional. Hint for how to order the results.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                        /// server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>Optional. A token identifying a page of results the server should return.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/gitRepositoryLinks";

                        /// <summary>Initializes List parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+$",
                            });
                            RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                            {
                                Name = "filter",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                            {
                                Name = "orderBy",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageSize",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageToken",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>
                    /// Modifies a Pull Request in the remote SCM repository associated with a GitRepositoryLink.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The GitRepositoryLink resource name in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual ModifyPullRequestRequest ModifyPullRequest(Google.Apis.DeveloperConnect.v1.Data.ModifyGitRepositoryLinkPullRequestRequest body, string name)
                    {
                        return new ModifyPullRequestRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Modifies a Pull Request in the remote SCM repository associated with a GitRepositoryLink.
                    /// </summary>
                    public class ModifyPullRequestRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.PullRequest>
                    {
                        /// <summary>Constructs a new ModifyPullRequest request.</summary>
                        public ModifyPullRequestRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.ModifyGitRepositoryLinkPullRequestRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The GitRepositoryLink resource name in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.ModifyGitRepositoryLinkPullRequestRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "modifyPullRequest";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:modifyPullRequest";

                        /// <summary>Initializes ModifyPullRequest parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Opens a Pull Request in the remote SCM repository associated with a GitRepositoryLink.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The GitRepositoryLink resource name in the format
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual OpenPullRequestRequest OpenPullRequest(Google.Apis.DeveloperConnect.v1.Data.OpenGitRepositoryLinkPullRequestRequest body, string name)
                    {
                        return new OpenPullRequestRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Opens a Pull Request in the remote SCM repository associated with a GitRepositoryLink.
                    /// </summary>
                    public class OpenPullRequestRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.PullRequest>
                    {
                        /// <summary>Constructs a new OpenPullRequest request.</summary>
                        public OpenPullRequestRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.OpenGitRepositoryLinkPullRequestRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The GitRepositoryLink resource name in the format
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.OpenGitRepositoryLinkPullRequestRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "openPullRequest";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:openPullRequest";

                        /// <summary>Initializes OpenPullRequest parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// ProcessBitbucketCloudWebhook is called by the external Bitbucket Cloud instances for notifying
                    /// events.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The GitRepositoryLink where the webhook will be received. Format:
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual ProcessBitbucketCloudWebhookRequest ProcessBitbucketCloudWebhook(Google.Apis.DeveloperConnect.v1.Data.ProcessBitbucketCloudWebhookRequest body, string name)
                    {
                        return new ProcessBitbucketCloudWebhookRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// ProcessBitbucketCloudWebhook is called by the external Bitbucket Cloud instances for notifying
                    /// events.
                    /// </summary>
                    public class ProcessBitbucketCloudWebhookRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Empty>
                    {
                        /// <summary>Constructs a new ProcessBitbucketCloudWebhook request.</summary>
                        public ProcessBitbucketCloudWebhookRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.ProcessBitbucketCloudWebhookRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The GitRepositoryLink where the webhook will be received. Format:
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.ProcessBitbucketCloudWebhookRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "processBitbucketCloudWebhook";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:processBitbucketCloudWebhook";

                        /// <summary>Initializes ProcessBitbucketCloudWebhook parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// ProcessBitbucketDataCenterWebhook is called by the external Bitbucket Data Center instances for
                    /// notifying events.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The GitRepositoryLink where the webhook will be received. Format:
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual ProcessBitbucketDataCenterWebhookRequest ProcessBitbucketDataCenterWebhook(Google.Apis.DeveloperConnect.v1.Data.ProcessBitbucketDataCenterWebhookRequest body, string name)
                    {
                        return new ProcessBitbucketDataCenterWebhookRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// ProcessBitbucketDataCenterWebhook is called by the external Bitbucket Data Center instances for
                    /// notifying events.
                    /// </summary>
                    public class ProcessBitbucketDataCenterWebhookRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Empty>
                    {
                        /// <summary>Constructs a new ProcessBitbucketDataCenterWebhook request.</summary>
                        public ProcessBitbucketDataCenterWebhookRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.ProcessBitbucketDataCenterWebhookRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The GitRepositoryLink where the webhook will be received. Format:
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.ProcessBitbucketDataCenterWebhookRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "processBitbucketDataCenterWebhook";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:processBitbucketDataCenterWebhook";

                        /// <summary>Initializes ProcessBitbucketDataCenterWebhook parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// ProcessGitLabEnterpriseWebhook is called by the external GitLab Enterprise instances for
                    /// notifying events.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The GitRepositoryLink resource where the webhook will be received. Format:
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual ProcessGitLabEnterpriseWebhookRequest ProcessGitLabEnterpriseWebhook(Google.Apis.DeveloperConnect.v1.Data.ProcessGitLabEnterpriseWebhookRequest body, string name)
                    {
                        return new ProcessGitLabEnterpriseWebhookRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// ProcessGitLabEnterpriseWebhook is called by the external GitLab Enterprise instances for
                    /// notifying events.
                    /// </summary>
                    public class ProcessGitLabEnterpriseWebhookRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Empty>
                    {
                        /// <summary>Constructs a new ProcessGitLabEnterpriseWebhook request.</summary>
                        public ProcessGitLabEnterpriseWebhookRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.ProcessGitLabEnterpriseWebhookRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The GitRepositoryLink resource where the webhook will be received. Format:
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.ProcessGitLabEnterpriseWebhookRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "processGitLabEnterpriseWebhook";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:processGitLabEnterpriseWebhook";

                        /// <summary>Initializes ProcessGitLabEnterpriseWebhook parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }

                    /// <summary>ProcessGitLabWebhook is called by the GitLab.com for notifying events.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The GitRepositoryLink resource where the webhook will be received. Format:
                    /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                    /// </param>
                    public virtual ProcessGitLabWebhookRequest ProcessGitLabWebhook(Google.Apis.DeveloperConnect.v1.Data.ProcessGitLabWebhookRequest body, string name)
                    {
                        return new ProcessGitLabWebhookRequest(this.service, body, name);
                    }

                    /// <summary>ProcessGitLabWebhook is called by the GitLab.com for notifying events.</summary>
                    public class ProcessGitLabWebhookRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Empty>
                    {
                        /// <summary>Constructs a new ProcessGitLabWebhook request.</summary>
                        public ProcessGitLabWebhookRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.ProcessGitLabWebhookRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The GitRepositoryLink resource where the webhook will be received. Format:
                        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.DeveloperConnect.v1.Data.ProcessGitLabWebhookRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "processGitLabWebhook";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:processGitLabWebhook";

                        /// <summary>Initializes ProcessGitLabWebhook parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+/gitRepositoryLinks/[^/]+$",
                            });
                        }
                    }
                }

                /// <summary>Creates a new Connection in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. Value for parent.</param>
                public virtual CreateRequest Create(Google.Apis.DeveloperConnect.v1.Data.Connection body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new Connection in a given project and location.</summary>
                public class CreateRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.Connection body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. Value for parent.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Required. The ID to use for the connection, which becomes the final component of the
                    /// connection's resource name.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("connectionId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ConnectionId { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes since the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.Connection Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/connections";

                    /// <summary>Initializes Create parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("connectionId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "connectionId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a single Connection.</summary>
                /// <param name="name">Required. Name of the resource</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Connection.</summary>
                public class DeleteRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Name of the resource</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The current etag of the Connection. If an etag is provided and does not match the
                    /// current etag of the Connection, deletion will be blocked and an ABORTED error will be returned.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Etag { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes after the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Delete parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+$",
                        });
                        RequestParameters.Add("etag", new Google.Apis.Discovery.Parameter
                        {
                            Name = "etag",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// FetchGitHubInstallations returns the list of GitHub Installations that are available to be added to
                /// a Connection. For github.com, only installations accessible to the authorizer token are returned.
                /// For GitHub Enterprise, all installations are returned.
                /// </summary>
                /// <param name="connection">
                /// Required. The resource name of the connection in the format `projects/*/locations/*/connections/*`.
                /// </param>
                public virtual FetchGitHubInstallationsRequest FetchGitHubInstallations(string connection)
                {
                    return new FetchGitHubInstallationsRequest(this.service, connection);
                }

                /// <summary>
                /// FetchGitHubInstallations returns the list of GitHub Installations that are available to be added to
                /// a Connection. For github.com, only installations accessible to the authorizer token are returned.
                /// For GitHub Enterprise, all installations are returned.
                /// </summary>
                public class FetchGitHubInstallationsRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchGitHubInstallationsResponse>
                {
                    /// <summary>Constructs a new FetchGitHubInstallations request.</summary>
                    public FetchGitHubInstallationsRequest(Google.Apis.Services.IClientService service, string connection) : base(service)
                    {
                        Connection = connection;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The resource name of the connection in the format
                    /// `projects/*/locations/*/connections/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("connection", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Connection { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "fetchGitHubInstallations";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+connection}:fetchGitHubInstallations";

                    /// <summary>Initializes FetchGitHubInstallations parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("connection", new Google.Apis.Discovery.Parameter
                        {
                            Name = "connection",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// FetchLinkableGitRepositories returns a list of git repositories from an SCM that are available to be
                /// added to a Connection.
                /// </summary>
                /// <param name="connection">
                /// Required. The name of the Connection. Format: `projects/*/locations/*/connections/*`.
                /// </param>
                public virtual FetchLinkableGitRepositoriesRequest FetchLinkableGitRepositories(string connection)
                {
                    return new FetchLinkableGitRepositoriesRequest(this.service, connection);
                }

                /// <summary>
                /// FetchLinkableGitRepositories returns a list of git repositories from an SCM that are available to be
                /// added to a Connection.
                /// </summary>
                public class FetchLinkableGitRepositoriesRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.FetchLinkableGitRepositoriesResponse>
                {
                    /// <summary>Constructs a new FetchLinkableGitRepositories request.</summary>
                    public FetchLinkableGitRepositoriesRequest(Google.Apis.Services.IClientService service, string connection) : base(service)
                    {
                        Connection = connection;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the Connection. Format: `projects/*/locations/*/connections/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("connection", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Connection { get; private set; }

                    /// <summary>Optional. Number of results to return in the list. Defaults to 20.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. Page start.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "fetchLinkableGitRepositories";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+connection}:fetchLinkableGitRepositories";

                    /// <summary>Initializes FetchLinkableGitRepositories parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("connection", new Google.Apis.Discovery.Parameter
                        {
                            Name = "connection",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+$",
                        });
                        RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageSize",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageToken",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets details of a single Connection.</summary>
                /// <param name="name">Required. Name of the resource</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets details of a single Connection.</summary>
                public class GetRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Connection>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Name of the resource</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Get parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists Connections in a given project and location.</summary>
                /// <param name="parent">Required. Parent value for ListConnectionsRequest</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists Connections in a given project and location.</summary>
                public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListConnectionsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. Parent value for ListConnectionsRequest</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Filtering results.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Hint for how to order the results.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                    /// server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. A token identifying a page of results the server should return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/connections";

                    /// <summary>Initializes List parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                        {
                            Name = "filter",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                        {
                            Name = "orderBy",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageSize",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageToken",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Updates the parameters of a single Connection.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Identifier. The resource name of the connection, in the format
                /// `projects/{project}/locations/{location}/connections/{connection_id}`.
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.DeveloperConnect.v1.Data.Connection body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates the parameters of a single Connection.</summary>
                public class PatchRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.Connection body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Identifier. The resource name of the connection, in the format
                    /// `projects/{project}/locations/{location}/connections/{connection_id}`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, and the connection is not found a new connection will be created. In
                    /// this situation `update_mask` is ignored. The creation will succeed only if the input connection
                    /// has all the necessary information (e.g a github_config with both user_oauth_token and
                    /// installation_id properties).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> AllowMissing { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes since the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Required. Field mask is used to specify the fields to be overwritten in the Connection resource
                    /// by the update. The fields specified in the update_mask are relative to the resource, not the
                    /// full request. A field will be overwritten if it is in the mask. If the user does not provide a
                    /// mask then all fields will be overwritten.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.Connection Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Patch parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connections/[^/]+$",
                        });
                        RequestParameters.Add("allowMissing", new Google.Apis.Discovery.Parameter
                        {
                            Name = "allowMissing",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("updateMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "updateMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// ProcessGitHubEnterpriseWebhook is called by the external GitHub Enterprise instances for notifying
                /// events.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. Project and location where the webhook will be received. Format: `projects/*/locations/*`.
                /// </param>
                public virtual ProcessGitHubEnterpriseWebhookRequest ProcessGitHubEnterpriseWebhook(Google.Apis.DeveloperConnect.v1.Data.ProcessGitHubEnterpriseWebhookRequest body, string parent)
                {
                    return new ProcessGitHubEnterpriseWebhookRequest(this.service, body, parent);
                }

                /// <summary>
                /// ProcessGitHubEnterpriseWebhook is called by the external GitHub Enterprise instances for notifying
                /// events.
                /// </summary>
                public class ProcessGitHubEnterpriseWebhookRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Empty>
                {
                    /// <summary>Constructs a new ProcessGitHubEnterpriseWebhook request.</summary>
                    public ProcessGitHubEnterpriseWebhookRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.ProcessGitHubEnterpriseWebhookRequest body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Project and location where the webhook will be received. Format:
                    /// `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.ProcessGitHubEnterpriseWebhookRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "processGitHubEnterpriseWebhook";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/connections:processGitHubEnterpriseWebhook";

                    /// <summary>Initializes ProcessGitHubEnterpriseWebhook parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>Gets the InsightsConfigs resource.</summary>
            public virtual InsightsConfigsResource InsightsConfigs { get; }

            /// <summary>The "insightsConfigs" collection of methods.</summary>
            public class InsightsConfigsResource
            {
                private const string Resource = "insightsConfigs";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public InsightsConfigsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    DeploymentEvents = new DeploymentEventsResource(service);
                }

                /// <summary>Gets the DeploymentEvents resource.</summary>
                public virtual DeploymentEventsResource DeploymentEvents { get; }

                /// <summary>The "deploymentEvents" collection of methods.</summary>
                public class DeploymentEventsResource
                {
                    private const string Resource = "deploymentEvents";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public DeploymentEventsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Gets a single Deployment Event.</summary>
                    /// <param name="name">
                    /// Required. The name of the deployment event to retrieve. Format:
                    /// projects/{project}/locations/{location}/insightsConfigs/{insights_config}/deploymentEvents/{uuid}
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets a single Deployment Event.</summary>
                    public class GetRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.DeploymentEvent>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the deployment event to retrieve. Format:
                        /// projects/{project}/locations/{location}/insightsConfigs/{insights_config}/deploymentEvents/{uuid}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}";

                        /// <summary>Initializes Get parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/insightsConfigs/[^/]+/deploymentEvents/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists Deployment Events in a given insights config.</summary>
                    /// <param name="parent">
                    /// Required. The parent insights config that owns this collection of deployment events. Format:
                    /// projects/{project}/locations/{location}/insightsConfigs/{insights_config}
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists Deployment Events in a given insights config.</summary>
                    public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListDeploymentEventsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The parent insights config that owns this collection of deployment events. Format:
                        /// projects/{project}/locations/{location}/insightsConfigs/{insights_config}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. Filter expression that matches a subset of the DeploymentEvents.
                        /// https://google.aip.dev/160.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>
                        /// Optional. Field to use to order the list of DeploymentEvents. Expects AIP-132 format
                        /// "field_name asc" or "field_name desc", e.g. "deploy_time desc" Supported fields for ordering
                        /// are: deploy_time, update_time. Currently, only sorting by a single field is supported. If
                        /// this field is not provided, the list will be sorted by "deploy_time desc". For more details
                        /// on the ordering syntax, see https://google.aip.dev/132#ordering.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. The maximum number of deployment events to return. The service may return fewer
                        /// than this value. If unspecified, at most 50 deployment events will be returned. The maximum
                        /// value is 1000; values above 1000 will be coerced to 1000.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. A page token, received from a previous `ListDeploymentEvents` call. Provide this
                        /// to retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListDeploymentEvents` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/deploymentEvents";

                        /// <summary>Initializes List parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/insightsConfigs/[^/]+$",
                            });
                            RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                            {
                                Name = "filter",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                            {
                                Name = "orderBy",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageSize",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                            {
                                Name = "pageToken",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }
                }

                /// <summary>Creates a new InsightsConfig in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. Value for parent.</param>
                public virtual CreateRequest Create(Google.Apis.DeveloperConnect.v1.Data.InsightsConfig body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new InsightsConfig in a given project and location.</summary>
                public class CreateRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.InsightsConfig body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. Value for parent.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. ID of the requesting InsightsConfig.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("insightsConfigId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string InsightsConfigId { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.InsightsConfig Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/insightsConfigs";

                    /// <summary>Initializes Create parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("insightsConfigId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "insightsConfigId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a single Insight.</summary>
                /// <param name="name">Required. Value for parent.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Insight.</summary>
                public class DeleteRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Value for parent.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. This checksum is computed by the server based on the value of other fields, and may be
                    /// sent on update and delete requests to ensure the client has an up-to-date value before
                    /// proceeding.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Etag { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes after the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Delete parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/insightsConfigs/[^/]+$",
                        });
                        RequestParameters.Add("etag", new Google.Apis.Discovery.Parameter
                        {
                            Name = "etag",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets details of a single Insight.</summary>
                /// <param name="name">Required. Name of the resource.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets details of a single Insight.</summary>
                public class GetRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.InsightsConfig>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Name of the resource.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Get parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/insightsConfigs/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists InsightsConfigs in a given project and location.</summary>
                /// <param name="parent">Required. Parent value for ListInsightsConfigsRequest.</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists InsightsConfigs in a given project and location.</summary>
                public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListInsightsConfigsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. Parent value for ListInsightsConfigsRequest.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Filtering results. See https://google.aip.dev/160 for more details. Filter string,
                    /// adhering to the rules in https://google.aip.dev/160. List only InsightsConfigs matching the
                    /// filter. If filter is empty, all InsightsConfigs are listed.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Hint for how to order the results.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                    /// server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. A token identifying a page of results the server should return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/insightsConfigs";

                    /// <summary>Initializes List parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                        {
                            Name = "filter",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                        {
                            Name = "orderBy",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageSize",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageToken",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Updates the parameters of a single InsightsConfig.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Identifier. The name of the InsightsConfig. Format:
                /// projects/{project}/locations/{location}/insightsConfigs/{insightsConfig}
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.DeveloperConnect.v1.Data.InsightsConfig body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates the parameters of a single InsightsConfig.</summary>
                public class PatchRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.InsightsConfig body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Identifier. The name of the InsightsConfig. Format:
                    /// projects/{project}/locations/{location}/insightsConfigs/{insightsConfig}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, and the insightsConfig is not found a new insightsConfig will be
                    /// created. In this situation `update_mask` is ignored. The creation will succeed only if the input
                    /// insightsConfig has all the necessary information (e.g a github_config with both user_oauth_token
                    /// and installation_id properties).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> AllowMissing { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server will know to ignore the request if it has already been
                    /// completed. The server will guarantee that for at least 60 minutes after the first request. For
                    /// example, consider a situation where you make an initial request and the request times out. If
                    /// you make the request again with the same request ID, the server can check if original operation
                    /// with the same request ID was received, and if so, will ignore the second request. This prevents
                    /// clients from accidentally creating duplicate commitments. The request ID must be a valid UUID
                    /// with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Optional. If set, validate the request, but do not actually post it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.InsightsConfig Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Patch parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/insightsConfigs/[^/]+$",
                        });
                        RequestParameters.Add("allowMissing", new Google.Apis.Discovery.Parameter
                        {
                            Name = "allowMissing",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("validateOnly", new Google.Apis.Discovery.Parameter
                        {
                            Name = "validateOnly",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }

            /// <summary>Gets the Operations resource.</summary>
            public virtual OperationsResource Operations { get; }

            /// <summary>The "operations" collection of methods.</summary>
            public class OperationsResource
            {
                private const string Resource = "operations";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public OperationsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>
                /// Starts asynchronous cancellation on a long-running operation. The server makes a best effort to
                /// cancel the operation, but success is not guaranteed. If the server doesn't support this method, it
                /// returns `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other methods to
                /// check whether the cancellation succeeded or whether the operation completed despite cancellation. On
                /// successful cancellation, the operation is not deleted; instead, it becomes an operation with an
                /// Operation.error value with a google.rpc.Status.code of `1`, corresponding to `Code.CANCELLED`.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">The name of the operation resource to be cancelled.</param>
                public virtual CancelRequest Cancel(Google.Apis.DeveloperConnect.v1.Data.CancelOperationRequest body, string name)
                {
                    return new CancelRequest(this.service, body, name);
                }

                /// <summary>
                /// Starts asynchronous cancellation on a long-running operation. The server makes a best effort to
                /// cancel the operation, but success is not guaranteed. If the server doesn't support this method, it
                /// returns `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other methods to
                /// check whether the cancellation succeeded or whether the operation completed despite cancellation. On
                /// successful cancellation, the operation is not deleted; instead, it becomes an operation with an
                /// Operation.error value with a google.rpc.Status.code of `1`, corresponding to `Code.CANCELLED`.
                /// </summary>
                public class CancelRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Empty>
                {
                    /// <summary>Constructs a new Cancel request.</summary>
                    public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.DeveloperConnect.v1.Data.CancelOperationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>The name of the operation resource to be cancelled.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.DeveloperConnect.v1.Data.CancelOperationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "cancel";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}:cancel";

                    /// <summary>Initializes Cancel parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/operations/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Deletes a long-running operation. This method indicates that the client is no longer interested in
                /// the operation result. It does not cancel the operation. If the server doesn't support this method,
                /// it returns `google.rpc.Code.UNIMPLEMENTED`.
                /// </summary>
                /// <param name="name">The name of the operation resource to be deleted.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>
                /// Deletes a long-running operation. This method indicates that the client is no longer interested in
                /// the operation result. It does not cancel the operation. If the server doesn't support this method,
                /// it returns `google.rpc.Code.UNIMPLEMENTED`.
                /// </summary>
                public class DeleteRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Empty>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>The name of the operation resource to be deleted.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Delete parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/operations/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Gets the latest state of a long-running operation. Clients can use this method to poll the operation
                /// result at intervals as recommended by the API service.
                /// </summary>
                /// <param name="name">The name of the operation resource.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>
                /// Gets the latest state of a long-running operation. Clients can use this method to poll the operation
                /// result at intervals as recommended by the API service.
                /// </summary>
                public class GetRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>The name of the operation resource.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}";

                    /// <summary>Initializes Get parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/operations/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Lists operations that match the specified filter in the request. If the server doesn't support this
                /// method, it returns `UNIMPLEMENTED`.
                /// </summary>
                /// <param name="name">The name of the operation's parent resource.</param>
                public virtual ListRequest List(string name)
                {
                    return new ListRequest(this.service, name);
                }

                /// <summary>
                /// Lists operations that match the specified filter in the request. If the server doesn't support this
                /// method, it returns `UNIMPLEMENTED`.
                /// </summary>
                public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListOperationsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>The name of the operation's parent resource.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>The standard list filter.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>The standard list page size.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>The standard list page token.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// When set to `true`, operations that are reachable are returned as normal, and those that are
                    /// unreachable are returned in the ListOperationsResponse.unreachable field. This can only be
                    /// `true` when reading across collections. For example, when `parent` is set to
                    /// `"projects/example/locations/-"`. This field is not supported by default and will result in an
                    /// `UNIMPLEMENTED` error if set unless explicitly documented otherwise in service or product
                    /// specific documentation.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("returnPartialSuccess", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ReturnPartialSuccess { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}/operations";

                    /// <summary>Initializes List parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                        {
                            Name = "filter",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageSize",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                        {
                            Name = "pageToken",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("returnPartialSuccess", new Google.Apis.Discovery.Parameter
                        {
                            Name = "returnPartialSuccess",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }

            /// <summary>Gets information about a location.</summary>
            /// <param name="name">Resource name for the location.</param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Gets information about a location.</summary>
            public class GetRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.Location>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Resource name for the location.</summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "get";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}";

                /// <summary>Initializes Get parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/locations/[^/]+$",
                    });
                }
            }

            /// <summary>
            /// Lists information about the supported locations for this service. This method lists locations based on
            /// the resource scope provided in the ListLocationsRequest.name field: * **Global locations**: If `name` is
            /// empty, the method lists the public locations available to all projects. * **Project-specific
            /// locations**: If `name` follows the format `projects/{project}`, the method lists locations visible to
            /// that specific project. This includes public, private, or other project-specific locations enabled for
            /// the project. For gRPC and client library implementations, the resource name is passed as the `name`
            /// field. For direct service calls, the resource name is incorporated into the request path based on the
            /// specific service implementation and version.
            /// </summary>
            /// <param name="name">The resource that owns the locations collection, if applicable.</param>
            public virtual ListRequest List(string name)
            {
                return new ListRequest(this.service, name);
            }

            /// <summary>
            /// Lists information about the supported locations for this service. This method lists locations based on
            /// the resource scope provided in the ListLocationsRequest.name field: * **Global locations**: If `name` is
            /// empty, the method lists the public locations available to all projects. * **Project-specific
            /// locations**: If `name` follows the format `projects/{project}`, the method lists locations visible to
            /// that specific project. This includes public, private, or other project-specific locations enabled for
            /// the project. For gRPC and client library implementations, the resource name is passed as the `name`
            /// field. For direct service calls, the resource name is incorporated into the request path based on the
            /// specific service implementation and version.
            /// </summary>
            public class ListRequest : DeveloperConnectBaseServiceRequest<Google.Apis.DeveloperConnect.v1.Data.ListLocationsResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>The resource that owns the locations collection, if applicable.</summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>
                /// Optional. Do not use this field unless explicitly documented otherwise. This is primarily for
                /// internal usage.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("extraLocationTypes", Google.Apis.Util.RequestParameterType.Query)]
                public virtual Google.Apis.Util.Repeatable<string> ExtraLocationTypes { get; set; }

                /// <summary>
                /// A filter to narrow down results to a preferred subset. The filtering language accepts strings like
                /// `"displayName=tokyo"`, and is documented in more detail in [AIP-160](https://google.aip.dev/160).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// The maximum number of results to return. If not set, the service selects a default.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// A page token received from the `next_page_token` field in the response. Send that page token to
                /// receive the subsequent page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}/locations";

                /// <summary>Initializes List parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+$",
                    });
                    RequestParameters.Add("extraLocationTypes", new Google.Apis.Discovery.Parameter
                    {
                        Name = "extraLocationTypes",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                    {
                        Name = "filter",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("pageSize", new Google.Apis.Discovery.Parameter
                    {
                        Name = "pageSize",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("pageToken", new Google.Apis.Discovery.Parameter
                    {
                        Name = "pageToken",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }
    }
}
namespace Google.Apis.DeveloperConnect.v1.Data
{
    /// <summary>
    /// AccountConnector encapsulates what a platform administrator needs to configure for users to connect to the
    /// service providers, which includes, among other fields, the OAuth client ID, client secret, and authorization and
    /// token endpoints.
    /// </summary>
    public class AccountConnector : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Allows users to store small amounts of arbitrary data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp when the accountConnector was created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Custom OAuth config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customOauthConfig")]
        public virtual CustomOAuthConfig CustomOauthConfig { get; set; }

        /// <summary>
        /// Optional. This checksum is computed by the server based on the value of other fields, and may be sent on
        /// update and delete requests to ensure the client has an up-to-date value before proceeding.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Optional. Labels as key value pairs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. The resource name of the accountConnector, in the format
        /// `projects/{project}/locations/{location}/accountConnectors/{account_connector_id}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. Start OAuth flow by clicking on this URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthStartUri")]
        public virtual string OauthStartUri { get; set; }

        /// <summary>Optional. Provider OAuth config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerOauthConfig")]
        public virtual ProviderOAuthConfig ProviderOauthConfig { get; set; }

        /// <summary>Optional. Configuration for the http and git proxy features.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("proxyConfig")]
        public virtual ProxyConfig ProxyConfig { get; set; }

        /// <summary>Output only. A system-assigned unique identifier for the Account Connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The timestamp when the accountConnector was updated.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }
    }

    /// <summary>Request message for AddGitRepositoryLinkPullRequestComment.</summary>
    public class AddGitRepositoryLinkPullRequestCommentRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The comment to add.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("comment")]
        public virtual PullRequestComment Comment { get; set; }

        /// <summary>Required. The ID of the Pull Request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pullRequestId")]
        public virtual string PullRequestId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for AddGitRepositoryLinkPullRequestReviewComment.</summary>
    public class AddGitRepositoryLinkPullRequestReviewCommentRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The review comment to add. Input fields used: `body`, `path`, `first_line`, `last_line`, `side`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("comment")]
        public virtual PullRequestReviewComment Comment { get; set; }

        /// <summary>
        /// Optional. The SHA of a commit in the pull request to comment on. If not specified, defaults to the HEAD
        /// commit of the pull request. Set this only to comment on a specific, known commit in the pull request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitId")]
        public virtual string CommitId { get; set; }

        /// <summary>Required. The ID of the Pull Request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pullRequestId")]
        public virtual string PullRequestId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AppHubService represents the App Hub Service.</summary>
    public class AppHubService : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Output only. Immutable. The name of the App Hub Service. Format:
        /// `projects/{project}/locations/{location}/applications/{application}/services/{service}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apphubService")]
        public virtual string ApphubService { get; set; }

        /// <summary>Output only. The criticality of the App Hub Service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("criticality")]
        public virtual string Criticality { get; set; }

        /// <summary>Output only. The environment of the App Hub Service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("environment")]
        public virtual string Environment { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AppHubWorkload represents the App Hub Workload.</summary>
    public class AppHubWorkload : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The criticality of the App Hub Workload.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("criticality")]
        public virtual string Criticality { get; set; }

        /// <summary>Output only. The environment of the App Hub Workload.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("environment")]
        public virtual string Environment { get; set; }

        /// <summary>
        /// Required. Output only. Immutable. The name of the App Hub Workload. Format:
        /// `projects/{project}/locations/{location}/applications/{application}/workloads/{workload}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workload")]
        public virtual string Workload { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The artifact config of the artifact that is deployed.</summary>
    public class ArtifactConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Set if the artifact metadata is stored in Artifact analysis.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleArtifactAnalysis")]
        public virtual GoogleArtifactAnalysis GoogleArtifactAnalysis { get; set; }

        /// <summary>Optional. Set if the artifact is stored in Artifact registry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleArtifactRegistry")]
        public virtual GoogleArtifactRegistry GoogleArtifactRegistry { get; set; }

        /// <summary>
        /// Required. Immutable. The URI of the artifact that is deployed. e.g.
        /// `us-docker.pkg.dev/my-project/my-repo/image`. The URI does not include the tag / digest because it captures
        /// a lineage of artifacts.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The ArtifactDeployment resource represents the deployment of the artifact within the InsightsConfig resource.
    /// </summary>
    public class ArtifactDeployment : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The artifact alias in the deployment spec, with Tag/SHA. e.g.
        /// us-docker.pkg.dev/my-project/my-repo/image:1.0.0
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("artifactAlias")]
        public virtual string ArtifactAlias { get; set; }

        /// <summary>Output only. The artifact that is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("artifactReference")]
        public virtual string ArtifactReference { get; set; }

        /// <summary>
        /// Output only. The summary of container status of the artifact deployment. Format as
        /// `ContainerStatusState-Reason : restartCount` e.g. "Waiting-ImagePullBackOff : 3"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerStatusSummary")]
        public virtual string ContainerStatusSummary { get; set; }

        private string _deployTimeRaw;

        private object _deployTime;

        /// <summary>Output only. The time at which the deployment was deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deployTime")]
        public virtual string DeployTimeRaw
        {
            get => _deployTimeRaw;
            set
            {
                _deployTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _deployTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DeployTimeDateTimeOffset instead.")]
        public virtual object DeployTime
        {
            get => _deployTime;
            set
            {
                _deployTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _deployTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="DeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DeployTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DeployTimeRaw);
            set => DeployTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Unique identifier of `ArtifactDeployment`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>
        /// Output only. The URIs of the source code, if available. For Cloud Run source deploy for example:
        /// `gs://my-bucket/my-folder/1234567890.abcde-fdbe.zip#1234567890`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceCodeUris")]
        public virtual System.Collections.Generic.IList<string> SourceCodeUris { get; set; }

        /// <summary>
        /// Output only. The source commits at which this artifact was built. Extracted from provenance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceCommitUris")]
        public virtual System.Collections.Generic.IList<string> SourceCommitUris { get; set; }

        private string _undeployTimeRaw;

        private object _undeployTime;

        /// <summary>
        /// Output only. The time at which the deployment was undeployed, all artifacts are considered undeployed once
        /// this time is set.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("undeployTime")]
        public virtual string UndeployTimeRaw
        {
            get => _undeployTimeRaw;
            set
            {
                _undeployTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _undeployTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UndeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UndeployTimeDateTimeOffset instead.")]
        public virtual object UndeployTime
        {
            get => _undeployTime;
            set
            {
                _undeployTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _undeployTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UndeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UndeployTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UndeployTimeRaw);
            set => UndeployTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Basic authentication with username and password.</summary>
    public class BasicAuthentication : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The password SecretManager secret version to authenticate as.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("passwordSecretVersion")]
        public virtual string PasswordSecretVersion { get; set; }

        /// <summary>Required. The username to authenticate as.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Bearer token authentication with a token.</summary>
    public class BearerTokenAuthentication : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The token SecretManager secret version to authenticate as.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tokenSecretVersion")]
        public virtual string TokenSecretVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for connections to an instance of Bitbucket Cloud.</summary>
    public class BitbucketCloudConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. An access token with the minimum `repository`, `pullrequest` and `webhook` scope access. It can
        /// either be a workspace, project or repository access token. This is needed to create webhooks. It's
        /// recommended to use a system account to generate these credentials.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizerCredential")]
        public virtual UserCredential AuthorizerCredential { get; set; }

        /// <summary>
        /// Required. An access token with the minimum `repository` access. It can either be a workspace, project or
        /// repository access token. It's recommended to use a system account to generate the credentials.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readAuthorizerCredential")]
        public virtual UserCredential ReadAuthorizerCredential { get; set; }

        /// <summary>
        /// Required. Immutable. SecretManager resource containing the webhook secret used to verify webhook events,
        /// formatted as `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if regional
        /// secrets are supported in that location). This is used to validate and create webhooks.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webhookSecretSecretVersion")]
        public virtual string WebhookSecretSecretVersion { get; set; }

        /// <summary>Required. The Bitbucket Cloud Workspace ID to be connected to Google Cloud Platform.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workspace")]
        public virtual string Workspace { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for connections to an instance of Bitbucket Data Center.</summary>
    public class BitbucketDataCenterConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. An http access token with the minimum `Repository admin` scope access. This is needed to create
        /// webhooks. It's recommended to use a system account to generate these credentials.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizerCredential")]
        public virtual UserCredential AuthorizerCredential { get; set; }

        /// <summary>Required. The URI of the Bitbucket Data Center host this connection is for.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostUri")]
        public virtual string HostUri { get; set; }

        /// <summary>
        /// Required. An http access token with the minimum `Repository read` access. It's recommended to use a system
        /// account to generate the credentials.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readAuthorizerCredential")]
        public virtual UserCredential ReadAuthorizerCredential { get; set; }

        /// <summary>Output only. Version of the Bitbucket Data Center server running on the `host_uri`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverVersion")]
        public virtual string ServerVersion { get; set; }

        /// <summary>
        /// Optional. Configuration for using Service Directory to privately connect to a Bitbucket Data Center
        /// instance. This should only be set if the Bitbucket Data Center is hosted on-premises and not reachable by
        /// public internet. If this field is left empty, calls to the Bitbucket Data Center will be made over the
        /// public internet.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceDirectoryConfig")]
        public virtual ServiceDirectoryConfig ServiceDirectoryConfig { get; set; }

        /// <summary>
        /// Optional. SSL certificate authority to trust when making requests to Bitbucket Data Center.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslCaCertificate")]
        public virtual string SslCaCertificate { get; set; }

        /// <summary>
        /// Required. Immutable. SecretManager resource containing the webhook secret used to verify webhook events,
        /// formatted as `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if regional
        /// secrets are supported in that location). This is used to validate webhooks.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webhookSecretSecretVersion")]
        public virtual string WebhookSecretSecretVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>BlameRange represents blame information for a range of lines.</summary>
    public class BlameRange : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The commit metadata for this line range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commit")]
        public virtual SCMCommit Commit { get; set; }

        /// <summary>The 1-indexed starting line number of the range (inclusive).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstLine")]
        public virtual System.Nullable<int> FirstLine { get; set; }

        /// <summary>The 1-indexed ending line number of the range (inclusive).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastLine")]
        public virtual System.Nullable<int> LastLine { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The request message for Operations.CancelOperation.</summary>
    public class CancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing Connection object</summary>
    public class Connection : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Allows clients to store small amounts of arbitrary data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>Configuration for connections to an instance of Bitbucket Clouds.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bitbucketCloudConfig")]
        public virtual BitbucketCloudConfig BitbucketCloudConfig { get; set; }

        /// <summary>Configuration for connections to an instance of Bitbucket Data Center.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bitbucketDataCenterConfig")]
        public virtual BitbucketDataCenterConfig BitbucketDataCenterConfig { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Create timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Optional. The crypto key configuration. This field is used by the Customer-Managed Encryption Keys (CMEK)
        /// feature.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cryptoKeyConfig")]
        public virtual CryptoKeyConfig CryptoKeyConfig { get; set; }

        private string _deleteTimeRaw;

        private object _deleteTime;

        /// <summary>Output only. Delete timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deleteTime")]
        public virtual string DeleteTimeRaw
        {
            get => _deleteTimeRaw;
            set
            {
                _deleteTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _deleteTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DeleteTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DeleteTimeDateTimeOffset instead.")]
        public virtual object DeleteTime
        {
            get => _deleteTime;
            set
            {
                _deleteTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _deleteTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="DeleteTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DeleteTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DeleteTimeRaw);
            set => DeleteTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Optional. If disabled is set to true, functionality is disabled for this connection. Repository based API
        /// methods and webhooks processing for repositories in this connection will be disabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>
        /// Optional. This checksum is computed by the server based on the value of other fields, and may be sent on
        /// update and delete requests to ensure the client has an up-to-date value before proceeding.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Optional. Configuration for the Git proxy feature. Enabling the Git proxy allows clients to perform Git
        /// operations on the repositories linked in the connection. [Learn
        /// more](https://docs.cloud.google.com/developer-connect/docs/configure-git-proxy).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitProxyConfig")]
        public virtual GitProxyConfig GitProxyConfig { get; set; }

        /// <summary>Configuration for connections to github.com.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("githubConfig")]
        public virtual GitHubConfig GithubConfig { get; set; }

        /// <summary>Configuration for connections to an instance of GitHub Enterprise.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("githubEnterpriseConfig")]
        public virtual GitHubEnterpriseConfig GithubEnterpriseConfig { get; set; }

        /// <summary>Configuration for connections to gitlab.com.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitlabConfig")]
        public virtual GitLabConfig GitlabConfig { get; set; }

        /// <summary>Configuration for connections to an instance of GitLab Enterprise.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitlabEnterpriseConfig")]
        public virtual GitLabEnterpriseConfig GitlabEnterpriseConfig { get; set; }

        /// <summary>Optional. Configuration for connections to an HTTP service provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpConfig")]
        public virtual GenericHTTPEndpointConfig HttpConfig { get; set; }

        /// <summary>Output only. Installation state of the Connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installationState")]
        public virtual InstallationState InstallationState { get; set; }

        /// <summary>Optional. Labels as key value pairs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. The resource name of the connection, in the format
        /// `projects/{project}/locations/{location}/connections/{connection_id}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Set to true when the connection is being set up or updated in the background.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Configuration for connections to an instance of Secure Source Manager.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secureSourceManagerInstanceConfig")]
        public virtual SecureSourceManagerInstanceConfig SecureSourceManagerInstanceConfig { get; set; }

        /// <summary>Output only. A system-assigned unique identifier for the Connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Update timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }
    }

    /// <summary>
    /// The crypto key configuration. This field is used by the Customer-managed encryption keys (CMEK) feature.
    /// </summary>
    public class CryptoKeyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The name of the key which is used to encrypt/decrypt customer data. For key in Cloud KMS, the key
        /// should be in the format of `projects/*/locations/*/keyRings/*/cryptoKeys/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyReference")]
        public virtual string KeyReference { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for a customized OAuth config.</summary>
    public class CustomOAuthConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Immutable. The OAuth2 authorization server URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authUri")]
        public virtual string AuthUri { get; set; }

        /// <summary>Required. The client ID of the OAuth application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientId")]
        public virtual string ClientId { get; set; }

        /// <summary>
        /// Required. Input only. The client secret of the OAuth application. It will be provided as plain text, but
        /// encrypted and stored in developer connect. As INPUT_ONLY field, it will not be included in the output.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientSecret")]
        public virtual string ClientSecret { get; set; }

        /// <summary>Required. The host URI of the OAuth application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostUri")]
        public virtual string HostUri { get; set; }

        /// <summary>Optional. Disable PKCE for this OAuth config. PKCE is enabled by default.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pkceDisabled")]
        public virtual System.Nullable<bool> PkceDisabled { get; set; }

        /// <summary>Required. The type of the SCM provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scmProvider")]
        public virtual string ScmProvider { get; set; }

        /// <summary>Required. The scopes to be requested during OAuth.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scopes")]
        public virtual System.Collections.Generic.IList<string> Scopes { get; set; }

        /// <summary>Output only. SCM server version installed at the host URI.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverVersion")]
        public virtual string ServerVersion { get; set; }

        /// <summary>Optional. Configuration for using Service Directory to connect to a private service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceDirectoryConfig")]
        public virtual ServiceDirectoryConfig ServiceDirectoryConfig { get; set; }

        /// <summary>Optional. SSL certificate to use for requests to a private service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslCaCertificate")]
        public virtual string SslCaCertificate { get; set; }

        /// <summary>Required. Immutable. The OAuth2 token request URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tokenUri")]
        public virtual string TokenUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The DeploymentEvent resource represents the deployment of the artifact within the InsightsConfig resource.
    /// </summary>
    public class DeploymentEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The artifact deployments of the DeploymentEvent. Each artifact deployment contains the artifact
        /// uri and the runtime configuration uri. For GKE, this would be all the containers images that are deployed in
        /// the pod.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("artifactDeployments")]
        public virtual System.Collections.Generic.IList<ArtifactDeployment> ArtifactDeployments { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The create time of the DeploymentEvent.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _deployTimeRaw;

        private object _deployTime;

        /// <summary>
        /// Output only. The time at which the DeploymentEvent was deployed. This would be the min of all
        /// ArtifactDeployment deploy_times.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deployTime")]
        public virtual string DeployTimeRaw
        {
            get => _deployTimeRaw;
            set
            {
                _deployTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _deployTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DeployTimeDateTimeOffset instead.")]
        public virtual object DeployTime
        {
            get => _deployTime;
            set
            {
                _deployTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _deployTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="DeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DeployTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DeployTimeRaw);
            set => DeployTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Identifier. The name of the DeploymentEvent. This name is provided by Developer Connect insights. Format:
        /// projects/{project}/locations/{location}/insightsConfigs/{insights_config}/deploymentEvents/{uuid}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. The runtime configurations where the DeploymentEvent happened.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("runtimeConfig")]
        public virtual RuntimeConfig RuntimeConfig { get; set; }

        /// <summary>
        /// Output only. The runtime assigned URI of the DeploymentEvent. For GKE, this is the fully qualified replica
        /// set uri. e.g.
        /// container.googleapis.com/projects/{project}/locations/{location}/clusters/{cluster}/k8s/namespaces/{namespace}/apps/replicasets/{replica-set-id}
        /// For Cloud Run, this is the revision name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("runtimeDeploymentUri")]
        public virtual string RuntimeDeploymentUri { get; set; }

        /// <summary>Output only. The state of the DeploymentEvent.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        private string _undeployTimeRaw;

        private object _undeployTime;

        /// <summary>
        /// Output only. The time at which the DeploymentEvent was undeployed, all artifacts are considered undeployed
        /// once this time is set. This would be the max of all ArtifactDeployment undeploy_times. If any
        /// ArtifactDeployment is still active (i.e. does not have an undeploy_time), this field will be empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("undeployTime")]
        public virtual string UndeployTimeRaw
        {
            get => _undeployTimeRaw;
            set
            {
                _undeployTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _undeployTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UndeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UndeployTimeDateTimeOffset instead.")]
        public virtual object UndeployTime
        {
            get => _undeployTime;
            set
            {
                _undeployTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _undeployTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UndeployTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UndeployTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UndeployTimeRaw);
            set => UndeployTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The update time of the DeploymentEvent.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for DiffGitRepositoryLinkCommit.</summary>
    public class DiffGitRepositoryLinkCommitResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The file diff extracted from the unified diff.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("files")]
        public virtual System.Collections.Generic.IList<FileDiff> Files { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A generic empty message that you can re-use to avoid defining duplicated empty messages in your APIs. A typical
    /// example is to use it as the request or the response type of an API method. For instance: service Foo { rpc
    /// Bar(google.protobuf.Empty) returns (google.protobuf.Empty); }
    /// </summary>
    public class Empty : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for representing an error from exchanging OAuth tokens.</summary>
    public class ExchangeError : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>https://datatracker.ietf.org/doc/html/rfc6749#section-5.2 - error</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>https://datatracker.ietf.org/doc/html/rfc6749#section-5.2 - error_description</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for fetching an OAuth access token.</summary>
    public class FetchAccessTokenRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for responding to getting an OAuth access token.</summary>
    public class FetchAccessTokenResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The error resulted from exchanging OAuth tokens from the service provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exchangeError")]
        public virtual ExchangeError ExchangeError { get; set; }

        private string _expirationTimeRaw;

        private object _expirationTime;

        /// <summary>Expiration timestamp. Can be empty if unknown or non-expiring.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expirationTime")]
        public virtual string ExpirationTimeRaw
        {
            get => _expirationTimeRaw;
            set
            {
                _expirationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _expirationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExpirationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExpirationTimeDateTimeOffset instead.")]
        public virtual object ExpirationTime
        {
            get => _expirationTime;
            set
            {
                _expirationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _expirationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="ExpirationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExpirationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExpirationTimeRaw);
            set => ExpirationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The scopes of the access token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scopes")]
        public virtual System.Collections.Generic.IList<string> Scopes { get; set; }

        /// <summary>The token content.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("token")]
        public virtual string Token { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response of fetching github installations.</summary>
    public class FetchGitHubInstallationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// List of installations available to the OAuth user (for github.com) or all the installations (for GitHub
        /// enterprise).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installations")]
        public virtual System.Collections.Generic.IList<Installation> Installations { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for fetching git refs.</summary>
    public class FetchGitRefsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Name of the refs fetched.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("refNames")]
        public virtual System.Collections.Generic.IList<string> RefNames { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for FetchGitRepositoryLinkCommitList.</summary>
    public class FetchGitRepositoryLinkCommitListResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of commit metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commits")]
        public virtual System.Collections.Generic.IList<SCMCommit> Commits { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for FetchGitRepositoryLinkCommit.</summary>
    public class FetchGitRepositoryLinkCommitResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The commit metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commit")]
        public virtual SCMCommit Commit { get; set; }

        /// <summary>
        /// List of file changes and patch diffs. Omitted when view is `BASIC`. Patch diffs (`FileDiff.patch`) are only
        /// populated when `path_filters` is specified in the request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("files")]
        public virtual System.Collections.Generic.IList<FileDiff> Files { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for FetchGitRepositoryLinkFileBlame.</summary>
    public class FetchGitRepositoryLinkFileBlameResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of blame ranges for the file.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ranges")]
        public virtual System.Collections.Generic.IList<BlameRange> Ranges { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for FetchGitRepositoryLinkPullRequestList.</summary>
    public class FetchGitRepositoryLinkPullRequestListResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of pull requests.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pullRequests")]
        public virtual System.Collections.Generic.IList<PullRequest> PullRequests { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for FetchLinkableGitRepositories.</summary>
    public class FetchLinkableGitRepositoriesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The git repositories that can be linked to the connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("linkableGitRepositories")]
        public virtual System.Collections.Generic.IList<LinkableGitRepository> LinkableGitRepositories { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for fetching SCM read token.</summary>
    public class FetchReadTokenRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for responding to get read token.</summary>
    public class FetchReadTokenResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _expirationTimeRaw;

        private object _expirationTime;

        /// <summary>Expiration timestamp. Can be empty if unknown or non-expiring.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expirationTime")]
        public virtual string ExpirationTimeRaw
        {
            get => _expirationTimeRaw;
            set
            {
                _expirationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _expirationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExpirationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExpirationTimeDateTimeOffset instead.")]
        public virtual object ExpirationTime
        {
            get => _expirationTime;
            set
            {
                _expirationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _expirationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="ExpirationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExpirationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExpirationTimeRaw);
            set => ExpirationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// The git_username to specify when making a git clone with the token. For example, for GitHub
        /// GitRepositoryLinks, this would be "x-access-token"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitUsername")]
        public virtual string GitUsername { get; set; }

        /// <summary>The token content.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("token")]
        public virtual string Token { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for fetching SCM read/write token.</summary>
    public class FetchReadWriteTokenRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for responding to get read/write token.</summary>
    public class FetchReadWriteTokenResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _expirationTimeRaw;

        private object _expirationTime;

        /// <summary>Expiration timestamp. Can be empty if unknown or non-expiring.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expirationTime")]
        public virtual string ExpirationTimeRaw
        {
            get => _expirationTimeRaw;
            set
            {
                _expirationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _expirationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExpirationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExpirationTimeDateTimeOffset instead.")]
        public virtual object ExpirationTime
        {
            get => _expirationTime;
            set
            {
                _expirationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _expirationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="ExpirationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExpirationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExpirationTimeRaw);
            set => ExpirationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// The git_username to specify when making a git clone with the token. For example, for GitHub
        /// GitRepositoryLinks, this would be "x-access-token"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitUsername")]
        public virtual string GitUsername { get; set; }

        /// <summary>The token content.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("token")]
        public virtual string Token { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for FetchUserRepositories.</summary>
    public class FetchUserRepositoriesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The repositories that the user can access with this account connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userRepos")]
        public virtual System.Collections.Generic.IList<UserRepository> UserRepos { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Visibility rules for individual tool parameters (fields). This allows producers to hide specific fields in
    /// tools/list and tools/call.
    /// </summary>
    public class FieldVisibility : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The visibility restriction labels for this field (comma-separated).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("restriction")]
        public virtual string Restriction { get; set; }

        /// <summary>The name of the parameter in the input_schema or output_schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selector")]
        public virtual string Selector { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for a file diff.</summary>
    public class FileDiff : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Standard unified diff patch hunk for the file. Only populated when `path_filters` is specified in the
        /// request; otherwise empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("patch")]
        public virtual string Patch { get; set; }

        /// <summary>Relative path to the file in the repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The previous path of the file. Only populated when `status` is "RENAMED".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("previousPath")]
        public virtual string PreviousPath { get; set; }

        /// <summary>Status of change: "ADDED", "MODIFIED", "REMOVED", "RENAMED".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for responding to finishing an OAuth flow.</summary>
    public class FinishOAuthResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The error resulted from exchanging OAuth tokens from the service provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exchangeError")]
        public virtual ExchangeError ExchangeError { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GKEWorkload represents the Google Kubernetes Engine runtime.</summary>
    public class GKEWorkload : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Immutable. The name of the GKE cluster. Format:
        /// `projects/{project}/locations/{location}/clusters/{cluster}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cluster")]
        public virtual string Cluster { get; set; }

        /// <summary>
        /// Output only. The name of the GKE deployment. Format:
        /// `projects/{project}/locations/{location}/clusters/{cluster}/namespaces/{namespace}/deployments/{deployment}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deployment")]
        public virtual string Deployment { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Defines the configuration for connections to an HTTP service provider.</summary>
    public class GenericHTTPEndpointConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Basic authentication with username and password.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("basicAuthentication")]
        public virtual BasicAuthentication BasicAuthentication { get; set; }

        /// <summary>Optional. Bearer token authentication with a token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bearerTokenAuthentication")]
        public virtual BearerTokenAuthentication BearerTokenAuthentication { get; set; }

        /// <summary>Required. Immutable. The service provider's https endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostUri")]
        public virtual string HostUri { get; set; }

        /// <summary>
        /// Optional. Configuration for using Service Directory to privately connect to a HTTP service provider. This
        /// should only be set if the Http service provider is hosted on-premises and not reachable by public internet.
        /// If this field is left empty, calls to the HTTP service provider will be made over the public internet.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceDirectoryConfig")]
        public virtual ServiceDirectoryConfig ServiceDirectoryConfig { get; set; }

        /// <summary>Optional. The SSL certificate to use for requests to the HTTP service provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslCaCertificate")]
        public virtual string SslCaCertificate { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for connections to github.com.</summary>
    public class GitHubConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. GitHub App installation id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstallationId")]
        public virtual System.Nullable<long> AppInstallationId { get; set; }

        /// <summary>
        /// Optional. OAuth credential of the account that authorized the GitHub App. It is recommended to use a robot
        /// account instead of a human user account. The OAuth token must be tied to the GitHub App of this config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizerCredential")]
        public virtual OAuthCredential AuthorizerCredential { get; set; }

        /// <summary>
        /// Required. Immutable. The GitHub Application that was installed to the GitHub user or organization.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("githubApp")]
        public virtual string GithubApp { get; set; }

        /// <summary>
        /// Output only. The URI to navigate to in order to manage the installation associated with this GitHubConfig.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installationUri")]
        public virtual string InstallationUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for connections to an instance of GitHub Enterprise.</summary>
    public class GitHubEnterpriseConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. ID of the GitHub App created from the manifest.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual System.Nullable<long> AppId { get; set; }

        /// <summary>Optional. ID of the installation of the GitHub App.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstallationId")]
        public virtual System.Nullable<long> AppInstallationId { get; set; }

        /// <summary>Output only. The URL-friendly name of the GitHub App.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appSlug")]
        public virtual string AppSlug { get; set; }

        /// <summary>Required. The URI of the GitHub Enterprise host this connection is for.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostUri")]
        public virtual string HostUri { get; set; }

        /// <summary>
        /// Output only. The URI to navigate to in order to manage the installation associated with this
        /// GitHubEnterpriseConfig.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installationUri")]
        public virtual string InstallationUri { get; set; }

        /// <summary>Optional. Immutable. GitHub Enterprise organization in which the GitHub App is created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("organization")]
        public virtual string Organization { get; set; }

        /// <summary>
        /// Optional. SecretManager resource containing the private key of the GitHub App, formatted as
        /// `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if regional secrets are
        /// supported in that location).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateKeySecretVersion")]
        public virtual string PrivateKeySecretVersion { get; set; }

        /// <summary>Output only. GitHub Enterprise version installed at the host_uri.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverVersion")]
        public virtual string ServerVersion { get; set; }

        /// <summary>
        /// Optional. Configuration for using Service Directory to privately connect to a GitHub Enterprise server. This
        /// should only be set if the GitHub Enterprise server is hosted on-premises and not reachable by public
        /// internet. If this field is left empty, calls to the GitHub Enterprise server will be made over the public
        /// internet.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceDirectoryConfig")]
        public virtual ServiceDirectoryConfig ServiceDirectoryConfig { get; set; }

        /// <summary>Optional. SSL certificate to use for requests to GitHub Enterprise.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslCaCertificate")]
        public virtual string SslCaCertificate { get; set; }

        /// <summary>
        /// Optional. SecretManager resource containing the webhook secret of the GitHub App, formatted as
        /// `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if regional secrets are
        /// supported in that location).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webhookSecretSecretVersion")]
        public virtual string WebhookSecretSecretVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for connections to gitlab.com.</summary>
    public class GitLabConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. A GitLab personal access token with the minimum `api` scope access and a minimum role of
        /// `maintainer`. The GitLab Projects visible to this Personal Access Token will control which Projects
        /// Developer Connect has access to.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizerCredential")]
        public virtual UserCredential AuthorizerCredential { get; set; }

        /// <summary>
        /// Required. A GitLab personal access token with the minimum `read_api` scope access and a minimum role of
        /// `reporter`. The GitLab Projects visible to this Personal Access Token will control which Projects Developer
        /// Connect has access to.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readAuthorizerCredential")]
        public virtual UserCredential ReadAuthorizerCredential { get; set; }

        /// <summary>
        /// Required. Immutable. SecretManager resource containing the webhook secret of a GitLab project, formatted as
        /// `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if regional secrets are
        /// supported in that location). This is used to validate webhooks.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webhookSecretSecretVersion")]
        public virtual string WebhookSecretSecretVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for connections to an instance of GitLab Enterprise.</summary>
    public class GitLabEnterpriseConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. A GitLab personal access token with the minimum `api` scope access and a minimum role of
        /// `maintainer`. The GitLab Projects visible to this Personal Access Token will control which Projects
        /// Developer Connect has access to.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizerCredential")]
        public virtual UserCredential AuthorizerCredential { get; set; }

        /// <summary>Required. The URI of the GitLab Enterprise host this connection is for.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostUri")]
        public virtual string HostUri { get; set; }

        /// <summary>
        /// Required. A GitLab personal access token with the minimum `read_api` scope access and a minimum role of
        /// `reporter`. The GitLab Projects visible to this Personal Access Token will control which Projects Developer
        /// Connect has access to.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readAuthorizerCredential")]
        public virtual UserCredential ReadAuthorizerCredential { get; set; }

        /// <summary>Output only. Version of the GitLab Enterprise server running on the `host_uri`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverVersion")]
        public virtual string ServerVersion { get; set; }

        /// <summary>
        /// Optional. Configuration for using Service Directory to privately connect to a GitLab Enterprise instance.
        /// This should only be set if the GitLab Enterprise server is hosted on-premises and not reachable by public
        /// internet. If this field is left empty, calls to the GitLab Enterprise server will be made over the public
        /// internet.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceDirectoryConfig")]
        public virtual ServiceDirectoryConfig ServiceDirectoryConfig { get; set; }

        /// <summary>
        /// Optional. SSL Certificate Authority certificate to use for requests to GitLab Enterprise instance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslCaCertificate")]
        public virtual string SslCaCertificate { get; set; }

        /// <summary>
        /// Required. Immutable. SecretManager resource containing the webhook secret of a GitLab project, formatted as
        /// `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if regional secrets are
        /// supported in that location). This is used to validate webhooks.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webhookSecretSecretVersion")]
        public virtual string WebhookSecretSecretVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration for proxies. For legacy reasons, this message is named `GitProxyConfig`, but it includes settings
    /// for both Git and HTTP proxy.
    /// </summary>
    public class GitProxyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Setting this to true allows the Git proxy to be used for performing Git operations on the
        /// repositories linked in the connection.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Output only. The base URI for the HTTP proxy endpoint. Has the format
        /// `https://{generatedID}-c-h-{shortRegion}.developerconnect.dev` Populated only when enabled is set to true.
        /// This endpoint is used by other Google services that integrate with Developer Connect.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpProxyBaseUri")]
        public virtual string HttpProxyBaseUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing the GitRepositoryLink object</summary>
    public class GitRepositoryLink : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Allows clients to store small amounts of arbitrary data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>Required. Git Clone URI.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloneUri")]
        public virtual string CloneUri { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Create timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _deleteTimeRaw;

        private object _deleteTime;

        /// <summary>Output only. Delete timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deleteTime")]
        public virtual string DeleteTimeRaw
        {
            get => _deleteTimeRaw;
            set
            {
                _deleteTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _deleteTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DeleteTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DeleteTimeDateTimeOffset instead.")]
        public virtual object DeleteTime
        {
            get => _deleteTime;
            set
            {
                _deleteTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _deleteTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="DeleteTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DeleteTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DeleteTimeRaw);
            set => DeleteTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Optional. This checksum is computed by the server based on the value of other fields, and may be sent on
        /// update and delete requests to ensure the client has an up-to-date value before proceeding.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Output only. URI to access the linked repository through the Git proxy. This field is only populated if the
        /// Git proxy is enabled for the connection.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitProxyUri")]
        public virtual string GitProxyUri { get; set; }

        /// <summary>Optional. Labels as key value pairs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. Resource name of the repository, in the format
        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Set to true when the connection is being set up or updated in the background.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Output only. A system-assigned unique identifier for the GitRepositoryLink.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Update timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. External ID of the webhook created for the repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webhookId")]
        public virtual string WebhookId { get; set; }
    }

    /// <summary>Google Artifact Analysis configurations.</summary>
    public class GoogleArtifactAnalysis : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The project id of the project where the provenance is stored.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Google Artifact Registry configurations.</summary>
    public class GoogleArtifactRegistry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Immutable. The name of the artifact registry package.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("artifactRegistryPackage")]
        public virtual string ArtifactRegistryPackage { get; set; }

        /// <summary>Required. The host project of Artifact Registry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GoogleCloudRun represents the Cloud Run runtime.</summary>
    public class GoogleCloudRun : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Immutable. The name of the Cloud Run service. Format:
        /// `projects/{project}/locations/{location}/services/{service}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceUri")]
        public virtual string ServiceUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message that represents an arbitrary HTTP body. It should only be used for payload formats that can't be
    /// represented as JSON, such as raw binary or an HTML page. This message can be used both in streaming and
    /// non-streaming API methods in the request as well as the response. It can be used as a top-level request field,
    /// which is convenient if one wants to extract parameters from either the URL or HTTP template into the request
    /// fields and also want access to the raw HTTP body. Example: message GetResourceRequest { // A unique request id.
    /// string request_id = 1; // The raw HTTP body is bound to this field. google.api.HttpBody http_body = 2; } service
    /// ResourceService { rpc GetResource(GetResourceRequest) returns (google.api.HttpBody); rpc
    /// UpdateResource(google.api.HttpBody) returns (google.protobuf.Empty); } Example with streaming methods: service
    /// CaldavService { rpc GetCalendar(stream google.api.HttpBody) returns (stream google.api.HttpBody); rpc
    /// UpdateCalendar(stream google.api.HttpBody) returns (stream google.api.HttpBody); } Use of this type only changes
    /// how the request and response bodies are handled, all other features will continue to work unchanged.
    /// </summary>
    public class HttpBody : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The HTTP Content-Type header value specifying the content type of the body.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentType")]
        public virtual string ContentType { get; set; }

        /// <summary>The HTTP request/response body as raw binary.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("data")]
        public virtual string Data { get; set; }

        /// <summary>
        /// Application specific response metadata. Must be set in the first response for streaming APIs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual System.Collections.Generic.IList<System.Collections.Generic.IDictionary<string, object>> Extensions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The InsightsConfig resource is the core configuration object to capture events from your Software Development
    /// Lifecycle. It acts as the central hub for managing how Developer Connect understands your application, its
    /// runtime environments, and the artifacts deployed within them.
    /// </summary>
    public class InsightsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. User specified annotations. See https://google.aip.dev/148#annotations for more details such as
        /// format and size limitations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>
        /// Optional. The name of the App Hub Application. Format:
        /// projects/{project}/locations/{location}/applications/{application}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appHubApplication")]
        public virtual string AppHubApplication { get; set; }

        /// <summary>Optional. The artifact configurations of the artifacts that are deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("artifactConfigs")]
        public virtual System.Collections.Generic.IList<ArtifactConfig> ArtifactConfigs { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Create timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. Any errors that occurred while setting up the InsightsConfig. Each error will be in the format:
        /// `field_name: error_message`, e.g. GetAppHubApplication: Permission denied while getting App Hub application.
        /// Please grant permissions to the P4SA.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<Status> Errors { get; set; }

        /// <summary>Optional. Set of labels associated with an InsightsConfig.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. The name of the InsightsConfig. Format:
        /// projects/{project}/locations/{location}/insightsConfigs/{insightsConfig}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Optional. The projects to track with the InsightsConfig.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projects")]
        public virtual Projects Projects { get; set; }

        /// <summary>
        /// Output only. Reconciling (https://google.aip.dev/128#reconciliation). Set to true if the current state of
        /// InsightsConfig does not match the user's intended state, and the service is actively updating the resource
        /// to reconcile them. This can happen due to user-triggered updates or system actions like failover or
        /// maintenance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Output only. The runtime configurations where the application is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("runtimeConfigs")]
        public virtual System.Collections.Generic.IList<RuntimeConfig> RuntimeConfigs { get; set; }

        /// <summary>Optional. Output only. The state of the InsightsConfig.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Update timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an installation of the GitHub App.</summary>
    public class Installation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>ID of the installation in GitHub.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual System.Nullable<long> Id { get; set; }

        /// <summary>Name of the GitHub user or organization that owns this installation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Either "user" or "organization".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Describes stage and necessary actions to be taken by the user to complete the installation. Used for GitHub and
    /// GitHub Enterprise based connections.
    /// </summary>
    public class InstallationState : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Link to follow for next action. Empty string if the installation is already complete.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("actionUri")]
        public virtual string ActionUri { get; set; }

        /// <summary>
        /// Output only. Message of what the user should do next to continue the installation. Empty string if the
        /// installation is already complete.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>Output only. Current step of the installation process.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stage")]
        public virtual string Stage { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>LinkableGitRepository represents a git repository that can be linked to a connection.</summary>
    public class LinkableGitRepository : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The clone uri of the repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloneUri")]
        public virtual string CloneUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing AccountConnectors</summary>
    public class ListAccountConnectorsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of AccountConnectors</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("accountConnectors")]
        public virtual System.Collections.Generic.IList<AccountConnector> AccountConnectors { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing Connections</summary>
    public class ListConnectionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of Connections.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connections")]
        public virtual System.Collections.Generic.IList<Connection> Connections { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to listing DeploymentEvents.</summary>
    public class ListDeploymentEventsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of DeploymentEvents.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deploymentEvents")]
        public virtual System.Collections.Generic.IList<DeploymentEvent> DeploymentEvents { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing GitRepositoryLinks</summary>
    public class ListGitRepositoryLinksResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of GitRepositoryLinks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitRepositoryLinks")]
        public virtual System.Collections.Generic.IList<GitRepositoryLink> GitRepositoryLinks { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request for response to listing InsightsConfigs.</summary>
    public class ListInsightsConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of InsightsConfigs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insightsConfigs")]
        public virtual System.Collections.Generic.IList<InsightsConfig> InsightsConfigs { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The response message for Locations.ListLocations.</summary>
    public class ListLocationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of locations that matches the specified filter in the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<Location> Locations { get; set; }

        /// <summary>The standard List next-page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The response message for Operations.ListOperations.</summary>
    public class ListOperationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The standard List next-page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>A list of operations that matches the specified filter in the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operations")]
        public virtual System.Collections.Generic.IList<Operation> Operations { get; set; }

        /// <summary>
        /// Unordered list. Unreachable resources. Populated when the request sets
        /// `ListOperationsRequest.return_partial_success` and reads across collections. For example, when attempting to
        /// list all resources across all supported locations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing Users</summary>
    public class ListUsersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The list of Users</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("users")]
        public virtual System.Collections.Generic.IList<User> Users { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A resource that represents a Google Cloud location.</summary>
    public class Location : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The friendly name for this location, typically a nearby city name. For example, "Tokyo".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Cross-service attributes for the location. For example {"cloud.googleapis.com/region": "us-east1"}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>The canonical id for this location. For example: `"us-east1"`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locationId")]
        public virtual string LocationId { get; set; }

        /// <summary>Service-specific metadata. For example the available capacity at the given location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual System.Collections.Generic.IDictionary<string, object> Metadata { get; set; }

        /// <summary>
        /// Resource name for the location, which may vary between implementations. For example:
        /// `"projects/example-project/locations/us-east1"`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Profile describing the visibility restriction of an MCP tool. Key:
    /// "google.com/tool.profiles/visibility.restriction"
    /// </summary>
    public class McpToolVisibility : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of field-level visibility restrictions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fieldVisibility")]
        public virtual System.Collections.Generic.IList<FieldVisibility> FieldVisibility { get; set; }

        /// <summary>
        /// The strategy used to enforce visibility restrictions. DO NOT USE. This field is not yet implemented.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("visibilityEnforcementStrategy")]
        public virtual string VisibilityEnforcementStrategy { get; set; }

        /// <summary>
        /// The visibility restriction labels for the tool itself (e.g., "PRODUCER_DEFINED_PREVIEW"). Multiple labels
        /// can be provided as a comma-separated string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("visibilityRestriction")]
        public virtual string VisibilityRestriction { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for modifying SCM Pull Request.</summary>
    public class ModifyGitRepositoryLinkPullRequestRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The target branch to merge into.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("baseRef")]
        public virtual string BaseRef { get; set; }

        /// <summary>Optional. The body description of the Pull Request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual string Body { get; set; }

        /// <summary>Required. The SCM-specific pull request identifier (for example, "45").</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pullRequestId")]
        public virtual string PullRequestId { get; set; }

        /// <summary>Optional. The state of the Pull Request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Optional. The title of the Pull Request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual string Title { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents an OAuth token of the account that authorized the Connection, and associated metadata.
    /// </summary>
    public class OAuthCredential : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. A SecretManager resource containing the OAuth token that authorizes the connection. Format:
        /// `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if regional secrets are
        /// supported in that location).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthTokenSecretVersion")]
        public virtual string OauthTokenSecretVersion { get; set; }

        /// <summary>Output only. The username associated with this token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for opening SCM Pull Request.</summary>
    public class OpenGitRepositoryLinkPullRequestRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The Pull Request details to open. Input fields used: title, body, head_ref, base_ref,
        /// source_branch_deletion_policy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pullRequest")]
        public virtual PullRequest PullRequest { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>This resource represents a long-running operation that is the result of a network API call.</summary>
    public class Operation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// If the value is `false`, it means the operation is still in progress. If `true`, the operation is completed,
        /// and either `error` or `response` is available.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("done")]
        public virtual System.Nullable<bool> Done { get; set; }

        /// <summary>The error result of the operation in case of failure or cancellation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual Status Error { get; set; }

        /// <summary>
        /// Service-specific metadata associated with the operation. It typically contains progress information and
        /// common metadata such as create time. Some services might not provide such metadata. Any method that returns
        /// a long-running operation should document the metadata type, if any.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual System.Collections.Generic.IDictionary<string, object> Metadata { get; set; }

        /// <summary>
        /// The server-assigned name, which is only unique within the same service that originally returns it. If you
        /// use the default HTTP mapping, the `name` should be a resource name ending with `operations/{unique_id}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// The normal, successful response of the operation. If the original method returns no data on success, such as
        /// `Delete`, the response is `google.protobuf.Empty`. If the original method is standard
        /// `Get`/`Create`/`Update`, the response should be the resource. For other methods, the response should have
        /// the type `XxxResponse`, where `Xxx` is the original method name. For example, if the original method name is
        /// `TakeSnapshot()`, the inferred response type is `TakeSnapshotResponse`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("response")]
        public virtual System.Collections.Generic.IDictionary<string, object> Response { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the metadata of the long-running operation.</summary>
    public class OperationMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. API version used to start the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiVersion")]
        public virtual string ApiVersion { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the operation was created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _endTimeRaw;

        private object _endTime;

        /// <summary>Output only. The time the operation finished running.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endTime")]
        public virtual string EndTimeRaw
        {
            get => _endTimeRaw;
            set
            {
                _endTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _endTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="EndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use EndTimeDateTimeOffset instead.")]
        public virtual object EndTime
        {
            get => _endTime;
            set
            {
                _endTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _endTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="EndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? EndTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(EndTimeRaw);
            set => EndTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. Identifies whether the user has requested cancellation of the operation. Operations that have
        /// been cancelled successfully have google.longrunning.Operation.error value with a google.rpc.Status.code of
        /// 1, corresponding to `Code.CANCELLED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestedCancellation")]
        public virtual System.Nullable<bool> RequestedCancellation { get; set; }

        /// <summary>Output only. Human-readable status of the operation, if any.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statusMessage")]
        public virtual string StatusMessage { get; set; }

        /// <summary>Output only. Server-defined resource path for the target of the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual string Target { get; set; }

        /// <summary>Output only. Name of the verb executed by the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verb")]
        public virtual string Verb { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RPC request object accepted by the ProcessBitbucketCloudWebhook RPC method.</summary>
    public class ProcessBitbucketCloudWebhookRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. HTTP request body.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual HttpBody Body { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RPC request object accepted by the ProcessBitbucketDataCenterWebhook RPC method.</summary>
    public class ProcessBitbucketDataCenterWebhookRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. HTTP request body.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual HttpBody Body { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RPC request object accepted by the ProcessGitHubEnterpriseWebhook RPC method.</summary>
    public class ProcessGitHubEnterpriseWebhookRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. HTTP request body.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual HttpBody Body { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RPC request object accepted by the ProcessGitLabEnterpriseWebhook RPC method.</summary>
    public class ProcessGitLabEnterpriseWebhookRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. HTTP request body.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual HttpBody Body { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RPC request object accepted by the ProcessGitLabWebhook RPC method.</summary>
    public class ProcessGitLabWebhookRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. HTTP request body.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual HttpBody Body { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Projects represents the projects to track with the InsightsConfig.</summary>
    public class Projects : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The project IDs. Format: {project}</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectIds")]
        public virtual System.Collections.Generic.IList<string> ProjectIds { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ProviderOAuthConfig is the OAuth config for a provider.</summary>
    public class ProviderOAuthConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. User selected scopes to apply to the Oauth config In the event of changing scopes, user records
        /// under AccountConnector will be deleted and users will re-auth again.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scopes")]
        public virtual System.Collections.Generic.IList<string> Scopes { get; set; }

        /// <summary>Optional. Immutable. Developer Connect provided OAuth.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("systemProviderId")]
        public virtual string SystemProviderId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The proxy configuration.</summary>
    public class ProxyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Setting this to true allows the git and http proxies to perform actions on behalf of the user
        /// configured under the account connector.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Output only. The base URI for the HTTP proxy endpoint. Has the format
        /// `https://{generatedID}-a-h-{shortRegion}.developerconnect.dev` Populated only when `enabled` is set to
        /// `true`. This endpoint is used by other Google services that integrate with Developer Connect.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpProxyBaseUri")]
        public virtual string HttpProxyBaseUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message representing a SCM Pull Request.</summary>
    public class PullRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The username of the author.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual string Author { get; set; }

        /// <summary>Required. The name of the target (base) branch that the changes are merged into.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("baseRef")]
        public virtual string BaseRef { get; set; }

        /// <summary>
        /// Output only. The base commit SHA. For GitHub and GitHub Enterprise, this is the tip of the base branch
        /// recorded on the pull request. For GitLab and GitLab Enterprise, this is the merge-base commit and may be
        /// empty in list responses or while diff references are still being computed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("baseSha")]
        public virtual string BaseSha { get; set; }

        /// <summary>Optional. The body description of the PR.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual string Body { get; set; }

        private string _closeTimeRaw;

        private object _closeTime;

        /// <summary>Output only. When the PR was closed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("closeTime")]
        public virtual string CloseTimeRaw
        {
            get => _closeTimeRaw;
            set
            {
                _closeTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _closeTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CloseTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CloseTimeDateTimeOffset instead.")]
        public virtual object CloseTime
        {
            get => _closeTime;
            set
            {
                _closeTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _closeTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CloseTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CloseTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CloseTimeRaw);
            set => CloseTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. When the PR was created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _declineTimeRaw;

        private object _declineTime;

        /// <summary>
        /// Output only. When the PR was declined. Only set for SCM providers that support declining pull requests.
        /// Never set for GitHub, GitHub Enterprise, GitLab, or GitLab Enterprise, where a pull request closed without
        /// being merged is `CLOSED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("declineTime")]
        public virtual string DeclineTimeRaw
        {
            get => _declineTimeRaw;
            set
            {
                _declineTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _declineTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DeclineTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DeclineTimeDateTimeOffset instead.")]
        public virtual object DeclineTime
        {
            get => _declineTime;
            set
            {
                _declineTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _declineTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="DeclineTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DeclineTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DeclineTimeRaw);
            set => DeclineTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. Whether the Pull Request is a draft. Ignored by `OpenGitRepositoryLinkPullRequest`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("draft")]
        public virtual System.Nullable<bool> Draft { get; set; }

        /// <summary>Required. The name of the source (head) branch that contains the changes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("headRef")]
        public virtual string HeadRef { get; set; }

        /// <summary>Output only. The commit SHA of the head (source) branch tip.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("headSha")]
        public virtual string HeadSha { get; set; }

        /// <summary>Output only. The HTML URL of the pull request on the SCM provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("htmlUrl")]
        public virtual string HtmlUrl { get; set; }

        /// <summary>
        /// Optional. The ID of the PR, assigned by the SCM provider (for example, "45"). Ignored by
        /// `OpenGitRepositoryLinkPullRequest`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        private string _mergeTimeRaw;

        private object _mergeTime;

        /// <summary>Output only. When the PR was merged.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mergeTime")]
        public virtual string MergeTimeRaw
        {
            get => _mergeTimeRaw;
            set
            {
                _mergeTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _mergeTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="MergeTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use MergeTimeDateTimeOffset instead.")]
        public virtual object MergeTime
        {
            get => _mergeTime;
            set
            {
                _mergeTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _mergeTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="MergeTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? MergeTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(MergeTimeRaw);
            set => MergeTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The mergeability state of the pull request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mergeability")]
        public virtual string Mergeability { get; set; }

        /// <summary>
        /// Optional. Policy for deleting the source branch when the Pull Request is merged. Currently supported only
        /// for GitLab and GitLab Enterprise; ignored when opening a Pull Request on other providers, and left
        /// `SOURCE_BRANCH_DELETION_POLICY_UNSPECIFIED` in responses when not populated by the provider. If
        /// `SOURCE_BRANCH_DELETION_POLICY_UNSPECIFIED` when opening a Pull Request, the upstream repository's default
        /// setting is used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceBranchDeletionPolicy")]
        public virtual string SourceBranchDeletionPolicy { get; set; }

        /// <summary>Output only. The current state of the PR.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Required. The title of the PR.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual string Title { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. When the PR was updated.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message representing a SCM Pull Request Comment.</summary>
    public class PullRequestComment : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The username of the author.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual string Author { get; set; }

        /// <summary>Required. The body of the comment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual string Body { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. When the comment was created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The ID of the comment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. When the comment was updated.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message representing a SCM Pull Request Review Comment (inline on diff).</summary>
    public class PullRequestReviewComment : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The username of the author.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual string Author { get; set; }

        /// <summary>Required. The body of the comment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("body")]
        public virtual string Body { get; set; }

        /// <summary>
        /// Output only. The commit SHA the comment was actually applied to. Ignored in requests; to choose the commit
        /// to comment on, set `AddGitRepositoryLinkPullRequestReviewCommentRequest.commit_id` or
        /// `BatchAddGitRepositoryLinkPullRequestReviewCommentsRequest.commit_id`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitId")]
        public virtual string CommitId { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. When the comment was created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Optional. The first line of the comment range (inclusive). If not specified, the comment applies only to the
        /// `last_line`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstLine")]
        public virtual System.Nullable<int> FirstLine { get; set; }

        /// <summary>Output only. The ID of the comment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>
        /// Optional. The last line of the comment range (inclusive). If `first_line` is not specified, the comment
        /// applies only to this line. Required when adding a new review comment on a diff.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastLine")]
        public virtual System.Nullable<int> LastLine { get; set; }

        /// <summary>
        /// Optional. The file path to comment on. Required when adding a new review comment on a diff.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>Optional. The side of the diff to comment on. Defaults to HEAD.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("side")]
        public virtual string Side { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. When the comment was updated.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateTime")]
        public virtual string UpdateTimeRaw
        {
            get => _updateTimeRaw;
            set
            {
                _updateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdateTimeDateTimeOffset instead.")]
        public virtual object UpdateTime
        {
            get => _updateTime;
            set
            {
                _updateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updateTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdateTimeRaw);
            set => UpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RuntimeConfig represents the runtimes where the application is deployed.</summary>
    public class RuntimeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. App Hub Service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appHubService")]
        public virtual AppHubService AppHubService { get; set; }

        /// <summary>Output only. App Hub Workload.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appHubWorkload")]
        public virtual AppHubWorkload AppHubWorkload { get; set; }

        /// <summary>Output only. Google Kubernetes Engine runtime.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeWorkload")]
        public virtual GKEWorkload GkeWorkload { get; set; }

        /// <summary>Output only. Cloud Run runtime.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleCloudRun")]
        public virtual GoogleCloudRun GoogleCloudRun { get; set; }

        /// <summary>Output only. The state of the Runtime.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Required. Immutable. The URI of the runtime configuration. For GKE, this is the cluster name. For Cloud Run,
        /// this is the service name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SCMCommit represents commit metadata.</summary>
    public class SCMCommit : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The author's display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual string Author { get; set; }

        /// <summary>The author's email address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorEmail")]
        public virtual string AuthorEmail { get; set; }

        private string _commitTimeRaw;

        private object _commitTime;

        /// <summary>Timestamp when the commit was authored.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitTime")]
        public virtual string CommitTimeRaw
        {
            get => _commitTimeRaw;
            set
            {
                _commitTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _commitTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CommitTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CommitTimeDateTimeOffset instead.")]
        public virtual object CommitTime
        {
            get => _commitTime;
            set
            {
                _commitTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _commitTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CommitTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CommitTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CommitTimeRaw);
            set => CommitTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Commit message text.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>Full 40-character SCM commit SHA.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sha")]
        public virtual string Sha { get; set; }

        /// <summary>The SCM provider's HTML URL link for this commit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("url")]
        public virtual string Url { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for connections to Secure Source Manager instance</summary>
    public class SecureSourceManagerInstanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Immutable. Secure Source Manager instance resource, formatted as
        /// `projects/*/locations/*/instances/*`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instance")]
        public virtual string Instance { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ServiceDirectoryConfig represents Service Directory configuration for a connection.</summary>
    public class ServiceDirectoryConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The Service Directory service name. Format:
        /// projects/{project}/locations/{location}/namespaces/{namespace}/services/{service}.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("service")]
        public virtual string Service { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for responding to starting an OAuth flow.</summary>
    public class StartOAuthResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The authorization server URL to the OAuth flow of the service provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authUri")]
        public virtual string AuthUri { get; set; }

        /// <summary>The client ID to the OAuth App of the service provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientId")]
        public virtual string ClientId { get; set; }

        /// <summary>Please refer to https://datatracker.ietf.org/doc/html/rfc7636#section-4.1</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("codeChallenge")]
        public virtual string CodeChallenge { get; set; }

        /// <summary>Please refer to https://datatracker.ietf.org/doc/html/rfc7636#section-4.2</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("codeChallengeMethod")]
        public virtual string CodeChallengeMethod { get; set; }

        /// <summary>The list of scopes requested by the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scopes")]
        public virtual System.Collections.Generic.IList<string> Scopes { get; set; }

        /// <summary>The ID of the system provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("systemProviderId")]
        public virtual string SystemProviderId { get; set; }

        /// <summary>The ticket to be used for post processing the callback from the service provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ticket")]
        public virtual string Ticket { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The `Status` type defines a logical error model that is suitable for different programming environments,
    /// including REST APIs and RPC APIs. It is used by [gRPC](https://github.com/grpc). Each `Status` message contains
    /// three pieces of data: error code, error message, and error details. You can find out more about this error model
    /// and how to work with it in the [API Design Guide](https://cloud.google.com/apis/design/errors).
    /// </summary>
    public class Status : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The status code, which should be an enum value of google.rpc.Code.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual System.Nullable<int> Code { get; set; }

        /// <summary>
        /// A list of messages that carry the error details. There is a common set of message types for APIs to use.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("details")]
        public virtual System.Collections.Generic.IList<System.Collections.Generic.IDictionary<string, object>> Details { get; set; }

        /// <summary>
        /// A developer-facing error message, which should be in English. Any user-facing error message should be
        /// localized and sent in the google.rpc.Status.details field, or localized by the client.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>User represents a user connected to the service providers through a AccountConnector.</summary>
    public class User : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp when the user was created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTimeRaw
        {
            get => _createTimeRaw;
            set
            {
                _createTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateTimeDateTimeOffset instead.")]
        public virtual object CreateTime
        {
            get => _createTime;
            set
            {
                _createTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateTimeRaw);
            set => CreateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. Developer Connect automatically converts user identity to some human readable description,
        /// e.g., email address.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        private string _lastTokenRequestTimeRaw;

        private object _lastTokenRequestTime;

        /// <summary>Output only. The timestamp when the token was last requested.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastTokenRequestTime")]
        public virtual string LastTokenRequestTimeRaw
        {
            get => _lastTokenRequestTimeRaw;
            set
            {
                _lastTokenRequestTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastTokenRequestTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastTokenRequestTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastTokenRequestTimeDateTimeOffset instead.")]
        public virtual object LastTokenRequestTime
        {
            get => _lastTokenRequestTime;
            set
            {
                _lastTokenRequestTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastTokenRequestTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastTokenRequestTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastTokenRequestTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastTokenRequestTimeRaw);
            set => LastTokenRequestTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Identifier. Resource name of the user, in the format `projects/*/locations/*/accountConnectors/*/users/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a personal access token that authorized the Connection, and associated metadata.</summary>
    public class UserCredential : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. A SecretManager resource containing the user token that authorizes the Developer Connect
        /// connection. Format: `projects/*/secrets/*/versions/*` or `projects/*/locations/*/secrets/*/versions/*` (if
        /// regional secrets are supported in that location).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userTokenSecretVersion")]
        public virtual string UserTokenSecretVersion { get; set; }

        /// <summary>Output only. The username associated with this token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A user repository that can be linked to the account connector. Consists of the repo name and the git proxy URL
    /// to forward requests to this repo.
    /// </summary>
    public class UserRepository : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The git clone URL of the repo. For example: https://github.com/myuser/myrepo.git
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloneUri")]
        public virtual string CloneUri { get; set; }

        /// <summary>Output only. The user friendly repo name (e.g., myuser/myrepo)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. The Git proxy URL for this repo. For example:
        /// https://us-west1-git.developerconnect.dev/a/my-proj/my-ac/myuser/myrepo.git. Populated only when
        /// `proxy_config.enabled` is set to `true` in the Account Connector. This URL is used by other Google services
        /// that integrate with Developer Connect.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitProxyUri")]
        public virtual string GitProxyUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
