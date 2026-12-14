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

namespace Google.Apis.FirebaseDataConnect.v1beta
{
    /// <summary>The FirebaseDataConnect Service.</summary>
    public class FirebaseDataConnectService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1beta";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public FirebaseDataConnectService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public FirebaseDataConnectService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://firebasedataconnect.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://firebasedataconnect.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "firebasedataconnect";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Firebase SQL Connect API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Firebase SQL Connect API.</summary>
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

    /// <summary>A base abstract class for FirebaseDataConnect requests.</summary>
    public abstract class FirebaseDataConnectBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new FirebaseDataConnectBaseServiceRequest instance.</summary>
        protected FirebaseDataConnectBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes FirebaseDataConnect parameter list.</summary>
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
                Operations = new OperationsResource(service);
                Services = new ServicesResource(service);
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
                public virtual CancelRequest Cancel(Google.Apis.FirebaseDataConnect.v1beta.Data.CancelOperationRequest body, string name)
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
                public class CancelRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Empty>
                {
                    /// <summary>Constructs a new Cancel request.</summary>
                    public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.CancelOperationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>The name of the operation resource to be cancelled.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.CancelOperationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "cancel";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}:cancel";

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
                public class DeleteRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Empty>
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
                    public override string RestPath => "v1beta/{+name}";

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
                public class GetRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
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
                    public override string RestPath => "v1beta/{+name}";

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
                public class ListRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.ListOperationsResponse>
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
                    public override string RestPath => "v1beta/{+name}/operations";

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

            /// <summary>Gets the Services resource.</summary>
            public virtual ServicesResource Services { get; }

            /// <summary>The "services" collection of methods.</summary>
            public class ServicesResource
            {
                private const string Resource = "services";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public ServicesResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    Connectors = new ConnectorsResource(service);
                    Postgrest = new PostgrestResource(service);
                    Schemas = new SchemasResource(service);
                }

                /// <summary>Gets the Connectors resource.</summary>
                public virtual ConnectorsResource Connectors { get; }

