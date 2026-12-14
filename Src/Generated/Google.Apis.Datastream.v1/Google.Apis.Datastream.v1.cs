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

namespace Google.Apis.Datastream.v1
{
    /// <summary>The Datastream Service.</summary>
    public class DatastreamService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public DatastreamService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public DatastreamService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://datastream.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://datastream.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "datastream";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Datastream API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Datastream API.</summary>
        public static class ScopeConstants
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public const string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Gets the Projects resource.</summary>
        public virtual ProjectsResource Projects { get; }
    }

    /// <summary>A base abstract class for Datastream requests.</summary>
    public abstract class DatastreamBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new DatastreamBaseServiceRequest instance.</summary>
        protected DatastreamBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes Datastream parameter list.</summary>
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
                ConnectionProfiles = new ConnectionProfilesResource(service);
                Operations = new OperationsResource(service);
                PrivateConnections = new PrivateConnectionsResource(service);
                Streams = new StreamsResource(service);
            }

            /// <summary>Gets the ConnectionProfiles resource.</summary>
            public virtual ConnectionProfilesResource ConnectionProfiles { get; }

            /// <summary>The "connectionProfiles" collection of methods.</summary>
            public class ConnectionProfilesResource
            {
                private const string Resource = "connectionProfiles";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public ConnectionProfilesResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Use this method to create a connection profile in a project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. The parent that owns the collection of ConnectionProfiles.</param>
                public virtual CreateRequest Create(Google.Apis.Datastream.v1.Data.ConnectionProfile body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Use this method to create a connection profile in a project and location.</summary>
                public class CreateRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.ConnectionProfile body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The parent that owns the collection of ConnectionProfiles.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. The connection profile identifier.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("connectionProfileId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ConnectionProfileId { get; set; }

                    /// <summary>Optional. Create the connection profile without validating it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. Only validate the connection profile, but don't create any resources. The default is
                    /// false.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.ConnectionProfile Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/connectionProfiles";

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
                        RequestParameters.Add("connectionProfileId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "connectionProfileId",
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

                /// <summary>Use this method to delete a connection profile.</summary>
                /// <param name="name">Required. The name of the connection profile resource to delete.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Use this method to delete a connection profile.</summary>
                public class DeleteRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The name of the connection profile resource to delete.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes after the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connectionProfiles/[^/]+$",
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// Use this method to discover a connection profile. The discover API call exposes the data objects and
                /// metadata belonging to the profile. Typically, a request returns children data objects of a parent
                /// data object that's optionally supplied in the request.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The parent resource of the connection profile type. Must be in the format
                /// `projects/*/locations/*`.
                /// </param>
                public virtual DiscoverRequest Discover(Google.Apis.Datastream.v1.Data.DiscoverConnectionProfileRequest body, string parent)
                {
                    return new DiscoverRequest(this.service, body, parent);
                }

                /// <summary>
                /// Use this method to discover a connection profile. The discover API call exposes the data objects and
                /// metadata belonging to the profile. Typically, a request returns children data objects of a parent
                /// data object that's optionally supplied in the request.
                /// </summary>
                public class DiscoverRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.DiscoverConnectionProfileResponse>
                {
                    /// <summary>Constructs a new Discover request.</summary>
                    public DiscoverRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.DiscoverConnectionProfileRequest body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource of the connection profile type. Must be in the format
                    /// `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.DiscoverConnectionProfileRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "discover";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/connectionProfiles:discover";

                    /// <summary>Initializes Discover parameter list.</summary>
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

                /// <summary>Use this method to get details about a connection profile.</summary>
                /// <param name="name">Required. The name of the connection profile resource to get.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Use this method to get details about a connection profile.</summary>
                public class GetRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ConnectionProfile>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The name of the connection profile resource to get.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connectionProfiles/[^/]+$",
                        });
                    }
                }

                /// <summary>Use this method to list connection profiles created in a project and location.</summary>
                /// <param name="parent">Required. The parent that owns the collection of connection profiles.</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Use this method to list connection profiles created in a project and location.</summary>
                public class ListRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ListConnectionProfilesResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. The parent that owns the collection of connection profiles.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Filter request.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Order by fields for the result.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of connection profiles to return. If unspecified, at most 50 connection
                    /// profiles will be returned. The maximum value is 1000; values above 1000 will be coerced to 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `ListConnectionProfiles` call. Provide this to
                    /// retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `ListConnectionProfiles` must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/connectionProfiles";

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

                /// <summary>Use this method to update the parameters of a connection profile.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Output only. Identifier. The resource's name.</param>
                public virtual PatchRequest Patch(Google.Apis.Datastream.v1.Data.ConnectionProfile body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Use this method to update the parameters of a connection profile.</summary>
                public class PatchRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.ConnectionProfile body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Output only. Identifier. The resource's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Optional. Update the connection profile without validating it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. Field mask is used to specify the fields to be overwritten in the ConnectionProfile
                    /// resource by the update. The fields specified in the update_mask are relative to the resource,
                    /// not the full request. A field will be overwritten if it is in the mask. If the user does not
                    /// provide a mask then all fields will be overwritten.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>
                    /// Optional. Only validate the connection profile, but don't update any resources. The default is
                    /// false.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.ConnectionProfile Body { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/connectionProfiles/[^/]+$",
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
                public virtual CancelRequest Cancel(Google.Apis.Datastream.v1.Data.CancelOperationRequest body, string name)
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
                public class CancelRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Empty>
                {
                    /// <summary>Constructs a new Cancel request.</summary>
                    public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.CancelOperationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>The name of the operation resource to be cancelled.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.CancelOperationRequest Body { get; set; }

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
                public class DeleteRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Empty>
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
                public class GetRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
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
                public class ListRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ListOperationsResponse>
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

            /// <summary>Gets the PrivateConnections resource.</summary>
            public virtual PrivateConnectionsResource PrivateConnections { get; }

            /// <summary>The "privateConnections" collection of methods.</summary>
            public class PrivateConnectionsResource
            {
                private const string Resource = "privateConnections";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public PrivateConnectionsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    Routes = new RoutesResource(service);
                }

                /// <summary>Gets the Routes resource.</summary>
                public virtual RoutesResource Routes { get; }

                /// <summary>The "routes" collection of methods.</summary>
                public class RoutesResource
                {
                    private const string Resource = "routes";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public RoutesResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>
                    /// Use this method to create a route for a private connectivity configuration in a project and
                    /// location.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">Required. The parent that owns the collection of Routes.</param>
                    public virtual CreateRequest Create(Google.Apis.Datastream.v1.Data.Route body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>
                    /// Use this method to create a route for a private connectivity configuration in a project and
                    /// location.
                    /// </summary>
                    public class CreateRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.Route body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The parent that owns the collection of Routes.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                        /// retry your request, the server will know to ignore the request if it has already been
                        /// completed. The server will guarantee that for at least 60 minutes since the first request.
                        /// For example, consider a situation where you make an initial request and the request times
                        /// out. If you make the request again with the same request ID, the server can check if
                        /// original operation with the same request ID was received, and if so, will ignore the second
                        /// request. This prevents clients from accidentally creating duplicate commitments. The request
                        /// ID must be a valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>Required. The Route identifier.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("routeId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RouteId { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Datastream.v1.Data.Route Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/routes";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/privateConnections/[^/]+$",
                            });
                            RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "requestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("routeId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "routeId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Use this method to delete a route.</summary>
                    /// <param name="name">Required. The name of the Route resource to delete.</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Use this method to delete a route.</summary>
                    public class DeleteRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The name of the Route resource to delete.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                        /// retry your request, the server will know to ignore the request if it has already been
                        /// completed. The server will guarantee that for at least 60 minutes after the first request.
                        /// For example, consider a situation where you make an initial request and the request times
                        /// out. If you make the request again with the same request ID, the server can check if
                        /// original operation with the same request ID was received, and if so, will ignore the second
                        /// request. This prevents clients from accidentally creating duplicate commitments. The request
                        /// ID must be a valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/privateConnections/[^/]+/routes/[^/]+$",
                            });
                            RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "requestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Use this method to get details about a route.</summary>
                    /// <param name="name">Required. The name of the Route resource to get.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Use this method to get details about a route.</summary>
                    public class GetRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Route>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The name of the Route resource to get.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/privateConnections/[^/]+/routes/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Use this method to list routes created for a private connectivity configuration in a project and
                    /// location.
                    /// </summary>
                    /// <param name="parent">Required. The parent that owns the collection of Routess.</param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>
                    /// Use this method to list routes created for a private connectivity configuration in a project and
                    /// location.
                    /// </summary>
                    public class ListRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ListRoutesResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>Required. The parent that owns the collection of Routess.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Filter request.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>Optional. Order by fields for the result.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. Maximum number of Routes to return. The service may return fewer than this value.
                        /// If unspecified, at most 50 Routes will be returned. The maximum value is 1000; values above
                        /// 1000 will be coerced to 1000.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `ListRoutes` call. Provide this to retrieve
                        /// the subsequent page. When paginating, all other parameters provided to `ListRoutes` must
                        /// match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/routes";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/privateConnections/[^/]+$",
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

                /// <summary>Use this method to create a private connectivity configuration.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. The parent that owns the collection of PrivateConnections.</param>
                public virtual CreateRequest Create(Google.Apis.Datastream.v1.Data.PrivateConnection body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Use this method to create a private connectivity configuration.</summary>
                public class CreateRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.PrivateConnection body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The parent that owns the collection of PrivateConnections.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. If set to true, will skip validations.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>Required. The private connectivity identifier.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("privateConnectionId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PrivateConnectionId { get; set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. When supplied with PSC Interface config, will get/create the tenant project required
                    /// for the customer to allow list and won't actually create the private connection.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.PrivateConnection Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/privateConnections";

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
                        RequestParameters.Add("force", new Google.Apis.Discovery.Parameter
                        {
                            Name = "force",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("privateConnectionId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "privateConnectionId",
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

                /// <summary>Use this method to delete a private connectivity configuration.</summary>
                /// <param name="name">Required. The name of the private connectivity configuration to delete.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Use this method to delete a private connectivity configuration.</summary>
                public class DeleteRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The name of the private connectivity configuration to delete.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, any child routes that belong to this PrivateConnection will also be
                    /// deleted.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes after the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/privateConnections/[^/]+$",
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
                    }
                }

                /// <summary>Use this method to get details about a private connectivity configuration.</summary>
                /// <param name="name">Required. The name of the private connectivity configuration to get.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Use this method to get details about a private connectivity configuration.</summary>
                public class GetRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.PrivateConnection>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The name of the private connectivity configuration to get.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/privateConnections/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Use this method to list private connectivity configurations in a project and location.
                /// </summary>
                /// <param name="parent">
                /// Required. The parent that owns the collection of private connectivity configurations.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>
                /// Use this method to list private connectivity configurations in a project and location.
                /// </summary>
                public class ListRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ListPrivateConnectionsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent that owns the collection of private connectivity configurations.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Filter request.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Order by fields for the result.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Maximum number of private connectivity configurations to return. If unspecified, at most 50
                    /// private connectivity configurations that will be returned. The maximum value is 1000; values
                    /// above 1000 will be coerced to 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `ListPrivateConnections` call. Provide this to
                    /// retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `ListPrivateConnections` must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/privateConnections";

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
            }

            /// <summary>Gets the Streams resource.</summary>
            public virtual StreamsResource Streams { get; }

            /// <summary>The "streams" collection of methods.</summary>
            public class StreamsResource
            {
                private const string Resource = "streams";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public StreamsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    Objects = new ObjectsResource(service);
                }

                /// <summary>Gets the Objects resource.</summary>
                public virtual ObjectsResource Objects { get; }

                /// <summary>The "objects" collection of methods.</summary>
                public class ObjectsResource
                {
                    private const string Resource = "objects";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public ObjectsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Use this method to get details about a stream object.</summary>
                    /// <param name="name">Required. The name of the stream object resource to get.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Use this method to get details about a stream object.</summary>
                    public class GetRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.StreamObject>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The name of the stream object resource to get.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+/objects/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Use this method to list the objects of a specific stream.</summary>
                    /// <param name="parent">Required. The parent stream that owns the collection of objects.</param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Use this method to list the objects of a specific stream.</summary>
                    public class ListRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ListStreamObjectsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>Required. The parent stream that owns the collection of objects.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. Maximum number of objects to return. Default is 50. The maximum value is 1000;
                        /// values above 1000 will be coerced to 1000.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `ListStreamObjectsRequest` call. Provide this
                        /// to retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListStreamObjectsRequest` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/objects";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+$",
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

                    /// <summary>Use this method to look up a stream object by its source object identifier.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">Required. The parent stream that owns the collection of objects.</param>
                    public virtual LookupRequest Lookup(Google.Apis.Datastream.v1.Data.LookupStreamObjectRequest body, string parent)
                    {
                        return new LookupRequest(this.service, body, parent);
                    }

                    /// <summary>Use this method to look up a stream object by its source object identifier.</summary>
                    public class LookupRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.StreamObject>
                    {
                        /// <summary>Constructs a new Lookup request.</summary>
                        public LookupRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.LookupStreamObjectRequest body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The parent stream that owns the collection of objects.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Datastream.v1.Data.LookupStreamObjectRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "lookup";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/objects:lookup";

                        /// <summary>Initializes Lookup parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Use this method to start a backfill job for the specified stream object.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="datastreamObject">
                    /// Required. The name of the stream object resource to start a backfill job for.
                    /// </param>
                    public virtual StartBackfillJobRequest StartBackfillJob(Google.Apis.Datastream.v1.Data.StartBackfillJobRequest body, string datastreamObject)
                    {
                        return new StartBackfillJobRequest(this.service, body, datastreamObject);
                    }

                    /// <summary>Use this method to start a backfill job for the specified stream object.</summary>
                    public class StartBackfillJobRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.StartBackfillJobResponse>
                    {
                        /// <summary>Constructs a new StartBackfillJob request.</summary>
                        public StartBackfillJobRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.StartBackfillJobRequest body, string datastreamObject) : base(service)
                        {
                            Object = datastreamObject;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the stream object resource to start a backfill job for.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("object", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Object { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Datastream.v1.Data.StartBackfillJobRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "startBackfillJob";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+object}:startBackfillJob";

                        /// <summary>Initializes StartBackfillJob parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("object", new Google.Apis.Discovery.Parameter
                            {
                                Name = "object",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+/objects/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Use this method to stop a backfill job for the specified stream object.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="datastreamObject">
                    /// Required. The name of the stream object resource to stop the backfill job for.
                    /// </param>
                    public virtual StopBackfillJobRequest StopBackfillJob(Google.Apis.Datastream.v1.Data.StopBackfillJobRequest body, string datastreamObject)
                    {
                        return new StopBackfillJobRequest(this.service, body, datastreamObject);
                    }

                    /// <summary>Use this method to stop a backfill job for the specified stream object.</summary>
                    public class StopBackfillJobRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.StopBackfillJobResponse>
                    {
                        /// <summary>Constructs a new StopBackfillJob request.</summary>
                        public StopBackfillJobRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.StopBackfillJobRequest body, string datastreamObject) : base(service)
                        {
                            Object = datastreamObject;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the stream object resource to stop the backfill job for.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("object", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Object { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Datastream.v1.Data.StopBackfillJobRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "stopBackfillJob";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+object}:stopBackfillJob";

                        /// <summary>Initializes StopBackfillJob parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("object", new Google.Apis.Discovery.Parameter
                            {
                                Name = "object",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+/objects/[^/]+$",
                            });
                        }
                    }
                }

                /// <summary>Use this method to create a stream.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. The parent that owns the collection of streams.</param>
                public virtual CreateRequest Create(Google.Apis.Datastream.v1.Data.Stream body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Use this method to create a stream.</summary>
                public class CreateRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.Stream body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The parent that owns the collection of streams.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Create the stream without validating it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>Required. The stream identifier.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("streamId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string StreamId { get; set; }

                    /// <summary>
                    /// Optional. Only validate the stream, but don't create any resources. The default is false.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.Stream Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/streams";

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
                        RequestParameters.Add("streamId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "streamId",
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

                /// <summary>Use this method to delete a stream.</summary>
                /// <param name="name">Required. The name of the stream resource to delete.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Use this method to delete a stream.</summary>
                public class DeleteRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The name of the stream resource to delete.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes after the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+$",
                        });
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Use this method to get details about a stream.</summary>
                /// <param name="name">Required. The name of the stream resource to get.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Use this method to get details about a stream.</summary>
                public class GetRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Stream>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The name of the stream resource to get.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+$",
                        });
                    }
                }

                /// <summary>Use this method to list streams in a project and location.</summary>
                /// <param name="parent">Required. The parent that owns the collection of streams.</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Use this method to list streams in a project and location.</summary>
                public class ListRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ListStreamsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. The parent that owns the collection of streams.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Filter request.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Order by fields for the result.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of streams to return. If unspecified, at most 50 streams will be
                    /// returned. The maximum value is 1000; values above 1000 will be coerced to 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `ListStreams` call. Provide this to retrieve the
                    /// subsequent page. When paginating, all other parameters provided to `ListStreams` must match the
                    /// call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/streams";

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

                /// <summary>Use this method to update the configuration of a stream.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Output only. Identifier. The stream's name.</param>
                public virtual PatchRequest Patch(Google.Apis.Datastream.v1.Data.Stream body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Use this method to update the configuration of a stream.</summary>
                public class PatchRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.Stream body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Output only. Identifier. The stream's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Optional. Update the stream without validating it.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>
                    /// Optional. A request ID to identify requests. Specify a unique request ID so that if you must
                    /// retry your request, the server will know to ignore the request if it has already been completed.
                    /// The server will guarantee that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if original operation with the
                    /// same request ID was received, and if so, will ignore the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. Field mask is used to specify the fields to be overwritten in the stream resource by
                    /// the update. The fields specified in the update_mask are relative to the resource, not the full
                    /// request. A field will be overwritten if it is in the mask. If the user does not provide a mask
                    /// then all fields will be overwritten.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>
                    /// Optional. Only validate the stream with the changes, without actually updating it. The default
                    /// is false.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.Stream Body { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+$",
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
                /// Use this method to start, resume or recover a stream with a non default CDC strategy.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. Name of the stream resource to start, in the format:
                /// projects/{project_id}/locations/{location}/streams/{stream_name}
                /// </param>
                public virtual RunRequest Run(Google.Apis.Datastream.v1.Data.RunStreamRequest body, string name)
                {
                    return new RunRequest(this.service, body, name);
                }

                /// <summary>
                /// Use this method to start, resume or recover a stream with a non default CDC strategy.
                /// </summary>
                public class RunRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Run request.</summary>
                    public RunRequest(Google.Apis.Services.IClientService service, Google.Apis.Datastream.v1.Data.RunStreamRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Name of the stream resource to start, in the format:
                    /// projects/{project_id}/locations/{location}/streams/{stream_name}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Datastream.v1.Data.RunStreamRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "run";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}:run";

                    /// <summary>Initializes Run parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/streams/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>The FetchStaticIps API call exposes the static IP addresses used by Datastream.</summary>
            /// <param name="name">
            /// Required. The resource name for the location for which static IPs should be returned. Must be in the
            /// format `projects/*/locations/*`.
            /// </param>
            public virtual FetchStaticIpsRequest FetchStaticIps(string name)
            {
                return new FetchStaticIpsRequest(this.service, name);
            }

            /// <summary>The FetchStaticIps API call exposes the static IP addresses used by Datastream.</summary>
            public class FetchStaticIpsRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.FetchStaticIpsResponse>
            {
                /// <summary>Constructs a new FetchStaticIps request.</summary>
                public FetchStaticIpsRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// Required. The resource name for the location for which static IPs should be returned. Must be in the
                /// format `projects/*/locations/*`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Optional. Maximum number of Ips to return, will likely not be specified.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token, received from a previous `ListStaticIps` call. will likely not be specified.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "fetchStaticIps";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}:fetchStaticIps";

                /// <summary>Initializes FetchStaticIps parameter list.</summary>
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

            /// <summary>Gets information about a location.</summary>
            /// <param name="name">Resource name for the location.</param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Gets information about a location.</summary>
            public class GetRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.Location>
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
            public class ListRequest : DatastreamBaseServiceRequest<Google.Apis.Datastream.v1.Data.ListLocationsResponse>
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
namespace Google.Apis.Datastream.v1.Data
{
    /// <summary>AppendOnly mode defines that all changes to a table will be written to the destination table.</summary>
    public class AppendOnly : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AVRO file format configuration.</summary>
    public class AvroFileFormat : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Backfill strategy to automatically backfill the Stream's objects. Specific objects can be excluded.
    /// </summary>
    public class BackfillAllStrategy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>MongoDB data source objects to avoid backfilling</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mongodbExcludedObjects")]
        public virtual MongodbCluster MongodbExcludedObjects { get; set; }

        /// <summary>MySQL data source objects to avoid backfilling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlExcludedObjects")]
        public virtual MysqlRdbms MysqlExcludedObjects { get; set; }

        /// <summary>Oracle data source objects to avoid backfilling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleExcludedObjects")]
        public virtual OracleRdbms OracleExcludedObjects { get; set; }

        /// <summary>PostgreSQL data source objects to avoid backfilling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlExcludedObjects")]
        public virtual PostgresqlRdbms PostgresqlExcludedObjects { get; set; }

        /// <summary>
        /// Source catalog data source objects to avoid backfilling. This is mainly used to represent SaaS applications
        /// objects.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("saasExcludedObjects")]
        public virtual SourceCatalog SaasExcludedObjects { get; set; }

        /// <summary>Salesforce data source objects to avoid backfilling</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceExcludedObjects")]
        public virtual SalesforceOrg SalesforceExcludedObjects { get; set; }

        /// <summary>Spanner data source objects to avoid backfilling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerExcludedObjects")]
        public virtual SpannerDatabase SpannerExcludedObjects { get; set; }

        /// <summary>SQLServer data source objects to avoid backfilling</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlServerExcludedObjects")]
        public virtual SqlServerRdbms SqlServerExcludedObjects { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a backfill job on a specific stream object.</summary>
    public class BackfillJob : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Errors which caused the backfill job to fail.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<Error> Errors { get; set; }

        /// <summary>Output only. The filter for performing a partial backfill.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventFilter")]
        public virtual EventFilter EventFilter { get; set; }

        private string _lastEndTimeRaw;

        private object _lastEndTime;

        /// <summary>Output only. Backfill job's end time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastEndTime")]
        public virtual string LastEndTimeRaw
        {
            get => _lastEndTimeRaw;
            set
            {
                _lastEndTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastEndTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastEndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastEndTimeDateTimeOffset instead.")]
        public virtual object LastEndTime
        {
            get => _lastEndTime;
            set
            {
                _lastEndTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastEndTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="LastEndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastEndTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastEndTimeRaw);
            set => LastEndTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastStartTimeRaw;

        private object _lastStartTime;

        /// <summary>Output only. Backfill job's start time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastStartTime")]
        public virtual string LastStartTimeRaw
        {
            get => _lastStartTimeRaw;
            set
            {
                _lastStartTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastStartTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastStartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastStartTimeDateTimeOffset instead.")]
        public virtual object LastStartTime
        {
            get => _lastStartTime;
            set
            {
                _lastStartTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastStartTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="LastStartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastStartTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastStartTimeRaw);
            set => LastStartTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Backfill job state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Backfill job's triggering reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trigger")]
        public virtual string Trigger { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Backfill strategy to disable automatic backfill for the Stream's objects.</summary>
    public class BackfillNoneStrategy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Describes violations in a client request. This error type focuses on the syntactic aspects of the request.
    /// </summary>
    public class BadRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Describes all violations in a client request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fieldViolations")]
        public virtual System.Collections.Generic.IList<FieldViolation> FieldViolations { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message to represent the option where Datastream will enforce encryption without authenticating server identity.
    /// Server certificates will be trusted by default.
    /// </summary>
    public class BasicEncryption : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>BigQuery clustering configuration.</summary>
    public class BigQueryClustering : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Column names to set as clustering columns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("columns")]
        public virtual System.Collections.Generic.IList<string> Columns { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>BigQuery destination configuration</summary>
    public class BigQueryDestinationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Append only mode</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appendOnly")]
        public virtual AppendOnly AppendOnly { get; set; }

        /// <summary>Optional. Big Lake Managed Tables (BLMT) configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("blmtConfig")]
        public virtual BlmtConfig BlmtConfig { get; set; }

        /// <summary>
        /// The guaranteed data freshness (in seconds) when querying tables created by the stream. Editing this field
        /// will only affect new tables created in the future, but existing tables will not be impacted. Lower values
        /// mean that queries will return fresher data, but may result in higher cost.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataFreshness")]
        public virtual object DataFreshness { get; set; }

        /// <summary>The standard mode</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("merge")]
        public virtual Merge Merge { get; set; }

        /// <summary>Single destination dataset.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("singleTargetDataset")]
        public virtual SingleTargetDataset SingleTargetDataset { get; set; }

        /// <summary>Source hierarchy datasets.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceHierarchyDatasets")]
        public virtual SourceHierarchyDatasets SourceHierarchyDatasets { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>BigQuery partitioning configuration.</summary>
    public class BigQueryPartitioning : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Ingestion time partitioning.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ingestionTimePartition")]
        public virtual IngestionTimePartition IngestionTimePartition { get; set; }

        /// <summary>Integer range partitioning.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("integerRangePartition")]
        public virtual IntegerRangePartition IntegerRangePartition { get; set; }

        /// <summary>Optional. If true, queries over the table require a partition filter.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requirePartitionFilter")]
        public virtual System.Nullable<bool> RequirePartitionFilter { get; set; }

        /// <summary>Time unit column partitioning.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeUnitPartition")]
        public virtual TimeUnitPartition TimeUnitPartition { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a BigQuery destination.</summary>
    public class BigQueryProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration to use Binary Log Parser CDC technique.</summary>
    public class BinaryLogParser : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Use Oracle directories.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("logFileDirectories")]
        public virtual LogFileDirectories LogFileDirectories { get; set; }

        /// <summary>Use Oracle ASM.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleAsmLogFileAccess")]
        public virtual OracleAsmLogFileAccess OracleAsmLogFileAccess { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Use Binary log position based replication.</summary>
    public class BinaryLogPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The configuration for BLMT.</summary>
    public class BlmtConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The Cloud Storage bucket name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bucket")]
        public virtual string Bucket { get; set; }

        /// <summary>Required. The bigquery connection. Format: `{project}.{location}.{name}`</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionName")]
        public virtual string ConnectionName { get; set; }

        /// <summary>Required. The file format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fileFormat")]
        public virtual string FileFormat { get; set; }

        /// <summary>The root path inside the Cloud Storage bucket.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rootPath")]
        public virtual string RootPath { get; set; }

        /// <summary>Required. The table format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tableFormat")]
        public virtual string TableFormat { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The request message for Operations.CancelOperation.</summary>
    public class CancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The strategy that the stream uses for CDC replication.</summary>
    public class CdcStrategy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Start replicating from the most recent position in the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mostRecentStartPosition")]
        public virtual MostRecentStartPosition MostRecentStartPosition { get; set; }

        /// <summary>Optional. Resume replication from the next available position in the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextAvailableStartPosition")]
        public virtual NextAvailableStartPosition NextAvailableStartPosition { get; set; }

        /// <summary>Optional. Start replicating from a specific position in the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("specificStartPosition")]
        public virtual SpecificStartPosition SpecificStartPosition { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A set of reusable connection configurations to be used as a source or destination for a stream.
    /// </summary>
    public class ConnectionProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Profile for connecting to a BigQuery destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryProfile")]
        public virtual BigQueryProfile BigqueryProfile { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The create time of the resource.</summary>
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

        /// <summary>Profile for connecting to a Dataverse source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataverseProfile")]
        public virtual DataverseProfile DataverseProfile { get; set; }

        /// <summary>Required. Display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Forward SSH tunnel connectivity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forwardSshConnectivity")]
        public virtual ForwardSshTunnelConnectivity ForwardSshConnectivity { get; set; }

        /// <summary>Profile for connecting to a Cloud Storage destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsProfile")]
        public virtual GcsProfile GcsProfile { get; set; }

        /// <summary>Labels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Profile for connecting to a MongoDB source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mongodbProfile")]
        public virtual MongodbProfile MongodbProfile { get; set; }

        /// <summary>Profile for connecting to a MySQL source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlProfile")]
        public virtual MysqlProfile MysqlProfile { get; set; }

        /// <summary>Output only. Identifier. The resource's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Profile for connecting to an Oracle source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleProfile")]
        public virtual OracleProfile OracleProfile { get; set; }

        /// <summary>Profile for connecting to a PostgreSQL source or destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlProfile")]
        public virtual PostgresqlProfile PostgresqlProfile { get; set; }

        /// <summary>Private connectivity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateConnectivity")]
        public virtual PrivateConnectivity PrivateConnectivity { get; set; }

        /// <summary>Profile for connecting to a Salesforce Marketing Cloud source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceMarketingCloudProfile")]
        public virtual SalesforceMarketingCloudProfile SalesforceMarketingCloudProfile { get; set; }

        /// <summary>Profile for connecting to a Salesforce source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceProfile")]
        public virtual SalesforceProfile SalesforceProfile { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzi")]
        public virtual System.Nullable<bool> SatisfiesPzi { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzs")]
        public virtual System.Nullable<bool> SatisfiesPzs { get; set; }

        /// <summary>Profile for connecting to a ServiceNow source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceNowProfile")]
        public virtual ServiceNowProfile ServiceNowProfile { get; set; }

        /// <summary>Profile for connecting to a Spanner source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerProfile")]
        public virtual SpannerProfile SpannerProfile { get; set; }

        /// <summary>Profile for connecting to a SQLServer source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlServerProfile")]
        public virtual SqlServerProfile SqlServerProfile { get; set; }

        /// <summary>Static Service IP connectivity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("staticServiceIpConnectivity")]
        public virtual StaticServiceIpConnectivity StaticServiceIpConnectivity { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The update time of the resource.</summary>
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

        /// <summary>Optional. Profile for connecting to a Workday source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workdayProfile")]
        public virtual WorkdayProfile WorkdayProfile { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A customization rule to apply to a set of objects.</summary>
    public class CustomizationRule : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>BigQuery clustering rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryClustering")]
        public virtual BigQueryClustering BigqueryClustering { get; set; }

        /// <summary>BigQuery partitioning rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryPartitioning")]
        public virtual BigQueryPartitioning BigqueryPartitioning { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Dataset template used for dynamic dataset creation.</summary>
    public class DatasetTemplate : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// If supplied, every created dataset will have its name prefixed by the provided value. The prefix and name
        /// will be separated by an underscore. i.e. _.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datasetIdPrefix")]
        public virtual string DatasetIdPrefix { get; set; }

        /// <summary>
        /// Describes the Cloud KMS encryption key that will be used to protect destination BigQuery table. The BigQuery
        /// Service Account associated with your project requires access to this encryption key. i.e.
        /// projects/{project}/locations/{location}/keyRings/{key_ring}/cryptoKeys/{cryptoKey}. See
        /// https://cloud.google.com/bigquery/docs/customer-managed-encryption for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kmsKeyName")]
        public virtual string KmsKeyName { get; set; }

        /// <summary>
        /// Required. The geographic location where the dataset should reside. See
        /// https://cloud.google.com/bigquery/docs/locations for supported locations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a Dataverse source.</summary>
    public class DataverseProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Environment URL of the Microsoft Dataverse instance. Example: `.crm.dynamics.com`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("environmentUrl")]
        public virtual string EnvironmentUrl { get; set; }

        /// <summary>Required. Credentials for authenticating with the Dataverse API.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthClientCredentials")]
        public virtual OauthClientCredentials OauthClientCredentials { get; set; }

        /// <summary>Required. Tenant id of the Microsoft Dataverse instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tenantId")]
        public virtual string TenantId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a Dataverse source.</summary>
    public class DataverseSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual SourceCatalog ExcludeObjects { get; set; }

        /// <summary>Optional. The objects to retrieve from the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual SourceCatalog IncludeObjects { get; set; }

        /// <summary>
        /// Required. Incremental sync polling interval for all objects. If not set, a default value of `5 minutes` is
        /// used. The duration must be from `5 minutes` to `24 hours`, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pollingInterval")]
        public virtual object PollingInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes additional debugging info.</summary>
    public class DebugInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Additional debugging information provided by the server.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detail")]
        public virtual string Detail { get; set; }

        /// <summary>The stack trace entries indicating where the error occurred.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stackEntries")]
        public virtual System.Collections.Generic.IList<string> StackEntries { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The configuration of the stream destination.</summary>
    public class DestinationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>BigQuery destination configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryDestinationConfig")]
        public virtual BigQueryDestinationConfig BigqueryDestinationConfig { get; set; }

        /// <summary>
        /// Required. Destination connection profile resource. Format:
        /// `projects/{project}/locations/{location}/connectionProfiles/{name}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationConnectionProfile")]
        public virtual string DestinationConnectionProfile { get; set; }

        /// <summary>A configuration for how data should be loaded to Cloud Storage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsDestinationConfig")]
        public virtual GcsDestinationConfig GcsDestinationConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for 'discover' ConnectionProfile request.</summary>
    public class DiscoverConnectionProfileRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. An ad-hoc connection profile configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionProfile")]
        public virtual ConnectionProfile ConnectionProfile { get; set; }

        /// <summary>Optional. A reference to an existing connection profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionProfileName")]
        public virtual string ConnectionProfileName { get; set; }

        /// <summary>
        /// Optional. Whether to retrieve the full hierarchy of data objects (TRUE) or only the current level (FALSE).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullHierarchy")]
        public virtual System.Nullable<bool> FullHierarchy { get; set; }

        /// <summary>Optional. The number of hierarchy levels below the current level to be retrieved.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hierarchyDepth")]
        public virtual System.Nullable<int> HierarchyDepth { get; set; }

        /// <summary>Optional. MongoDB cluster to enrich with child data objects and metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mongodbCluster")]
        public virtual MongodbCluster MongodbCluster { get; set; }

        /// <summary>Optional. MySQL RDBMS to enrich with child data objects and metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlRdbms")]
        public virtual MysqlRdbms MysqlRdbms { get; set; }

        /// <summary>Optional. Oracle RDBMS to enrich with child data objects and metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleRdbms")]
        public virtual OracleRdbms OracleRdbms { get; set; }

        /// <summary>Optional. PostgreSQL RDBMS to enrich with child data objects and metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlRdbms")]
        public virtual PostgresqlRdbms PostgresqlRdbms { get; set; }

        /// <summary>Optional. Salesforce organization to enrich with child data objects and metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceOrg")]
        public virtual SalesforceOrg SalesforceOrg { get; set; }

        /// <summary>
        /// Optional. Source catalog to enrich with child data objects and metadata. This is mainly used to represent
        /// SaaS sources databases.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceCatalog")]
        public virtual SourceCatalog SourceCatalog { get; set; }

        /// <summary>Optional. Spanner database to enrich with child data objects and metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerDatabase")]
        public virtual SpannerDatabase SpannerDatabase { get; set; }

        /// <summary>Optional. SQLServer RDBMS to enrich with child data objects and metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlServerRdbms")]
        public virtual SqlServerRdbms SqlServerRdbms { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response from a discover request.</summary>
    public class DiscoverConnectionProfileResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enriched MongoDB cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mongodbCluster")]
        public virtual MongodbCluster MongodbCluster { get; set; }

        /// <summary>Enriched MySQL RDBMS object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlRdbms")]
        public virtual MysqlRdbms MysqlRdbms { get; set; }

        /// <summary>Enriched Oracle RDBMS object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleRdbms")]
        public virtual OracleRdbms OracleRdbms { get; set; }

        /// <summary>Enriched PostgreSQL RDBMS object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlRdbms")]
        public virtual PostgresqlRdbms PostgresqlRdbms { get; set; }

        /// <summary>Enriched Salesforce organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceOrg")]
        public virtual SalesforceOrg SalesforceOrg { get; set; }

        /// <summary>Enriched source catalog. This is mainly used to represent SaaS sources databases.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceCatalog")]
        public virtual SourceCatalog SourceCatalog { get; set; }

        /// <summary>Enriched Spanner database.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerDatabase")]
        public virtual SpannerDatabase SpannerDatabase { get; set; }

        /// <summary>Enriched SQLServer RDBMS object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlServerRdbms")]
        public virtual SqlServerRdbms SqlServerRdbms { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration to drop large object values.</summary>
    public class DropLargeObjects : Google.Apis.Requests.IDirectResponseSchema
    {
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

    /// <summary>
    /// Message to represent the option where Datastream will enforce encryption and authenticate server identity.
    /// ca_certificate must be set if user selects this option.
    /// </summary>
    public class EncryptionAndServerValidation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Input only. PEM-encoded certificate of the CA that signed the source database server's
        /// certificate.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificate")]
        public virtual string CaCertificate { get; set; }

        /// <summary>
        /// Optional. The hostname mentioned in the Subject or SAN extension of the server certificate. This field is
        /// used for bypassing the hostname validation while verifying server certificate. This is required for
        /// scenarios where the host name that datastream connects to is different from the certificate's subject. This
        /// specifically happens for private connectivity. It could also happen when the customer provides a public IP
        /// in connection profile but the same is not present in the server certificate.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverCertificateHostname")]
        public virtual string ServerCertificateHostname { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message to represent the option where encryption is not enforced. An empty message right now to allow future
    /// extensibility.
    /// </summary>
    public class EncryptionNotEnforced : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represent a user-facing Error.</summary>
    public class Error : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Additional information about the error.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("details")]
        public virtual System.Collections.Generic.IDictionary<string, string> Details { get; set; }

        private string _errorTimeRaw;

        private object _errorTime;

        /// <summary>The time when the error occurred.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorTime")]
        public virtual string ErrorTimeRaw
        {
            get => _errorTimeRaw;
            set
            {
                _errorTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _errorTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ErrorTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ErrorTimeDateTimeOffset instead.")]
        public virtual object ErrorTime
        {
            get => _errorTime;
            set
            {
                _errorTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _errorTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ErrorTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ErrorTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ErrorTimeRaw);
            set => ErrorTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// A unique identifier for this specific error, allowing it to be traced throughout the system in logs and API
        /// responses.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorUuid")]
        public virtual string ErrorUuid { get; set; }

        /// <summary>A message containing more information about the error that occurred.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>A title that explains the reason for the error.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reason")]
        public virtual string Reason { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Describes the cause of the error with structured details. Example of an error when contacting the
    /// "pubsub.googleapis.com" API when it is not enabled: { "reason": "API_DISABLED" "domain": "googleapis.com"
    /// "metadata": { "resource": "projects/123", "service": "pubsub.googleapis.com" } } This response indicates that
    /// the pubsub.googleapis.com API is not enabled. Example of an error that is returned when attempting to create a
    /// Spanner instance in a region that is out of stock: { "reason": "STOCKOUT" "domain": "spanner.googleapis.com",
    /// "metadata": { "availableRegions": "us-central1,us-east2" } }
    /// </summary>
    public class ErrorInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The logical grouping to which the "reason" belongs. The error domain is typically the registered service
        /// name of the tool or product that generates the error. Example: "pubsub.googleapis.com". If the error is
        /// generated by some common infrastructure, the error domain must be a globally unique value that identifies
        /// the infrastructure. For Google API infrastructure, the error domain is "googleapis.com".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domain")]
        public virtual string Domain { get; set; }

        /// <summary>
        /// Additional structured details about this error. Keys must match a regular expression of `a-z+` but should
        /// ideally be lowerCamelCase. Also, they must be limited to 64 characters in length. When identifying the
        /// current value of an exceeded limit, the units should be contained in the key, not the value. For example,
        /// rather than `{"instanceLimit": "100/request"}`, should be returned as, `{"instanceLimitPerRequest": "100"}`,
        /// if the client exceeds the number of instances that can be created in a single (batch) request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual System.Collections.Generic.IDictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The reason for the error. This is a constant value that identifies the proximate cause of the error. Error
        /// reasons are unique within a particular domain of errors. This should be at most 63 characters and match a
        /// regular expression of `A-Z+[A-Z0-9]`, which represents UPPER_SNAKE_CASE.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reason")]
        public virtual string Reason { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a filter for included data on a stream object.</summary>
    public class EventFilter : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// An SQL-query Where clause selecting which data should be included, not including the "WHERE" keyword. e.g.,
        /// `t.key1 = 'value1' AND t.key2 = 'value2'`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlWhereClause")]
        public virtual string SqlWhereClause { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for a 'FetchStaticIps' response.</summary>
    public class FetchStaticIpsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token that can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>list of static ips by account</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("staticIps")]
        public virtual System.Collections.Generic.IList<string> StaticIps { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A message type used to describe a single bad request field.</summary>
    public class FieldViolation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A description of why the request element is bad.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>
        /// A path that leads to a field in the request body. The value will be a sequence of dot-separated identifiers
        /// that identify a protocol buffer field. Consider the following: message CreateContactRequest { message
        /// EmailAddress { enum Type { TYPE_UNSPECIFIED = 0; HOME = 1; WORK = 2; } optional string email = 1; repeated
        /// EmailType type = 2; } string full_name = 1; repeated EmailAddress email_addresses = 2; } In this example, in
        /// proto `field` could take one of the following values: * `full_name` for a violation in the `full_name` value
        /// * `email_addresses[0].email` for a violation in the `email` field of the first `email_addresses` message *
        /// `email_addresses[2].type[1]` for a violation in the second `type` value in the third `email_addresses`
        /// message. In JSON, the same values are represented as: * `fullName` for a violation in the `fullName` value *
        /// `emailAddresses[0].email` for a violation in the `email` field of the first `emailAddresses` message *
        /// `emailAddresses[2].type[1]` for a violation in the second `type` value in the third `emailAddresses`
        /// message.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("field")]
        public virtual string Field { get; set; }

        /// <summary>
        /// Provides a localized error message for field-level errors that is safe to return to the API consumer.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("localizedMessage")]
        public virtual LocalizedMessage LocalizedMessage { get; set; }

        /// <summary>
        /// The reason for the field-level error. This is a constant value that identifies the proximate cause of the
        /// field-level error. It should uniquely identify the type of the FieldViolation within the scope of the
        /// google.rpc.ErrorInfo.domain. This should be at most 63 characters and match a regular expression of
        /// `A-Z+[A-Z0-9]`, which represents UPPER_SNAKE_CASE.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reason")]
        public virtual string Reason { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Forward SSH Tunnel connectivity.</summary>
    public class ForwardSshTunnelConnectivity : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Hostname for the SSH tunnel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>Input only. SSH password.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>Port for the SSH tunnel, default value is 22.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>Input only. SSH private key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateKey")]
        public virtual string PrivateKey { get; set; }

        /// <summary>Required. Username for the SSH tunnel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Google Cloud Storage destination configuration</summary>
    public class GcsDestinationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>AVRO file format configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("avroFileFormat")]
        public virtual AvroFileFormat AvroFileFormat { get; set; }

        /// <summary>
        /// The maximum duration for which new events are added before a file is closed and a new file is created.
        /// Values within the range of 15-60 seconds are allowed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fileRotationInterval")]
        public virtual object FileRotationInterval { get; set; }

        /// <summary>The maximum file size to be saved in the bucket.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fileRotationMb")]
        public virtual System.Nullable<int> FileRotationMb { get; set; }

        /// <summary>JSON file format configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jsonFileFormat")]
        public virtual JsonFileFormat JsonFileFormat { get; set; }

        /// <summary>Path inside the Cloud Storage bucket to write data to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a Cloud Storage destination.</summary>
    public class GcsProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The Cloud Storage bucket name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bucket")]
        public virtual string Bucket { get; set; }

        /// <summary>Optional. The root path inside the Cloud Storage bucket.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rootPath")]
        public virtual string RootPath { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Use GTID based replication.</summary>
    public class Gtid : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Provides links to documentation or for performing an out of band action. For example, if a quota check failed
    /// with an error indicating the calling project hasn't enabled the accessed service, this can contain a URL
    /// pointing directly to the right place in the developer console to flip the bit.
    /// </summary>
    public class Help : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>URL(s) pointing to additional information on handling the current error.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("links")]
        public virtual System.Collections.Generic.IList<Link> Links { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A HostAddress represents a transport end point, which is the combination of an IP address or hostname and a port
    /// number.
    /// </summary>
    public class HostAddress : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Hostname for the connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>Optional. Port for the connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Ingestion time partitioning. see https://cloud.google.com/bigquery/docs/partitioned-tables#ingestion_time
    /// </summary>
    public class IngestionTimePartition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Partition granularity</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("partitioningTimeGranularity")]
        public virtual string PartitioningTimeGranularity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Integer range partitioning. see https://cloud.google.com/bigquery/docs/partitioned-tables#integer_range
    /// </summary>
    public class IntegerRangePartition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The partitioning column.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>Required. The ending value for range partitioning (exclusive).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("end")]
        public virtual System.Nullable<long> End { get; set; }

        /// <summary>Required. The interval of each range within the partition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interval")]
        public virtual System.Nullable<long> Interval { get; set; }

        /// <summary>Required. The starting value for range partitioning (inclusive).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("start")]
        public virtual System.Nullable<long> Start { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>JSON file format configuration.</summary>
    public class JsonFileFormat : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Compression of the loaded JSON file.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compression")]
        public virtual string Compression { get; set; }

        /// <summary>The schema file format along JSON data files.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemaFileFormat")]
        public virtual string SchemaFileFormat { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a URL link.</summary>
    public class Link : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Describes what the link offers.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>The URL of the link.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("url")]
        public virtual string Url { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for listing connection profiles.</summary>
    public class ListConnectionProfilesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of connection profiles.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionProfiles")]
        public virtual System.Collections.Generic.IList<ConnectionProfile> ConnectionProfiles { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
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

    /// <summary>Response containing a list of private connection configurations.</summary>
    public class ListPrivateConnectionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of private connectivity configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateConnections")]
        public virtual System.Collections.Generic.IList<PrivateConnection> PrivateConnections { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Route list response.</summary>
    public class ListRoutesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of Routes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("routes")]
        public virtual System.Collections.Generic.IList<Route> Routes { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing the objects for a stream.</summary>
    public class ListStreamObjectsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A token, which can be sent as `page_token` to retrieve the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of stream objects.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("streamObjects")]
        public virtual System.Collections.Generic.IList<StreamObject> StreamObjects { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for listing streams.</summary>
    public class ListStreamsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of streams</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("streams")]
        public virtual System.Collections.Generic.IList<Stream> Streams { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Provides a localized error message that is safe to return to the user which can be attached to an RPC error.
    /// </summary>
    public class LocalizedMessage : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The locale used following the specification defined at https://www.rfc-editor.org/rfc/bcp/bcp47.txt.
        /// Examples are: "en-US", "fr-CH", "es-MX"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locale")]
        public virtual string Locale { get; set; }

        /// <summary>The localized error message in the above locale.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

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

    /// <summary>Configuration to specify the Oracle directories to access the log files.</summary>
    public class LogFileDirectories : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Oracle directory for archived logs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("archivedLogDirectory")]
        public virtual string ArchivedLogDirectory { get; set; }

        /// <summary>Required. Oracle directory for online logs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("onlineLogDirectory")]
        public virtual string OnlineLogDirectory { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration to use LogMiner CDC method.</summary>
    public class LogMiner : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request for looking up a specific stream object by its source object identifier.</summary>
    public class LookupStreamObjectRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The source object identifier which maps to the stream object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceObjectIdentifier")]
        public virtual SourceObjectIdentifier SourceObjectIdentifier { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Merge mode defines that all changes to a table will be merged at the destination table.</summary>
    public class Merge : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MongoDB change stream position</summary>
    public class MongodbChangeStreamPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _startTimeRaw;

        private object _startTime;

        /// <summary>Required. The timestamp to start change stream from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startTime")]
        public virtual string StartTimeRaw
        {
            get => _startTimeRaw;
            set
            {
                _startTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _startTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="StartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use StartTimeDateTimeOffset instead.")]
        public virtual object StartTime
        {
            get => _startTime;
            set
            {
                _startTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _startTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="StartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? StartTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(StartTimeRaw);
            set => StartTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MongoDB Cluster structure.</summary>
    public class MongodbCluster : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>MongoDB databases in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databases")]
        public virtual System.Collections.Generic.IList<MongodbDatabase> Databases { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MongoDB Collection.</summary>
    public class MongodbCollection : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The collection name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("collection")]
        public virtual string Collection { get; set; }

        /// <summary>Fields in the collection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fields")]
        public virtual System.Collections.Generic.IList<MongodbField> Fields { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MongoDB Database.</summary>
    public class MongodbDatabase : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Collections in the database.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("collections")]
        public virtual System.Collections.Generic.IList<MongodbCollection> Collections { get; set; }

        /// <summary>The database name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MongoDB Field.</summary>
    public class MongodbField : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The field name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("field")]
        public virtual string Field { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MongoDB data source object identifier.</summary>
    public class MongodbObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The collection name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("collection")]
        public virtual string Collection { get; set; }

        /// <summary>Required. The database name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a MongoDB source.</summary>
    public class MongodbProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Specifies additional options for the MongoDB connection. The options should be sent as key-value
        /// pairs, for example: `additional_options = {"serverSelectionTimeoutMS": "10000", "directConnection":
        /// "true"}`. Keys are case-sensitive and should match the official MongoDB connection string options:
        /// https://www.mongodb.com/docs/manual/reference/connection-string-options/ The server will not modify the
        /// values provided by the user.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalOptions")]
        public virtual System.Collections.Generic.IDictionary<string, string> AdditionalOptions { get; set; }

        /// <summary>
        /// Required. List of host addresses for a MongoDB cluster. For SRV connection format, this list must contain
        /// exactly one DNS host without a port. For Standard connection format, this list must contain all the required
        /// hosts in the cluster with their respective ports.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostAddresses")]
        public virtual System.Collections.Generic.IList<HostAddress> HostAddresses { get; set; }

        /// <summary>
        /// Optional. Password for the MongoDB connection. Mutually exclusive with the `secret_manager_stored_password`
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>
        /// Optional. Name of the replica set. Only needed for self hosted replica set type MongoDB cluster. For SRV
        /// connection format, this field must be empty. For Standard connection format, this field must be specified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("replicaSet")]
        public virtual string ReplicaSet { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the SQLServer connection password. Mutually
        /// exclusive with the `password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredPassword")]
        public virtual string SecretManagerStoredPassword { get; set; }

        /// <summary>Srv connection format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("srvConnectionFormat")]
        public virtual SrvConnectionFormat SrvConnectionFormat { get; set; }

        /// <summary>Optional. SSL configuration for the MongoDB connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslConfig")]
        public virtual MongodbSslConfig SslConfig { get; set; }

        /// <summary>Standard connection format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("standardConnectionFormat")]
        public virtual StandardConnectionFormat StandardConnectionFormat { get; set; }

        /// <summary>Required. Username for the MongoDB connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a MongoDB source.</summary>
    public class MongodbSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The MongoDB collections to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual MongodbCluster ExcludeObjects { get; set; }

        /// <summary>The MongoDB collections to include in the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual MongodbCluster IncludeObjects { get; set; }

        /// <summary>Optional. MongoDB JSON mode to use for the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jsonMode")]
        public virtual string JsonMode { get; set; }

        /// <summary>
        /// Optional. Maximum number of concurrent backfill tasks. The number should be non-negative and less than or
        /// equal to 50. If not set (or set to 0), the system's default value is used
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentBackfillTasks")]
        public virtual System.Nullable<int> MaxConcurrentBackfillTasks { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MongoDB SSL configuration information.</summary>
    public class MongodbSslConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Input only. PEM-encoded certificate of the CA that signed the source database server's
        /// certificate.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificate")]
        public virtual string CaCertificate { get; set; }

        /// <summary>Output only. Indicates whether the ca_certificate field is set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificateSet")]
        public virtual System.Nullable<bool> CaCertificateSet { get; set; }

        /// <summary>
        /// Optional. Input only. PEM-encoded certificate that will be used by the replica to authenticate against the
        /// source database server. If this field is used then the 'client_key' and the 'ca_certificate' fields are
        /// mandatory.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCertificate")]
        public virtual string ClientCertificate { get; set; }

        /// <summary>Output only. Indicates whether the client_certificate field is set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCertificateSet")]
        public virtual System.Nullable<bool> ClientCertificateSet { get; set; }

        /// <summary>
        /// Optional. Input only. PEM-encoded private key associated with the Client Certificate. If this field is used
        /// then the 'client_certificate' and the 'ca_certificate' fields are mandatory.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientKey")]
        public virtual string ClientKey { get; set; }

        /// <summary>Output only. Indicates whether the client_key field is set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientKeySet")]
        public virtual System.Nullable<bool> ClientKeySet { get; set; }

        /// <summary>
        /// Optional. Input only. A reference to a Secret Manager resource name storing the PEM-encoded private key
        /// associated with the Client Certificate. If this field is used then the 'client_certificate' and the
        /// 'ca_certificate' fields are mandatory. Mutually exclusive with the `client_key` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredClientKey")]
        public virtual string SecretManagerStoredClientKey { get; set; }

        /// <summary>
        /// Optional. The hostname mentioned in the Subject or SAN extension of the server certificate. If not provided,
        /// the server certificate is verified against the configured host address. For multi-host or SRV clusters, this
        /// single value applies to all discovered members, which must present a shared or wildcard SAN.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverCertificateHostname")]
        public virtual string ServerCertificateHostname { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CDC strategy to start replicating from the most recent position in the source.</summary>
    public class MostRecentStartPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MySQL Column.</summary>
    public class MysqlColumn : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Column collation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("collation")]
        public virtual string Collation { get; set; }

        /// <summary>The column name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>
        /// The MySQL data type. Full data types list can be found here:
        /// https://dev.mysql.com/doc/refman/8.0/en/data-types.html
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataType")]
        public virtual string DataType { get; set; }

        /// <summary>Column length.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("length")]
        public virtual System.Nullable<int> Length { get; set; }

        /// <summary>Whether or not the column can accept a null value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nullable")]
        public virtual System.Nullable<bool> Nullable { get; set; }

        /// <summary>The ordinal position of the column in the table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ordinalPosition")]
        public virtual System.Nullable<int> OrdinalPosition { get; set; }

        /// <summary>Column precision.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precision")]
        public virtual System.Nullable<int> Precision { get; set; }

        /// <summary>Whether or not the column represents a primary key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryKey")]
        public virtual System.Nullable<bool> PrimaryKey { get; set; }

        /// <summary>Column scale.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scale")]
        public virtual System.Nullable<int> Scale { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MySQL database.</summary>
    public class MysqlDatabase : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The database name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>Tables in the database.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlTables")]
        public virtual System.Collections.Generic.IList<MysqlTable> MysqlTables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MySQL GTID position</summary>
    public class MysqlGtidPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The gtid set to start replication from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gtidSet")]
        public virtual string GtidSet { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MySQL log position</summary>
    public class MysqlLogPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The binary log file name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("logFile")]
        public virtual string LogFile { get; set; }

        /// <summary>Optional. The position within the binary log file. Default is head of file.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("logPosition")]
        public virtual System.Nullable<int> LogPosition { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Mysql data source object identifier.</summary>
    public class MysqlObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The database name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>Required. The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a MySQL source.</summary>
    public class MysqlProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Hostname for the MySQL connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>
        /// Optional. Input only. Password for the MySQL connection. Mutually exclusive with the
        /// `secret_manager_stored_password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>Port for the MySQL connection, default value is 3306.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the MySQL connection password. Mutually
        /// exclusive with the `password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredPassword")]
        public virtual string SecretManagerStoredPassword { get; set; }

        /// <summary>SSL configuration for the MySQL connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslConfig")]
        public virtual MysqlSslConfig SslConfig { get; set; }

        /// <summary>Required. Username for the MySQL connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MySQL database structure</summary>
    public class MysqlRdbms : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Mysql databases on the server</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlDatabases")]
        public virtual System.Collections.Generic.IList<MysqlDatabase> MysqlDatabases { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a MySQL source.</summary>
    public class MysqlSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Use Binary log position based replication.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("binaryLogPosition")]
        public virtual BinaryLogPosition BinaryLogPosition { get; set; }

        /// <summary>The MySQL objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual MysqlRdbms ExcludeObjects { get; set; }

        /// <summary>Use GTID based replication.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gtid")]
        public virtual Gtid Gtid { get; set; }

        /// <summary>The MySQL objects to retrieve from the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual MysqlRdbms IncludeObjects { get; set; }

        /// <summary>
        /// Maximum number of concurrent backfill tasks. The number should be non negative. If not set (or set to 0),
        /// the system's default value will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentBackfillTasks")]
        public virtual System.Nullable<int> MaxConcurrentBackfillTasks { get; set; }

        /// <summary>
        /// Maximum number of concurrent CDC tasks. The number should be non negative. If not set (or set to 0), the
        /// system's default value will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentCdcTasks")]
        public virtual System.Nullable<int> MaxConcurrentCdcTasks { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MySQL SSL configuration information.</summary>
    public class MysqlSslConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Input only. PEM-encoded certificate of the CA that signed the source database server's certificate.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificate")]
        public virtual string CaCertificate { get; set; }

        /// <summary>Output only. Indicates whether the ca_certificate field is set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificateSet")]
        public virtual System.Nullable<bool> CaCertificateSet { get; set; }

        /// <summary>
        /// Optional. Input only. PEM-encoded certificate that will be used by the replica to authenticate against the
        /// source database server. If this field is used then the 'client_key' and the 'ca_certificate' fields are
        /// mandatory.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCertificate")]
        public virtual string ClientCertificate { get; set; }

        /// <summary>Output only. Indicates whether the client_certificate field is set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCertificateSet")]
        public virtual System.Nullable<bool> ClientCertificateSet { get; set; }

        /// <summary>
        /// Optional. Input only. PEM-encoded private key associated with the Client Certificate. If this field is used
        /// then the 'client_certificate' and the 'ca_certificate' fields are mandatory.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientKey")]
        public virtual string ClientKey { get; set; }

        /// <summary>Output only. Indicates whether the client_key field is set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientKeySet")]
        public virtual System.Nullable<bool> ClientKeySet { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MySQL table.</summary>
    public class MysqlTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// MySQL columns in the database. When unspecified as part of include/exclude objects, includes/excludes
        /// everything.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlColumns")]
        public virtual System.Collections.Generic.IList<MysqlColumn> MysqlColumns { get; set; }

        /// <summary>The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CDC strategy to resume replication from the next available position in the source.</summary>
    public class NextAvailableStartPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>OAuth2 Client Credentials.</summary>
    public class Oauth2ClientCredentials : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Client ID for Salesforce OAuth2 Client Credentials.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientId")]
        public virtual string ClientId { get; set; }

        /// <summary>
        /// Optional. Client secret for Salesforce OAuth2 Client Credentials. Mutually exclusive with the
        /// `secret_manager_stored_client_secret` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientSecret")]
        public virtual string ClientSecret { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the Salesforce OAuth2 client_secret.
        /// Mutually exclusive with the `client_secret` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredClientSecret")]
        public virtual string SecretManagerStoredClientSecret { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>OAuth Client Credentials.</summary>
    public class OauthClientCredentials : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Client ID for OAuth Client Credentials.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientId")]
        public virtual string ClientId { get; set; }

        /// <summary>Required. Client secret for OAuth Client Credentials.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientSecret")]
        public virtual Secret ClientSecret { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>OAuth Refresh Token Credentials.</summary>
    public class OauthRefreshTokenCredentials : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Specifies the OAuth Client Credentials.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthClientCredentials")]
        public virtual OauthClientCredentials OauthClientCredentials { get; set; }

        /// <summary>Required. Specifies the OAuth Refresh Token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("refreshToken")]
        public virtual Secret RefreshToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Object filter to apply the rules to.</summary>
    public class ObjectFilter : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Specific source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceObjectIdentifier")]
        public virtual SourceObjectIdentifier SourceObjectIdentifier { get; set; }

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
        /// successfully been cancelled have google.longrunning.Operation.error value with a google.rpc.Status.code of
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

        /// <summary>Output only. Results of executed validations if there are any.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validationResult")]
        public virtual ValidationResult ValidationResult { get; set; }

        /// <summary>Output only. Name of the verb executed by the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verb")]
        public virtual string Verb { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for Oracle Automatic Storage Management (ASM) connection.</summary>
    public class OracleAsmConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. ASM service name for the Oracle ASM connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("asmService")]
        public virtual string AsmService { get; set; }

        /// <summary>Optional. Connection string attributes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionAttributes")]
        public virtual System.Collections.Generic.IDictionary<string, string> ConnectionAttributes { get; set; }

        /// <summary>Required. Hostname for the Oracle ASM connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>Optional. SSL configuration for the Oracle connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleSslConfig")]
        public virtual OracleSslConfig OracleSslConfig { get; set; }

        /// <summary>
        /// Optional. Password for the Oracle ASM connection. Mutually exclusive with the
        /// `secret_manager_stored_password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>Required. Port for the Oracle ASM connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the Oracle ASM connection password. Mutually
        /// exclusive with the `password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredPassword")]
        public virtual string SecretManagerStoredPassword { get; set; }

        /// <summary>Required. Username for the Oracle ASM connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration to use Oracle ASM to access the log files.</summary>
    public class OracleAsmLogFileAccess : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Oracle Column.</summary>
    public class OracleColumn : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The column name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>The Oracle data type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataType")]
        public virtual string DataType { get; set; }

        /// <summary>Column encoding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encoding")]
        public virtual string Encoding { get; set; }

        /// <summary>Column length.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("length")]
        public virtual System.Nullable<int> Length { get; set; }

        /// <summary>Whether or not the column can accept a null value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nullable")]
        public virtual System.Nullable<bool> Nullable { get; set; }

        /// <summary>The ordinal position of the column in the table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ordinalPosition")]
        public virtual System.Nullable<int> OrdinalPosition { get; set; }

        /// <summary>Column precision.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precision")]
        public virtual System.Nullable<int> Precision { get; set; }

        /// <summary>Whether or not the column represents a primary key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryKey")]
        public virtual System.Nullable<bool> PrimaryKey { get; set; }

        /// <summary>Column scale.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scale")]
        public virtual System.Nullable<int> Scale { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Oracle data source object identifier.</summary>
    public class OracleObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>Required. The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to an Oracle source.</summary>
    public class OracleProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Connection string attributes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionAttributes")]
        public virtual System.Collections.Generic.IDictionary<string, string> ConnectionAttributes { get; set; }

        /// <summary>Required. Database for the Oracle connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseService")]
        public virtual string DatabaseService { get; set; }

        /// <summary>Required. Hostname for the Oracle connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>Optional. Configuration for Oracle ASM connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleAsmConfig")]
        public virtual OracleAsmConfig OracleAsmConfig { get; set; }

        /// <summary>Optional. SSL configuration for the Oracle connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleSslConfig")]
        public virtual OracleSslConfig OracleSslConfig { get; set; }

        /// <summary>
        /// Optional. Password for the Oracle connection. Mutually exclusive with the `secret_manager_stored_password`
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>Port for the Oracle connection, default value is 1521.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the Oracle connection password. Mutually
        /// exclusive with the `password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredPassword")]
        public virtual string SecretManagerStoredPassword { get; set; }

        /// <summary>Required. Username for the Oracle connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Oracle database structure.</summary>
    public class OracleRdbms : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Oracle schemas/databases in the database server.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleSchemas")]
        public virtual System.Collections.Generic.IList<OracleSchema> OracleSchemas { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Oracle schema.</summary>
    public class OracleSchema : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Tables in the schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleTables")]
        public virtual System.Collections.Generic.IList<OracleTable> OracleTables { get; set; }

        /// <summary>The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Oracle SCN position</summary>
    public class OracleScnPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. SCN number from where Logs will be read</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scn")]
        public virtual System.Nullable<long> Scn { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from an Oracle source.</summary>
    public class OracleSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Use Binary Log Parser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("binaryLogParser")]
        public virtual BinaryLogParser BinaryLogParser { get; set; }

        /// <summary>Drop large object values.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dropLargeObjects")]
        public virtual DropLargeObjects DropLargeObjects { get; set; }

        /// <summary>The Oracle objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual OracleRdbms ExcludeObjects { get; set; }

        /// <summary>The Oracle objects to include in the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual OracleRdbms IncludeObjects { get; set; }

        /// <summary>Use LogMiner.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("logMiner")]
        public virtual LogMiner LogMiner { get; set; }

        /// <summary>
        /// Maximum number of concurrent backfill tasks. The number should be non-negative. If not set (or set to 0),
        /// the system's default value is used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentBackfillTasks")]
        public virtual System.Nullable<int> MaxConcurrentBackfillTasks { get; set; }

        /// <summary>
        /// Maximum number of concurrent CDC tasks. The number should be non-negative. If not set (or set to 0), the
        /// system's default value is used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentCdcTasks")]
        public virtual System.Nullable<int> MaxConcurrentCdcTasks { get; set; }

        /// <summary>Stream large object values.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("streamLargeObjects")]
        public virtual StreamLargeObjects StreamLargeObjects { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Oracle SSL configuration information.</summary>
    public class OracleSslConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Input only. PEM-encoded certificate of the CA that signed the source database server's certificate.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificate")]
        public virtual string CaCertificate { get; set; }

        /// <summary>
        /// Output only. Indicates whether the ca_certificate field has been set for this Connection-Profile.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificateSet")]
        public virtual System.Nullable<bool> CaCertificateSet { get; set; }

        /// <summary>
        /// Optional. The distinguished name (DN) mentioned in the server certificate. This corresponds to
        /// SSL_SERVER_CERT_DN sqlnet parameter. Refer
        /// https://docs.oracle.com/en/database/oracle/oracle-database/19/netrf/local-naming-parameters-in-tns-ora-file.html#GUID-70AB0695-A9AA-4A94-B141-4C605236EEB7
        /// If this field is not provided, the DN matching is not enforced.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverCertificateDistinguishedName")]
        public virtual string ServerCertificateDistinguishedName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Oracle table.</summary>
    public class OracleTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Oracle columns in the schema. When unspecified as part of include/exclude objects, includes/excludes
        /// everything.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleColumns")]
        public virtual System.Collections.Generic.IList<OracleColumn> OracleColumns { get; set; }

        /// <summary>The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PostgreSQL Column.</summary>
    public class PostgresqlColumn : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The column name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>The PostgreSQL data type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataType")]
        public virtual string DataType { get; set; }

        /// <summary>Column length.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("length")]
        public virtual System.Nullable<int> Length { get; set; }

        /// <summary>Whether or not the column can accept a null value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nullable")]
        public virtual System.Nullable<bool> Nullable { get; set; }

        /// <summary>The ordinal position of the column in the table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ordinalPosition")]
        public virtual System.Nullable<int> OrdinalPosition { get; set; }

        /// <summary>Column precision.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precision")]
        public virtual System.Nullable<int> Precision { get; set; }

        /// <summary>Whether or not the column represents a primary key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryKey")]
        public virtual System.Nullable<bool> PrimaryKey { get; set; }

        /// <summary>Column scale.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scale")]
        public virtual System.Nullable<int> Scale { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PostgreSQL data source object identifier.</summary>
    public class PostgresqlObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>Required. The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a PostgreSQL source or destination.</summary>
    public class PostgresqlProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Database for the PostgreSQL connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>Required. Hostname for the PostgreSQL connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>
        /// Optional. Password for the PostgreSQL connection. Mutually exclusive with the
        /// `secret_manager_stored_password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>Port for the PostgreSQL connection, default value is 5432.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the PostgreSQL connection password. Mutually
        /// exclusive with the `password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredPassword")]
        public virtual string SecretManagerStoredPassword { get; set; }

        /// <summary>
        /// Optional. SSL configuration for the PostgreSQL connection. In case PostgresqlSslConfig is not set, the
        /// connection will use the default SSL mode, which is `prefer` (i.e. this mode will only use encryption if
        /// enabled from database side, otherwise will use unencrypted communication)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslConfig")]
        public virtual PostgresqlSslConfig SslConfig { get; set; }

        /// <summary>Required. Username for the PostgreSQL connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PostgreSQL database structure.</summary>
    public class PostgresqlRdbms : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>PostgreSQL schemas in the database server.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlSchemas")]
        public virtual System.Collections.Generic.IList<PostgresqlSchema> PostgresqlSchemas { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PostgreSQL schema.</summary>
    public class PostgresqlSchema : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Tables in the schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlTables")]
        public virtual System.Collections.Generic.IList<PostgresqlTable> PostgresqlTables { get; set; }

        /// <summary>The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a PostgreSQL source.</summary>
    public class PostgresqlSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The PostgreSQL objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual PostgresqlRdbms ExcludeObjects { get; set; }

        /// <summary>The PostgreSQL objects to include in the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual PostgresqlRdbms IncludeObjects { get; set; }

        /// <summary>
        /// Maximum number of concurrent backfill tasks. The number should be non negative. If not set (or set to 0),
        /// the system's default value will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentBackfillTasks")]
        public virtual System.Nullable<int> MaxConcurrentBackfillTasks { get; set; }

        /// <summary>
        /// Required. The name of the publication that includes the set of all tables that are defined in the stream's
        /// include_objects.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publication")]
        public virtual string Publication { get; set; }

        /// <summary>
        /// Required. Immutable. The name of the logical replication slot that's configured with the pgoutput plugin.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("replicationSlot")]
        public virtual string ReplicationSlot { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PostgreSQL SSL configuration information.</summary>
    public class PostgresqlSslConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// If this field is set, the communication will be encrypted with TLS encryption and both the server identity
        /// and the client identity will be authenticated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverAndClientVerification")]
        public virtual ServerAndClientVerification ServerAndClientVerification { get; set; }

        /// <summary>
        ///  If this field is set, the communication will be encrypted with TLS encryption and the server identity will
        /// be authenticated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverVerification")]
        public virtual ServerVerification ServerVerification { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PostgreSQL table.</summary>
    public class PostgresqlTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// PostgreSQL columns in the schema. When unspecified as part of include/exclude objects, includes/excludes
        /// everything.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlColumns")]
        public virtual System.Collections.Generic.IList<PostgresqlColumn> PostgresqlColumns { get; set; }

        /// <summary>The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Describes what preconditions have failed. For example, if an RPC failed because it required the Terms of Service
    /// to be acknowledged, it could list the terms of service violation in the PreconditionFailure message.
    /// </summary>
    public class PreconditionFailure : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Describes all precondition violations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("violations")]
        public virtual System.Collections.Generic.IList<PreconditionFailureViolation> Violations { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A message type used to describe a single precondition failure.</summary>
    public class PreconditionFailureViolation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A description of how the precondition failed. Developers can use this description to understand how to fix
        /// the failure. For example: "Terms of service not accepted".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>
        /// The subject, relative to the type, that failed. For example, "google.com/cloud" relative to the "TOS" type
        /// would indicate which terms of service is being referenced.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subject")]
        public virtual string Subject { get; set; }

        /// <summary>
        /// The type of PreconditionFailure. We recommend using a service-specific enum type to define the supported
        /// precondition violation subjects. For example, "TOS" for "Terms of Service violation".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The PrivateConnection resource is used to establish private connectivity between Datastream and a customer's
    /// network.
    /// </summary>
    public class PrivateConnection : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The create time of the resource.</summary>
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

        /// <summary>Required. Display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. In case of error, the details of the error in a user-friendly format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual Error Error { get; set; }

        /// <summary>Labels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Output only. Identifier. The resource's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>PSC Interface Config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscInterfaceConfig")]
        public virtual PscInterfaceConfig PscInterfaceConfig { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzi")]
        public virtual System.Nullable<bool> SatisfiesPzi { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzs")]
        public virtual System.Nullable<bool> SatisfiesPzs { get; set; }

        /// <summary>Output only. The state of the Private Connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The update time of the resource.</summary>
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

        /// <summary>VPC Peering Config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpcPeeringConfig")]
        public virtual VpcPeeringConfig VpcPeeringConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Private Connectivity</summary>
    public class PrivateConnectivity : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. A reference to a private connection resource. Format:
        /// `projects/{project}/locations/{location}/privateConnections/{name}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateConnection")]
        public virtual string PrivateConnection { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The PSC Interface configuration is used to create PSC Interface between Datastream and the consumer's PSC.
    /// </summary>
    public class PscInterfaceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Fully qualified name of the Network Attachment that Datastream will connect to. Format:
        /// `projects/{project}/regions/{region}/networkAttachments/{name}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkAttachment")]
        public virtual string NetworkAttachment { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Describes how a quota check failed. For example if a daily limit was exceeded for the calling project, a service
    /// could respond with a QuotaFailure detail containing the project id and the description of the quota limit that
    /// was exceeded. If the calling project hasn't enabled the service in the developer console, then a service could
    /// respond with the project id and set `service_disabled` to true. Also see RetryInfo and Help types for other
    /// details about handling a quota failure.
    /// </summary>
    public class QuotaFailure : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Describes all quota violations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("violations")]
        public virtual System.Collections.Generic.IList<QuotaFailureViolation> Violations { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A message type used to describe a single quota violation. For example, a daily quota or a custom quota that was
    /// exceeded.
    /// </summary>
    public class QuotaFailureViolation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The API Service from which the `QuotaFailure.Violation` originates. In some cases, Quota issues originate
        /// from an API Service other than the one that was called. In other words, a dependency of the called API
        /// Service could be the cause of the `QuotaFailure`, and this field would have the dependency API service name.
        /// For example, if the called API is Kubernetes Engine API (container.googleapis.com), and a quota violation
        /// occurs in the Kubernetes Engine API itself, this field would be "container.googleapis.com". On the other
        /// hand, if the quota violation occurs when the Kubernetes Engine API creates VMs in the Compute Engine API
        /// (compute.googleapis.com), this field would be "compute.googleapis.com".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiService")]
        public virtual string ApiService { get; set; }

        /// <summary>
        /// A description of how the quota check failed. Clients can use this description to find more about the quota
        /// configuration in the service's public documentation, or find the relevant quota limit to adjust through
        /// developer console. For example: "Service disabled" or "Daily Limit for read operations exceeded".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>
        /// The new quota value being rolled out at the time of the violation. At the completion of the rollout, this
        /// value will be enforced in place of quota_value. If no rollout is in progress at the time of the violation,
        /// this field is not set. For example, if at the time of the violation a rollout is in progress changing the
        /// number of CPUs quota from 10 to 20, 20 would be the value of this field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("futureQuotaValue")]
        public virtual System.Nullable<long> FutureQuotaValue { get; set; }

        /// <summary>
        /// The dimensions of the violated quota. Every non-global quota is enforced on a set of dimensions. While quota
        /// metric defines what to count, the dimensions specify for what aspects the counter should be increased. For
        /// example, the quota "CPUs per region per VM family" enforces a limit on the metric
        /// "compute.googleapis.com/cpus_per_vm_family" on dimensions "region" and "vm_family". And if the violation
        /// occurred in region "us-central1" and for VM family "n1", the quota_dimensions would be, { "region":
        /// "us-central1", "vm_family": "n1", } When a quota is enforced globally, the quota_dimensions would always be
        /// empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quotaDimensions")]
        public virtual System.Collections.Generic.IDictionary<string, string> QuotaDimensions { get; set; }

        /// <summary>
        /// The id of the violated quota. Also know as "limit name", this is the unique identifier of a quota in the
        /// context of an API service. For example, "CPUS-PER-VM-FAMILY-per-project-region".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quotaId")]
        public virtual string QuotaId { get; set; }

        /// <summary>
        /// The metric of the violated quota. A quota metric is a named counter to measure usage, such as API requests
        /// or CPUs. When an activity occurs in a service, such as Virtual Machine allocation, one or more quota metrics
        /// may be affected. For example, "compute.googleapis.com/cpus_per_vm_family",
        /// "storage.googleapis.com/internet_egress_bandwidth".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quotaMetric")]
        public virtual string QuotaMetric { get; set; }

        /// <summary>
        /// The enforced quota value at the time of the `QuotaFailure`. For example, if the enforced quota value at the
        /// time of the `QuotaFailure` on the number of CPUs is "10", then the value of this field would reflect this
        /// quantity.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quotaValue")]
        public virtual System.Nullable<long> QuotaValue { get; set; }

        /// <summary>The subject on which the quota check failed. For example, "clientip:" or "project:".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subject")]
        public virtual string Subject { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Contains metadata about the request that clients can attach when filing a bug or providing other forms of
    /// feedback.
    /// </summary>
    public class RequestInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// An opaque string that should only be interpreted by the service generating it. For example, it can be used
        /// to identify requests in the service's logs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Any data that was used to serve this request. For example, an encrypted stack trace that can be sent back to
        /// the service provider for debugging.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("servingData")]
        public virtual string ServingData { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes the resource that is being accessed.</summary>
    public class ResourceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Describes what error is encountered when accessing this resource. For example, updating a cloud project may
        /// require the `writer` permission on the developer console project.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>The owner of the resource (optional). For example, "user:" or "project:".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("owner")]
        public virtual string Owner { get; set; }

        /// <summary>
        /// The name of the resource being accessed. For example, a shared calendar name:
        /// "example.com_4fghdhgsrgh@group.calendar.google.com", if the current error is
        /// google.rpc.Code.PERMISSION_DENIED.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceName")]
        public virtual string ResourceName { get; set; }

        /// <summary>
        /// A name for the type of resource being accessed, e.g. "sql table", "cloud storage bucket", "file", "Google
        /// calendar"; or the type URL of the resource: e.g. "type.googleapis.com/google.pubsub.v1.Topic".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Describes when the clients can retry a failed request. Clients could ignore the recommendation here or retry
    /// when this information is missing from error responses. It's always recommended that clients should use
    /// exponential backoff when retrying. Clients should wait until `retry_delay` amount of time has passed since
    /// receiving the error response before retrying. If retrying requests also fail, clients should use an exponential
    /// backoff scheme to gradually increase the delay between retries based on `retry_delay`, until either a maximum
    /// number of retries have been reached or a maximum retry delay cap has been reached.
    /// </summary>
    public class RetryInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Clients should wait at least this long between retrying the same request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retryDelay")]
        public virtual object RetryDelay { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The route resource is the child of the private connection resource, used for defining a route for a private
    /// connection.
    /// </summary>
    public class Route : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The create time of the resource.</summary>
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

        /// <summary>Required. Destination address for connection</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationAddress")]
        public virtual string DestinationAddress { get; set; }

        /// <summary>Destination port for connection</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationPort")]
        public virtual System.Nullable<int> DestinationPort { get; set; }

        /// <summary>Required. Display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Labels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Output only. Identifier. The resource's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The update time of the resource.</summary>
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

    /// <summary>A set of rules to apply to a set of objects.</summary>
    public class RuleSet : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. List of customization rules to apply.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customizationRules")]
        public virtual System.Collections.Generic.IList<CustomizationRule> CustomizationRules { get; set; }

        /// <summary>Required. Object filter to apply the customization rules to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("objectFilter")]
        public virtual ObjectFilter ObjectFilter { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for running a stream.</summary>
    public class RunStreamRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The CDC strategy of the stream. If not set, the system's default value will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cdcStrategy")]
        public virtual CdcStrategy CdcStrategy { get; set; }

        /// <summary>Optional. Update the stream without validating it.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("force")]
        public virtual System.Nullable<bool> Force { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Salesforce field.</summary>
    public class SalesforceField : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The data type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataType")]
        public virtual string DataType { get; set; }

        /// <summary>The field name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Indicates whether the field can accept nil values.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nillable")]
        public virtual System.Nullable<bool> Nillable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a Salesforce Marketing Cloud source.</summary>
    public class SalesforceMarketingCloudProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Input only. Credentials for authenticating with the Salesforce Marketing Cloud API.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthClientCredentials")]
        public virtual OauthClientCredentials OauthClientCredentials { get; set; }

        /// <summary>
        /// Required. Subdomain for the Salesforce Marketing Cloud connection. Example: if your specific endpoint is
        /// `https://{your-specific-subdomain}.rest.marketingcloudapis.com/`, the subdomain is
        /// `{your-specific-subdomain}`. Must be 1-63 characters, start and end with an alphanumeric character, and
        /// contain only lowercase letters, numbers, and hyphens (-).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subdomain")]
        public virtual string Subdomain { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a Salesforce Marketing Cloud source.</summary>
    public class SalesforceMarketingCloudSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual SourceCatalog ExcludeObjects { get; set; }

        /// <summary>
        /// Required. Specifies the polling interval for a full refresh of objects that do not support incremental sync.
        /// If not set, a default value of 24 hours is used. The duration must be between 1 and 24 hours, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullRefreshPollingInterval")]
        public virtual object FullRefreshPollingInterval { get; set; }

        /// <summary>Optional. The objects to retrieve from the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual SourceCatalog IncludeObjects { get; set; }

        /// <summary>
        /// Required. Incremental sync polling interval for all objects. If not set, a default value of `5 minutes` is
        /// used. The duration must be from `5 minutes` to `24 hours`, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pollingInterval")]
        public virtual object PollingInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Salesforce object.</summary>
    public class SalesforceObject : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Salesforce fields. When unspecified as part of include objects, includes everything, when unspecified as
        /// part of exclude objects, excludes nothing.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fields")]
        public virtual System.Collections.Generic.IList<SalesforceField> Fields { get; set; }

        /// <summary>The object name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("objectName")]
        public virtual string ObjectName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Salesforce data source object identifier.</summary>
    public class SalesforceObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The object name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("objectName")]
        public virtual string ObjectName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Salesforce organization structure.</summary>
    public class SalesforceOrg : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Salesforce objects in the database server.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("objects")]
        public virtual System.Collections.Generic.IList<SalesforceObject> Objects { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a Salesforce source.</summary>
    public class SalesforceProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Domain endpoint for the Salesforce connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domain")]
        public virtual string Domain { get; set; }

        /// <summary>Connected app authentication.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauth2ClientCredentials")]
        public virtual Oauth2ClientCredentials Oauth2ClientCredentials { get; set; }

        /// <summary>
        /// Deprecated: Salesforce is retiring Username-Password authentication. Use `oauth2_client_credentials`
        /// instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userCredentials")]
        public virtual UserCredentials UserCredentials { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a Salesforce source.</summary>
    public class SalesforceSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The Salesforce objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual SalesforceOrg ExcludeObjects { get; set; }

        /// <summary>The Salesforce objects to retrieve from the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual SalesforceOrg IncludeObjects { get; set; }

        /// <summary>
        /// Required. Salesforce objects polling interval. The interval at which new changes will be polled for each
        /// object. The duration must be from `5 minutes` to `24 hours`, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pollingInterval")]
        public virtual object PollingInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A confidential piece of information where the actual value is either directly specified in the message as a raw
    /// string or stored in GCP secret manager.
    /// </summary>
    public class Secret : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Input only. The actual raw value of the secret as plain text.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rawValue")]
        public virtual string RawValue { get; set; }

        /// <summary>
        /// Optional. A Secret Manager resource name storing the actual value of the secret. Supported formats: *
        /// projects/{project}/locations/{location}/secrets/{secret}/versions/{version} *
        /// projects/{project}/secrets/{secret}/versions/{version}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretVersion")]
        public virtual string SecretVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message represents the option where Datastream will enforce the encryption and authenticate the server identity
    /// as well as the client identity. ca_certificate, client_certificate and client_key must be set if user selects
    /// this option.
    /// </summary>
    public class ServerAndClientVerification : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Input only. PEM-encoded server root CA certificate.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificate")]
        public virtual string CaCertificate { get; set; }

        /// <summary>
        /// Required. Input only. PEM-encoded certificate used by the source database to authenticate the client
        /// identity (i.e., the Datastream's identity). This certificate is signed by either a root certificate trusted
        /// by the server or one or more intermediate certificates (which is stored with the leaf certificate) to link
        /// the this certificate to the trusted root certificate.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCertificate")]
        public virtual string ClientCertificate { get; set; }

        /// <summary>
        /// Optional. Input only. PEM-encoded private key associated with the client certificate. This value will be
        /// used during the SSL/TLS handshake, allowing the PostgreSQL server to authenticate the client's identity,
        /// i.e. identity of the Datastream.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientKey")]
        public virtual string ClientKey { get; set; }

        /// <summary>
        /// Optional. The hostname mentioned in the Subject or SAN extension of the server certificate. If this field is
        /// not provided, the hostname in the server certificate is not validated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverCertificateHostname")]
        public virtual string ServerCertificateHostname { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message represents the option where Datastream will enforce the encryption and authenticate the server identity.
    /// ca_certificate must be set if user selects this option.
    /// </summary>
    public class ServerVerification : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Input only. PEM-encoded server root CA certificate.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caCertificate")]
        public virtual string CaCertificate { get; set; }

        /// <summary>
        /// Optional. The hostname mentioned in the Subject or SAN extension of the server certificate. If this field is
        /// not provided, the hostname in the server certificate is not validated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverCertificateHostname")]
        public virtual string ServerCertificateHostname { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a ServiceNow source.</summary>
    public class ServiceNowProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The instance of the ServiceNow account. This is the `` part of the URL `https://.service-now.com`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instance")]
        public virtual string Instance { get; set; }

        /// <summary>Credentials for authenticating with the ServiceNow API.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthClientCredentials")]
        public virtual OauthClientCredentials OauthClientCredentials { get; set; }

        /// <summary>User-password authentication.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userPasswordCredentials")]
        public virtual UserPasswordCredentials UserPasswordCredentials { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a ServiceNow source.</summary>
    public class ServiceNowSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual SourceCatalog ExcludeObjects { get; set; }

        /// <summary>Optional. The objects to retrieve from the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual SourceCatalog IncludeObjects { get; set; }

        /// <summary>
        /// Required. Incremental sync polling interval for all objects. If not set, a default value of `5 minutes` is
        /// used. The duration must be from `5 minutes` to `24 hours`, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pollingInterval")]
        public virtual object PollingInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A single target dataset to which all data will be streamed.</summary>
    public class SingleTargetDataset : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The dataset ID of the target dataset. DatasetIds allowed characters:
        /// https://cloud.google.com/bigquery/docs/reference/rest/v2/datasets#datasetreference.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datasetId")]
        public virtual string DatasetId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Source catalog.</summary>
    public class SourceCatalog : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Source objects in the catalog.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("objects")]
        public virtual System.Collections.Generic.IList<SourceObject> Objects { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The configuration of the stream source.</summary>
    public class SourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Dataverse data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataverseSourceConfig")]
        public virtual DataverseSourceConfig DataverseSourceConfig { get; set; }

        /// <summary>MongoDB data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mongodbSourceConfig")]
        public virtual MongodbSourceConfig MongodbSourceConfig { get; set; }

        /// <summary>MySQL data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlSourceConfig")]
        public virtual MysqlSourceConfig MysqlSourceConfig { get; set; }

        /// <summary>Oracle data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleSourceConfig")]
        public virtual OracleSourceConfig OracleSourceConfig { get; set; }

        /// <summary>PostgreSQL data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlSourceConfig")]
        public virtual PostgresqlSourceConfig PostgresqlSourceConfig { get; set; }

        /// <summary>Salesforce Marketing Cloud data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceMarketingCloudSourceConfig")]
        public virtual SalesforceMarketingCloudSourceConfig SalesforceMarketingCloudSourceConfig { get; set; }

        /// <summary>Salesforce data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceSourceConfig")]
        public virtual SalesforceSourceConfig SalesforceSourceConfig { get; set; }

        /// <summary>ServiceNow data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceNowSourceConfig")]
        public virtual ServiceNowSourceConfig ServiceNowSourceConfig { get; set; }

        /// <summary>
        /// Required. Source connection profile resource. Format:
        /// `projects/{project}/locations/{location}/connectionProfiles/{name}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceConnectionProfile")]
        public virtual string SourceConnectionProfile { get; set; }

        /// <summary>Spanner data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerSourceConfig")]
        public virtual SpannerSourceConfig SpannerSourceConfig { get; set; }

        /// <summary>SQLServer data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlServerSourceConfig")]
        public virtual SqlServerSourceConfig SqlServerSourceConfig { get; set; }

        /// <summary>Optional. Workday data source configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workdaySourceConfig")]
        public virtual WorkdaySourceConfig WorkdaySourceConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Destination datasets are created so that hierarchy of the destination data objects matches the source hierarchy.
    /// </summary>
    public class SourceHierarchyDatasets : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The dataset template to use for dynamic dataset creation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datasetTemplate")]
        public virtual DatasetTemplate DatasetTemplate { get; set; }

        /// <summary>
        /// Optional. The project id of the BigQuery dataset. If not specified, the project will be inferred from the
        /// stream resource.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Source object.</summary>
    public class SourceObject : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The object name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("objectName")]
        public virtual string ObjectName { get; set; }

        /// <summary>
        /// Optional. Source properties. When unspecified as part of include objects, includes everything, when
        /// unspecified as part of exclude objects, excludes nothing.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("properties")]
        public virtual System.Collections.Generic.IList<SourceProperty> Properties { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an identifier of an object in the data source.</summary>
    public class SourceObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>MongoDB data source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mongodbIdentifier")]
        public virtual MongodbObjectIdentifier MongodbIdentifier { get; set; }

        /// <summary>Mysql data source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlIdentifier")]
        public virtual MysqlObjectIdentifier MysqlIdentifier { get; set; }

        /// <summary>Oracle data source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleIdentifier")]
        public virtual OracleObjectIdentifier OracleIdentifier { get; set; }

        /// <summary>PostgreSQL data source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresqlIdentifier")]
        public virtual PostgresqlObjectIdentifier PostgresqlIdentifier { get; set; }

        /// <summary>Salesforce data source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salesforceIdentifier")]
        public virtual SalesforceObjectIdentifier SalesforceIdentifier { get; set; }

        /// <summary>Spanner data source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerIdentifier")]
        public virtual SpannerObjectIdentifier SpannerIdentifier { get; set; }

        /// <summary>SQLServer data source object identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlServerIdentifier")]
        public virtual SqlServerObjectIdentifier SqlServerIdentifier { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Source property.</summary>
    public class SourceProperty : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether or not the property is a primary key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryKey")]
        public virtual System.Nullable<bool> PrimaryKey { get; set; }

        /// <summary>
        /// Optional. Source properties. When specified, it means that the current property contains nested properties
        /// of its own. When unspecified as part of include objects, includes everything, when unspecified as part of
        /// exclude objects, excludes nothing.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("properties")]
        public virtual System.Collections.Generic.IList<SourceProperty> Properties { get; set; }

        /// <summary>Required. The property name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("propertyName")]
        public virtual string PropertyName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a position in a Spanner change stream from which to start replicating.</summary>
    public class SpannerChangeStreamPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _startTimeRaw;

        private object _startTime;

        /// <summary>
        /// Required. The timestamp to start change stream queries from. The timestamp must be a positive value.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startTime")]
        public virtual string StartTimeRaw
        {
            get => _startTimeRaw;
            set
            {
                _startTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _startTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="StartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use StartTimeDateTimeOffset instead.")]
        public virtual object StartTime
        {
            get => _startTime;
            set
            {
                _startTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _startTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="StartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? StartTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(StartTimeRaw);
            set => StartTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Spanner column.</summary>
    public class SpannerColumn : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The column name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>Optional. Spanner data type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataType")]
        public virtual string DataType { get; set; }

        /// <summary>Optional. Whether or not the column is a primary key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isPrimaryKey")]
        public virtual System.Nullable<bool> IsPrimaryKey { get; set; }

        /// <summary>Optional. The ordinal position of the column in the table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ordinalPosition")]
        public virtual System.Nullable<long> OrdinalPosition { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Spanner database structure.</summary>
    public class SpannerDatabase : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Spanner schemas in the database.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemas")]
        public virtual System.Collections.Generic.IList<SpannerSchema> Schemas { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Spanner data source object identifier.</summary>
    public class SpannerObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>Required. The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a Spanner source.</summary>
    public class SpannerProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Immutable. Cloud Spanner database resource. This field is immutable. Must be in the format:
        /// projects/{project}/instances/{instance}/databases/{database_id}.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>
        /// Optional. The Spanner endpoint to connect to. Defaults to the global endpoint
        /// (https://spanner.googleapis.com). Must be in the format: https://spanner.{region}.rep.googleapis.com.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Spanner schema.</summary>
    public class SpannerSchema : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>Optional. Spanner tables in the schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tables")]
        public virtual System.Collections.Generic.IList<SpannerTable> Tables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a Spanner source.</summary>
    public class SpannerSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether to use Data Boost for Spanner backfills. Defaults to false if not set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backfillDataBoostEnabled")]
        public virtual System.Nullable<bool> BackfillDataBoostEnabled { get; set; }

        /// <summary>Required. Immutable. The change stream name to use for the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("changeStreamName")]
        public virtual string ChangeStreamName { get; set; }

        /// <summary>
        /// Optional. The Spanner objects to avoid retrieving. If some objects are both included and excluded, an error
        /// will be thrown.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual SpannerDatabase ExcludeObjects { get; set; }

        /// <summary>Optional. The FGAC role to use for the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fgacRole")]
        public virtual string FgacRole { get; set; }

        /// <summary>
        /// Optional. The Spanner objects to retrieve from the data source. If some objects are both included and
        /// excluded, an error will be thrown.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual SpannerDatabase IncludeObjects { get; set; }

        /// <summary>Optional. Maximum number of concurrent backfill tasks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentBackfillTasks")]
        public virtual System.Nullable<int> MaxConcurrentBackfillTasks { get; set; }

        /// <summary>Optional. Maximum number of concurrent CDC tasks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentCdcTasks")]
        public virtual System.Nullable<int> MaxConcurrentCdcTasks { get; set; }

        /// <summary>Optional. The RPC priority to use for the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerRpcPriority")]
        public virtual string SpannerRpcPriority { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Spanner table.</summary>
    public class SpannerTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Spanner columns in the table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("columns")]
        public virtual System.Collections.Generic.IList<SpannerColumn> Columns { get; set; }

        /// <summary>Required. The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CDC strategy to start replicating from a specific position in the source.</summary>
    public class SpecificStartPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>MongoDB change stream position to start replicating from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mongodbChangeStreamPosition")]
        public virtual MongodbChangeStreamPosition MongodbChangeStreamPosition { get; set; }

        /// <summary>MySQL GTID set to start replicating from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlGtidPosition")]
        public virtual MysqlGtidPosition MysqlGtidPosition { get; set; }

        /// <summary>MySQL specific log position to start replicating from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mysqlLogPosition")]
        public virtual MysqlLogPosition MysqlLogPosition { get; set; }

        /// <summary>Oracle SCN to start replicating from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oracleScnPosition")]
        public virtual OracleScnPosition OracleScnPosition { get; set; }

        /// <summary>Optional. Spanner change stream position to start replicating from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spannerChangeStreamPosition")]
        public virtual SpannerChangeStreamPosition SpannerChangeStreamPosition { get; set; }

        /// <summary>SqlServer LSN to start replicating from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlServerLsnPosition")]
        public virtual SqlServerLsnPosition SqlServerLsnPosition { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration to use Change Tables CDC read method.</summary>
    public class SqlServerChangeTables : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. DDL configuration for change tables.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ddlConfig")]
        public virtual SqlServerDdlConfig DdlConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SQLServer Column.</summary>
    public class SqlServerColumn : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The column name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>The SQLServer data type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataType")]
        public virtual string DataType { get; set; }

        /// <summary>Column length.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("length")]
        public virtual System.Nullable<int> Length { get; set; }

        /// <summary>Whether or not the column can accept a null value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nullable")]
        public virtual System.Nullable<bool> Nullable { get; set; }

        /// <summary>The ordinal position of the column in the table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ordinalPosition")]
        public virtual System.Nullable<int> OrdinalPosition { get; set; }

        /// <summary>Column precision.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precision")]
        public virtual System.Nullable<int> Precision { get; set; }

        /// <summary>Whether or not the column represents a primary key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryKey")]
        public virtual System.Nullable<bool> PrimaryKey { get; set; }

        /// <summary>Column scale.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scale")]
        public virtual System.Nullable<int> Scale { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DDL configuration for change tables.</summary>
    public class SqlServerDdlConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If set to true, Datastream will automatically create a new capture instance when DDL is detected
        /// on a table.The customer will be responsible for deleting it so that the next set of DDLs can be handled. The
        /// default is false and it means that DDL's will not be handled .
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoCreateNewCaptureInstanceOnDdl")]
        public virtual System.Nullable<bool> AutoCreateNewCaptureInstanceOnDdl { get; set; }

        /// <summary>
        /// Optional. If set to true, Datastream will automatically delete the old capture instance after creating a new
        /// one to support a DDL change. The default is false and means that the customer has to delete the old capture
        /// instance manually.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoDeleteOldCaptureInstance")]
        public virtual System.Nullable<bool> AutoDeleteOldCaptureInstance { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SQL Server LSN position</summary>
    public class SqlServerLsnPosition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Log sequence number (LSN) from where Logs will be read</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lsn")]
        public virtual string Lsn { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SQLServer data source object identifier.</summary>
    public class SqlServerObjectIdentifier : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>Required. The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a SQLServer source.</summary>
    public class SqlServerProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Database for the SQLServer connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>Required. Hostname for the SQLServer connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>
        /// Optional. Password for the SQLServer connection. Mutually exclusive with the
        /// `secret_manager_stored_password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>Port for the SQLServer connection, default value is 1433.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the SQLServer connection password. Mutually
        /// exclusive with the `password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredPassword")]
        public virtual string SecretManagerStoredPassword { get; set; }

        /// <summary>Optional. SSL configuration for the SQLServer connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslConfig")]
        public virtual SqlServerSslConfig SslConfig { get; set; }

        /// <summary>Required. Username for the SQLServer connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SQLServer database structure.</summary>
    public class SqlServerRdbms : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>SQLServer schemas in the database server.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemas")]
        public virtual System.Collections.Generic.IList<SqlServerSchema> Schemas { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SQLServer schema.</summary>
    public class SqlServerSchema : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The schema name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>Tables in the schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tables")]
        public virtual System.Collections.Generic.IList<SqlServerTable> Tables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a SQLServer source.</summary>
    public class SqlServerSourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>CDC reader reads from change tables.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("changeTables")]
        public virtual SqlServerChangeTables ChangeTables { get; set; }

        /// <summary>The SQLServer objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual SqlServerRdbms ExcludeObjects { get; set; }

        /// <summary>The SQLServer objects to include in the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual SqlServerRdbms IncludeObjects { get; set; }

        /// <summary>Max concurrent backfill tasks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentBackfillTasks")]
        public virtual System.Nullable<int> MaxConcurrentBackfillTasks { get; set; }

        /// <summary>Max concurrent CDC tasks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxConcurrentCdcTasks")]
        public virtual System.Nullable<int> MaxConcurrentCdcTasks { get; set; }

        /// <summary>CDC reader reads from transaction logs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transactionLogs")]
        public virtual SqlServerTransactionLogs TransactionLogs { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SQL Server SSL configuration information.</summary>
    public class SqlServerSslConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// If set, Datastream will enforce encryption without authenticating server identity. Server certificates will
        /// be trusted by default.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("basicEncryption")]
        public virtual BasicEncryption BasicEncryption { get; set; }

        /// <summary>If set, Datastream will enforce encryption and authenticate server identity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionAndServerValidation")]
        public virtual EncryptionAndServerValidation EncryptionAndServerValidation { get; set; }

        /// <summary>
        /// If set, Datastream will not enforce encryption. If the DB server mandates encryption, then connection will
        /// be encrypted but server identity will not be authenticated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionNotEnforced")]
        public virtual EncryptionNotEnforced EncryptionNotEnforced { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SQLServer table.</summary>
    public class SqlServerTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// SQLServer columns in the schema. When unspecified as part of include/exclude objects, includes/excludes
        /// everything.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("columns")]
        public virtual System.Collections.Generic.IList<SqlServerColumn> Columns { get; set; }

        /// <summary>The table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration to use Transaction Logs CDC read method.</summary>
    public class SqlServerTransactionLogs : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Srv connection format.</summary>
    public class SrvConnectionFormat : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Standard connection format.</summary>
    public class StandardConnectionFormat : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Deprecated: Use the `additional_options` map to specify the `directConnection` parameter instead.
        /// For example: `additional_options = {"directConnection": "true"}`. Specifies whether the client connects
        /// directly to the host[:port] in the connection URI.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directConnection")]
        public virtual System.Nullable<bool> DirectConnection { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request for manually initiating a backfill job for a specific stream object.</summary>
    public class StartBackfillJobRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Optional event filter. If not set, or empty, the backfill will be performed on the entire object.
        /// This is currently used for partial backfill and only supported for SQL sources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventFilter")]
        public virtual EventFilter EventFilter { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for manually initiating a backfill job for a specific stream object.</summary>
    public class StartBackfillJobResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The stream object resource a backfill job was started for.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("object")]
        public virtual StreamObject Object__ { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Static IP address connectivity. Used when the source database is configured to allow incoming connections from
    /// the Datastream public IP addresses for the region specified in the connection profile.
    /// </summary>
    public class StaticServiceIpConnectivity : Google.Apis.Requests.IDirectResponseSchema
    {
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

    /// <summary>Request for manually stopping a running backfill job for a specific stream object.</summary>
    public class StopBackfillJobRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for manually stop a backfill job for a specific stream object.</summary>
    public class StopBackfillJobResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The stream object resource the backfill job was stopped for.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("object")]
        public virtual StreamObject Object__ { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A resource representing streaming data from a source to a destination.</summary>
    public class Stream : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Automatically backfill objects included in the stream source configuration. Specific objects can be
        /// excluded.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backfillAll")]
        public virtual BackfillAllStrategy BackfillAll { get; set; }

        /// <summary>Do not automatically backfill any objects.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backfillNone")]
        public virtual BackfillNoneStrategy BackfillNone { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The creation time of the stream.</summary>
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
        /// Immutable. A reference to a KMS encryption key. If provided, it will be used to encrypt the data. If left
        /// blank, data will be encrypted using an internal Stream-specific encryption key provisioned through KMS.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customerManagedEncryptionKey")]
        public virtual string CustomerManagedEncryptionKey { get; set; }

        /// <summary>Required. Destination connection profile configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationConfig")]
        public virtual DestinationConfig DestinationConfig { get; set; }

        /// <summary>Required. Display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. Errors on the Stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<Error> Errors { get; set; }

        /// <summary>Labels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        private string _lastRecoveryTimeRaw;

        private object _lastRecoveryTime;

        /// <summary>
        /// Output only. If the stream was recovered, the time of the last recovery. Note: This field is currently
        /// experimental.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastRecoveryTime")]
        public virtual string LastRecoveryTimeRaw
        {
            get => _lastRecoveryTimeRaw;
            set
            {
                _lastRecoveryTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastRecoveryTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastRecoveryTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastRecoveryTimeDateTimeOffset instead.")]
        public virtual object LastRecoveryTime
        {
            get => _lastRecoveryTime;
            set
            {
                _lastRecoveryTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastRecoveryTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastRecoveryTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastRecoveryTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastRecoveryTimeRaw);
            set => LastRecoveryTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Identifier. The stream's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Optional. Rule sets to apply to the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ruleSets")]
        public virtual System.Collections.Generic.IList<RuleSet> RuleSets { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzi")]
        public virtual System.Nullable<bool> SatisfiesPzi { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzs")]
        public virtual System.Nullable<bool> SatisfiesPzs { get; set; }

        /// <summary>Required. Source connection profile configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceConfig")]
        public virtual SourceConfig SourceConfig { get; set; }

        /// <summary>The state of the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The last update time of the stream.</summary>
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

    /// <summary>Configuration to stream large object values.</summary>
    public class StreamLargeObjects : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A specific stream object (e.g a specific DB table).</summary>
    public class StreamObject : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The latest backfill job that was initiated for the stream object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backfillJob")]
        public virtual BackfillJob BackfillJob { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The creation time of the object.</summary>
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
        /// Output only. The customization rules for the object. These rules are derived from the parent Stream's
        /// `rule_sets` and represent the intended configuration for the object.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customizationRules")]
        public virtual System.Collections.Generic.IList<CustomizationRule> CustomizationRules { get; set; }

        /// <summary>Required. Display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. Active errors on the object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<Error> Errors { get; set; }

        /// <summary>Output only. Identifier. The object resource's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The object identifier in the data source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceObject")]
        public virtual SourceObjectIdentifier SourceObject { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The last update time of the object.</summary>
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

    /// <summary>
    /// Time unit column partitioning. see
    /// https://cloud.google.com/bigquery/docs/partitioned-tables#date_timestamp_partitioned_tables
    /// </summary>
    public class TimeUnitPartition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The partitioning column.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>Optional. Partition granularity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("partitioningTimeGranularity")]
        public virtual string PartitioningTimeGranularity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Deprecated: Salesforce is retiring Username-Password authentication. Use `Oauth2ClientCredentials` instead.
    /// </summary>
    public class UserCredentials : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Password for the Salesforce connection. Mutually exclusive with the
        /// `secret_manager_stored_password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the Salesforce connection's password.
        /// Mutually exclusive with the `password` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredPassword")]
        public virtual string SecretManagerStoredPassword { get; set; }

        /// <summary>
        /// Optional. A reference to a Secret Manager resource name storing the Salesforce connection's security token.
        /// Mutually exclusive with the `security_token` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerStoredSecurityToken")]
        public virtual string SecretManagerStoredSecurityToken { get; set; }

        /// <summary>
        /// Optional. Security token for the Salesforce connection. Mutually exclusive with the
        /// `secret_manager_stored_security_token` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("securityToken")]
        public virtual string SecurityToken { get; set; }

        /// <summary>Required. Username for the Salesforce connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>User-password credentials.</summary>
    public class UserPasswordCredentials : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Password for the connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual Secret Password { get; set; }

        /// <summary>Required. Username for the connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A validation to perform on a stream.</summary>
    public class Validation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A custom code identifying this validation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>A short description of the validation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Messages reflecting the validation results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual System.Collections.Generic.IList<ValidationMessage> Message { get; set; }

        /// <summary>Output only. Validation execution status.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represent user-facing validation result message.</summary>
    public class ValidationMessage : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A custom code identifying this specific message.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>Message severity level (warning or error).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("level")]
        public virtual string Level { get; set; }

        /// <summary>The result of the validation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>Additional metadata related to the result.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual System.Collections.Generic.IDictionary<string, string> Metadata { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains the current validation results.</summary>
    public class ValidationResult : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of validations (includes both executed as well as not executed validations).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validations")]
        public virtual System.Collections.Generic.IList<Validation> Validations { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The VPC Peering configuration is used to create VPC peering between Datastream and the consumer's VPC.
    /// </summary>
    public class VpcPeeringConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. A free subnet for peering. (CIDR of /29)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnet")]
        public virtual string Subnet { get; set; }

        /// <summary>
        /// Required. Fully qualified name of the VPC that Datastream will peer to. Format:
        /// `projects/{project}/global/{networks}/{name}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpc")]
        public virtual string Vpc { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Profile for connecting to a Workday source.</summary>
    public class WorkdayProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Host for the Workday connection. Must be a valid hostname (e.g.,
        /// `wd3-impl-services1.workday.com`).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>
        /// Required. Credentials for authenticating with the Workday API. OAuth Refresh Token credentials for
        /// authenticating with the Workday API.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthRefreshTokenCredentials")]
        public virtual OauthRefreshTokenCredentials OauthRefreshTokenCredentials { get; set; }

        /// <summary>Required. Tenant for the Workday connection (e.g., `google12`).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tenant")]
        public virtual string Tenant { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for syncing data from a Workday source.</summary>
    public class WorkdaySourceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The objects to exclude from the stream.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludeObjects")]
        public virtual SourceCatalog ExcludeObjects { get; set; }

        /// <summary>Optional. The objects to retrieve from the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeObjects")]
        public virtual SourceCatalog IncludeObjects { get; set; }

        /// <summary>
        /// Required. Incremental sync polling interval for all objects. If not set, a default value of `5 minutes` is
        /// used. The duration must be from `5 minutes` to `24 hours`, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pollingInterval")]
        public virtual object PollingInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