                /// <summary>The "connectors" collection of methods.</summary>
                public class ConnectorsResource
                {
                    private const string Resource = "connectors";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public ConnectorsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>
                    /// Creates a new Connector in a given project and location. The operations are validated against
                    /// and must be compatible with the active schema. If the operations and schema are not compatible
                    /// or if the schema is not present, this will result in an error.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">Required. Value for parent.</param>
                    public virtual CreateRequest Create(Google.Apis.FirebaseDataConnect.v1beta.Data.Connector body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>
                    /// Creates a new Connector in a given project and location. The operations are validated against
                    /// and must be compatible with the active schema. If the operations and schema are not compatible
                    /// or if the schema is not present, this will result in an error.
                    /// </summary>
                    public class CreateRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.Connector body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. Value for parent.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Required. The ID to use for the connector, which will become the final component of the
                        /// connector's resource name.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("connectorId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ConnectorId { get; set; }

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

                        /// <summary>
                        /// Optional. If set, validate the request and preview the Connector, but do not actually create
                        /// it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.Connector Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+parent}/connectors";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                            });
                            RequestParameters.Add("connectorId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "connectorId",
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

                    /// <summary>Deletes a single Connector.</summary>
                    /// <param name="name">
                    /// Required. The name of the connector to delete, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                    /// ```
                    /// </param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single Connector.</summary>
                    public class DeleteRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the connector to delete, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. If true and the Connector is not found, the request will succeed but no action
                        /// will be taken on the server.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> AllowMissing { get; set; }

                        /// <summary>
                        /// Optional. The etag of the Connector. If this is provided, it must match the server's etag.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Etag { get; set; }

                        /// <summary>
                        /// Optional. If set to true, any child resources (i.e. ConnectorRevisions) will also be
                        /// deleted. Otherwise, the request will only work if the Connector has no child resources.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> Force { get; set; }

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

                        /// <summary>
                        /// Optional. If set, validate the request and preview the Connector, but do not actually delete
                        /// it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/connectors/[^/]+$",
                            });
                            RequestParameters.Add("allowMissing", new Google.Apis.Discovery.Parameter
                            {
                                Name = "allowMissing",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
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

                    /// <summary>Execute a predefined mutation in a Connector.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The resource name of the connector to find the predefined mutation, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                    /// ```
                    /// </param>
                    public virtual ExecuteMutationRequest ExecuteMutation(Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteMutationRequest body, string name)
                    {
                        return new ExecuteMutationRequest(this.service, body, name);
                    }

                    /// <summary>Execute a predefined mutation in a Connector.</summary>
                    public class ExecuteMutationRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteMutationResponse>
                    {
                        /// <summary>Constructs a new ExecuteMutation request.</summary>
                        public ExecuteMutationRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteMutationRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the connector to find the predefined mutation, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteMutationRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "executeMutation";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}:executeMutation";

                        /// <summary>Initializes ExecuteMutation parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/connectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Execute a predefined query in a Connector.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The resource name of the connector to find the predefined query, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                    /// ```
                    /// </param>
                    public virtual ExecuteQueryRequest ExecuteQuery(Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteQueryRequest body, string name)
                    {
                        return new ExecuteQueryRequest(this.service, body, name);
                    }

                    /// <summary>Execute a predefined query in a Connector.</summary>
                    public class ExecuteQueryRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteQueryResponse>
                    {
                        /// <summary>Constructs a new ExecuteQuery request.</summary>
                        public ExecuteQueryRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteQueryRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the connector to find the predefined query, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.ExecuteQueryRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "executeQuery";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}:executeQuery";

                        /// <summary>Initializes ExecuteQuery parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/connectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Gets details of a single Connector.</summary>
                    /// <param name="name">
                    /// Required. The name of the connector to retrieve, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                    /// ```
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets details of a single Connector.</summary>
                    public class GetRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Connector>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the connector to retrieve, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/connectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Impersonate a mutation defined on a Firebase SQL Connect connector. It grants the admin SDK
                    /// access to mutations defined in the given connector. The caller can choose to impersonate a
                    /// particular Firebase Auth user, or skip @auth completely.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The resource name of the connector to find the predefined query/mutation, in the
                    /// format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                    /// ```
                    /// </param>
                    public virtual ImpersonateMutationRequest ImpersonateMutation(Google.Apis.FirebaseDataConnect.v1beta.Data.ImpersonateRequest body, string name)
                    {
                        return new ImpersonateMutationRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Impersonate a mutation defined on a Firebase SQL Connect connector. It grants the admin SDK
                    /// access to mutations defined in the given connector. The caller can choose to impersonate a
                    /// particular Firebase Auth user, or skip @auth completely.
                    /// </summary>
                    public class ImpersonateMutationRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlResponse>
                    {
                        /// <summary>Constructs a new ImpersonateMutation request.</summary>
                        public ImpersonateMutationRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.ImpersonateRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the connector to find the predefined query/mutation, in the
                        /// format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.ImpersonateRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "impersonateMutation";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}:impersonateMutation";

                        /// <summary>Initializes ImpersonateMutation parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/connectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Impersonate a query defined on a Firebase SQL Connect connector. It grants the admin SDK access
                    /// to queries defined in the given connector. The caller can choose to impersonate a particular
                    /// Firebase Auth user, or skip @auth completely.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The resource name of the connector to find the predefined query/mutation, in the
                    /// format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                    /// ```
                    /// </param>
                    public virtual ImpersonateQueryRequest ImpersonateQuery(Google.Apis.FirebaseDataConnect.v1beta.Data.ImpersonateRequest body, string name)
                    {
                        return new ImpersonateQueryRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Impersonate a query defined on a Firebase SQL Connect connector. It grants the admin SDK access
                    /// to queries defined in the given connector. The caller can choose to impersonate a particular
                    /// Firebase Auth user, or skip @auth completely.
                    /// </summary>
                    public class ImpersonateQueryRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlResponse>
                    {
                        /// <summary>Constructs a new ImpersonateQuery request.</summary>
                        public ImpersonateQueryRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.ImpersonateRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the connector to find the predefined query/mutation, in the
                        /// format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.ImpersonateRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "impersonateQuery";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}:impersonateQuery";

                        /// <summary>Initializes ImpersonateQuery parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/connectors/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists Connectors in a given project and location.</summary>
                    /// <param name="parent">Required. Value of parent.</param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists Connectors in a given project and location.</summary>
                    public class ListRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.ListConnectorsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>Required. Value of parent.</summary>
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

                        /// <summary>
                        /// Optional. A page token, received from a previous `ListConnectors` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListConnectors` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+parent}/connectors";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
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
                    /// Updates the parameters of a single Connector, and creates a new ConnectorRevision with the
                    /// updated Connector. The operations are validated against and must be compatible with the live
                    /// schema. If the operations and schema are not compatible or if the schema is not present, this
                    /// will result in an error.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Identifier. The relative resource name of the connector, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                    /// ```
                    /// </param>
                    public virtual PatchRequest Patch(Google.Apis.FirebaseDataConnect.v1beta.Data.Connector body, string name)
                    {
                        return new PatchRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Updates the parameters of a single Connector, and creates a new ConnectorRevision with the
                    /// updated Connector. The operations are validated against and must be compatible with the live
                    /// schema. If the operations and schema are not compatible or if the schema is not present, this
                    /// will result in an error.
                    /// </summary>
                    public class PatchRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                    {
                        /// <summary>Constructs a new Patch request.</summary>
                        public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.Connector body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Identifier. The relative resource name of the connector, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. If true and the Connector is not found, a new Connector will be created. In this
                        /// case, `update_mask` is ignored.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> AllowMissing { get; set; }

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

                        /// <summary>
                        /// Optional. Field mask is used to specify the fields to be overwritten in the Connector
                        /// resource by the update. The fields specified in the update_mask are relative to the
                        /// resource, not the full request. A field will be overwritten if it is in the mask. If the
                        /// user does not provide a mask then all fields will be overwritten.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual object UpdateMask { get; set; }

                        /// <summary>
                        /// Optional. If set, validate the request and preview the Connector, but do not actually update
                        /// it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.Connector Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "patch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PATCH";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/connectors/[^/]+$",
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

                /// <summary>Gets the Postgrest resource.</summary>
                public virtual PostgrestResource Postgrest { get; }

                /// <summary>The "postgrest" collection of methods.</summary>
                public class PostgrestResource
                {
                    private const string Resource = "postgrest";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public PostgrestResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                        Rpc = new RpcResource(service);
                    }

                    /// <summary>Gets the Rpc resource.</summary>
                    public virtual RpcResource Rpc { get; }

                    /// <summary>The "rpc" collection of methods.</summary>
                    public class RpcResource
                    {
                        private const string Resource = "rpc";

                        /// <summary>The service which this resource belongs to.</summary>
                        private readonly Google.Apis.Services.IClientService service;

                        /// <summary>Constructs a new resource.</summary>
                        public RpcResource(Google.Apis.Services.IClientService service)
                        {
                            this.service = service;
                        }

                        /// <summary>Executes a PostgreSQL database function.</summary>
                        /// <param name="body">The body of the request.</param>
                        /// <param name="firebasedataconnectService">
                        /// Required. The resource name of the service, in the format:
                        /// `projects/{project}/locations/{location}/services/{service}`
                        /// </param>
                        /// <param name="firebasedataconnectFunction">
                        /// Required. The name of the database function.
                        /// </param>
                        public virtual PostgrestCallFunctionRequest PostgrestCallFunction(Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectFunction)
                        {
                            return new PostgrestCallFunctionRequest(this.service, body, firebasedataconnectService, firebasedataconnectFunction);
                        }

                        /// <summary>Executes a PostgreSQL database function.</summary>
                        public class PostgrestCallFunctionRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody>
                        {
                            /// <summary>Constructs a new PostgrestCallFunction request.</summary>
                            public PostgrestCallFunctionRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectFunction) : base(service)
                            {
                                FirebasedataconnectService = firebasedataconnectService;
                                FirebasedataconnectFunction = firebasedataconnectFunction;
                                Body = body;
                                InitParameters();
                            }

                            /// <summary>
                            /// Required. The resource name of the service, in the format:
                            /// `projects/{project}/locations/{location}/services/{service}`
                            /// </summary>
                            [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectService", Google.Apis.Util.RequestParameterType.Path)]
                            public virtual string FirebasedataconnectService { get; private set; }

                            /// <summary>Required. The name of the database function.</summary>
                            [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectFunction", Google.Apis.Util.RequestParameterType.Path)]
                            public virtual string FirebasedataconnectFunction { get; private set; }

                            /// <summary>Gets or sets the body of this request.</summary>
                            Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody Body { get; set; }

                            /// <summary>Returns the body of the request.</summary>
                            protected override object GetBody() => Body;

                            /// <summary>Gets the method name.</summary>
                            public override string MethodName => "postgrestCallFunction";

                            /// <summary>Gets the HTTP method.</summary>
                            public override string HttpMethod => "POST";

                            /// <summary>Gets the REST path.</summary>
                            public override string RestPath => "v1beta/{+firebasedataconnectService}/postgrest/rpc/{+firebasedataconnectFunction}";

                            /// <summary>Initializes PostgrestCallFunction parameter list.</summary>
                            protected override void InitParameters()
                            {
                                base.InitParameters();
                                RequestParameters.Add("firebasedataconnectService", new Google.Apis.Discovery.Parameter
                                {
                                    Name = "firebasedataconnectService",
                                    IsRequired = true,
                                    ParameterType = "path",
                                    DefaultValue = null,
                                    Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                                });
                                RequestParameters.Add("firebasedataconnectFunction", new Google.Apis.Discovery.Parameter
                                {
                                    Name = "firebasedataconnectFunction",
                                    IsRequired = true,
                                    ParameterType = "path",
                                    DefaultValue = null,
                                    Pattern = @"^[^/]+$",
                                });
                            }
                        }

                        /// <summary>Executes a read-only PostgreSQL database function.</summary>
                        /// <param name="firebasedataconnectService">
                        /// Required. The resource name of the service, in the format:
                        /// `projects/{project}/locations/{location}/services/{service}`
                        /// </param>
                        /// <param name="firebasedataconnectFunction">
                        /// Required. The name of the database function.
                        /// </param>
                        public virtual PostgrestQueryFunctionRequest PostgrestQueryFunction(string firebasedataconnectService, string firebasedataconnectFunction)
                        {
                            return new PostgrestQueryFunctionRequest(this.service, firebasedataconnectService, firebasedataconnectFunction);
                        }

                        /// <summary>Executes a read-only PostgreSQL database function.</summary>
                        public class PostgrestQueryFunctionRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody>
                        {
                            /// <summary>Constructs a new PostgrestQueryFunction request.</summary>
                            public PostgrestQueryFunctionRequest(Google.Apis.Services.IClientService service, string firebasedataconnectService, string firebasedataconnectFunction) : base(service)
                            {
                                FirebasedataconnectService = firebasedataconnectService;
                                FirebasedataconnectFunction = firebasedataconnectFunction;
                                InitParameters();
                            }

                            /// <summary>
                            /// Required. The resource name of the service, in the format:
                            /// `projects/{project}/locations/{location}/services/{service}`
                            /// </summary>
                            [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectService", Google.Apis.Util.RequestParameterType.Path)]
                            public virtual string FirebasedataconnectService { get; private set; }

                            /// <summary>Required. The name of the database function.</summary>
                            [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectFunction", Google.Apis.Util.RequestParameterType.Path)]
                            public virtual string FirebasedataconnectFunction { get; private set; }

                            /// <summary>Gets the method name.</summary>
                            public override string MethodName => "postgrestQueryFunction";

                            /// <summary>Gets the HTTP method.</summary>
                            public override string HttpMethod => "GET";

                            /// <summary>Gets the REST path.</summary>
                            public override string RestPath => "v1beta/{+firebasedataconnectService}/postgrest/rpc/{+firebasedataconnectFunction}";

                            /// <summary>Initializes PostgrestQueryFunction parameter list.</summary>
                            protected override void InitParameters()
                            {
                                base.InitParameters();
                                RequestParameters.Add("firebasedataconnectService", new Google.Apis.Discovery.Parameter
                                {
                                    Name = "firebasedataconnectService",
                                    IsRequired = true,
                                    ParameterType = "path",
                                    DefaultValue = null,
                                    Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                                });
                                RequestParameters.Add("firebasedataconnectFunction", new Google.Apis.Discovery.Parameter
                                {
                                    Name = "firebasedataconnectFunction",
                                    IsRequired = true,
                                    ParameterType = "path",
                                    DefaultValue = null,
                                    Pattern = @"^[^/]+$",
                                });
                            }
                        }
                    }

                    /// <summary>Executes a dynamic DELETE mutation on rows matching the URL filters.</summary>
                    /// <param name="firebasedataconnectService">
                    /// Required. The resource name of the service, in the format:
                    /// `projects/{project}/locations/{location}/services/{service}`
                    /// </param>
                    /// <param name="firebasedataconnectTable">Required. The name of the table to delete from.</param>
                    public virtual PostgrestDeleteRequest PostgrestDelete(string firebasedataconnectService, string firebasedataconnectTable)
                    {
                        return new PostgrestDeleteRequest(this.service, firebasedataconnectService, firebasedataconnectTable);
                    }

                    /// <summary>Executes a dynamic DELETE mutation on rows matching the URL filters.</summary>
                    public class PostgrestDeleteRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody>
                    {
                        /// <summary>Constructs a new PostgrestDelete request.</summary>
                        public PostgrestDeleteRequest(Google.Apis.Services.IClientService service, string firebasedataconnectService, string firebasedataconnectTable) : base(service)
                        {
                            FirebasedataconnectService = firebasedataconnectService;
                            FirebasedataconnectTable = firebasedataconnectTable;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the service, in the format:
                        /// `projects/{project}/locations/{location}/services/{service}`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectService", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectService { get; private set; }

                        /// <summary>Required. The name of the table to delete from.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectTable", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectTable { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "postgrestDelete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+firebasedataconnectService}/postgrest/{+firebasedataconnectTable}";

                        /// <summary>Initializes PostgrestDelete parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("firebasedataconnectService", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectService",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                            });
                            RequestParameters.Add("firebasedataconnectTable", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectTable",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^[^/]+$",
                            });
                        }
                    }

                    /// <summary>Executes a dynamic INSERT (create) or UPSERT mutation on a target table.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="firebasedataconnectService">
                    /// Required. The resource name of the service, in the format:
                    /// `projects/{project}/locations/{location}/services/{service}`
                    /// </param>
                    /// <param name="firebasedataconnectTable">Required. The name of the table to insert into.</param>
                    public virtual PostgrestInsertRequest PostgrestInsert(Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectTable)
                    {
                        return new PostgrestInsertRequest(this.service, body, firebasedataconnectService, firebasedataconnectTable);
                    }

                    /// <summary>Executes a dynamic INSERT (create) or UPSERT mutation on a target table.</summary>
                    public class PostgrestInsertRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody>
                    {
                        /// <summary>Constructs a new PostgrestInsert request.</summary>
                        public PostgrestInsertRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectTable) : base(service)
                        {
                            FirebasedataconnectService = firebasedataconnectService;
                            FirebasedataconnectTable = firebasedataconnectTable;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the service, in the format:
                        /// `projects/{project}/locations/{location}/services/{service}`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectService", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectService { get; private set; }

                        /// <summary>Required. The name of the table to insert into.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectTable", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectTable { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "postgrestInsert";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+firebasedataconnectService}/postgrest/{+firebasedataconnectTable}";

                        /// <summary>Initializes PostgrestInsert parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("firebasedataconnectService", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectService",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                            });
                            RequestParameters.Add("firebasedataconnectTable", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectTable",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Executes a dynamic SELECT (read) query on a target PostgreSQL table. Projections, filters,
                    /// sorting, and embeddings are mapped from the HTTP URL query parameters.
                    /// </summary>
                    /// <param name="firebasedataconnectService">
                    /// Required. The resource name of the service, in the format:
                    /// `projects/{project}/locations/{location}/services/{service}`
                    /// </param>
                    /// <param name="firebasedataconnectTable">Required. The name of the table to select from.</param>
                    public virtual PostgrestSelectRequest PostgrestSelect(string firebasedataconnectService, string firebasedataconnectTable)
                    {
                        return new PostgrestSelectRequest(this.service, firebasedataconnectService, firebasedataconnectTable);
                    }

                    /// <summary>
                    /// Executes a dynamic SELECT (read) query on a target PostgreSQL table. Projections, filters,
                    /// sorting, and embeddings are mapped from the HTTP URL query parameters.
                    /// </summary>
                    public class PostgrestSelectRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody>
                    {
                        /// <summary>Constructs a new PostgrestSelect request.</summary>
                        public PostgrestSelectRequest(Google.Apis.Services.IClientService service, string firebasedataconnectService, string firebasedataconnectTable) : base(service)
                        {
                            FirebasedataconnectService = firebasedataconnectService;
                            FirebasedataconnectTable = firebasedataconnectTable;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the service, in the format:
                        /// `projects/{project}/locations/{location}/services/{service}`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectService", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectService { get; private set; }

                        /// <summary>Required. The name of the table to select from.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectTable", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectTable { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "postgrestSelect";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+firebasedataconnectService}/postgrest/{+firebasedataconnectTable}";

                        /// <summary>Initializes PostgrestSelect parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("firebasedataconnectService", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectService",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                            });
                            RequestParameters.Add("firebasedataconnectTable", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectTable",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^[^/]+$",
                            });
                        }
                    }

                    /// <summary>Executes a dynamic UPDATE (modify) mutation on rows matching the URL filters.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="firebasedataconnectService">
                    /// Required. The resource name of the service, in the format:
                    /// `projects/{project}/locations/{location}/services/{service}`
                    /// </param>
                    /// <param name="firebasedataconnectTable">Required. The name of the table to update.</param>
                    public virtual PostgrestUpdateRequest PostgrestUpdate(Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectTable)
                    {
                        return new PostgrestUpdateRequest(this.service, body, firebasedataconnectService, firebasedataconnectTable);
                    }

                    /// <summary>Executes a dynamic UPDATE (modify) mutation on rows matching the URL filters.</summary>
                    public class PostgrestUpdateRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody>
                    {
                        /// <summary>Constructs a new PostgrestUpdate request.</summary>
                        public PostgrestUpdateRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectTable) : base(service)
                        {
                            FirebasedataconnectService = firebasedataconnectService;
                            FirebasedataconnectTable = firebasedataconnectTable;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the service, in the format:
                        /// `projects/{project}/locations/{location}/services/{service}`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectService", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectService { get; private set; }

                        /// <summary>Required. The name of the table to update.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectTable", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectTable { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "postgrestUpdate";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PATCH";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+firebasedataconnectService}/postgrest/{+firebasedataconnectTable}";

                        /// <summary>Initializes PostgrestUpdate parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("firebasedataconnectService", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectService",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                            });
                            RequestParameters.Add("firebasedataconnectTable", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectTable",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Executes a dynamic UPSERT (replace or create) mutation on a target table identified by primary
                    /// key filters.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="firebasedataconnectService">
                    /// Required. The resource name of the service, in the format:
                    /// `projects/{project}/locations/{location}/services/{service}`
                    /// </param>
                    /// <param name="firebasedataconnectTable">Required. The name of the table to upsert into.</param>
                    public virtual PostgrestUpsertRequest PostgrestUpsert(Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectTable)
                    {
                        return new PostgrestUpsertRequest(this.service, body, firebasedataconnectService, firebasedataconnectTable);
                    }

                    /// <summary>
                    /// Executes a dynamic UPSERT (replace or create) mutation on a target table identified by primary
                    /// key filters.
                    /// </summary>
                    public class PostgrestUpsertRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody>
                    {
                        /// <summary>Constructs a new PostgrestUpsert request.</summary>
                        public PostgrestUpsertRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody body, string firebasedataconnectService, string firebasedataconnectTable) : base(service)
                        {
                            FirebasedataconnectService = firebasedataconnectService;
                            FirebasedataconnectTable = firebasedataconnectTable;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The resource name of the service, in the format:
                        /// `projects/{project}/locations/{location}/services/{service}`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectService", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectService { get; private set; }

                        /// <summary>Required. The name of the table to upsert into.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("firebasedataconnectTable", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string FirebasedataconnectTable { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.HttpBody Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "postgrestUpsert";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PUT";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+firebasedataconnectService}/postgrest/{+firebasedataconnectTable}";

                        /// <summary>Initializes PostgrestUpsert parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("firebasedataconnectService", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectService",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                            });
                            RequestParameters.Add("firebasedataconnectTable", new Google.Apis.Discovery.Parameter
                            {
                                Name = "firebasedataconnectTable",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^[^/]+$",
                            });
                        }
                    }
                }

                /// <summary>Gets the Schemas resource.</summary>
                public virtual SchemasResource Schemas { get; }

                /// <summary>The "schemas" collection of methods.</summary>
                public class SchemasResource
                {
                    private const string Resource = "schemas";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public SchemasResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>
                    /// Creates a new Schema in a given project and location. Only creation of `schemas/main` is
                    /// supported and calling create with any other schema ID will result in an error.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">Required. Value for parent.</param>
                    public virtual CreateRequest Create(Google.Apis.FirebaseDataConnect.v1beta.Data.Schema body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>
                    /// Creates a new Schema in a given project and location. Only creation of `schemas/main` is
                    /// supported and calling create with any other schema ID will result in an error.
                    /// </summary>
                    public class CreateRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.Schema body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. Value for parent.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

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

                        /// <summary>
                        /// Required. The ID to use for the schema, which will become the final component of the
                        /// schema's resource name. Currently, only `main` is supported and any other schema ID will
                        /// result in an error.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("schemaId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string SchemaId { get; set; }

                        /// <summary>
                        /// Optional. If set, validate the request and preview the Schema, but do not actually update
                        /// it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.Schema Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+parent}/schemas";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                            });
                            RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "requestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("schemaId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "schemaId",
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
                    /// Deletes a single Schema. Because the schema and connectors must be compatible at all times, if
                    /// this is called while any connectors are active, this will result in an error.
                    /// </summary>
                    /// <param name="name">
                    /// Required. The name of the schema to delete, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/schemas/{schema}
                    /// ```
                    /// </param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>
                    /// Deletes a single Schema. Because the schema and connectors must be compatible at all times, if
                    /// this is called while any connectors are active, this will result in an error.
                    /// </summary>
                    public class DeleteRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the schema to delete, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/schemas/{schema}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. If true and the Schema is not found, the request will succeed but no action will
                        /// be taken on the server.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> AllowMissing { get; set; }

                        /// <summary>
                        /// Optional. The etag of the Schema. If this is provided, it must match the server's etag.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Etag { get; set; }

                        /// <summary>
                        /// Optional. If set to true, any child resources (i.e. SchemaRevisions) will also be deleted.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> Force { get; set; }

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

                        /// <summary>
                        /// Optional. If set, validate the request and preview the Schema, but do not actually delete
                        /// it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/schemas/[^/]+$",
                            });
                            RequestParameters.Add("allowMissing", new Google.Apis.Discovery.Parameter
                            {
                                Name = "allowMissing",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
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

                    /// <summary>Gets details of a single Schema.</summary>
                    /// <param name="name">
                    /// Required. The name of the schema to retrieve, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/schemas/{schema}
                    /// ```
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets details of a single Schema.</summary>
                    public class GetRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Schema>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the schema to retrieve, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/schemas/{schema}
                        /// ```
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/schemas/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists Schemas in a given project and location.</summary>
                    /// <param name="parent">Required. Value of parent.</param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists Schemas in a given project and location.</summary>
                    public class ListRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.ListSchemasResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>Required. Value of parent.</summary>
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

                        /// <summary>
                        /// Optional. A page token, received from a previous `ListSchemas` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListSchemas` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+parent}/schemas";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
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
                    /// Executes SQL migration steps against the active database schema. This operation compares
                    /// submitted migration steps against the schema migration ledger (`firebasesql.schema_migrations`),
                    /// executes unapplied DDL, and records applied steps. It does NOT persist the GraphQL schema to the
                    /// control plane.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. Resource name of the target schema:
                    /// projects/{project}/locations/{location}/services/{service}/schemas/{schema} Note: Only
                    /// `schemas/main` is supported (singleton schema per service).
                    /// </param>
                    public virtual MigrateRequest Migrate(Google.Apis.FirebaseDataConnect.v1beta.Data.MigrateSchemaRequest body, string name)
                    {
                        return new MigrateRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Executes SQL migration steps against the active database schema. This operation compares
                    /// submitted migration steps against the schema migration ledger (`firebasesql.schema_migrations`),
                    /// executes unapplied DDL, and records applied steps. It does NOT persist the GraphQL schema to the
                    /// control plane.
                    /// </summary>
                    public class MigrateRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                    {
                        /// <summary>Constructs a new Migrate request.</summary>
                        public MigrateRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.MigrateSchemaRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Resource name of the target schema:
                        /// projects/{project}/locations/{location}/services/{service}/schemas/{schema} Note: Only
                        /// `schemas/main` is supported (singleton schema per service).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.MigrateSchemaRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "migrate";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}:migrate";

                        /// <summary>Initializes Migrate parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/schemas/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Updates the parameters of a single Schema, and creates a new SchemaRevision with the updated
                    /// Schema.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Identifier. The relative resource name of the schema, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}/schemas/{schema}
                    /// ```
                    /// Right now, the
                    /// only supported schema is "main".
                    /// </param>
                    public virtual PatchRequest Patch(Google.Apis.FirebaseDataConnect.v1beta.Data.Schema body, string name)
                    {
                        return new PatchRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Updates the parameters of a single Schema, and creates a new SchemaRevision with the updated
                    /// Schema.
                    /// </summary>
                    public class PatchRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                    {
                        /// <summary>Constructs a new Patch request.</summary>
                        public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.Schema body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Identifier. The relative resource name of the schema, in the format:
                        /// ```
                        /// projects/{project}/locations/{location}/services/{service}/schemas/{schema}
                        /// ```
                        /// Right now,
                        /// the only supported schema is "main".
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. If true and the Schema is not found, a new Schema will be created. In this case,
                        /// `update_mask` is ignored.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> AllowMissing { get; set; }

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

                        /// <summary>
                        /// Optional. Field mask is used to specify the fields to be overwritten in the Schema resource
                        /// by the update. The fields specified in the update_mask are relative to the resource, not the
                        /// full request. A field will be overwritten if it is in the mask. If the user does not provide
                        /// a mask then all fields will be overwritten.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual object UpdateMask { get; set; }

                        /// <summary>
                        /// Optional. If set, validate the request and preview the Schema, but do not actually update
                        /// it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.FirebaseDataConnect.v1beta.Data.Schema Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "patch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PATCH";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+/schemas/[^/]+$",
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

                /// <summary>Creates a new Service in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. Value of parent.</param>
                public virtual CreateRequest Create(Google.Apis.FirebaseDataConnect.v1beta.Data.Service body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new Service in a given project and location.</summary>
                public class CreateRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.Service body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. Value of parent.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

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
                    /// Required. The ID to use for the service, which will become the final component of the service's
                    /// resource name.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("serviceId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ServiceId { get; set; }

                    /// <summary>
                    /// Optional. If set, validate the request and preview the Service, but do not actually create it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.Service Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+parent}/services";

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
                        RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "requestId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("serviceId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "serviceId",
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

                /// <summary>Deletes a single Service.</summary>
                /// <param name="name">
                /// Required. The name of the service to delete, in the format:
                /// ```
                /// projects/{project}/locations/{location}/services/{service}
                /// ```
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Service.</summary>
                public class DeleteRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the service to delete, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}
                    /// ```
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If true and the Service is not found, the request will succeed but no action will be
                    /// taken on the server.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> AllowMissing { get; set; }

                    /// <summary>
                    /// Optional. The etag of the Service. If this is provided, it must match the server's etag.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Etag { get; set; }

                    /// <summary>
                    /// Optional. If set to true, any child resources (i.e. Schema, SchemaRevisions, Connectors, and
                    /// ConnectorRevisions) will also be deleted. Otherwise, the request will only work if the Service
                    /// has no child resources.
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

                    /// <summary>
                    /// Optional. If set, validate the request and preview the Service, but do not actually delete it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                        });
                        RequestParameters.Add("allowMissing", new Google.Apis.Discovery.Parameter
                        {
                            Name = "allowMissing",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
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
                /// Execute any GraphQL query or mutation against the Firebase SQL Connect's generated GraphQL schema.
                /// Grants full read and write access to the connected data sources. Note: Use introspection query to
                /// explore the generated GraphQL schema.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The relative resource name of Firebase SQL Connect service, in the format:
                /// ```
                /// projects/{project}/locations/{location}/services/{service}
                /// ```
                /// </param>
                public virtual ExecuteGraphqlRequest ExecuteGraphql(Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest body, string name)
                {
                    return new ExecuteGraphqlRequest(this.service, body, name);
                }

                /// <summary>
                /// Execute any GraphQL query or mutation against the Firebase SQL Connect's generated GraphQL schema.
                /// Grants full read and write access to the connected data sources. Note: Use introspection query to
                /// explore the generated GraphQL schema.
                /// </summary>
                public class ExecuteGraphqlRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlResponse>
                {
                    /// <summary>Constructs a new ExecuteGraphql request.</summary>
                    public ExecuteGraphqlRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The relative resource name of Firebase SQL Connect service, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}
                    /// ```
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "executeGraphql";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}:executeGraphql";

                    /// <summary>Initializes ExecuteGraphql parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Execute any GraphQL query against the Firebase SQL Connect's generated GraphQL schema. Grants full
                /// read to the connected data sources. `ExecuteGraphqlRead` is identical to `ExecuteGraphql` except it
                /// only accepts read-only query.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The relative resource name of Firebase SQL Connect service, in the format:
                /// ```
                /// projects/{project}/locations/{location}/services/{service}
                /// ```
                /// </param>
                public virtual ExecuteGraphqlReadRequest ExecuteGraphqlRead(Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest body, string name)
                {
                    return new ExecuteGraphqlReadRequest(this.service, body, name);
                }

                /// <summary>
                /// Execute any GraphQL query against the Firebase SQL Connect's generated GraphQL schema. Grants full
                /// read to the connected data sources. `ExecuteGraphqlRead` is identical to `ExecuteGraphql` except it
                /// only accepts read-only query.
                /// </summary>
                public class ExecuteGraphqlReadRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlResponse>
                {
                    /// <summary>Constructs a new ExecuteGraphqlRead request.</summary>
                    public ExecuteGraphqlReadRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The relative resource name of Firebase SQL Connect service, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}
                    /// ```
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "executeGraphqlRead";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}:executeGraphqlRead";

                    /// <summary>Initializes ExecuteGraphqlRead parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Generates a GraphQL query based on a natural language prompt and the provided schema context. This
                /// is a stateless method; the schema is provided per request to support local development states.
                /// Streams results with real-time status and output chunks.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The resource name of the service in which to generate the query. Format:
                /// projects/{project}/locations/{location}/services/{service}
                /// </param>
                public virtual GenerateQueryRequest GenerateQuery(Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateQueryRequest body, string name)
                {
                    return new GenerateQueryRequest(this.service, body, name);
                }

                /// <summary>
                /// Generates a GraphQL query based on a natural language prompt and the provided schema context. This
                /// is a stateless method; the schema is provided per request to support local development states.
                /// Streams results with real-time status and output chunks.
                /// </summary>
                public class GenerateQueryRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateQueryResponse>
                {
                    /// <summary>Constructs a new GenerateQuery request.</summary>
                    public GenerateQueryRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateQueryRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The resource name of the service in which to generate the query. Format:
                    /// projects/{project}/locations/{location}/services/{service}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateQueryRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "generateQuery";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}:generateQuery";

                    /// <summary>Initializes GenerateQuery parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Generates GraphQL schema based on a natural language prompt or data description. This allows users
                /// to scaffold new types and tables quickly. Streams results with real-time status and output chunks.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The resource name of the service in which to generate the schema. Format:
                /// projects/{project}/locations/{location}/services/{service}
                /// </param>
                public virtual GenerateSchemaRequest GenerateSchema(Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateSchemaRequest body, string name)
                {
                    return new GenerateSchemaRequest(this.service, body, name);
                }

                /// <summary>
                /// Generates GraphQL schema based on a natural language prompt or data description. This allows users
                /// to scaffold new types and tables quickly. Streams results with real-time status and output chunks.
                /// </summary>
                public class GenerateSchemaRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateSchemaResponse>
                {
                    /// <summary>Constructs a new GenerateSchema request.</summary>
                    public GenerateSchemaRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateSchemaRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The resource name of the service in which to generate the schema. Format:
                    /// projects/{project}/locations/{location}/services/{service}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.GenerateSchemaRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "generateSchema";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}:generateSchema";

                    /// <summary>Initializes GenerateSchema parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                        });
                    }
                }

                /// <summary>Gets details of a single Service.</summary>
                /// <param name="name">
                /// Required. The name of the service to retrieve, in the format:
                /// ```
                /// projects/{project}/locations/{location}/services/{service}
                /// ```
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets details of a single Service.</summary>
                public class GetRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Service>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the service to retrieve, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}
                    /// ```
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Execute introspection query against the Firebase SQL Connect's generated GraphQL schema. GraphQL
                /// introspection query provides metadata such as what tables the schema have, what queries and
                /// mutations can be performed on the schema, and so on. Read more at
                /// https://graphql.org/learn/introspection. IntrospectGraphql can read schema metadata but cannot read
                /// rows from Cloud SQL instance, which can be done via ExecuteGraphqlRead.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The relative resource name of Firebase SQL Connect service, in the format:
                /// ```
                /// projects/{project}/locations/{location}/services/{service}
                /// ```
                /// </param>
                public virtual IntrospectGraphqlRequest IntrospectGraphql(Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest body, string name)
                {
                    return new IntrospectGraphqlRequest(this.service, body, name);
                }

                /// <summary>
                /// Execute introspection query against the Firebase SQL Connect's generated GraphQL schema. GraphQL
                /// introspection query provides metadata such as what tables the schema have, what queries and
                /// mutations can be performed on the schema, and so on. Read more at
                /// https://graphql.org/learn/introspection. IntrospectGraphql can read schema metadata but cannot read
                /// rows from Cloud SQL instance, which can be done via ExecuteGraphqlRead.
                /// </summary>
                public class IntrospectGraphqlRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlResponse>
                {
                    /// <summary>Constructs a new IntrospectGraphql request.</summary>
                    public IntrospectGraphqlRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The relative resource name of Firebase SQL Connect service, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}
                    /// ```
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.GraphqlRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "introspectGraphql";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}:introspectGraphql";

                    /// <summary>Initializes IntrospectGraphql parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists Services in a given project and location.</summary>
                /// <param name="parent">Required. Value of parent.</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists Services in a given project and location.</summary>
                public class ListRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.ListServicesResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. Value of parent.</summary>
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

                    /// <summary>
                    /// Optional. A page token, received from a previous `ListServices` call. Provide this to retrieve
                    /// the subsequent page. When paginating, all other parameters provided to `ListServices` must match
                    /// the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+parent}/services";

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

                /// <summary>Updates the parameters of a single Service.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Identifier. The relative resource name of the Firebase SQL Connect service, in the format:
                /// ```
                /// projects/{project}/locations/{location}/services/{service}
                /// ```
                /// Note that the service ID is specific
                /// to Firebase SQL Connect and does not correspond to any of the instance IDs of the underlying data
                /// source connections.
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.FirebaseDataConnect.v1beta.Data.Service body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates the parameters of a single Service.</summary>
                public class PatchRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.FirebaseDataConnect.v1beta.Data.Service body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Identifier. The relative resource name of the Firebase SQL Connect service, in the format:
                    /// ```
                    /// projects/{project}/locations/{location}/services/{service}
                    /// ```
                    /// Note that the service ID is
                    /// specific to Firebase SQL Connect and does not correspond to any of the instance IDs of the
                    /// underlying data source connections.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If true and the Service is not found, a new Service will be created. In this case,
                    /// `update_mask` is ignored.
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
                    /// Optional. Field mask is used to specify the fields to be overwritten in the Service resource by
                    /// the update. The fields specified in the update_mask are relative to the resource, not the full
                    /// request. A field will be overwritten if it is in the mask. If the user does not provide a mask
                    /// then all fields will be overwritten.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>
                    /// Optional. If set, validate the request and preview the Service, but do not actually update it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.FirebaseDataConnect.v1beta.Data.Service Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/services/[^/]+$",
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

            /// <summary>Gets information about a location.</summary>
            /// <param name="name">Resource name for the location.</param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Gets information about a location.</summary>
            public class GetRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.Location>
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
                public override string RestPath => "v1beta/{+name}";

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
            public class ListRequest : FirebaseDataConnectBaseServiceRequest<Google.Apis.FirebaseDataConnect.v1beta.Data.ListLocationsResponse>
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
                public override string RestPath => "v1beta/{+name}/locations";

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
namespace Google.Apis.FirebaseDataConnect.v1beta.Data
{
    /// <summary>Settings for AlloyDB instance configuration.</summary>
    public class AlloyDbInstance : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. [Output only] The AlloyDB instance edition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edition")]
        public virtual string Edition { get; set; }

        /// <summary>
        /// Required. Name of the AlloyDB instance, in the format:
        /// ```
        /// projects/{project}/locations/{location}/clusters/{cluster}/instances/{instance}
        /// ```
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instance")]
        public virtual string Instance { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The request message for Operations.CancelOperation.</summary>
    public class CancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Client caching settings of a connector.</summary>
    public class ClientCache : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. A field that, if true, means that responses served by this connector will include entityIds in
        /// GraphQL response extensions. This helps the client SDK cache responses in an improved way, known as
        /// "normalized caching", if caching is enabled on the client. Each entityId is a stable key based on primary
        /// key values. Therefore, this field should only be set to true if the primary keys of accessed tables do not
        /// contain sensitive information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entityIdIncluded")]
        public virtual System.Nullable<bool> EntityIdIncluded { get; set; }

        /// <summary>
        /// Optional. A field that, if true, enables stricter validation on the connector source code to make sure the
        /// operation response shapes are suitable for client-side caching. This can include additional errors and
        /// warnings. For example, using the same alias for different fields is disallowed, as it may cause conflicts or
        /// confusion with normalized caching. (This field is off by default for compatibility, but enabling it is
        /// highly recommended to catch common caching pitfalls.)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("strictValidationEnabled")]
        public virtual System.Nullable<bool> StrictValidationEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Settings for CloudSQL instance configuration.</summary>
    public class CloudSqlInstance : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. [Output only] The Cloud SQL instance edition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edition")]
        public virtual string Edition { get; set; }

        /// <summary>
        /// Required. Name of the CloudSQL instance, in the format:
        /// ```
        /// projects/{project}/locations/{location}/instances/{instance}
        /// ```
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instance")]
        public virtual string Instance { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A chunk of code.</summary>
    public class CodeChunk : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The code content string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>
        /// Optional. Specifies the language if we expand support beyond GraphQL (e.g., SQL or JSON) The standard is
        /// BCP-47 language code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("languageCode")]
        public virtual string LanguageCode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Connector consists of a set of operations, i.e. queries and mutations.</summary>
    public class Connector : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Stores small amounts of arbitrary data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>Optional. The client cache settings of the connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCache")]
        public virtual ClientCache ClientCache { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. [Output only] Create time stamp.</summary>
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

        /// <summary>Optional. Mutable human-readable name. 63 character limit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. This checksum is computed by the server based on the value of other fields, and may be sent on
        /// update and delete requests to ensure the client has an up-to-date value before proceeding.
        /// [AIP-154](https://google.aip.dev/154)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Optional. Labels as key value pairs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. The relative resource name of the connector, in the format:
        /// ```
        /// projects/{project}/locations/{location}/services/{service}/connectors/{connector}
        /// ```
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. A field that if true, indicates that the system is working to compile and deploy the connector.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Required. The source files that comprise the connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual Source Source { get; set; }

        /// <summary>Output only. System-assigned, unique identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. [Output only] Update time stamp.</summary>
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

    /// <summary>SQL Connect specific properties for a path under response.data.</summary>
    public class DataConnectProperties : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A single Entity ID. Set if the path points to a single entity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entityId")]
        public virtual string EntityId { get; set; }

        /// <summary>
        /// A list of Entity IDs. Set if the path points to an array of entities. An ID is present for each element of
        /// the array at the corresponding index.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entityIds")]
        public virtual System.Collections.Generic.IList<string> EntityIds { get; set; }

        /// <summary>The server-suggested duration before data under path is considered stale.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxAge")]
        public virtual object MaxAge { get; set; }

        /// <summary>
        /// The path under response.data where the rest of the fields apply. Each element may be a string (field name)
        /// or number (array index). The root of response.data is denoted by the empty list `[]`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual System.Collections.Generic.IList<object> Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A data source that backs Firebase SQL Connect services.</summary>
    public class Datasource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>HTTP GraphQL server webhook configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpGraphql")]
        public virtual HttpGraphql HttpGraphql { get; set; }

        /// <summary>PostgreSQL configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postgresql")]
        public virtual PostgreSql Postgresql { get; set; }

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

    /// <summary>The ExecuteMutation request to Firebase SQL Connect.</summary>
    public class ExecuteMutationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The name of the GraphQL operation name. Required because all Connector operations must be named.
        /// See https://graphql.org/learn/queries/#operation-name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operationName")]
        public virtual string OperationName { get; set; }

        /// <summary>Optional. Values for GraphQL variables provided in this request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("variables")]
        public virtual System.Collections.Generic.IDictionary<string, object> Variables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The ExecuteMutation response from Firebase SQL Connect.</summary>
    public class ExecuteMutationResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The result of executing the requested operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("data")]
        public virtual System.Collections.Generic.IDictionary<string, object> Data { get; set; }

        /// <summary>Errors of this response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<GraphqlError> Errors { get; set; }

        /// <summary>Additional response information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual GraphqlResponseExtensions Extensions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The ExecuteQuery request to Firebase SQL Connect.</summary>
    public class ExecuteQueryRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The name of the GraphQL operation name. Required because all Connector operations must be named.
        /// See https://graphql.org/learn/queries/#operation-name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operationName")]
        public virtual string OperationName { get; set; }

        /// <summary>Optional. Values for GraphQL variables provided in this request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("variables")]
        public virtual System.Collections.Generic.IDictionary<string, object> Variables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The ExecuteQuery response from Firebase SQL Connect.</summary>
    public class ExecuteQueryResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The result of executing the requested operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("data")]
        public virtual System.Collections.Generic.IDictionary<string, object> Data { get; set; }

        /// <summary>Errors of this response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<GraphqlError> Errors { get; set; }

        /// <summary>Additional response information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual GraphqlResponseExtensions Extensions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Individual files.</summary>
    public class File : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The file's textual content.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("content")]
        public virtual string Content { get; set; }

        /// <summary>
        /// Required. The file name including folder path, if applicable. The path should be relative to a local
        /// workspace (e.g. dataconnect/(schema|connector)/*.gql) and not an absolute path (e.g.
        /// /absolute/path/(schema|connector)/*.gql).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for GenerateQuery.</summary>
    public class GenerateQueryRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The natural language description of the desired query. Example: "Find all users who signed up in
        /// the last 7 days."
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("prompt")]
        public virtual string Prompt { get; set; }

        /// <summary>
        /// Optional. The user's locally defined FDC Schema(s). If not defined, the backend will fetch the user's
        /// deployed schema.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemas")]
        public virtual System.Collections.Generic.IList<Schema> Schemas { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Output for streaming generate query requests</summary>
    public class GenerateQueryResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The content from the current conversational turn.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("part")]
        public virtual Part Part { get; set; }

        /// <summary>
        /// Essential for providing responsive UI feedback (e.g., a spinner or "Analyzing schema..." step).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual GenerationStatus Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for GenerateSchema.</summary>
    public class GenerateSchemaRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The natural language description of the data model to generate. Example: "A blog system with
        /// Users, Posts, and Comments. Users can have multiple posts."
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("prompt")]
        public virtual string Prompt { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Output for streaming generate schema requests</summary>
    public class GenerateSchemaResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The content from the current conversational turn.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("part")]
        public virtual Part Part { get; set; }

        /// <summary>
        /// Essential for providing responsive UI feedback (e.g., a spinner or "Analyzing schema..." step).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual GenerationStatus Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the progress of the server side generation request.</summary>
    public class GenerationStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. A message providing more details about the state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>Output only. The state of generation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// GraphqlError conforms to the GraphQL error spec. https://spec.graphql.org/draft/#sec-Errors Firebase SQL Connect
    /// API surfaces `GraphqlError` in various APIs: - Upon compile error, `UpdateSchema` and `UpdateConnector` return
    /// Code.Invalid_Argument with a list of `GraphqlError` in error details. - Upon query compile error,
    /// `ExecuteGraphql`, `ExecuteGraphqlRead` and `IntrospectGraphql` return Code.OK with a list of `GraphqlError` in
    /// response body. - Upon query execution error, `ExecuteGraphql`, `ExecuteGraphqlRead`, `ExecuteMutation`,
    /// `ExecuteQuery`, `IntrospectGraphql`, `ImpersonateQuery` and `ImpersonateMutation` all return Code.OK with a list
    /// of `GraphqlError` in response body.
    /// </summary>
    public class GraphqlError : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Additional error information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual GraphqlErrorExtensions Extensions { get; set; }

        /// <summary>
        /// The source locations where the error occurred. Locations should help developers and toolings identify the
        /// source of error quickly. Included in admin endpoints (`ExecuteGraphql`, `ExecuteGraphqlRead`,
        /// `IntrospectGraphql`, `ImpersonateQuery`, `ImpersonateMutation`, `UpdateSchema` and `UpdateConnector`) to
        /// reference the provided GraphQL GQL document. Omitted in `ExecuteMutation` and `ExecuteQuery` since the
        /// caller shouldn't have access access the underlying GQL source.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<SourceLocation> Locations { get; set; }

        /// <summary>
        /// The detailed error message. The message should help developer understand the underlying problem without
        /// leaking internal data.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>
        /// The result field which could not be populated due to error. Clients can use path to identify whether a null
        /// result is intentional or caused by a runtime error. It should be a list of string or index from the root of
        /// GraphQL query document.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual System.Collections.Generic.IList<object> Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GraphqlErrorExtensions contains additional information of `GraphqlError`.</summary>
    public class GraphqlErrorExtensions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Maps to canonical gRPC codes. If not specified, it represents `Code.INTERNAL`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>
        /// More detailed error message to assist debugging. It contains application business logic that are
        /// inappropriate to leak publicly. In the emulator, SQL Connect API always includes it to assist local
        /// development and debugging. In the backend, ConnectorService always hides it. GraphqlService without
        /// impersonation always include it. GraphqlService with impersonation includes it only if explicitly opted-in
        /// with `include_debug_details` in `GraphqlRequestExtensions`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("debugDetails")]
        public virtual string DebugDetails { get; set; }

        /// <summary>
        /// The source file name where the error occurred. Included only for `UpdateSchema` and `UpdateConnector`, it
        /// corresponds to `File.path` of the provided `Source`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("file")]
        public virtual string File { get; set; }

        /// <summary>
        /// Warning level describes the severity and required action to suppress this warning when Firebase CLI run into
        /// it.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("warningLevel")]
        public virtual string WarningLevel { get; set; }

        /// <summary>Workarounds provide suggestions to address the compile errors or warnings.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workarounds")]
        public virtual System.Collections.Generic.IList<Workaround> Workarounds { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The GraphQL request to Firebase SQL Connect. It strives to match the GraphQL over HTTP spec.
    /// https://github.com/graphql/graphql-over-http/blob/main/spec/GraphQLOverHTTP.md#post
    /// </summary>
    public class GraphqlRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Additional GraphQL request information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual GraphqlRequestExtensions Extensions { get; set; }

        /// <summary>
        /// Optional. The name of the GraphQL operation name. Required only if `query` contains multiple operations. See
        /// https://graphql.org/learn/queries/#operation-name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operationName")]
        public virtual string OperationName { get; set; }

        /// <summary>Required. The GraphQL query document source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("query")]
        public virtual string Query { get; set; }

        /// <summary>Optional. Values for GraphQL variables provided in this request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("variables")]
        public virtual System.Collections.Generic.IDictionary<string, object> Variables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GraphqlRequestExtensions contains additional information of `GraphqlRequest`.</summary>
    public class GraphqlRequestExtensions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If set, impersonate a request with given Firebase Auth context and evaluate the auth policies on
        /// the operation. If omitted, bypass any defined auth policies.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("impersonate")]
        public virtual Impersonation Impersonate { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The GraphQL response from Firebase SQL Connect. It strives to match the GraphQL over HTTP spec. Note: Firebase
    /// SQL Connect always responds with `Content-Type: application/json`.
    /// https://github.com/graphql/graphql-over-http/blob/main/spec/GraphQLOverHTTP.md#body
    /// </summary>
    public class GraphqlResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The result of the execution of the requested operation. If an error was raised before execution begins, the
        /// data entry should not be present in the result. (a request error:
        /// https://spec.graphql.org/draft/#sec-Errors.Request-Errors) If an error was raised during the execution that
        /// prevented a valid response, the data entry in the response should be null. (a field error:
        /// https://spec.graphql.org/draft/#sec-Errors.Error-Result-Format)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("data")]
        public virtual System.Collections.Generic.IDictionary<string, object> Data { get; set; }

        /// <summary>
        /// Errors of this response. If the data entry in the response is not present, the errors entry must be present.
        /// It conforms to https://spec.graphql.org/draft/#sec-Errors .
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<GraphqlError> Errors { get; set; }

        /// <summary>
        /// Additional response information. It conforms to https://spec.graphql.org/draft/#sec-Extensions .
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual GraphqlResponseExtensions Extensions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// GraphqlResponseExtensions contains additional information of `GraphqlResponse` or `ExecuteQueryResponse`.
    /// </summary>
    public class GraphqlResponseExtensions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>SQL Connect specific GraphQL extension, a list of paths and properties.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataConnect")]
        public virtual System.Collections.Generic.IList<DataConnectProperties> DataConnect { get; set; }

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

    /// <summary>Settings for HTTP GraphQL server webhook.</summary>
    public class HttpGraphql : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Timeout duration for the HTTP request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeout")]
        public virtual object Timeout { get; set; }

        /// <summary>Required. The endpoint of the HTTP GraphQL server.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The Impersonate request to Firebase SQL Connect.</summary>
    public class ImpersonateRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Additional GraphQL request information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual GraphqlRequestExtensions Extensions { get; set; }

        /// <summary>
        /// Required. The name of the GraphQL operation name. Required because all Connector operations must be named.
        /// See https://graphql.org/learn/queries/#operation-name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operationName")]
        public virtual string OperationName { get; set; }

        /// <summary>Optional. Values for GraphQL variables provided in this request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("variables")]
        public virtual System.Collections.Generic.IDictionary<string, object> Variables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Impersonation configures the Firebase Auth context to impersonate.</summary>
    public class Impersonation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Evaluate the auth policy with a customized JWT auth token. Should follow the Firebase Auth token format.
        /// https://firebase.google.com/docs/rules/rules-and-auth For example: a verified user may have auth_claims of
        /// {"sub": , "email_verified": true}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authClaims")]
        public virtual System.Collections.Generic.IDictionary<string, object> AuthClaims { get; set; }

        /// <summary>Optional. If set, include debug details in GraphQL error extensions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includeDebugDetails")]
        public virtual System.Nullable<bool> IncludeDebugDetails { get; set; }

        /// <summary>Evaluate the auth policy as an unauthenticated request. Can only be set to true.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unauthenticated")]
        public virtual System.Nullable<bool> Unauthenticated { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message for response to listing Connectors. By default, `connectors.source` will not be included in the
    /// response. To specify the fields included in the response, the response field mask can be provided by using the
    /// query parameter `$fields` or the header `X-Goog-FieldMask`.
    /// </summary>
    public class ListConnectorsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of Connectors.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectors")]
        public virtual System.Collections.Generic.IList<Connector> Connectors { get; set; }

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

    /// <summary>
    /// Message for response to listing Schemas. By default, `schemas.source` will not be included in the response. To
    /// specify the fields included in the response, the response field mask can be provided by using the query
    /// parameter `$fields` or the header `X-Goog-FieldMask`.
    /// </summary>
    public class ListSchemasResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of Schemas.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemas")]
        public virtual System.Collections.Generic.IList<Schema> Schemas { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing Services.</summary>
    public class ListServicesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of Services.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("services")]
        public virtual System.Collections.Generic.IList<Service> Services { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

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

    /// <summary>Request message for `MigrateSchema`. Next tag: 7</summary>
    public class MigrateSchemaRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Execution mode controlling DDL execution and ledger recording. Defaults to EXECUTE_AND_RECORD.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("executionMode")]
        public virtual string ExecutionMode { get; set; }

        /// <summary>
        /// Required. Ordered migration steps from `./sql/migrations/` (or a single ad-hoc step). Backend compares
        /// submitted versions against `firebasesql.schema_migrations`: already-applied steps are verified for SQL
        /// immutability and skipped, while unapplied steps (`version &amp;gt; MAX(applied_version)`) are executed. All
        /// unapplied transactional steps in a single request execute atomically within one database transaction (BEGIN
        /// ... COMMIT): either every unapplied step commits and is recorded in the ledger, or the entire request rolls
        /// back. An unapplied step containing CREATE INDEX CONCURRENTLY or DROP INDEX CONCURRENTLY cannot be mixed with
        /// other unapplied steps and must be the sole unapplied step executed in the request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("migrationSteps")]
        public virtual System.Collections.Generic.IList<MigrationStep> MigrationSteps { get; set; }

        /// <summary>
        /// Optional. When true, runs preflight validation (syntax, applied-step immutability, sequence ordering,
        /// CONCURRENTLY isolation, and SAVEPOINT catalog checks) without committing mutations to the database.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>An individual unit of migration work. Next tag: 4</summary>
    public class MigrationStep : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Descriptive migration label (e.g. "create_accounts_table"). If omitted, defaults to "adhoc".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Required. Raw multi-statement SQL script. The backend splits it into individual statements before execution;
        /// callers do not pre-split. Required whenever the request executes or records DDL, which is every publicly
        /// available execution mode; omitting it returns INVALID_ARGUMENT.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sql")]
        public virtual string Sql { get; set; }

        /// <summary>
        /// Optional. Monotonic 14-digit UTC timestamp (YYYYMMDDHHMMSS), matching the timestamp prefix of the
        /// developer's migration filename. Constrained to `^[0-9]{14}$`. - When specified (file migrations): If
        /// `version` is already recorded in `firebasesql.schema_migrations`, the backend verifies that `sql` matches
        /// the recorded statements and skips execution. If `version` is unapplied, the backend validates `version
        /// &amp;gt; MAX(applied_version)` and records the value unchanged, so the ledger row and the on-disk filename
        /// stay identical. - When omitted (Console/ad-hoc): Backend auto-generates a 14-digit UTC timestamp.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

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

    /// <summary>
    /// Represents the metadata of the long-running operation. Note: This message is auto-generated by CCFE. CCFE's
    /// storage, called Resource Metadata Store (RMS), holds metadata about long-running operations (i.e.
    /// OperationMetadata) and resources (i.e. ResourceMetadata). OperationMetadata documents the status of the
    /// operation. See [CCFE documentation for sidechannel
    /// data](https://g3doc.corp.google.com/cloud/control2/g3doc/dev/codelab_extras/sidechannel.md?cl=head#sidechannel-data)
    /// and yaqs/4289526912465764352.
    /// </summary>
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
        /// been cancelled successfully have Operation.error value with a google.rpc.Status.code of 1, corresponding to
        /// `Code.CANCELLED`.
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

    /// <summary>Represents a chunk of content.</summary>
    public class Part : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. A chunk of code.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("codeChunk")]
        public virtual CodeChunk CodeChunk { get; set; }

        /// <summary>Optional. A chunk of text.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("textChunk")]
        public virtual TextChunk TextChunk { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Settings for PostgreSQL data source.</summary>
    public class PostgreSql : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>AlloyDB configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alloydb")]
        public virtual AlloyDbInstance Alloydb { get; set; }

        /// <summary>Cloud SQL configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudSql")]
        public virtual CloudSqlInstance CloudSql { get; set; }

        /// <summary>Required. Name of the PostgreSQL database.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>
        /// Output only. Ephemeral is true if this SQL Connect service is served from temporary in-memory emulation of
        /// Postgres. While Cloud SQL is being provisioned, the SQL Connect service provides the ephemeral service to
        /// help developers get started. Once the Cloud SQL is provisioned, SQL Connect service will transfer its data
        /// on a best-effort basis to the Cloud SQL instance. WARNING: Ephemeral data sources will expire after 24 hour.
        /// The data will be lost if they aren't transferred to the Cloud SQL instance. WARNING: When `ephemeral=true`,
        /// mutations to the database are not guaranteed to be durably persisted, even if an OK status code is returned.
        /// All or parts of the data may be lost or reverted to earlier versions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ephemeral")]
        public virtual System.Nullable<bool> Ephemeral { get; set; }

        /// <summary>Optional. User-configured PostgreSQL schema. Defaults to "public" if not specified.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>
        /// Optional. Configure how to perform automatic PostgreSQL schema migration before deploying the FDC schema.
        /// This is an additive-only operation.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemaMigration")]
        public virtual string SchemaMigration { get; set; }

        /// <summary>
        /// Optional. Configure how much PostgreSQL schema validation to perform against the live database before
        /// deploying the FDC schema.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemaValidation")]
        public virtual string SchemaValidation { get; set; }

        /// <summary>
        /// No Postgres data source is linked. If set, don't allow `database` and `schema_validation` to be configured.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unlinked")]
        public virtual System.Nullable<bool> Unlinked { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The application schema of a Firebase SQL Connect service.</summary>
    public class Schema : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Stores small amounts of arbitrary data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. [Output only] Create time stamp.</summary>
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

        /// <summary>Required. The data sources linked in the schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datasources")]
        public virtual System.Collections.Generic.IList<Datasource> Datasources { get; set; }

        /// <summary>Optional. Mutable human-readable name. 63 character limit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. This checksum is computed by the server based on the value of other fields, and may be sent on
        /// update and delete requests to ensure the client has an up-to-date value before proceeding.
        /// [AIP-154](https://google.aip.dev/154)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Optional. Labels as key value pairs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. The relative resource name of the schema, in the format:
        /// ```
        /// projects/{project}/locations/{location}/services/{service}/schemas/{schema}
        /// ```
        /// Right now, the only
        /// supported schema is "main".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. A field that if true, indicates that the system is working to compile and deploy the schema.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Required. The source files that comprise the application schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual Source Source { get; set; }

        /// <summary>Output only. System-assigned, unique identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. [Output only] Update time stamp.</summary>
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

    /// <summary>A Firebase SQL Connect service.</summary>
    public class Service : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Stores small amounts of arbitrary data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>
        /// Output only. The list of connectors in this service. Connectors returned in this collection are a summary
        /// view. Authoritative lifecycle metadata and entity tags are omitted from embedded representations. Call
        /// `GetConnector` to retrieve the complete resource.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectors")]
        public virtual System.Collections.Generic.IList<Connector> Connectors { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. [Output only] Create time stamp.</summary>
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

        /// <summary>Optional. Mutable human-readable name. 63 character limit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. This checksum is computed by the server based on the value of other fields, and may be sent on
        /// update and delete requests to ensure the client has an up-to-date value before proceeding.
        /// [AIP-154](https://google.aip.dev/154)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Optional. Input only. The GraphQL source files like `dataconnect.yaml` and `*.gql`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("graphqlSource")]
        public virtual Source GraphqlSource { get; set; }

        /// <summary>Optional. Labels as key value pairs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. The relative resource name of the Firebase SQL Connect service, in the format:
        /// ```
        /// projects/{project}/locations/{location}/services/{service}
        /// ```
        /// Note that the service ID is specific to
        /// Firebase SQL Connect and does not correspond to any of the instance IDs of the underlying data source
        /// connections.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. A field that if true, indicates that the system is working update the service.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>
        /// Optional. The list of schemas in this service. Schemas returned in this collection are a summary view.
        /// Authoritative lifecycle metadata and entity tags are omitted from embedded representations. Call `GetSchema`
        /// to retrieve the complete resource.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemas")]
        public virtual System.Collections.Generic.IList<Schema> Schemas { get; set; }

        /// <summary>
        /// Optional. Input only. Deprecated: Use `sql_source` or `graphql_source` instead. The source files for
        /// service, schemas, and connectors.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual Source Source { get; set; }

        /// <summary>
        /// Optional. Input only. The SQL source files like `*.sql` for deploying a PostgREST service.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlSource")]
        public virtual Source SqlSource { get; set; }

        /// <summary>Output only. System-assigned, unique identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. [Output only] Update time stamp.</summary>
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

    /// <summary>Used to represent a set of source files.</summary>
    public class Source : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The files that comprise the source set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("files")]
        public virtual System.Collections.Generic.IList<File> Files { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SourceLocation references a location in a GraphQL source.</summary>
    public class SourceLocation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Column number starting at 1.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual System.Nullable<int> Column { get; set; }

        /// <summary>Line number starting at 1.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("line")]
        public virtual System.Nullable<int> Line { get; set; }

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

    /// <summary>A chunk of conversational text.</summary>
    public class TextChunk : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The text content string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("text")]
        public virtual string Text { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Workaround provides suggestions to address errors and warnings.</summary>
    public class Workaround : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Description of this workaround.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Why would this workaround address the error and warning.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reason")]
        public virtual string Reason { get; set; }

        /// <summary>A suggested code snippet to fix the error and warning.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("replace")]
        public virtual string Replace { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
