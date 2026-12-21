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

namespace Google.Apis.NetworkManagement.v1
{
    /// <summary>The NetworkManagement Service.</summary>
    public class NetworkManagementService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public NetworkManagementService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public NetworkManagementService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Organizations = new OrganizationsResource(this);
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://networkmanagement.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://networkmanagement.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "networkmanagement";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Network Management API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Network Management API.</summary>
        public static class ScopeConstants
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public const string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Gets the Organizations resource.</summary>
        public virtual OrganizationsResource Organizations { get; }

        /// <summary>Gets the Projects resource.</summary>
        public virtual ProjectsResource Projects { get; }
    }

    /// <summary>A base abstract class for NetworkManagement requests.</summary>
    public abstract class NetworkManagementBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new NetworkManagementBaseServiceRequest instance.</summary>
        protected NetworkManagementBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes NetworkManagement parameter list.</summary>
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

    /// <summary>The "organizations" collection of methods.</summary>
    public class OrganizationsResource
    {
        private const string Resource = "organizations";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public OrganizationsResource(Google.Apis.Services.IClientService service)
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
                Global = new GlobalResource(service);
                VpcFlowLogsConfigs = new VpcFlowLogsConfigsResource(service);
            }

            /// <summary>Gets the Global resource.</summary>
            public virtual GlobalResource Global { get; }

            /// <summary>The "global" collection of methods.</summary>
            public class GlobalResource
            {
                private const string Resource = "global";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public GlobalResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    Operations = new OperationsResource(service);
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
                    /// cancel the operation, but success is not guaranteed. If the server doesn't support this method,
                    /// it returns `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other
                    /// methods to check whether the cancellation succeeded or whether the operation completed despite
                    /// cancellation. On successful cancellation, the operation is not deleted; instead, it becomes an
                    /// operation with an Operation.error value with a google.rpc.Status.code of `1`, corresponding to
                    /// `Code.CANCELLED`.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">The name of the operation resource to be cancelled.</param>
                    public virtual CancelRequest Cancel(Google.Apis.NetworkManagement.v1.Data.CancelOperationRequest body, string name)
                    {
                        return new CancelRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Starts asynchronous cancellation on a long-running operation. The server makes a best effort to
                    /// cancel the operation, but success is not guaranteed. If the server doesn't support this method,
                    /// it returns `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other
                    /// methods to check whether the cancellation succeeded or whether the operation completed despite
                    /// cancellation. On successful cancellation, the operation is not deleted; instead, it becomes an
                    /// operation with an Operation.error value with a google.rpc.Status.code of `1`, corresponding to
                    /// `Code.CANCELLED`.
                    /// </summary>
                    public class CancelRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Empty>
                    {
                        /// <summary>Constructs a new Cancel request.</summary>
                        public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.CancelOperationRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>The name of the operation resource to be cancelled.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.NetworkManagement.v1.Data.CancelOperationRequest Body { get; set; }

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
                                Pattern = @"^organizations/[^/]+/locations/global/operations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Deletes a long-running operation. This method indicates that the client is no longer interested
                    /// in the operation result. It does not cancel the operation. If the server doesn't support this
                    /// method, it returns `google.rpc.Code.UNIMPLEMENTED`.
                    /// </summary>
                    /// <param name="name">The name of the operation resource to be deleted.</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>
                    /// Deletes a long-running operation. This method indicates that the client is no longer interested
                    /// in the operation result. It does not cancel the operation. If the server doesn't support this
                    /// method, it returns `google.rpc.Code.UNIMPLEMENTED`.
                    /// </summary>
                    public class DeleteRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Empty>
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
                                Pattern = @"^organizations/[^/]+/locations/global/operations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Gets the latest state of a long-running operation. Clients can use this method to poll the
                    /// operation result at intervals as recommended by the API service.
                    /// </summary>
                    /// <param name="name">The name of the operation resource.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>
                    /// Gets the latest state of a long-running operation. Clients can use this method to poll the
                    /// operation result at intervals as recommended by the API service.
                    /// </summary>
                    public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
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
                                Pattern = @"^organizations/[^/]+/locations/global/operations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Lists operations that match the specified filter in the request. If the server doesn't support
                    /// this method, it returns `UNIMPLEMENTED`.
                    /// </summary>
                    /// <param name="name">The name of the operation's parent resource.</param>
                    public virtual ListRequest List(string name)
                    {
                        return new ListRequest(this.service, name);
                    }

                    /// <summary>
                    /// Lists operations that match the specified filter in the request. If the server doesn't support
                    /// this method, it returns `UNIMPLEMENTED`.
                    /// </summary>
                    public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListOperationsResponse>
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
                        /// `"projects/example/locations/-"`. This field is not supported by default and will result in
                        /// an `UNIMPLEMENTED` error if set unless explicitly documented otherwise in service or product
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
                                Pattern = @"^organizations/[^/]+/locations/global$",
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
            }

            /// <summary>Gets the VpcFlowLogsConfigs resource.</summary>
            public virtual VpcFlowLogsConfigsResource VpcFlowLogsConfigs { get; }

            /// <summary>The "vpcFlowLogsConfigs" collection of methods.</summary>
            public class VpcFlowLogsConfigsResource
            {
                private const string Resource = "vpcFlowLogsConfigs";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public VpcFlowLogsConfigsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>
                /// Creates a new `VpcFlowLogsConfig`. If a configuration with the exact same settings already exists
                /// (even if the ID is different), the creation fails. Notes: 1. Creating a configuration with
                /// `state=DISABLED` will fail 2. The following fields are not considered as settings for the purpose of
                /// the check mentioned above, therefore - creating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The parent resource of the VpcFlowLogsConfig to create, in one of the following formats: -
                /// For project-level resources: `projects/{project_id}/locations/global` - For organization-level
                /// resources: `organizations/{organization_id}/locations/global`
                /// </param>
                public virtual CreateRequest Create(Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>
                /// Creates a new `VpcFlowLogsConfig`. If a configuration with the exact same settings already exists
                /// (even if the ID is different), the creation fails. Notes: 1. Creating a configuration with
                /// `state=DISABLED` will fail 2. The following fields are not considered as settings for the purpose of
                /// the check mentioned above, therefore - creating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                public class CreateRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource of the VpcFlowLogsConfig to create, in one of the following
                    /// formats: - For project-level resources: `projects/{project_id}/locations/global` - For
                    /// organization-level resources: `organizations/{organization_id}/locations/global`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. ID of the `VpcFlowLogsConfig`.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("vpcFlowLogsConfigId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string VpcFlowLogsConfigId { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/vpcFlowLogsConfigs";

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
                            Pattern = @"^organizations/[^/]+/locations/[^/]+$",
                        });
                        RequestParameters.Add("vpcFlowLogsConfigId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "vpcFlowLogsConfigId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a specific `VpcFlowLogsConfig`.</summary>
                /// <param name="name">
                /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For a
                /// project-level resource:
                /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For an
                /// organization-level resource:
                /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a specific `VpcFlowLogsConfig`.</summary>
                public class DeleteRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For a
                    /// project-level resource:
                    /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For an
                    /// organization-level resource:
                    /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                    /// </summary>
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
                            Pattern = @"^organizations/[^/]+/locations/[^/]+/vpcFlowLogsConfigs/[^/]+$",
                        });
                    }
                }

                /// <summary>Gets the details of a specific `VpcFlowLogsConfig`.</summary>
                /// <param name="name">
                /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For
                /// project-level resources:
                /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                /// organization-level resources:
                /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets the details of a specific `VpcFlowLogsConfig`.</summary>
                public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For
                    /// project-level resources:
                    /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                    /// organization-level resources:
                    /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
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
                            Pattern = @"^organizations/[^/]+/locations/[^/]+/vpcFlowLogsConfigs/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists all `VpcFlowLogsConfigs` in a given organization.</summary>
                /// <param name="parent">
                /// Required. The parent resource of the VpcFlowLogsConfig, in one of the following formats: - For
                /// project-level resources: `projects/{project_id}/locations/global` - For organization-level
                /// resources: `organizations/{organization_id}/locations/global`
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists all `VpcFlowLogsConfigs` in a given organization.</summary>
                public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListVpcFlowLogsConfigsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource of the VpcFlowLogsConfig, in one of the following formats: - For
                    /// project-level resources: `projects/{project_id}/locations/global` - For organization-level
                    /// resources: `organizations/{organization_id}/locations/global`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Lists the `VpcFlowLogsConfigs` that match the filter expression. A filter expression
                    /// must use the supported [CEL logic operators]
                    /// (https://cloud.google.com/vpc/docs/about-flow-logs-records#supported_cel_logic_operators).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Field to use to sort the list.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>Optional. Number of `VpcFlowLogsConfigs` to return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. Page token from an earlier query, as returned in `next_page_token`.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/vpcFlowLogsConfigs";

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
                            Pattern = @"^organizations/[^/]+/locations/[^/]+$",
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
                /// Updates an existing `VpcFlowLogsConfig`. If a configuration with the exact same settings already
                /// exists (even if the ID is different), the creation fails. Notes: 1. Updating a configuration with
                /// `state=DISABLED` will fail 2. The following fields are not considered as settings for the purpose of
                /// the check mentioned above, therefore - updating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Identifier. Unique name of the configuration. The name can have one of the following forms: - For
                /// project-level configurations:
                /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                /// organization-level configurations:
                /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>
                /// Updates an existing `VpcFlowLogsConfig`. If a configuration with the exact same settings already
                /// exists (even if the ID is different), the creation fails. Notes: 1. Updating a configuration with
                /// `state=DISABLED` will fail 2. The following fields are not considered as settings for the purpose of
                /// the check mentioned above, therefore - updating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                public class PatchRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Identifier. Unique name of the configuration. The name can have one of the following forms: -
                    /// For project-level configurations:
                    /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                    /// organization-level configurations:
                    /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Required. Mask of fields to update. At least one path must be supplied in this field. For
                    /// example, to change the state of the configuration to ENABLED, specify `update_mask` = `"state"`,
                    /// and the `vpc_flow_logs_config` would be: `vpc_flow_logs_config = { name =
                    /// "projects/my-project/locations/global/vpcFlowLogsConfigs/my-config" state = "ENABLED" }`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig Body { get; set; }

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
                            Pattern = @"^organizations/[^/]+/locations/[^/]+/vpcFlowLogsConfigs/[^/]+$",
                        });
                        RequestParameters.Add("updateMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "updateMask",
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
            public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Location>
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
                        Pattern = @"^organizations/[^/]+/locations/[^/]+$",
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
            public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListLocationsResponse>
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
                        Pattern = @"^organizations/[^/]+$",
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
                Global = new GlobalResource(service);
                NetworkMonitoringProviders = new NetworkMonitoringProvidersResource(service);
                VpcFlowLogsConfigs = new VpcFlowLogsConfigsResource(service);
            }

            /// <summary>Gets the Global resource.</summary>
            public virtual GlobalResource Global { get; }

            /// <summary>The "global" collection of methods.</summary>
            public class GlobalResource
            {
                private const string Resource = "global";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public GlobalResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    ConnectivityTests = new ConnectivityTestsResource(service);
                    Operations = new OperationsResource(service);
                }

                /// <summary>Gets the ConnectivityTests resource.</summary>
                public virtual ConnectivityTestsResource ConnectivityTests { get; }

                /// <summary>The "connectivityTests" collection of methods.</summary>
                public class ConnectivityTestsResource
                {
                    private const string Resource = "connectivityTests";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public ConnectivityTestsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>
                    /// Creates a new Connectivity Test. After you create a test, the reachability analysis is performed
                    /// as part of the long running operation, which completes when the analysis completes. If the
                    /// endpoint specifications in `ConnectivityTest` are invalid (for example, containing non-existent
                    /// resources in the network, or you don't have read permissions to the network configurations of
                    /// listed projects), then the reachability result returns a value of `UNKNOWN`. If the endpoint
                    /// specifications in `ConnectivityTest` are incomplete, the reachability result returns a value of
                    /// `AMBIGUOUS`. For more information, see the Connectivity Test documentation.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The parent resource of the Connectivity Test to create:
                    /// `projects/{project_id}/locations/global`
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.NetworkManagement.v1.Data.ConnectivityTest body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>
                    /// Creates a new Connectivity Test. After you create a test, the reachability analysis is performed
                    /// as part of the long running operation, which completes when the analysis completes. If the
                    /// endpoint specifications in `ConnectivityTest` are invalid (for example, containing non-existent
                    /// resources in the network, or you don't have read permissions to the network configurations of
                    /// listed projects), then the reachability result returns a value of `UNKNOWN`. If the endpoint
                    /// specifications in `ConnectivityTest` are incomplete, the reachability result returns a value of
                    /// `AMBIGUOUS`. For more information, see the Connectivity Test documentation.
                    /// </summary>
                    public class CreateRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.ConnectivityTest body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The parent resource of the Connectivity Test to create:
                        /// `projects/{project_id}/locations/global`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Required. The logical name of the Connectivity Test in your project with the following
                        /// restrictions: * Must contain only lowercase letters, numbers, and hyphens. * Must start with
                        /// a letter. * Must be between 1-40 characters. * Must end with a number or a letter. * Must be
                        /// unique within the customer project
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("testId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string TestId { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.NetworkManagement.v1.Data.ConnectivityTest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/connectivityTests";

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
                                Pattern = @"^projects/[^/]+/locations/global$",
                            });
                            RequestParameters.Add("testId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "testId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Deletes a specific `ConnectivityTest`.</summary>
                    /// <param name="name">
                    /// Required. Connectivity Test resource name using the form:
                    /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
                    /// </param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a specific `ConnectivityTest`.</summary>
                    public class DeleteRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Connectivity Test resource name using the form:
                        /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
                        /// </summary>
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
                                Pattern = @"^projects/[^/]+/locations/global/connectivityTests/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Gets the details of a specific Connectivity Test.</summary>
                    /// <param name="name">
                    /// Required. `ConnectivityTest` resource name using the form:
                    /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets the details of a specific Connectivity Test.</summary>
                    public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ConnectivityTest>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. `ConnectivityTest` resource name using the form:
                        /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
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
                                Pattern = @"^projects/[^/]+/locations/global/connectivityTests/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Gets the access control policy for a resource. Returns an empty policy if the resource exists
                    /// and does not have a policy set.
                    /// </summary>
                    /// <param name="resource">
                    /// REQUIRED: The resource for which the policy is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </param>
                    public virtual GetIamPolicyRequest GetIamPolicy(string resource)
                    {
                        return new GetIamPolicyRequest(this.service, resource);
                    }

                    /// <summary>
                    /// Gets the access control policy for a resource. Returns an empty policy if the resource exists
                    /// and does not have a policy set.
                    /// </summary>
                    public class GetIamPolicyRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Policy>
                    {
                        /// <summary>Constructs a new GetIamPolicy request.</summary>
                        public GetIamPolicyRequest(Google.Apis.Services.IClientService service, string resource) : base(service)
                        {
                            Resource = resource;
                            InitParameters();
                        }

                        /// <summary>
                        /// REQUIRED: The resource for which the policy is being requested. See [Resource
                        /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for
                        /// this field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Resource { get; private set; }

                        /// <summary>
                        /// Optional. The maximum policy version that will be used to format the policy. Valid values
                        /// are 0, 1, and 3. Requests specifying an invalid value will be rejected. Requests for
                        /// policies with any conditional role bindings must specify version 3. Policies with no
                        /// conditional role bindings may specify any valid value or leave the field unset. The policy
                        /// in the response might use the policy version that you specified, or it might use a lower
                        /// policy version. For example, if you specify version 3, but the policy has no conditional
                        /// role bindings, the response uses version 1. To learn which resources support conditions in
                        /// their IAM policies, see the [IAM
                        /// documentation](https://cloud.google.com/iam/help/conditions/resource-policies).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("options.requestedPolicyVersion", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> OptionsRequestedPolicyVersion { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "getIamPolicy";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+resource}:getIamPolicy";

                        /// <summary>Initializes GetIamPolicy parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("resource", new Google.Apis.Discovery.Parameter
                            {
                                Name = "resource",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/global/connectivityTests/[^/]+$",
                            });
                            RequestParameters.Add("options.requestedPolicyVersion", new Google.Apis.Discovery.Parameter
                            {
                                Name = "options.requestedPolicyVersion",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Lists all Connectivity Tests owned by a project.</summary>
                    /// <param name="parent">
                    /// Required. The parent resource of the Connectivity Tests:
                    /// `projects/{project_id}/locations/global`
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists all Connectivity Tests owned by a project.</summary>
                    public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListConnectivityTestsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The parent resource of the Connectivity Tests:
                        /// `projects/{project_id}/locations/global`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. Lists the `ConnectivityTests` that match the filter expression. A filter
                        /// expression filters the resources listed in the response. The expression must be of the form
                        /// ` ` where operators: `&amp;lt;`, `&amp;gt;`, `&amp;lt;=`, `&amp;gt;=`, `!=`, `=`, `:` are
                        /// supported (colon `:` represents a HAS operator which is roughly synonymous with equality).
                        /// can refer to a proto or JSON field, or a synthetic field. Field names can be camelCase or
                        /// snake_case. Examples: - Filter by name: name =
                        /// "projects/proj-1/locations/global/connectivityTests/test-1 - Filter by labels: - Resources
                        /// that have a key called `foo` labels.foo:* - Resources that have a key called `foo` whose
                        /// value is `bar` labels.foo = bar
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>Optional. Field to use to sort the list.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>Optional. Number of `ConnectivityTests` to return.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token from an earlier query, as returned in `next_page_token`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/connectivityTests";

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
                                Pattern = @"^projects/[^/]+/locations/global$",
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
                    /// Updates the configuration of an existing `ConnectivityTest`. After you update a test, the
                    /// reachability analysis is performed as part of the long running operation, which completes when
                    /// the analysis completes. The Reachability state in the test resource is updated with the new
                    /// result. If the endpoint specifications in `ConnectivityTest` are invalid (for example, they
                    /// contain non-existent resources in the network, or the user does not have read permissions to the
                    /// network configurations of listed projects), then the reachability result returns a value of
                    /// `UNKNOWN`. If the endpoint specifications in `ConnectivityTest` are incomplete, the reachability
                    /// result returns a value of `AMBIGUOUS`. See the documentation in `ConnectivityTest` for more
                    /// details.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Identifier. Unique name of the resource using the form:
                    /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
                    /// </param>
                    public virtual PatchRequest Patch(Google.Apis.NetworkManagement.v1.Data.ConnectivityTest body, string name)
                    {
                        return new PatchRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Updates the configuration of an existing `ConnectivityTest`. After you update a test, the
                    /// reachability analysis is performed as part of the long running operation, which completes when
                    /// the analysis completes. The Reachability state in the test resource is updated with the new
                    /// result. If the endpoint specifications in `ConnectivityTest` are invalid (for example, they
                    /// contain non-existent resources in the network, or the user does not have read permissions to the
                    /// network configurations of listed projects), then the reachability result returns a value of
                    /// `UNKNOWN`. If the endpoint specifications in `ConnectivityTest` are incomplete, the reachability
                    /// result returns a value of `AMBIGUOUS`. See the documentation in `ConnectivityTest` for more
                    /// details.
                    /// </summary>
                    public class PatchRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Patch request.</summary>
                        public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.ConnectivityTest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Identifier. Unique name of the resource using the form:
                        /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Required. Mask of fields to update. At least one path must be supplied in this field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual object UpdateMask { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.NetworkManagement.v1.Data.ConnectivityTest Body { get; set; }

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
                                Pattern = @"^projects/[^/]+/locations/global/connectivityTests/[^/]+$",
                            });
                            RequestParameters.Add("updateMask", new Google.Apis.Discovery.Parameter
                            {
                                Name = "updateMask",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>
                    /// Rerun an existing `ConnectivityTest`. After the user triggers the rerun, the reachability
                    /// analysis is performed as part of the long running operation, which completes when the analysis
                    /// completes. Even though the test configuration remains the same, the reachability result may
                    /// change due to underlying network configuration changes. If the endpoint specifications in
                    /// `ConnectivityTest` become invalid (for example, specified resources are deleted in the network,
                    /// or you lost read permissions to the network configurations of listed projects), then the
                    /// reachability result returns a value of `UNKNOWN`.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. Connectivity Test resource name using the form:
                    /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
                    /// </param>
                    public virtual RerunRequest Rerun(Google.Apis.NetworkManagement.v1.Data.RerunConnectivityTestRequest body, string name)
                    {
                        return new RerunRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Rerun an existing `ConnectivityTest`. After the user triggers the rerun, the reachability
                    /// analysis is performed as part of the long running operation, which completes when the analysis
                    /// completes. Even though the test configuration remains the same, the reachability result may
                    /// change due to underlying network configuration changes. If the endpoint specifications in
                    /// `ConnectivityTest` become invalid (for example, specified resources are deleted in the network,
                    /// or you lost read permissions to the network configurations of listed projects), then the
                    /// reachability result returns a value of `UNKNOWN`.
                    /// </summary>
                    public class RerunRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                    {
                        /// <summary>Constructs a new Rerun request.</summary>
                        public RerunRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.RerunConnectivityTestRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Connectivity Test resource name using the form:
                        /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.NetworkManagement.v1.Data.RerunConnectivityTestRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "rerun";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:rerun";

                        /// <summary>Initializes Rerun parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/global/connectivityTests/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Sets the access control policy on the specified resource. Replaces any existing policy. Can
                    /// return `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="resource">
                    /// REQUIRED: The resource for which the policy is being specified. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </param>
                    public virtual SetIamPolicyRequest SetIamPolicy(Google.Apis.NetworkManagement.v1.Data.SetIamPolicyRequest body, string resource)
                    {
                        return new SetIamPolicyRequest(this.service, body, resource);
                    }

                    /// <summary>
                    /// Sets the access control policy on the specified resource. Replaces any existing policy. Can
                    /// return `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                    /// </summary>
                    public class SetIamPolicyRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Policy>
                    {
                        /// <summary>Constructs a new SetIamPolicy request.</summary>
                        public SetIamPolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.SetIamPolicyRequest body, string resource) : base(service)
                        {
                            Resource = resource;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// REQUIRED: The resource for which the policy is being specified. See [Resource
                        /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for
                        /// this field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Resource { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.NetworkManagement.v1.Data.SetIamPolicyRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "setIamPolicy";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+resource}:setIamPolicy";

                        /// <summary>Initializes SetIamPolicy parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("resource", new Google.Apis.Discovery.Parameter
                            {
                                Name = "resource",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/global/connectivityTests/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                    /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                    /// designed to be used for building permission-aware UIs and command-line tools, not for
                    /// authorization checking. This operation may "fail open" without warning.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="resource">
                    /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </param>
                    public virtual TestIamPermissionsRequest TestIamPermissions(Google.Apis.NetworkManagement.v1.Data.TestIamPermissionsRequest body, string resource)
                    {
                        return new TestIamPermissionsRequest(this.service, body, resource);
                    }

                    /// <summary>
                    /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                    /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                    /// designed to be used for building permission-aware UIs and command-line tools, not for
                    /// authorization checking. This operation may "fail open" without warning.
                    /// </summary>
                    public class TestIamPermissionsRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.TestIamPermissionsResponse>
                    {
                        /// <summary>Constructs a new TestIamPermissions request.</summary>
                        public TestIamPermissionsRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.TestIamPermissionsRequest body, string resource) : base(service)
                        {
                            Resource = resource;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                        /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for
                        /// this field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Resource { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.NetworkManagement.v1.Data.TestIamPermissionsRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "testIamPermissions";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+resource}:testIamPermissions";

                        /// <summary>Initializes TestIamPermissions parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("resource", new Google.Apis.Discovery.Parameter
                            {
                                Name = "resource",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/global/connectivityTests/[^/]+$",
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
                    /// cancel the operation, but success is not guaranteed. If the server doesn't support this method,
                    /// it returns `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other
                    /// methods to check whether the cancellation succeeded or whether the operation completed despite
                    /// cancellation. On successful cancellation, the operation is not deleted; instead, it becomes an
                    /// operation with an Operation.error value with a google.rpc.Status.code of `1`, corresponding to
                    /// `Code.CANCELLED`.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">The name of the operation resource to be cancelled.</param>
                    public virtual CancelRequest Cancel(Google.Apis.NetworkManagement.v1.Data.CancelOperationRequest body, string name)
                    {
                        return new CancelRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Starts asynchronous cancellation on a long-running operation. The server makes a best effort to
                    /// cancel the operation, but success is not guaranteed. If the server doesn't support this method,
                    /// it returns `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other
                    /// methods to check whether the cancellation succeeded or whether the operation completed despite
                    /// cancellation. On successful cancellation, the operation is not deleted; instead, it becomes an
                    /// operation with an Operation.error value with a google.rpc.Status.code of `1`, corresponding to
                    /// `Code.CANCELLED`.
                    /// </summary>
                    public class CancelRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Empty>
                    {
                        /// <summary>Constructs a new Cancel request.</summary>
                        public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.CancelOperationRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>The name of the operation resource to be cancelled.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.NetworkManagement.v1.Data.CancelOperationRequest Body { get; set; }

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
                                Pattern = @"^projects/[^/]+/locations/global/operations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Deletes a long-running operation. This method indicates that the client is no longer interested
                    /// in the operation result. It does not cancel the operation. If the server doesn't support this
                    /// method, it returns `google.rpc.Code.UNIMPLEMENTED`.
                    /// </summary>
                    /// <param name="name">The name of the operation resource to be deleted.</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>
                    /// Deletes a long-running operation. This method indicates that the client is no longer interested
                    /// in the operation result. It does not cancel the operation. If the server doesn't support this
                    /// method, it returns `google.rpc.Code.UNIMPLEMENTED`.
                    /// </summary>
                    public class DeleteRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Empty>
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
                                Pattern = @"^projects/[^/]+/locations/global/operations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Gets the latest state of a long-running operation. Clients can use this method to poll the
                    /// operation result at intervals as recommended by the API service.
                    /// </summary>
                    /// <param name="name">The name of the operation resource.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>
                    /// Gets the latest state of a long-running operation. Clients can use this method to poll the
                    /// operation result at intervals as recommended by the API service.
                    /// </summary>
                    public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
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
                                Pattern = @"^projects/[^/]+/locations/global/operations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Lists operations that match the specified filter in the request. If the server doesn't support
                    /// this method, it returns `UNIMPLEMENTED`.
                    /// </summary>
                    /// <param name="name">The name of the operation's parent resource.</param>
                    public virtual ListRequest List(string name)
                    {
                        return new ListRequest(this.service, name);
                    }

                    /// <summary>
                    /// Lists operations that match the specified filter in the request. If the server doesn't support
                    /// this method, it returns `UNIMPLEMENTED`.
                    /// </summary>
                    public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListOperationsResponse>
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
                        /// `"projects/example/locations/-"`. This field is not supported by default and will result in
                        /// an `UNIMPLEMENTED` error if set unless explicitly documented otherwise in service or product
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
                                Pattern = @"^projects/[^/]+/locations/global$",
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
            }

            /// <summary>Gets the NetworkMonitoringProviders resource.</summary>
            public virtual NetworkMonitoringProvidersResource NetworkMonitoringProviders { get; }

            /// <summary>The "networkMonitoringProviders" collection of methods.</summary>
            public class NetworkMonitoringProvidersResource
            {
                private const string Resource = "networkMonitoringProviders";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public NetworkMonitoringProvidersResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    MonitoringPoints = new MonitoringPointsResource(service);
                    NetworkPaths = new NetworkPathsResource(service);
                    WebPaths = new WebPathsResource(service);
                }

                /// <summary>Gets the MonitoringPoints resource.</summary>
                public virtual MonitoringPointsResource MonitoringPoints { get; }

                /// <summary>The "monitoringPoints" collection of methods.</summary>
                public class MonitoringPointsResource
                {
                    private const string Resource = "monitoringPoints";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public MonitoringPointsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>
                    /// Downloads an install script for MonitoringPoints for a given network monitoring provider.
                    /// </summary>
                    /// <param name="parent">
                    /// Required. Parent value for DownloadInstallScriptRequest. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </param>
                    public virtual DownloadInstallScriptRequest DownloadInstallScript(string parent)
                    {
                        return new DownloadInstallScriptRequest(this.service, parent);
                    }

                    /// <summary>
                    /// Downloads an install script for MonitoringPoints for a given network monitoring provider.
                    /// </summary>
                    public class DownloadInstallScriptRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.HttpBody>
                    {
                        /// <summary>Constructs a new DownloadInstallScript request.</summary>
                        public DownloadInstallScriptRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Parent value for DownloadInstallScriptRequest. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Password for logging into the MonitoringPoint.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("_password", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Password { get; set; }

                        /// <summary>
                        /// Optional. Specifies the deployment type for Cloud Monitoring Points. Supported values:
                        /// `TERRAFORM` for `GCE_VM`; `BICEP` or `TERRAFORM` for `AZURE_VM`; and `CLOUD_FORMATION` or
                        /// `TERRAFORM` for `AWS_EC2`. If unspecified, defaults to `TERRAFORM`, `BICEP`, and
                        /// `CLOUD_FORMATION`, respectively. Leave it unspecified for other types.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("cloudDeploymentType", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<CloudDeploymentTypeEnum> CloudDeploymentType { get; set; }

                        /// <summary>
                        /// Optional. Specifies the deployment type for Cloud Monitoring Points. Supported values:
                        /// `TERRAFORM` for `GCE_VM`; `BICEP` or `TERRAFORM` for `AZURE_VM`; and `CLOUD_FORMATION` or
                        /// `TERRAFORM` for `AWS_EC2`. If unspecified, defaults to `TERRAFORM`, `BICEP`, and
                        /// `CLOUD_FORMATION`, respectively. Leave it unspecified for other types.
                        /// </summary>
                        public enum CloudDeploymentTypeEnum
                        {
                            /// <summary>
                            /// Default value. If unspecified, defaults to `TERRAFORM` for Compute Engine VMs, `BICEP`
                            /// for Azure VMs, and `CLOUD_FORMATION` for AWS EC2 instances.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("CLOUD_DEPLOYMENT_TYPE_UNSPECIFIED")]
                            CLOUDDEPLOYMENTTYPEUNSPECIFIED = 0,

                            /// <summary>
                            /// Deploys using Terraform. Supported only for Compute Engine VMs, Azure VMs, and AWS EC2
                            /// instances.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("TERRAFORM")]
                            TERRAFORM = 1,

                            /// <summary>
                            /// Deploys using AWS CloudFormation. Supported only for AWS EC2 instances.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("CLOUD_FORMATION")]
                            CLOUDFORMATION = 2,

                            /// <summary>Deploys using Azure Bicep. Supported only for Azure VMs.</summary>
                            [Google.Apis.Util.StringValueAttribute("BICEP")]
                            BICEP = 3,
                        }

                        /// <summary>
                        /// Required. The hostname of the MonitoringPoint, for example `test-vm`. Must contain only
                        /// ASCII letters, digits, and hyphens. When `monitoring_point_type` is `GCE_VM`, it must also
                        /// be 1-40 characters long, start with a lowercase letter, end with a lowercase letter or
                        /// digit, and contain no uppercase letters.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("hostname", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Hostname { get; set; }

                        /// <summary>Required. The type of the monitoring point.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("monitoringPointType", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<MonitoringPointTypeEnum> MonitoringPointType { get; set; }

                        /// <summary>Required. The type of the monitoring point.</summary>
                        public enum MonitoringPointTypeEnum
                        {
                            /// <summary>This value should not be used.</summary>
                            [Google.Apis.Util.StringValueAttribute("MONITORING_POINT_TYPE_UNSPECIFIED")]
                            MONITORINGPOINTTYPEUNSPECIFIED = 0,

                            /// <summary>Monitoring Point that runs in a Docker container.</summary>
                            [Google.Apis.Util.StringValueAttribute("CONTAINER")]
                            CONTAINER = 1,

                            /// <summary>
                            /// Monitoring Point that runs in a Kernel-based Virtual Machine (KVM) hypervisor.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("KVM")]
                            KVM = 2,

                            /// <summary>Monitoring Point that runs in a VMware hypervisor.</summary>
                            [Google.Apis.Util.StringValueAttribute("VMWARE")]
                            VMWARE = 3,

                            /// <summary>Monitoring Point that runs on a K8S Helm.</summary>
                            [Google.Apis.Util.StringValueAttribute("HELM")]
                            HELM = 4,

                            /// <summary>
                            /// Monitoring Point that runs as a startup script in a Compute Engine VM.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("GCE_VM")]
                            GCEVM = 5,

                            /// <summary>Monitoring Point that runs as a startup script in an Azure VM.</summary>
                            [Google.Apis.Util.StringValueAttribute("AZURE_VM")]
                            AZUREVM = 6,

                            /// <summary>
                            /// Monitoring Point that runs as a startup script in an AWS EC2 instance.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("AWS_EC2")]
                            AWSEC2 = 7,
                        }

                        /// <summary>
                        /// Optional. Network Time Protocol a user can configure. If the user omits the field, the
                        /// default is either NTP servers provided in the DHCP lease or a set of well-known NTP servers
                        /// pre-configured on the monitoring point. This field can be an IP address or FQDN.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("ntpServerAddress", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string NtpServerAddress { get; set; }

                        /// <summary>Optional. Second NTP server.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("ntpServerSecondaryAddress", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string NtpServerSecondaryAddress { get; set; }

                        /// <summary>
                        /// Optional. Whether the MonitoringPoint connects to the provider through private connectivity,
                        /// such as Private Service Connect. If `true`, the package for a `GCE_VM`, `AZURE_VM`, or
                        /// `AWS_EC2` MonitoringPoint uses the private endpoints of the provider; otherwise, it uses the
                        /// public endpoints. Not used for other types.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("privateConnectivityEnabled", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> PrivateConnectivityEnabled { get; set; }

                        /// <summary>Required. DNS server.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("staticIpAddress.dnsServerAddress", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string StaticIpAddressDnsServerAddress { get; set; }

                        /// <summary>Optional. Second DNS server.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("staticIpAddress.dnsServerSecondaryAddress", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string StaticIpAddressDnsServerSecondaryAddress { get; set; }

                        /// <summary>Optional. Domain name of the MonitoringPoint.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("staticIpAddress.domain", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string StaticIpAddressDomain { get; set; }

                        /// <summary>Required. Gateway IP address. Example: "100.80.40.1".</summary>
                        [Google.Apis.Util.RequestParameterAttribute("staticIpAddress.gatewayAddress", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string StaticIpAddressGatewayAddress { get; set; }

                        /// <summary>Required. IP address of the MonitoringPoint.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("staticIpAddress.ipAddress", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string StaticIpAddressIpAddress { get; set; }

                        /// <summary>Optional. Networkmask and CIDR range. Example: "255.255.255.0/24"</summary>
                        [Google.Apis.Util.RequestParameterAttribute("staticIpAddress.netmask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string StaticIpAddressNetmask { get; set; }

                        /// <summary>IANA Time Zone Database time zone. For example "America/New_York".</summary>
                        [Google.Apis.Util.RequestParameterAttribute("timeZone.id", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string TimeZoneId { get; set; }

                        /// <summary>Optional. IANA Time Zone Database version number. For example "2019a".</summary>
                        [Google.Apis.Util.RequestParameterAttribute("timeZone.version", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string TimeZoneVersion { get; set; }

                        /// <summary>
                        /// Optional. Dynamic Host Configuration Protocol, is a network management protocol that
                        /// automatically assigns IP addresses and other network configuration parameters to devices
                        /// connecting to a network.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("useDhcp", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> UseDhcp { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "downloadInstallScript";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/monitoringPoints:downloadInstallScript";

                        /// <summary>Initializes DownloadInstallScript parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
                            });
                            RequestParameters.Add("_password", new Google.Apis.Discovery.Parameter
                            {
                                Name = "_password",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("cloudDeploymentType", new Google.Apis.Discovery.Parameter
                            {
                                Name = "cloudDeploymentType",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("hostname", new Google.Apis.Discovery.Parameter
                            {
                                Name = "hostname",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("monitoringPointType", new Google.Apis.Discovery.Parameter
                            {
                                Name = "monitoringPointType",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("ntpServerAddress", new Google.Apis.Discovery.Parameter
                            {
                                Name = "ntpServerAddress",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("ntpServerSecondaryAddress", new Google.Apis.Discovery.Parameter
                            {
                                Name = "ntpServerSecondaryAddress",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("privateConnectivityEnabled", new Google.Apis.Discovery.Parameter
                            {
                                Name = "privateConnectivityEnabled",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("staticIpAddress.dnsServerAddress", new Google.Apis.Discovery.Parameter
                            {
                                Name = "staticIpAddress.dnsServerAddress",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("staticIpAddress.dnsServerSecondaryAddress", new Google.Apis.Discovery.Parameter
                            {
                                Name = "staticIpAddress.dnsServerSecondaryAddress",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("staticIpAddress.domain", new Google.Apis.Discovery.Parameter
                            {
                                Name = "staticIpAddress.domain",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("staticIpAddress.gatewayAddress", new Google.Apis.Discovery.Parameter
                            {
                                Name = "staticIpAddress.gatewayAddress",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("staticIpAddress.ipAddress", new Google.Apis.Discovery.Parameter
                            {
                                Name = "staticIpAddress.ipAddress",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("staticIpAddress.netmask", new Google.Apis.Discovery.Parameter
                            {
                                Name = "staticIpAddress.netmask",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("timeZone.id", new Google.Apis.Discovery.Parameter
                            {
                                Name = "timeZone.id",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("timeZone.version", new Google.Apis.Discovery.Parameter
                            {
                                Name = "timeZone.version",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("useDhcp", new Google.Apis.Discovery.Parameter
                            {
                                Name = "useDhcp",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>
                    /// Downloads an install script for recreating a specific MonitoringPoint with the same GUID. The
                    /// returned file depends on how the MonitoringPoint is deployed: * Docker or Podman container: a
                    /// tar.gz file with Docker Compose files. * Helm: a tar.gz file with Helm chart values files. *
                    /// Compute Engine VM: a zip file with a Terraform package. * Azure VM: a zip file with an Azure
                    /// Bicep package (default) or a Terraform package. * AWS EC2 instance: a zip file with an AWS
                    /// CloudFormation package (default) or a Terraform package. A MonitoringPoint whose
                    /// `deployment_type` is `DOCKER`, `PODMAN`, or `HELM` gets a container or Helm package, even if it
                    /// runs in a cloud. Otherwise, `host.cloud_provider` (`GCP`, `Azure`, or `AWS`) determines whether
                    /// it is a Compute Engine VM, Azure VM, or AWS EC2 instance. Other MonitoringPoints can't be
                    /// recreated. Only MonitoringPoints whose `connection_status` isn't `ONLINE` can be recreated;
                    /// otherwise, the request fails with `FAILED_PRECONDITION`. Before you deploy the recreated
                    /// package, delete or stop the original container or Helm release, or delete the original VM, so
                    /// that only one deployment connects with the GUID. The package of a Compute Engine VM, Azure VM,
                    /// or AWS EC2 instance names its cloud resources after the hostname, which can't change.
                    /// </summary>
                    /// <param name="name">
                    /// Required. Resource name of the MonitoringPoint. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/monitoringPoints/{monitoring_point}
                    /// </param>
                    public virtual DownloadRecreateInstallScriptRequest DownloadRecreateInstallScript(string name)
                    {
                        return new DownloadRecreateInstallScriptRequest(this.service, name);
                    }

                    /// <summary>
                    /// Downloads an install script for recreating a specific MonitoringPoint with the same GUID. The
                    /// returned file depends on how the MonitoringPoint is deployed: * Docker or Podman container: a
                    /// tar.gz file with Docker Compose files. * Helm: a tar.gz file with Helm chart values files. *
                    /// Compute Engine VM: a zip file with a Terraform package. * Azure VM: a zip file with an Azure
                    /// Bicep package (default) or a Terraform package. * AWS EC2 instance: a zip file with an AWS
                    /// CloudFormation package (default) or a Terraform package. A MonitoringPoint whose
                    /// `deployment_type` is `DOCKER`, `PODMAN`, or `HELM` gets a container or Helm package, even if it
                    /// runs in a cloud. Otherwise, `host.cloud_provider` (`GCP`, `Azure`, or `AWS`) determines whether
                    /// it is a Compute Engine VM, Azure VM, or AWS EC2 instance. Other MonitoringPoints can't be
                    /// recreated. Only MonitoringPoints whose `connection_status` isn't `ONLINE` can be recreated;
                    /// otherwise, the request fails with `FAILED_PRECONDITION`. Before you deploy the recreated
                    /// package, delete or stop the original container or Helm release, or delete the original VM, so
                    /// that only one deployment connects with the GUID. The package of a Compute Engine VM, Azure VM,
                    /// or AWS EC2 instance names its cloud resources after the hostname, which can't change.
                    /// </summary>
                    public class DownloadRecreateInstallScriptRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.HttpBody>
                    {
                        /// <summary>Constructs a new DownloadRecreateInstallScript request.</summary>
                        public DownloadRecreateInstallScriptRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Resource name of the MonitoringPoint. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/monitoringPoints/{monitoring_point}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. Specifies the deployment type for recreating a Compute Engine VM, Azure VM, or AWS
                        /// EC2 instance. Supported values: `TERRAFORM` for Compute Engine VMs; `BICEP` or `TERRAFORM`
                        /// for Azure VMs; and `CLOUD_FORMATION` or `TERRAFORM` for AWS EC2 instances. If unspecified,
                        /// defaults to `TERRAFORM`, `BICEP`, and `CLOUD_FORMATION`, respectively. Must be unspecified
                        /// for container and Helm MonitoringPoints.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("cloudDeploymentType", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<CloudDeploymentTypeEnum> CloudDeploymentType { get; set; }

                        /// <summary>
                        /// Optional. Specifies the deployment type for recreating a Compute Engine VM, Azure VM, or AWS
                        /// EC2 instance. Supported values: `TERRAFORM` for Compute Engine VMs; `BICEP` or `TERRAFORM`
                        /// for Azure VMs; and `CLOUD_FORMATION` or `TERRAFORM` for AWS EC2 instances. If unspecified,
                        /// defaults to `TERRAFORM`, `BICEP`, and `CLOUD_FORMATION`, respectively. Must be unspecified
                        /// for container and Helm MonitoringPoints.
                        /// </summary>
                        public enum CloudDeploymentTypeEnum
                        {
                            /// <summary>
                            /// Default value. If unspecified, defaults to `TERRAFORM` for Compute Engine VMs, `BICEP`
                            /// for Azure VMs, and `CLOUD_FORMATION` for AWS EC2 instances.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("CLOUD_DEPLOYMENT_TYPE_UNSPECIFIED")]
                            CLOUDDEPLOYMENTTYPEUNSPECIFIED = 0,

                            /// <summary>
                            /// Deploys using Terraform. Supported only for Compute Engine VMs, Azure VMs, and AWS EC2
                            /// instances.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("TERRAFORM")]
                            TERRAFORM = 1,

                            /// <summary>
                            /// Deploys using AWS CloudFormation. Supported only for AWS EC2 instances.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("CLOUD_FORMATION")]
                            CLOUDFORMATION = 2,

                            /// <summary>Deploys using Azure Bicep. Supported only for Azure VMs.</summary>
                            [Google.Apis.Util.StringValueAttribute("BICEP")]
                            BICEP = 3,
                        }

                        /// <summary>
                        /// Optional. The hostname for the recreated MonitoringPoint, for example `test-vm`. * Container
                        /// or Helm MonitoringPoint: it keeps the existing hostname unless you set a new one. A new
                        /// hostname must contain only ASCII letters, digits, and hyphens, and start with a letter or
                        /// digit. It's required if the existing hostname can't be used in the package. * Compute Engine
                        /// VM, Azure VM, or AWS EC2 instance: it always keeps the existing hostname, like its GUID. A
                        /// different hostname fails with `INVALID_ARGUMENT`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("hostname", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Hostname { get; set; }

                        /// <summary>
                        /// Optional. Whether the MonitoringPoint connects to the provider through private connectivity,
                        /// such as Private Service Connect. If `true`, the package for a Compute Engine VM, Azure VM,
                        /// or AWS EC2 instance uses the private endpoints of the provider; otherwise, it uses the
                        /// public endpoints. It isn't taken from the existing MonitoringPoint, so set it again if that
                        /// MonitoringPoint uses private connectivity. Ignored for container and Helm MonitoringPoints,
                        /// whose packages have files for both the public and the private endpoints.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("privateConnectivityEnabled", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> PrivateConnectivityEnabled { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "downloadRecreateInstallScript";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+name}:downloadRecreateInstallScript";

                        /// <summary>Initializes DownloadRecreateInstallScript parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+/monitoringPoints/[^/]+$",
                            });
                            RequestParameters.Add("cloudDeploymentType", new Google.Apis.Discovery.Parameter
                            {
                                Name = "cloudDeploymentType",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("hostname", new Google.Apis.Discovery.Parameter
                            {
                                Name = "hostname",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("privateConnectivityEnabled", new Google.Apis.Discovery.Parameter
                            {
                                Name = "privateConnectivityEnabled",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>
                    /// Downloads the server connect configuration for a given network monitoring provider.
                    /// </summary>
                    /// <param name="parent">
                    /// Required. Parent value for DownloadServerConnectConfigRequest. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </param>
                    public virtual DownloadServerConnectConfigRequest DownloadServerConnectConfig(string parent)
                    {
                        return new DownloadServerConnectConfigRequest(this.service, parent);
                    }

                    /// <summary>
                    /// Downloads the server connect configuration for a given network monitoring provider.
                    /// </summary>
                    public class DownloadServerConnectConfigRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.HttpBody>
                    {
                        /// <summary>Constructs a new DownloadServerConnectConfig request.</summary>
                        public DownloadServerConnectConfigRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Parent value for DownloadServerConnectConfigRequest. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "downloadServerConnectConfig";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/monitoringPoints:downloadServerConnectConfig";

                        /// <summary>Initializes DownloadServerConnectConfig parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Gets the MonitoringPoint resource.</summary>
                    /// <param name="name">
                    /// Required. Name of the resource. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/monitoringPoints/{monitoring_point}
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets the MonitoringPoint resource.</summary>
                    public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.MonitoringPoint>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Name of the resource. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/monitoringPoints/{monitoring_point}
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+/monitoringPoints/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists MonitoringPoints for a given network monitoring provider.</summary>
                    /// <param name="parent">
                    /// Required. Parent value for ListMonitoringPointsRequest. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists MonitoringPoints for a given network monitoring provider.</summary>
                    public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListMonitoringPointsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Parent value for ListMonitoringPointsRequest. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. The maximum number of monitoring points to return. The service may return fewer
                        /// than this value. If unspecified, at most 20 monitoring points will be returned. The maximum
                        /// value is 1000; values above 1000 will be coerced to 1000.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. A page token, received from a previous `ListMonitoringPoints` call. Provide this
                        /// to retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListMonitoringPoints` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/monitoringPoints";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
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

                /// <summary>Gets the NetworkPaths resource.</summary>
                public virtual NetworkPathsResource NetworkPaths { get; }

                /// <summary>The "networkPaths" collection of methods.</summary>
                public class NetworkPathsResource
                {
                    private const string Resource = "networkPaths";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public NetworkPathsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Gets the NetworkPath resource.</summary>
                    /// <param name="name">
                    /// Required. Name of the resource. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/networkPaths/{network_path}
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets the NetworkPath resource.</summary>
                    public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.NetworkPath>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Name of the resource. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/networkPaths/{network_path}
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+/networkPaths/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists NetworkPaths for a given network monitoring provider.</summary>
                    /// <param name="parent">
                    /// Required. Parent value for ListNetworkPathsRequest. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists NetworkPaths for a given network monitoring provider.</summary>
                    public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListNetworkPathsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Parent value for ListNetworkPathsRequest. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. The maximum number of network paths to return. The service may return fewer than
                        /// this value. If unspecified, at most 20 network pathswill be returned. The maximum value is
                        /// 1000; values above 1000 will be coerced to 1000.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. A page token, received from a previous `ListNetworkPaths` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListNetworkPaths` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/networkPaths";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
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

                /// <summary>Gets the WebPaths resource.</summary>
                public virtual WebPathsResource WebPaths { get; }

                /// <summary>The "webPaths" collection of methods.</summary>
                public class WebPathsResource
                {
                    private const string Resource = "webPaths";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public WebPathsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Gets the WebPath resource.</summary>
                    /// <param name="name">
                    /// Required. Name of the resource.. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/webPaths/{web_path}
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets the WebPath resource.</summary>
                    public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.WebPath>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Name of the resource.. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/webPaths/{web_path}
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+/webPaths/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists WebPaths for a given network monitoring provider.</summary>
                    /// <param name="parent">
                    /// Required. Parent value for ListWebPathsRequest. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists WebPaths for a given network monitoring provider.</summary>
                    public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListWebPathsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. Parent value for ListWebPathsRequest. Format:
                        /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. The maximum number of web paths to return. The service may return fewer than this
                        /// value. If unspecified, at most 20 web paths will be returned. The maximum value is 1000;
                        /// values above 1000 will be coerced to 1000.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. A page token, received from a previous `ListWebPaths` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListWebPaths` must match the call that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1/{+parent}/webPaths";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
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

                /// <summary>Creates a NetworkMonitoringProvider resource.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. Parent value for CreateNetworkMonitoringProviderRequest. Format:
                /// projects/{project}/locations/{location}
                /// </param>
                public virtual CreateRequest Create(Google.Apis.NetworkManagement.v1.Data.NetworkMonitoringProvider body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a NetworkMonitoringProvider resource.</summary>
                public class CreateRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.NetworkMonitoringProvider body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Parent value for CreateNetworkMonitoringProviderRequest. Format:
                    /// projects/{project}/locations/{location}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Required. The ID to use for the NetworkMonitoringProvider resource, which will become the final
                    /// component of the NetworkMonitoringProvider resource's name.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("networkMonitoringProviderId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string NetworkMonitoringProviderId { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.NetworkManagement.v1.Data.NetworkMonitoringProvider Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/networkMonitoringProviders";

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
                        RequestParameters.Add("networkMonitoringProviderId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "networkMonitoringProviderId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a NetworkMonitoringProvider resource and all of its child resources.</summary>
                /// <param name="name">
                /// Required. Name of the resource. Format:
                /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a NetworkMonitoringProvider resource and all of its child resources.</summary>
                public class DeleteRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Name of the resource. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, any nested MonitoringPoints, NetworkPaths and WebPaths resources from
                    /// this NetworkMonitoringProvider will also be deleted. Otherwise, the request will only work if
                    /// there are no nested resources.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
                        });
                        RequestParameters.Add("force", new Google.Apis.Discovery.Parameter
                        {
                            Name = "force",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Generates Monitoring Point configuration of a NetworkMonitoringProvider resource.</summary>
                /// <param name="name">
                /// Required. Name of the resource. Format:
                /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                /// </param>
                public virtual GenerateMonitoringPointConfigRequest GenerateMonitoringPointConfig(string name)
                {
                    return new GenerateMonitoringPointConfigRequest(this.service, name);
                }

                /// <summary>Generates Monitoring Point configuration of a NetworkMonitoringProvider resource.</summary>
                public class GenerateMonitoringPointConfigRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.GenerateMonitoringPointConfigResponse>
                {
                    /// <summary>Constructs a new GenerateMonitoringPointConfig request.</summary>
                    public GenerateMonitoringPointConfigRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Name of the resource. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. For Google Cloud MPs, this field indicates whether the Monitoring Point is deployed in
                    /// a Private Service Connect deployment. Not used for non-Google Cloud MPs.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("privateConnectivityEnabled", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> PrivateConnectivityEnabled { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "generateMonitoringPointConfig";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}:generateMonitoringPointConfig";

                    /// <summary>Initializes GenerateMonitoringPointConfig parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
                        });
                        RequestParameters.Add("privateConnectivityEnabled", new Google.Apis.Discovery.Parameter
                        {
                            Name = "privateConnectivityEnabled",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// Generates a provider access token for a given Google access token. Provider access token is a
                /// short-lived token that is used to access resources in the provider's platform.
                /// </summary>
                /// <param name="name">
                /// Required. Name of the resource. Format:
                /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                /// </param>
                public virtual GenerateProviderAccessTokenRequest GenerateProviderAccessToken(string name)
                {
                    return new GenerateProviderAccessTokenRequest(this.service, name);
                }

                /// <summary>
                /// Generates a provider access token for a given Google access token. Provider access token is a
                /// short-lived token that is used to access resources in the provider's platform.
                /// </summary>
                public class GenerateProviderAccessTokenRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.GenerateProviderAccessTokenResponse>
                {
                    /// <summary>Constructs a new GenerateProviderAccessToken request.</summary>
                    public GenerateProviderAccessTokenRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Name of the resource. Format:
                    /// projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Required. Google access token.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("gcpAccessToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string GcpAccessToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "generateProviderAccessToken";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+name}:generateProviderAccessToken";

                    /// <summary>Initializes GenerateProviderAccessToken parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
                        });
                        RequestParameters.Add("gcpAccessToken", new Google.Apis.Discovery.Parameter
                        {
                            Name = "gcpAccessToken",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets the NetworkMonitoringProvider resource.</summary>
                /// <param name="name">
                /// Required. Name of the resource. Format:
                /// `projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}`
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets the NetworkMonitoringProvider resource.</summary>
                public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.NetworkMonitoringProvider>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Name of the resource. Format:
                    /// `projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}`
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/networkMonitoringProviders/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists NetworkMonitoringProviders for a given project and location.</summary>
                /// <param name="parent">
                /// Required. Parent value for ListNetworkMonitoringProvidersRequest. Format:
                /// `projects/{project}/locations/{location}`
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists NetworkMonitoringProviders for a given project and location.</summary>
                public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListNetworkMonitoringProvidersResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Parent value for ListNetworkMonitoringProvidersRequest. Format:
                    /// `projects/{project}/locations/{location}`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. The maximum number of monitoring points to return. The service may return fewer than
                    /// this value. If unspecified, at most 20 monitoring points will be returned. The maximum value is
                    /// 1000; values above 1000 will be coerced to 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. A page token, received from a previous `ListMonitoringPoints` call. Provide this to
                    /// retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `ListMonitoringPoints` must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/networkMonitoringProviders";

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

            /// <summary>Gets the VpcFlowLogsConfigs resource.</summary>
            public virtual VpcFlowLogsConfigsResource VpcFlowLogsConfigs { get; }

            /// <summary>The "vpcFlowLogsConfigs" collection of methods.</summary>
            public class VpcFlowLogsConfigsResource
            {
                private const string Resource = "vpcFlowLogsConfigs";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public VpcFlowLogsConfigsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>
                /// Creates a new `VpcFlowLogsConfig`. If a configuration with the exact same settings already exists
                /// (even if the ID is different), the creation fails. Notes: 1. Creating a configuration with
                /// `state=DISABLED` will fail 2. The following fields are not considered as settings for the purpose of
                /// the check mentioned above, therefore - creating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The parent resource of the VpcFlowLogsConfig to create, in one of the following formats: -
                /// For project-level resources: `projects/{project_id}/locations/global` - For organization-level
                /// resources: `organizations/{organization_id}/locations/global`
                /// </param>
                public virtual CreateRequest Create(Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>
                /// Creates a new `VpcFlowLogsConfig`. If a configuration with the exact same settings already exists
                /// (even if the ID is different), the creation fails. Notes: 1. Creating a configuration with
                /// `state=DISABLED` will fail 2. The following fields are not considered as settings for the purpose of
                /// the check mentioned above, therefore - creating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                public class CreateRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource of the VpcFlowLogsConfig to create, in one of the following
                    /// formats: - For project-level resources: `projects/{project_id}/locations/global` - For
                    /// organization-level resources: `organizations/{organization_id}/locations/global`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. ID of the `VpcFlowLogsConfig`.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("vpcFlowLogsConfigId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string VpcFlowLogsConfigId { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/vpcFlowLogsConfigs";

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
                        RequestParameters.Add("vpcFlowLogsConfigId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "vpcFlowLogsConfigId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a specific `VpcFlowLogsConfig`.</summary>
                /// <param name="name">
                /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For a
                /// project-level resource:
                /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For an
                /// organization-level resource:
                /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a specific `VpcFlowLogsConfig`.</summary>
                public class DeleteRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For a
                    /// project-level resource:
                    /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For an
                    /// organization-level resource:
                    /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                    /// </summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/vpcFlowLogsConfigs/[^/]+$",
                        });
                    }
                }

                /// <summary>Gets the details of a specific `VpcFlowLogsConfig`.</summary>
                /// <param name="name">
                /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For
                /// project-level resources:
                /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                /// organization-level resources:
                /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets the details of a specific `VpcFlowLogsConfig`.</summary>
                public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The resource name of the VpcFlowLogsConfig, in one of the following formats: - For
                    /// project-level resources:
                    /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                    /// organization-level resources:
                    /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/vpcFlowLogsConfigs/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists all `VpcFlowLogsConfigs` in a given project.</summary>
                /// <param name="parent">
                /// Required. The parent resource of the VpcFlowLogsConfig, in one of the following formats: - For
                /// project-level resources: `projects/{project_id}/locations/global` - For organization-level
                /// resources: `organizations/{organization_id}/locations/global`
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists all `VpcFlowLogsConfigs` in a given project.</summary>
                public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListVpcFlowLogsConfigsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource of the VpcFlowLogsConfig, in one of the following formats: - For
                    /// project-level resources: `projects/{project_id}/locations/global` - For organization-level
                    /// resources: `organizations/{organization_id}/locations/global`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Lists the `VpcFlowLogsConfigs` that match the filter expression. A filter expression
                    /// must use the supported [CEL logic operators]
                    /// (https://cloud.google.com/vpc/docs/about-flow-logs-records#supported_cel_logic_operators).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Field to use to sort the list.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>Optional. Number of `VpcFlowLogsConfigs` to return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. Page token from an earlier query, as returned in `next_page_token`.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/vpcFlowLogsConfigs";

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

                /// <summary>
                /// Updates an existing `VpcFlowLogsConfig`. If a configuration with the exact same settings already
                /// exists (even if the ID is different), the creation fails. Notes: 1. Updating a configuration with
                /// `state=DISABLED` will fail. 2. The following fields are not considered as settings for the purpose
                /// of the check mentioned above, therefore - updating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Identifier. Unique name of the configuration. The name can have one of the following forms: - For
                /// project-level configurations:
                /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                /// organization-level configurations:
                /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>
                /// Updates an existing `VpcFlowLogsConfig`. If a configuration with the exact same settings already
                /// exists (even if the ID is different), the creation fails. Notes: 1. Updating a configuration with
                /// `state=DISABLED` will fail. 2. The following fields are not considered as settings for the purpose
                /// of the check mentioned above, therefore - updating another configuration with the same fields but
                /// different values for the following fields will fail as well: * name * create_time * update_time *
                /// labels * description
                /// </summary>
                public class PatchRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Identifier. Unique name of the configuration. The name can have one of the following forms: -
                    /// For project-level configurations:
                    /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
                    /// organization-level configurations:
                    /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Required. Mask of fields to update. At least one path must be supplied in this field. For
                    /// example, to change the state of the configuration to ENABLED, specify `update_mask` = `"state"`,
                    /// and the `vpc_flow_logs_config` would be: `vpc_flow_logs_config = { name =
                    /// "projects/my-project/locations/global/vpcFlowLogsConfigs/my-config" state = "ENABLED" }`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.NetworkManagement.v1.Data.VpcFlowLogsConfig Body { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/vpcFlowLogsConfigs/[^/]+$",
                        });
                        RequestParameters.Add("updateMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "updateMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// QueryOrgVpcFlowLogsConfigs returns a list of all organization-level VPC Flow Logs configurations
                /// applicable to the specified project.
                /// </summary>
                /// <param name="parent">
                /// Required. The parent resource of the VpcFlowLogsConfig, specified in the following format:
                /// `projects/{project_id}/locations/global`
                /// </param>
                public virtual QueryOrgVpcFlowLogsConfigsRequest QueryOrgVpcFlowLogsConfigs(string parent)
                {
                    return new QueryOrgVpcFlowLogsConfigsRequest(this.service, parent);
                }

                /// <summary>
                /// QueryOrgVpcFlowLogsConfigs returns a list of all organization-level VPC Flow Logs configurations
                /// applicable to the specified project.
                /// </summary>
                public class QueryOrgVpcFlowLogsConfigsRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.QueryOrgVpcFlowLogsConfigsResponse>
                {
                    /// <summary>Constructs a new QueryOrgVpcFlowLogsConfigs request.</summary>
                    public QueryOrgVpcFlowLogsConfigsRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource of the VpcFlowLogsConfig, specified in the following format:
                    /// `projects/{project_id}/locations/global`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Lists the `VpcFlowLogsConfigs` that match the filter expression. A filter expression
                    /// must use the supported [CEL logic operators]
                    /// (https://cloud.google.com/vpc/docs/about-flow-logs-records#supported_cel_logic_operators).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Number of `VpcFlowLogsConfigs` to return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. Page token from an earlier query, as returned in `next_page_token`.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryOrgVpcFlowLogsConfigs";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/vpcFlowLogsConfigs:queryOrgVpcFlowLogsConfigs";

                    /// <summary>Initializes QueryOrgVpcFlowLogsConfigs parameter list.</summary>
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
                /// ShowEffectiveFlowLogsConfigs returns a list of all VPC Flow Logs configurations applicable to a
                /// specified resource.
                /// </summary>
                /// <param name="parent">
                /// Required. The parent resource of the VpcFlowLogsConfig, specified in the following format:
                /// `projects/{project_id}/locations/global`
                /// </param>
                public virtual ShowEffectiveFlowLogsConfigsRequest ShowEffectiveFlowLogsConfigs(string parent)
                {
                    return new ShowEffectiveFlowLogsConfigsRequest(this.service, parent);
                }

                /// <summary>
                /// ShowEffectiveFlowLogsConfigs returns a list of all VPC Flow Logs configurations applicable to a
                /// specified resource.
                /// </summary>
                public class ShowEffectiveFlowLogsConfigsRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ShowEffectiveFlowLogsConfigsResponse>
                {
                    /// <summary>Constructs a new ShowEffectiveFlowLogsConfigs request.</summary>
                    public ShowEffectiveFlowLogsConfigsRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource of the VpcFlowLogsConfig, specified in the following format:
                    /// `projects/{project_id}/locations/global`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Lists the `EffectiveVpcFlowLogsConfigs` that match the filter expression. A filter
                    /// expression must use the supported [CEL logic operators]
                    /// (https://cloud.google.com/vpc/docs/about-flow-logs-records#supported_cel_logic_operators).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Number of `EffectiveVpcFlowLogsConfigs` to return. Default is 30.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. Page token from an earlier query, as returned in `next_page_token`.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// Required. The resource to get the effective VPC Flow Logs configuration for. The resource must
                    /// belong to the same project as the parent. The resource must be a network, subnetwork,
                    /// interconnect attachment, VPN tunnel, or a project.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Resource { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "showEffectiveFlowLogsConfigs";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/vpcFlowLogsConfigs:showEffectiveFlowLogsConfigs";

                    /// <summary>Initializes ShowEffectiveFlowLogsConfigs parameter list.</summary>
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
                        RequestParameters.Add("resource", new Google.Apis.Discovery.Parameter
                        {
                            Name = "resource",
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
            public class GetRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.Location>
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
            public class ListRequest : NetworkManagementBaseServiceRequest<Google.Apis.NetworkManagement.v1.Data.ListLocationsResponse>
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
namespace Google.Apis.NetworkManagement.v1.Data
{
    /// <summary>Details of the final state "abort" and associated resource.</summary>
    public class AbortInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Causes that the analysis is aborted.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cause")]
        public virtual string Cause { get; set; }

        /// <summary>IP address that caused the abort.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// List of project IDs the user specified in the request but lacks access to. In this case, analysis is aborted
        /// with the PERMISSION_DENIED cause.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectsMissingPermission")]
        public virtual System.Collections.Generic.IList<string> ProjectsMissingPermission { get; set; }

        /// <summary>
        /// URI of the resource that caused the abort. Format: * `projects/{project}/global/networks/{network}` (VPC
        /// network) * `projects/{project}/zones/{zone}/instances/{instance}` (VM instance)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceUri")]
        public virtual string ResourceUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Wrapper for the App Engine service version attributes.</summary>
    public class AppEngineVersionEndpoint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// An [App Engine](https://cloud.google.com/appengine) [service
        /// version](https://cloud.google.com/appengine/docs/admin-api/reference/rest/v1/apps.services.versions) name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with an App Engine version.</summary>
    public class AppEngineVersionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of an App Engine version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>App Engine execution environment for a version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("environment")]
        public virtual string Environment { get; set; }

        /// <summary>Runtime of the App Engine version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("runtime")]
        public virtual string Runtime { get; set; }

        /// <summary>URI of the App Engine version. Format: `apps/{app}/services/{service}/versions/{version}`</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Specifies the audit configuration for a service. The configuration determines which permission types are logged,
    /// and what identities, if any, are exempted from logging. An AuditConfig must have one or more AuditLogConfigs. If
    /// there are AuditConfigs for both `allServices` and a specific service, the union of the two AuditConfigs is used
    /// for that service: the log_types specified in each AuditConfig are enabled, and the exempted_members in each
    /// AuditLogConfig are exempted. Example Policy with multiple AuditConfigs: { "audit_configs": [ { "service":
    /// "allServices", "audit_log_configs": [ { "log_type": "DATA_READ", "exempted_members": [ "user:jose@example.com" ]
    /// }, { "log_type": "DATA_WRITE" }, { "log_type": "ADMIN_READ" } ] }, { "service": "sampleservice.googleapis.com",
    /// "audit_log_configs": [ { "log_type": "DATA_READ" }, { "log_type": "DATA_WRITE", "exempted_members": [
    /// "user:aliya@example.com" ] } ] } ] } For sampleservice, this policy enables DATA_READ, DATA_WRITE and ADMIN_READ
    /// logging. It also exempts `jose@example.com` from DATA_READ logging, and `aliya@example.com` from DATA_WRITE
    /// logging.
    /// </summary>
    public class AuditConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The configuration for logging of each type of permission.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("auditLogConfigs")]
        public virtual System.Collections.Generic.IList<AuditLogConfig> AuditLogConfigs { get; set; }

        /// <summary>
        /// Specifies a service that will be enabled for audit logging. For example, `storage.googleapis.com`,
        /// `cloudsql.googleapis.com`. `allServices` is a special value that covers all services.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("service")]
        public virtual string Service { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Provides the configuration for logging a type of permissions. Example: { "audit_log_configs": [ { "log_type":
    /// "DATA_READ", "exempted_members": [ "user:jose@example.com" ] }, { "log_type": "DATA_WRITE" } ] } This enables
    /// 'DATA_READ' and 'DATA_WRITE' logging, while exempting jose@example.com from DATA_READ logging.
    /// </summary>
    public class AuditLogConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Specifies the identities that do not cause logging for this type of permission. Follows the same format of
        /// Binding.members.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exemptedMembers")]
        public virtual System.Collections.Generic.IList<string> ExemptedMembers { get; set; }

        /// <summary>The log type that this config enables.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("logType")]
        public virtual string LogType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Associates `members`, or principals, with a `role`.</summary>
    public class Binding : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The condition that is associated with this binding. If the condition evaluates to `true`, then this binding
        /// applies to the current request. If the condition evaluates to `false`, then this binding does not apply to
        /// the current request. However, a different role binding might grant the same role to one or more of the
        /// principals in this binding. To learn which resources support conditions in their IAM policies, see the [IAM
        /// documentation](https://cloud.google.com/iam/help/conditions/resource-policies).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("condition")]
        public virtual Expr Condition { get; set; }

        /// <summary>
        /// Specifies the principals requesting access for a Google Cloud resource. `members` can have the following
        /// values: * `allUsers`: A special identifier that represents anyone who is on the internet; with or without a
        /// Google account. * `allAuthenticatedUsers`: A special identifier that represents anyone who is authenticated
        /// with a Google account or a service account. Does not include identities that come from external identity
        /// providers (IdPs) through identity federation. * `user:{emailid}`: An email address that represents a
        /// specific Google account. For example, `alice@example.com` . * `serviceAccount:{emailid}`: An email address
        /// that represents a Google service account. For example, `my-other-app@appspot.gserviceaccount.com`. *
        /// `serviceAccount:{projectid}.svc.id.goog[{namespace}/{kubernetes-sa}]`: An identifier for a [Kubernetes
        /// service account](https://cloud.google.com/kubernetes-engine/docs/how-to/kubernetes-service-accounts). For
        /// example, `my-project.svc.id.goog[my-namespace/my-kubernetes-sa]`. * `group:{emailid}`: An email address that
        /// represents a Google group. For example, `admins@example.com`. * `domain:{domain}`: The G Suite domain
        /// (primary) that represents all the users of that domain. For example, `google.com` or `example.com`. *
        /// `principal://iam.googleapis.com/locations/global/workforcePools/{pool_id}/subject/{subject_attribute_value}`:
        /// A single identity in a workforce identity pool. *
        /// `principalSet://iam.googleapis.com/locations/global/workforcePools/{pool_id}/group/{group_id}`: All
        /// workforce identities in a group. *
        /// `principalSet://iam.googleapis.com/locations/global/workforcePools/{pool_id}/attribute.{attribute_name}/{attribute_value}`:
        /// All workforce identities with a specific attribute value. *
        /// `principalSet://iam.googleapis.com/locations/global/workforcePools/{pool_id}/*`: All identities in a
        /// workforce identity pool. *
        /// `principal://iam.googleapis.com/projects/{project_number}/locations/global/workloadIdentityPools/{pool_id}/subject/{subject_attribute_value}`:
        /// A single identity in a workload identity pool. *
        /// `principalSet://iam.googleapis.com/projects/{project_number}/locations/global/workloadIdentityPools/{pool_id}/group/{group_id}`:
        /// A workload identity pool group. *
        /// `principalSet://iam.googleapis.com/projects/{project_number}/locations/global/workloadIdentityPools/{pool_id}/attribute.{attribute_name}/{attribute_value}`:
        /// All identities in a workload identity pool with a certain attribute. *
        /// `principalSet://iam.googleapis.com/projects/{project_number}/locations/global/workloadIdentityPools/{pool_id}/*`:
        /// All identities in a workload identity pool. * `deleted:user:{emailid}?uid={uniqueid}`: An email address
        /// (plus unique identifier) representing a user that has been recently deleted. For example,
        /// `alice@example.com?uid=123456789012345678901`. If the user is recovered, this value reverts to
        /// `user:{emailid}` and the recovered user retains the role in the binding. *
        /// `deleted:serviceAccount:{emailid}?uid={uniqueid}`: An email address (plus unique identifier) representing a
        /// service account that has been recently deleted. For example,
        /// `my-other-app@appspot.gserviceaccount.com?uid=123456789012345678901`. If the service account is undeleted,
        /// this value reverts to `serviceAccount:{emailid}` and the undeleted service account retains the role in the
        /// binding. * `deleted:group:{emailid}?uid={uniqueid}`: An email address (plus unique identifier) representing
        /// a Google group that has been recently deleted. For example, `admins@example.com?uid=123456789012345678901`.
        /// If the group is recovered, this value reverts to `group:{emailid}` and the recovered group retains the role
        /// in the binding. *
        /// `deleted:principal://iam.googleapis.com/locations/global/workforcePools/{pool_id}/subject/{subject_attribute_value}`:
        /// Deleted single identity in a workforce identity pool. For example,
        /// `deleted:principal://iam.googleapis.com/locations/global/workforcePools/my-pool-id/subject/my-subject-attribute-value`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("members")]
        public virtual System.Collections.Generic.IList<string> Members { get; set; }

        /// <summary>
        /// Role that is assigned to the list of `members`, or principals. For example, `roles/viewer`, `roles/editor`,
        /// or `roles/owner`. For an overview of the IAM roles and permissions, see the [IAM
        /// documentation](https://cloud.google.com/iam/docs/roles-overview). For a list of the available pre-defined
        /// roles, see [here](https://cloud.google.com/iam/docs/understanding-roles).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("role")]
        public virtual string Role { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The request message for Operations.CancelOperation.</summary>
    public class CancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Wrapper for Cloud Function attributes.</summary>
    public class CloudFunctionEndpoint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A [Cloud Function](https://cloud.google.com/functions) name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Cloud Function.</summary>
    public class CloudFunctionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Cloud Function.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Location in which the Cloud Function is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>
        /// URI of the Cloud Function. Format: `projects/{project}/locations/{location}/functions/{function}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>Latest successfully deployed version id of the Cloud Function.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("versionId")]
        public virtual System.Nullable<long> VersionId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Cloud Run job.</summary>
    public class CloudRunJobInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Cloud Run job.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Location in which this job is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>URI of the Cloud Run job. Format: `projects/{project}/locations/{location}/jobs/{job}`</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Wrapper for Cloud Run revision attributes.</summary>
    public class CloudRunRevisionEndpoint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The URI of the Cloud Run service that the revision belongs to. The format is:
        /// projects/{project}/locations/{location}/services/{service}. Mutually exclusive with worker_pool_uri.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceUri")]
        public virtual string ServiceUri { get; set; }

        /// <summary>
        /// A [Cloud Run](https://cloud.google.com/run)
        /// [revision](https://cloud.google.com/run/docs/reference/rest/v1/namespaces.revisions/get) URI. The format is:
        /// projects/{project}/locations/{location}/revisions/{revision}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>
        /// Output only. The URI of the worker pool that the revision belongs to. The format is:
        /// projects/{project}/locations/{location}/workerPools/{workerPool}. Mutually exclusive with service_uri.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workerPoolUri")]
        public virtual string WorkerPoolUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Cloud Run revision.</summary>
    public class CloudRunRevisionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Cloud Run revision.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// IP address of a Cloud Run revision. If the Cloud Run revision is in dual-stack subnetwork, this is the IP
        /// address relevant to the trace. Populated for `ARRIVE_AT_CLOUD_RUN_REVISION` steps.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>Location in which this revision is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>
        /// URI of Cloud Run service this revision belongs to. Format:
        /// `projects/{project}/locations/{location}/services/{service}` Mutually exclusive with `worker_pool_uri`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceUri")]
        public virtual string ServiceUri { get; set; }

        /// <summary>
        /// URI of the Cloud Run revision. Format: `projects/{project}/locations/{location}/revisions/{revision}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>
        /// URI of Cloud Run worker pool this revision belongs to. Format:
        /// `projects/{project}/locations/{location}/workerPools/{worker_pool}` Mutually exclusive with `service_uri`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workerPoolUri")]
        public virtual string WorkerPoolUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Cloud SQL instance.</summary>
    public class CloudSQLInstanceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Cloud SQL instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>External IP address of a Cloud SQL instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalIp")]
        public virtual string ExternalIp { get; set; }

        /// <summary>Internal IP address of a Cloud SQL instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalIp")]
        public virtual string InternalIp { get; set; }

        /// <summary>
        /// URI of a Cloud SQL instance network or empty string if the instance does not have one. In format
        /// "projects/{project}/global/networks/{network}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Region in which the Cloud SQL instance is running.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>URI of a Cloud SQL instance in format "projects/{project}/instances/{instance}"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A Connectivity Test for a network reachability analysis.</summary>
    public class ConnectivityTest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the analysis should skip firewall checking. Default value is false.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bypassFirewallChecks")]
        public virtual System.Nullable<bool> BypassFirewallChecks { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the test was created.</summary>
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

        /// <summary>The user-supplied description of the Connectivity Test. Maximum of 512 characters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>
        /// Required. Destination specification of the Connectivity Test. You can use a combination of destination IP
        /// address, URI of a supported endpoint, project ID, or VPC network to identify the destination location.
        /// Reachability analysis proceeds even if the destination location is ambiguous. However, the test result might
        /// include endpoints or use a destination that you don't intend to test.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destination")]
        public virtual Endpoint Destination { get; set; }

        /// <summary>Output only. The display name of a Connectivity Test.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Resource labels to represent user-provided metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Identifier. Unique name of the resource using the form:
        /// `projects/{project_id}/locations/global/connectivityTests/{test_id}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. The probing details of this test from the latest run, present for applicable tests only. The
        /// details are updated when creating a new test, updating an existing test, or triggering a one-time rerun of
        /// an existing test.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("probingDetails")]
        public virtual ProbingDetails ProbingDetails { get; set; }

        /// <summary>IP Protocol of the test. When not provided, "TCP" is assumed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protocol")]
        public virtual string Protocol { get; set; }

        /// <summary>
        /// Output only. The reachability details of this test from the latest run. The details are updated when
        /// creating a new test, updating an existing test, or triggering a one-time rerun of an existing test.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reachabilityDetails")]
        public virtual ReachabilityDetails ReachabilityDetails { get; set; }

        /// <summary>
        /// Other projects that may be relevant for reachability analysis. This is applicable to scenarios where a test
        /// can cross project boundaries.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relatedProjects")]
        public virtual System.Collections.Generic.IList<string> RelatedProjects { get; set; }

        /// <summary>
        /// Output only. The reachability details of this test from the latest run for the return path. The details are
        /// updated when creating a new test, updating an existing test, or triggering a one-time rerun of an existing
        /// test.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("returnReachabilityDetails")]
        public virtual ReachabilityDetails ReturnReachabilityDetails { get; set; }

        /// <summary>
        /// Whether run analysis for the return path from destination to source. Default value is false.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("roundTrip")]
        public virtual System.Nullable<bool> RoundTrip { get; set; }

        /// <summary>
        /// Required. Source specification of the Connectivity Test. You can use a combination of source IP address, URI
        /// of a supported endpoint, project ID, or VPC network to identify the source location. Reachability analysis
        /// might proceed even if the source location is ambiguous. However, the test result might include endpoints or
        /// use a source that you don't intend to test.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual Endpoint Source { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The time the test's configuration was updated.</summary>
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

    /// <summary>Details of the final state "deliver" and associated resource.</summary>
    public class DeliverInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Recognized type of a Google Service the packet is delivered to (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleServiceType")]
        public virtual string GoogleServiceType { get; set; }

        /// <summary>IP address of the target (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>PSC Google API target the packet is delivered to (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscGoogleApiTarget")]
        public virtual string PscGoogleApiTarget { get; set; }

        /// <summary>
        /// URI of the resource that the packet is delivered to. For example: *
        /// `"projects/{project}/zones/{zone}/instances/{instance}"` *
        /// `"projects/{project}/regions/{region}/networkEndpointGroups/{network_endpoint_group}"`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceUri")]
        public virtual string ResourceUri { get; set; }

        /// <summary>Name of the Cloud Storage Bucket the packet is delivered to (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageBucket")]
        public virtual string StorageBucket { get; set; }

        /// <summary>Target type where the packet is delivered to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual string Target { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a serverless direct VPC egress connection.</summary>
    public class DirectVpcEgressConnectionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// URI of the VPC network for direct egress. Format: `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Region in which the Direct VPC egress is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>Selected starting IP address, from the selected IP range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectedIpAddress")]
        public virtual string SelectedIpAddress { get; set; }

        /// <summary>Selected IP range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectedIpRange")]
        public virtual string SelectedIpRange { get; set; }

        /// <summary>
        /// URI of the subnetwork for direct egress. Format:
        /// `projects/{project}/regions/{region}/subnetworks/{subnetwork}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetworkUri")]
        public virtual string SubnetworkUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// For display only. Metadata associated with resolving an endpoint supporting direct VPC ingress.
    /// </summary>
    public class DirectVpcIngressConnectionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>URI of the endpoint to which the destination IP address is resolved.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpointUri")]
        public virtual string EndpointUri { get; set; }

        /// <summary>
        /// URI of the VPC network for direct ingress. Format: `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Region in which the Direct VPC ingress is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>Selected destination IP address, from the selected IP range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectedIpAddress")]
        public virtual string SelectedIpAddress { get; set; }

        /// <summary>Selected IP range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectedIpRange")]
        public virtual string SelectedIpRange { get; set; }

        /// <summary>
        /// URI of the subnetwork for direct ingress. Format:
        /// `projects/{project}/regions/{region}/subnetworks/{subnetwork}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetworkUri")]
        public virtual string SubnetworkUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details of the final state "drop" and associated resource.</summary>
    public class DropInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Cause that the packet is dropped.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cause")]
        public virtual string Cause { get; set; }

        /// <summary>Geolocation (region code) of the destination IP address (if relevant).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationGeolocationCode")]
        public virtual string DestinationGeolocationCode { get; set; }

        /// <summary>Destination IP address of the dropped packet (if relevant).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationIp")]
        public virtual string DestinationIp { get; set; }

        /// <summary>Region of the dropped packet (if relevant).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>
        /// URI of the resource that caused the drop. Format: * `projects/{project}/global/firewalls/{firewall}`
        /// (firewall rule) * `projects/{project}/global/routes/{route}` (subnet, static or peering subnet route) *
        /// `projects/{project}/locations/{location}/policyBasedRoutes/{route}` (policy-based route)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceUri")]
        public virtual string ResourceUri { get; set; }

        /// <summary>Geolocation (region code) of the source IP address (if relevant).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceGeolocationCode")]
        public virtual string SourceGeolocationCode { get; set; }

        /// <summary>Source IP address of the dropped packet (if relevant).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceIp")]
        public virtual string SourceIp { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Representation of a network edge location as per https://cloud.google.com/vpc/docs/edge-locations.
    /// </summary>
    public class EdgeLocation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of the metropolitan area.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metropolitanArea")]
        public virtual string MetropolitanArea { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A configuration to generate a response for GetEffectiveVpcFlowLogsConfig request.</summary>
    public class EffectiveVpcFlowLogsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The aggregation interval for the logs. Default value is INTERVAL_5_SEC.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aggregationInterval")]
        public virtual string AggregationInterval { get; set; }

        /// <summary>Optional. Configures whether connection logging is enabled for VPC Flow Logs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionLogging")]
        public virtual string ConnectionLogging { get; set; }

        /// <summary>
        /// Determines whether to include cross project annotations in the logs. This field is available only for
        /// organization configurations. If not specified in org configs will be set to CROSS_PROJECT_METADATA_ENABLED.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crossProjectMetadata")]
        public virtual string CrossProjectMetadata { get; set; }

        /// <summary>Export filter used to define which VPC Flow Logs should be logged.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("filterExpr")]
        public virtual string FilterExpr { get; set; }

        /// <summary>
        /// The value of the field must be in (0, 1]. The sampling rate of VPC Flow Logs where 1.0 means all collected
        /// logs are reported. Setting the sampling rate to 0.0 is not allowed. If you want to disable VPC Flow Logs,
        /// use the state field instead. Default value is 1.0.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flowSampling")]
        public virtual System.Nullable<float> FlowSampling { get; set; }

        /// <summary>
        /// Traffic will be logged from the Interconnect Attachment. Format:
        /// projects/{project_id}/regions/{region}/interconnectAttachments/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interconnectAttachment")]
        public virtual string InterconnectAttachment { get; set; }

        /// <summary>
        /// Configures whether all, none or a subset of metadata fields should be added to the reported VPC flow logs.
        /// Default value is INCLUDE_ALL_METADATA.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual string Metadata { get; set; }

        /// <summary>
        /// Custom metadata fields to include in the reported VPC flow logs. Can only be specified if "metadata" was set
        /// to CUSTOM_METADATA. If empty when "metadata" is CUSTOM_METADATA, only base fields are exported (matching
        /// EXCLUDE_ALL_METADATA).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadataFields")]
        public virtual System.Collections.Generic.IList<string> MetadataFields { get; set; }

        /// <summary>
        /// Unique name of the configuration. The name can have one of the following forms: - For project-level
        /// configurations: `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
        /// organization-level configurations:
        /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For a
        /// Compute config, the name will be the path of the subnet:
        /// `projects/{project_id}/regions/{region}/subnetworks/{subnet_id}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Traffic will be logged from VMs, VPN tunnels and Interconnect Attachments within the network. Format:
        /// projects/{project_id}/global/networks/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Specifies the scope of the config (e.g., SUBNET, NETWORK, ORGANIZATION..).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scope")]
        public virtual string Scope { get; set; }

        /// <summary>
        /// The state of the VPC Flow Log configuration. Default value is ENABLED. When creating a new configuration, it
        /// must be enabled. Setting state=DISABLED will pause the log generation for this config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Traffic will be logged from VMs within the subnetwork. Format:
        /// projects/{project_id}/regions/{region}/subnetworks/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnet")]
        public virtual string Subnet { get; set; }

        /// <summary>
        /// Traffic will be logged from the VPN Tunnel. Format: projects/{project_id}/regions/{region}/vpnTunnels/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpnTunnel")]
        public virtual string VpnTunnel { get; set; }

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

    /// <summary>Source or destination of the Connectivity Test.</summary>
    public class Endpoint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// An [App Engine](https://cloud.google.com/appengine) [service
        /// version](https://cloud.google.com/appengine/docs/admin-api/reference/rest/v1/apps.services.versions).
        /// Applicable only to source endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appEngineVersion")]
        public virtual AppEngineVersionEndpoint AppEngineVersion { get; set; }

        /// <summary>
        /// A [Cloud Function](https://cloud.google.com/functions). Applicable only to source endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudFunction")]
        public virtual CloudFunctionEndpoint CloudFunction { get; set; }

        /// <summary>
        /// A [Cloud Run](https://cloud.google.com/run)
        /// [job](https://docs.cloud.google.com/run/docs/reference/rest/v2/projects.locations.jobs#Job) URI. Applicable
        /// only to source endpoint. The format is: projects/{project}/locations/{location}/jobs/{job}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudRunJob")]
        public virtual string CloudRunJob { get; set; }

        /// <summary>
        /// A [Cloud Run](https://cloud.google.com/run)
        /// [revision](https://cloud.google.com/run/docs/reference/rest/v1/namespaces.revisions/get). Applicable to
        /// source endpoints for Cloud Run service and worker pool revisions, and to destination endpoints for Cloud Run
        /// worker pool revisions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudRunRevision")]
        public virtual CloudRunRevisionEndpoint CloudRunRevision { get; set; }

        /// <summary>A [Cloud SQL](https://cloud.google.com/sql) instance URI.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudSqlInstance")]
        public virtual string CloudSqlInstance { get; set; }

        /// <summary>
        /// A [Datastream Private
        /// Connection](https://docs.cloud.google.com/datastream/docs/reference/rest/v1/projects.locations.privateConnections)
        /// name format: projects/{project}/locations/{location}/privateConnections/{privateConnection}.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datastreamPrivateConnection")]
        public virtual string DatastreamPrivateConnection { get; set; }

        /// <summary>
        /// A [DMS Private
        /// Connection](https://docs.cloud.google.com/database-migration/docs/reference/rest/v1/projects.locations.privateConnections)
        /// name format: projects/{project}/locations/{location}/privateConnections/{privateConnection}.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dmsPrivateConnection")]
        public virtual string DmsPrivateConnection { get; set; }

        /// <summary>
        /// A forwarding rule and its corresponding IP address represent the frontend configuration of a Google Cloud
        /// load balancer. Forwarding rules are also used for protocol forwarding, Private Service Connect and other
        /// network services to provide forwarding information in the control plane. Applicable only to destination
        /// endpoint. Format: `projects/{project}/global/forwardingRules/{id}` or
        /// `projects/{project}/regions/{region}/forwardingRules/{id}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forwardingRule")]
        public virtual string ForwardingRule { get; set; }

        /// <summary>Output only. Specifies the type of the target of the forwarding rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forwardingRuleTarget")]
        public virtual string ForwardingRuleTarget { get; set; }

        /// <summary>
        /// DNS endpoint of [Google Kubernetes Engine cluster control
        /// plane](https://cloud.google.com/kubernetes-engine/docs/concepts/cluster-architecture). Requires
        /// gke_master_cluster to be set, can't be used simultaneoulsly with ip_address or network. Applicable only to
        /// destination endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fqdn")]
        public virtual string Fqdn { get; set; }

        /// <summary>
        /// A cluster URI for [Google Kubernetes Engine cluster control
        /// plane](https://cloud.google.com/kubernetes-engine/docs/concepts/cluster-architecture).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeMasterCluster")]
        public virtual string GkeMasterCluster { get; set; }

        /// <summary>A [GKE Pod](https://cloud.google.com/kubernetes-engine/docs/concepts/pod) URI.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkePod")]
        public virtual string GkePod { get; set; }

        /// <summary>A Compute Engine instance URI.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instance")]
        public virtual string Instance { get; set; }

        /// <summary>The IP address of the endpoint, which can be an external or internal IP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// Output only. ID of the load balancer the forwarding rule points to. Empty for forwarding rules not related
        /// to load balancers.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadBalancerId")]
        public virtual string LoadBalancerId { get; set; }

        /// <summary>Output only. Type of the load balancer the forwarding rule points to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadBalancerType")]
        public virtual string LoadBalancerType { get; set; }

        /// <summary>
        /// A VPC network URI. For source endpoints, used according to the `network_type`. For destination endpoints,
        /// used only when the source is an external IP address endpoint, and the destination is an internal IP address
        /// endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>
        /// For source endpoints, type of the network where the endpoint is located. Not relevant for destination
        /// endpoints.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkType")]
        public virtual string NetworkType { get; set; }

        /// <summary>The IP protocol port of the endpoint. Only applicable when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("port")]
        public virtual System.Nullable<int> Port { get; set; }

        /// <summary>
        /// For source endpoints, endpoint project ID. Used according to the `network_type`. Not relevant for
        /// destination endpoints.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// A [Redis Cluster](https://cloud.google.com/memorystore/docs/cluster) URI. Applicable only to destination
        /// endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("redisCluster")]
        public virtual string RedisCluster { get; set; }

        /// <summary>
        /// A [Redis Instance](https://cloud.google.com/memorystore/docs/redis) URI. Applicable only to destination
        /// endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("redisInstance")]
        public virtual string RedisInstance { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// For display only. The specification of the endpoints for the test. EndpointInfo is derived from source and
    /// destination Endpoint and validated by the backend data plane model.
    /// </summary>
    public class EndpointInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Destination IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationIp")]
        public virtual string DestinationIp { get; set; }

        /// <summary>
        /// URI of the network where this packet is sent to. Format: `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationNetworkUri")]
        public virtual string DestinationNetworkUri { get; set; }

        /// <summary>Destination port. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationPort")]
        public virtual System.Nullable<int> DestinationPort { get; set; }

        /// <summary>IP protocol in string format, for example: "TCP", "UDP", "ICMP".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protocol")]
        public virtual string Protocol { get; set; }

        /// <summary>URI of the source telemetry agent this packet originates from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceAgentUri")]
        public virtual string SourceAgentUri { get; set; }

        /// <summary>Source IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceIp")]
        public virtual string SourceIp { get; set; }

        /// <summary>
        /// URI of the network where this packet originates from. Format: `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceNetworkUri")]
        public virtual string SourceNetworkUri { get; set; }

        /// <summary>Source port. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourcePort")]
        public virtual System.Nullable<int> SourcePort { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a textual expression in the Common Expression Language (CEL) syntax. CEL is a C-like expression
    /// language. The syntax and semantics of CEL are documented at https://github.com/google/cel-spec. Example
    /// (Comparison): title: "Summary size limit" description: "Determines if a summary is less than 100 chars"
    /// expression: "document.summary.size() &amp;lt; 100" Example (Equality): title: "Requestor is owner" description:
    /// "Determines if requestor is the document owner" expression: "document.owner == request.auth.claims.email"
    /// Example (Logic): title: "Public documents" description: "Determine whether the document should be publicly
    /// visible" expression: "document.type != 'private' &amp;amp;&amp;amp; document.type != 'internal'" Example (Data
    /// Manipulation): title: "Notification string" description: "Create a notification string with a timestamp."
    /// expression: "'New message received at ' + string(document.create_time)" The exact variables and functions that
    /// may be referenced within an expression are determined by the service that evaluates it. See the service
    /// documentation for additional information.
    /// </summary>
    public class Expr : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Description of the expression. This is a longer text which describes the expression, e.g. when
        /// hovered over it in a UI.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Textual representation of an expression in Common Expression Language syntax.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expression")]
        public virtual string Expression { get; set; }

        /// <summary>
        /// Optional. String indicating the location of the expression for error reporting, e.g. a file name and a
        /// position in the file.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>
        /// Optional. Title for the expression, i.e. a short string describing its purpose. This can be used e.g. in UIs
        /// which allow to enter the expression.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual string Title { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// For display only. Metadata associated with a VPC firewall rule, an implied VPC firewall rule, or a firewall
    /// policy rule.
    /// </summary>
    public class FirewallInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Possible values: ALLOW, DENY, APPLY_SECURITY_PROFILE_GROUP</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("action")]
        public virtual string Action { get; set; }

        /// <summary>Possible values: INGRESS, EGRESS</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("direction")]
        public virtual string Direction { get; set; }

        /// <summary>
        /// The display name of the firewall rule. This field might be empty for firewall policy rules.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>The firewall rule's type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firewallRuleType")]
        public virtual string FirewallRuleType { get; set; }

        /// <summary>
        /// The URI of the VPC network that the firewall rule is associated with in format
        /// "projects/{project}/global/networks/{network}". This field is not applicable to hierarchical firewall policy
        /// rules.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>
        /// The name of the firewall policy that this rule is associated with. This field is not applicable to VPC
        /// firewall rules and implied VPC firewall rules.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policy")]
        public virtual string Policy { get; set; }

        /// <summary>
        /// The priority of the firewall policy that this rule is associated with. This field is not applicable to VPC
        /// firewall rules and implied VPC firewall rules.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyPriority")]
        public virtual System.Nullable<int> PolicyPriority { get; set; }

        /// <summary>
        /// The URI of the firewall policy that this rule is associated with. This field is not applicable to VPC
        /// firewall rules and implied VPC firewall rules. Format: * `locations/global/firewallPolicies/{policy}`
        /// (hierarchical policy) * `projects/{project}/global/firewallPolicies/{policy}` (global network firewall
        /// policy) * `projects/{project}/regions/{region}/firewallPolicies/{policy}` (regional network firewall policy)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyUri")]
        public virtual string PolicyUri { get; set; }

        /// <summary>The priority of the firewall rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priority")]
        public virtual System.Nullable<int> Priority { get; set; }

        /// <summary>The target service accounts specified by the firewall rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetServiceAccounts")]
        public virtual System.Collections.Generic.IList<string> TargetServiceAccounts { get; set; }

        /// <summary>
        /// The target tags defined by the VPC firewall rule. This field is not applicable to firewall policy rules.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetTags")]
        public virtual System.Collections.Generic.IList<string> TargetTags { get; set; }

        /// <summary>Target type of the firewall rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetType")]
        public virtual string TargetType { get; set; }

        /// <summary>
        /// The URI of the firewall rule in format * `locations/global/firewallPolicies/{policy}/priority/{priority}`
        /// (hierarchical policy) * `projects/{project}/global/firewallPolicies/{policy}/priority/{priority}` (global
        /// network firewall policy) *
        /// `projects/{project}/regions/{region}/firewallPolicies/{policy}/priority/{priority}` (regional network
        /// firewall policy) * `projects/{project}/global/firewalls/{firewall}` (VPC firewall rule). This field is not
        /// applicable to implied VPC firewall rules.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details of the final state "forward" and associated resource.</summary>
    public class ForwardInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>IP address of the target (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// URI of the resource that the packet is forwarded to. Format: *
        /// `projects/{project}/global/networks/{network}` (VPC peering network) *
        /// `projects/{project}/regions/{region}/vpnGateways/{vpn_gateway}` (VPN gateway)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceUri")]
        public virtual string ResourceUri { get; set; }

        /// <summary>Target type where this packet is forwarded to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual string Target { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Compute Engine forwarding rule.</summary>
    public class ForwardingRuleInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of the forwarding rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. State of the firewalls allowing health check traffic to the load balancer frontend (Envoy
        /// proxies). This is the result of the firewall configuration analysis verifying that health check traffic from
        /// required IP ranges to the the Envoy-based load balancer frontend is allowed by firewall rules with the load
        /// balancer target.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("envoyHealthCheckFirewallsConfigState")]
        public virtual string EnvoyHealthCheckFirewallsConfigState { get; set; }

        /// <summary>
        /// Name of the load balancer the forwarding rule belongs to. Empty for forwarding rules not related to load
        /// balancers (like PSC forwarding rules).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadBalancerName")]
        public virtual string LoadBalancerName { get; set; }

        /// <summary>Port range defined in the forwarding rule that matches the packet.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchedPortRange")]
        public virtual string MatchedPortRange { get; set; }

        /// <summary>Protocol defined in the forwarding rule that matches the packet.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchedProtocol")]
        public virtual string MatchedProtocol { get; set; }

        /// <summary>
        /// URI of a VPC network where the forwarding rule is located in format
        /// "projects/{project}/global/networks/{network}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>PSC Google API target this forwarding rule targets (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscGoogleApiTarget")]
        public virtual string PscGoogleApiTarget { get; set; }

        /// <summary>
        /// URI of the PSC service attachment this forwarding rule targets (if applicable) in format
        /// "projects/{project}/regions/{region}/serviceAttachments/{service_attachment}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscServiceAttachmentUri")]
        public virtual string PscServiceAttachmentUri { get; set; }

        /// <summary>Region of the forwarding rule. Set only for regional forwarding rules.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>Target type of the forwarding rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual string Target { get; set; }

        /// <summary>
        /// URI of the forwarding rule in format "projects/{project}/global/forwardingRules/{forwarding_rule}" (global)
        /// or "projects/{project}/regions/{region}/forwardingRules/{forwarding_rule}" (regional).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>VIP of the forwarding rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vip")]
        public virtual string Vip { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Google Kubernetes Engine (GKE) cluster master.</summary>
    public class GKEMasterInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>URI of the GKE cluster network. Format: `projects/{project}/global/networks/{network}`</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterNetworkUri")]
        public virtual string ClusterNetworkUri { get; set; }

        /// <summary>
        /// URI of the GKE cluster. Format: * `projects/{project}/locations/{location}/clusters/{cluster}` (regional
        /// cluster) * `projects/{project}/zones/{zone}/clusters/{cluster}` (zonal cluster)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterUri")]
        public virtual string ClusterUri { get; set; }

        /// <summary>DNS endpoint of a GKE cluster control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsEndpoint")]
        public virtual string DnsEndpoint { get; set; }

        /// <summary>External IP address of a GKE cluster control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalIp")]
        public virtual string ExternalIp { get; set; }

        /// <summary>Internal IP address of a GKE cluster control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalIp")]
        public virtual string InternalIp { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message for response for getting Monitoring Point configuration of a NetworkMonitoringProvider resource.
    /// </summary>
    public class GenerateMonitoringPointConfigResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The Monitoring Point configuration of the provider in JSON format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("config")]
        public virtual System.Collections.Generic.IDictionary<string, object> Config { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response for generating an access token for a NetworkMonitoringProvider resource.</summary>
    public class GenerateProviderAccessTokenResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Provider access token for the NetworkMonitoringProvider resource.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerAccessToken")]
        public virtual string ProviderAccessToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The geographical location of the MonitoringPoint.</summary>
    public class GeoLocation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Formatted address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("formattedAddress")]
        public virtual string FormattedAddress { get; set; }

        /// <summary>Unicode CLDR region code.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("regionCode")]
        public virtual string RegionCode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a GKE Network Policy.</summary>
    public class GkeNetworkPolicyInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Possible values: ALLOW, DENY</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("action")]
        public virtual string Action { get; set; }

        /// <summary>Possible values: INGRESS, EGRESS</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("direction")]
        public virtual string Direction { get; set; }

        /// <summary>The name of the Network Policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// The URI of the Network Policy. Format for a Network Policy in a zonal cluster:
        /// `projects//zones//clusters//k8s/namespaces//networking.k8s.io/networkpolicies/` Format for a Network Policy
        /// in a regional cluster: `projects//locations//clusters//k8s/namespaces//networking.k8s.io/networkpolicies/`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Contains information about why GKE Network Policy evaluation was skipped.</summary>
    public class GkeNetworkPolicySkippedInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Reason why Network Policy evaluation was skipped.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reason")]
        public virtual string Reason { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Google Kubernetes Engine (GKE) Pod.</summary>
    public class GkePodInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// IP address of a GKE Pod. If the Pod is dual-stack, this is the IP address relevant to the trace.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// URI of the network containing the GKE Pod. Format: `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>
        /// URI of a GKE Pod. For Pods in regional Clusters, the URI format is:
        /// `projects/{project}/locations/{location}/clusters/{cluster}/k8s/namespaces/{namespace}/pods/{pod}` For Pods
        /// in zonal Clusters, the URI format is:
        /// `projects/{project}/zones/{zone}/clusters/{cluster}/k8s/namespaces/{namespace}/pods/{pod}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podUri")]
        public virtual string PodUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with ARRIVE_AT_GOOGLE_MANAGED_SERVICE state.</summary>
    public class GoogleManagedServiceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>IP address of the Google-managed service endpoint (if relevant).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// URI of the Google-managed service endpoint network (if relevant). Format:
        /// `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Type of a Google-managed service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceType")]
        public virtual string ServiceType { get; set; }

        /// <summary>
        /// URI of the Google-managed service. For example: * `"projects/{project}/instances/{instance}"` (Cloud SQL) *
        /// `"projects/{project}/locations/{location}/instances/{instance}"` (Redis Instance)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceUri")]
        public virtual string ServiceUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// For display only. Details of a Google Service sending packets to a VPC network. Although the source IP might be
    /// a publicly routable address, some Google Services use special routes within Google production infrastructure to
    /// reach Compute Engine Instances. https://cloud.google.com/vpc/docs/routes#special_return_paths
    /// </summary>
    public class GoogleServiceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Recognized type of a Google Service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleServiceType")]
        public virtual string GoogleServiceType { get; set; }

        /// <summary>Source IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceIp")]
        public virtual string SourceIp { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing information about the host.</summary>
    public class Host : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The cloud instance id of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudInstanceId")]
        public virtual string CloudInstanceId { get; set; }

        /// <summary>Output only. The cloud project id of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudProjectId")]
        public virtual string CloudProjectId { get; set; }

        /// <summary>Output only. The cloud provider of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudProvider")]
        public virtual string CloudProvider { get; set; }

        /// <summary>Output only. The cloud region of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudRegion")]
        public virtual string CloudRegion { get; set; }

        /// <summary>Output only. The ids of cloud virtual networks of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudVirtualNetworkIds")]
        public virtual System.Collections.Generic.IList<string> CloudVirtualNetworkIds { get; set; }

        /// <summary>Output only. The cloud zone of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudZone")]
        public virtual string CloudZone { get; set; }

        /// <summary>Output only. The operating system of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("os")]
        public virtual string Os { get; set; }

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

    /// <summary>For display only. Metadata associated with a hybrid subnet.</summary>
    public class HybridSubnetInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a hybrid subnet.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Name of a Google Cloud region where the hybrid subnet is configured.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>
        /// URI of the hybrid subnet. Format: `projects/{project}/regions/{region}/subnetworks/{subnetwork}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Compute Engine instance.</summary>
    public class InstanceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Compute Engine instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>External IP address of the network interface.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalIp")]
        public virtual string ExternalIp { get; set; }

        /// <summary>Name of the network interface of a Compute Engine instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interface")]
        public virtual string Interface__ { get; set; }

        /// <summary>Internal IP address of the network interface.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalIp")]
        public virtual string InternalIp { get; set; }

        /// <summary>Network tags configured on the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkTags")]
        public virtual System.Collections.Generic.IList<string> NetworkTags { get; set; }

        /// <summary>URI of a Compute Engine network in format "projects/{project}/global/networks/{network}"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>
        /// URI of the PSC network attachment the NIC is attached to (if relevant) in format
        /// "projects/{project}/regions/{region}/networkAttachments/{network_attachment}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscNetworkAttachmentUri")]
        public virtual string PscNetworkAttachmentUri { get; set; }

        /// <summary>
        /// Indicates whether the Compute Engine instance is running. Deprecated: use the `status` field instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("running")]
        public virtual System.Nullable<bool> Running { get; set; }

        /// <summary>Service account authorized for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccount")]
        public virtual string ServiceAccount { get; set; }

        /// <summary>The status of the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>
        /// URI of a Compute Engine instance in format "projects/{project}/zones/{zone}/instances/{instance}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with an Interconnect attachment.</summary>
    public class InterconnectAttachmentInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// URI of the Cloud Router to be used for dynamic routing. Format:
        /// `projects/{project}/regions/{region}/routers/{router}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudRouterUri")]
        public virtual string CloudRouterUri { get; set; }

        /// <summary>Name of an Interconnect attachment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>URI of the Interconnect. Format: `projects/{project}/global/interconnects/{interconnect}`</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interconnectUri")]
        public virtual string InterconnectUri { get; set; }

        /// <summary>Appliance IP address that was matched for L2_DEDICATED attachments.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("l2AttachmentMatchedIpAddress")]
        public virtual string L2AttachmentMatchedIpAddress { get; set; }

        /// <summary>Name of a Google Cloud region where the Interconnect attachment is configured.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>The type of interconnect attachment this is.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>
        /// URI of the Interconnect attachment. Format:
        /// `projects/{project}/regions/{region}/interconnectAttachments/{attachment}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Contains information about why IP masquerading was skipped for the packet.</summary>
    public class IpMasqueradingSkippedInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The matched non-masquerade IP range. Only set if reason is DESTINATION_IP_IN_CONFIGURED_NON_MASQUERADE_RANGE
        /// or DESTINATION_IP_IN_DEFAULT_NON_MASQUERADE_RANGE.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nonMasqueradeRange")]
        public virtual string NonMasqueradeRange { get; set; }

        /// <summary>Reason why IP masquerading was not applied.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reason")]
        public virtual string Reason { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes measured latency distribution.</summary>
    public class LatencyDistribution : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Representative latency percentiles.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("latencyPercentiles")]
        public virtual System.Collections.Generic.IList<LatencyPercentile> LatencyPercentiles { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Latency percentile rank and value.</summary>
    public class LatencyPercentile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// percent-th percentile of latency observed, in microseconds. Fraction of percent/100 of samples have latency
        /// lower or equal to the value of this field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("latencyMicros")]
        public virtual System.Nullable<long> LatencyMicros { get; set; }

        /// <summary>Percentage of samples this data point applies to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("percent")]
        public virtual System.Nullable<int> Percent { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the `ListConnectivityTests` method.</summary>
    public class ListConnectivityTestsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Page token to fetch the next set of Connectivity Tests.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of Connectivity Tests.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resources")]
        public virtual System.Collections.Generic.IList<ConnectivityTest> Resources { get; set; }

        /// <summary>Locations that could not be reached (when querying all locations with `-`).</summary>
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

    /// <summary>Message for response to listing MonitoringPoints</summary>
    public class ListMonitoringPointsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of MonitoringPoints.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringPoints")]
        public virtual System.Collections.Generic.IList<MonitoringPoint> MonitoringPoints { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing NetworkMonitoringProviders</summary>
    public class ListNetworkMonitoringProvidersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of NetworkMonitoringProvider</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkMonitoringProviders")]
        public virtual System.Collections.Generic.IList<NetworkMonitoringProvider> NetworkMonitoringProviders { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing NetworkPaths</summary>
    public class ListNetworkPathsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of NetworkPath</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkPaths")]
        public virtual System.Collections.Generic.IList<NetworkPath> NetworkPaths { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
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

    /// <summary>Response for the `ListVpcFlowLogsConfigs` method.</summary>
    public class ListVpcFlowLogsConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Page token to fetch the next set of configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached (when querying all locations with `-`).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>List of VPC Flow Log configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpcFlowLogsConfigs")]
        public virtual System.Collections.Generic.IList<VpcFlowLogsConfig> VpcFlowLogsConfigs { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing WebPaths</summary>
    public class ListWebPathsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of WebPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webPaths")]
        public virtual System.Collections.Generic.IList<WebPath> WebPaths { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a specific load balancer backend.</summary>
    public class LoadBalancerBackend : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Compute Engine instance or network endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>A list of firewall rule URIs allowing probes from health check IP ranges.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("healthCheckAllowingFirewallRules")]
        public virtual System.Collections.Generic.IList<string> HealthCheckAllowingFirewallRules { get; set; }

        /// <summary>A list of firewall rule URIs blocking probes from health check IP ranges.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("healthCheckBlockingFirewallRules")]
        public virtual System.Collections.Generic.IList<string> HealthCheckBlockingFirewallRules { get; set; }

        /// <summary>State of the health check firewall configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("healthCheckFirewallState")]
        public virtual string HealthCheckFirewallState { get; set; }

        /// <summary>
        /// URI of the backend instance or network endpoint. Format: *
        /// `projects/{project}/zones/{zone}/instances/{instance}` (instance) *
        /// `projects/{project}/zones/{zone}/networkEndpointGroups/{neg}` (zonal NEG) *
        /// `projects/{project}/regions/{region}/networkEndpointGroups/{neg}` (regional NEG) *
        /// `projects/{project}/global/networkEndpointGroups/{neg}` (global NEG)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with the load balancer backend.</summary>
    public class LoadBalancerBackendInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// URI of the backend bucket this backend targets (if applicable) in format
        /// "projects/{project}/global/backendBuckets/{backend_bucket}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backendBucketUri")]
        public virtual string BackendBucketUri { get; set; }

        /// <summary>
        /// URI of the backend service this backend belongs to (if applicable) in format
        /// "projects/{project}/regions/{region}/backendServices/{backend_service}" (regional) or
        /// "projects/{project}/global/backendServices/{backend_service}" (global).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backendServiceUri")]
        public virtual string BackendServiceUri { get; set; }

        /// <summary>
        /// Output only. Health check firewalls configuration state for the backend. This is a result of the static
        /// firewall analysis (verifying that health check traffic from required IP ranges to the backend is allowed or
        /// not). The backend might still be unhealthy even if these firewalls are configured. Please refer to the
        /// documentation for more information: https://cloud.google.com/load-balancing/docs/firewall-rules
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("healthCheckFirewallsConfigState")]
        public virtual string HealthCheckFirewallsConfigState { get; set; }

        /// <summary>
        /// URI of the health check attached to this backend (if applicable). Format: *
        /// `projects/{project}/global/healthChecks/{health_check}` *
        /// `projects/{project}/regions/{region}/healthChecks/{health_check}` *
        /// `projects/{project}/global/httpHealthChecks/{health_check}` (legacy)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("healthCheckUri")]
        public virtual string HealthCheckUri { get; set; }

        /// <summary>
        /// URI of the instance group this backend belongs to (if applicable) in format
        /// "projects/{project}/zones/{zone}/instanceGroups/{instance_group}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceGroupUri")]
        public virtual string InstanceGroupUri { get; set; }

        /// <summary>
        /// URI of the backend instance (if applicable) in format
        /// "projects/{project}/zones/{zone}/instances/{instance}". Populated for instance group backends, and zonal NEG
        /// backends.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceUri")]
        public virtual string InstanceUri { get; set; }

        /// <summary>
        /// Display name of the backend. For example, it might be an instance name for the instance group backends, or
        /// an IP address and port for zonal network endpoint group backends.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// URI of the network endpoint group this backend belongs to (if applicable) Format: *
        /// `projects/{project}/zones/{zone}/networkEndpointGroups/{neg}` (zonal NEG) *
        /// `projects/{project}/regions/{region}/networkEndpointGroups/{neg}` (regional NEG) *
        /// `projects/{project}/global/networkEndpointGroups/{neg}` (global NEG)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkEndpointGroupUri")]
        public virtual string NetworkEndpointGroupUri { get; set; }

        /// <summary>PSC Google API target this PSC NEG backend targets (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscGoogleApiTarget")]
        public virtual string PscGoogleApiTarget { get; set; }

        /// <summary>
        /// URI of the PSC service attachment this PSC NEG backend targets (if applicable) in format
        /// "projects/{project}/regions/{region}/serviceAttachments/{service_attachment}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscServiceAttachmentUri")]
        public virtual string PscServiceAttachmentUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a load balancer.</summary>
    public class LoadBalancerInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Type of load balancer's backend configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backendType")]
        public virtual string BackendType { get; set; }

        /// <summary>
        /// URI of the backend associated with the load balancer. Format: *
        /// `projects/{project}/regions/{region}/backendServices/{backend_service}` *
        /// `projects/{project}/global/backendServices/{backend_service}` *
        /// `projects/{project}/regions/{region}/targetPools/{target_pool}` *
        /// `projects/{project}/zones/{zone}/targetInstances/{target_instance}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backendUri")]
        public virtual string BackendUri { get; set; }

        /// <summary>Information for the loadbalancer backends.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backends")]
        public virtual System.Collections.Generic.IList<LoadBalancerBackend> Backends { get; set; }

        /// <summary>
        /// URI of the health check for the load balancer. Deprecated and no longer populated as different load balancer
        /// backends might have different health checks.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("healthCheckUri")]
        public virtual string HealthCheckUri { get; set; }

        /// <summary>Type of the load balancer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadBalancerType")]
        public virtual string LoadBalancerType { get; set; }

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

    /// <summary>Message describing MonitoringPoint resource.</summary>
    public class MonitoringPoint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Indicates if automaitic geographic location is enabled for the MonitoringPoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoGeoLocationEnabled")]
        public virtual System.Nullable<bool> AutoGeoLocationEnabled { get; set; }

        /// <summary>Output only. Connection status of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionStatus")]
        public virtual string ConnectionStatus { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the MonitoringPoint was created.</summary>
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

        /// <summary>Output only. The deployment type of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deploymentType")]
        public virtual string DeploymentType { get; set; }

        /// <summary>Output only. Display name of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. The codes of errors detected in the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<string> Errors { get; set; }

        /// <summary>Output only. The geographical location of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("geoLocation")]
        public virtual GeoLocation GeoLocation { get; set; }

        /// <summary>Output only. The GUID of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("guid")]
        public virtual string Guid { get; set; }

        /// <summary>Output only. The host information of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual Host Host { get; set; }

        /// <summary>Output only. The hostname of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>
        /// Identifier. Name of the resource. Format:
        /// `projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/monitoringPoints/{monitoring_point}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. The network interfaces of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkInterfaces")]
        public virtual System.Collections.Generic.IList<NetworkInterface> NetworkInterfaces { get; set; }

        /// <summary>Output only. IP address visible when MonitoringPoint connects to the provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("originatingIp")]
        public virtual string OriginatingIp { get; set; }

        /// <summary>Output only. The provider tags of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerTags")]
        public virtual System.Collections.Generic.IList<ProviderTag> ProviderTags { get; set; }

        /// <summary>Output only. Deployment type of the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The time the MonitoringPoint was updated.</summary>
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

        /// <summary>Output only. Indicates if an upgrade is available for the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeAvailable")]
        public virtual System.Nullable<bool> UpgradeAvailable { get; set; }

        /// <summary>Output only. The type of upgrade available for the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeType")]
        public virtual string UpgradeType { get; set; }

        /// <summary>Output only. Version of the software running on the MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with NAT.</summary>
    public class NatInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Type of Cloud NAT gateway. Only valid when `type` is CLOUD_NAT.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudNatGatewayType")]
        public virtual string CloudNatGatewayType { get; set; }

        /// <summary>The name of Cloud NAT Gateway. Only valid when type is CLOUD_NAT.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("natGatewayName")]
        public virtual string NatGatewayName { get; set; }

        /// <summary>
        /// URI of the VPC network where NAT translation takes place. Format:
        /// `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Destination IP address after NAT translation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newDestinationIp")]
        public virtual string NewDestinationIp { get; set; }

        /// <summary>Destination port after NAT translation. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newDestinationPort")]
        public virtual System.Nullable<int> NewDestinationPort { get; set; }

        /// <summary>Source IP address after NAT translation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newSourceIp")]
        public virtual string NewSourceIp { get; set; }

        /// <summary>Source port after NAT translation. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newSourcePort")]
        public virtual System.Nullable<int> NewSourcePort { get; set; }

        /// <summary>Destination IP address before NAT translation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldDestinationIp")]
        public virtual string OldDestinationIp { get; set; }

        /// <summary>Destination port before NAT translation. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldDestinationPort")]
        public virtual System.Nullable<int> OldDestinationPort { get; set; }

        /// <summary>Source IP address before NAT translation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldSourceIp")]
        public virtual string OldSourceIp { get; set; }

        /// <summary>Source port before NAT translation. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldSourcePort")]
        public virtual System.Nullable<int> OldSourcePort { get; set; }

        /// <summary>IP protocol in string format, for example: "TCP", "UDP", "ICMP".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protocol")]
        public virtual string Protocol { get; set; }

        /// <summary>
        /// URI of the Cloud Router. Only valid when type is CLOUD_NAT. Format:
        /// `projects/{project}/regions/{region}/routers/{router}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("routerUri")]
        public virtual string RouterUri { get; set; }

        /// <summary>The number of the NAT rule that was matched. Only valid when `type` is CLOUD_NAT.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ruleNumber")]
        public virtual System.Nullable<int> RuleNumber { get; set; }

        /// <summary>Type of NAT.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Compute Engine network.</summary>
    public class NetworkInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Compute Engine network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>The IP range of the subnet matching the source IP address of the test.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchedIpRange")]
        public virtual string MatchedIpRange { get; set; }

        /// <summary>
        /// URI of the subnet matching the source IP address of the test in format
        /// "projects/{project}/regions/{region}/subnetworks/{subnetwork}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchedSubnetUri")]
        public virtual string MatchedSubnetUri { get; set; }

        /// <summary>The region of the subnet matching the source IP address of the test.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>URI of a Compute Engine network in format "projects/{project}/global/networks/{network}"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing network interfaces.</summary>
    public class NetworkInterface : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The description of the interface.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("adapterDescription")]
        public virtual string AdapterDescription { get; set; }

        /// <summary>
        /// Output only. The IP address of the interface and subnet mask in CIDR format. Examples: 192.168.1.0/24,
        /// 2001:db8::/32
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cidr")]
        public virtual string Cidr { get; set; }

        /// <summary>Output only. The name of the network interface. Examples: eth0, eno1</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interfaceName")]
        public virtual string InterfaceName { get; set; }

        /// <summary>Output only. The IP address of the interface.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>Output only. The MAC address of the interface.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("macAddress")]
        public virtual string MacAddress { get; set; }

        /// <summary>Output only. Speed of the interface in millions of bits per second.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("speed")]
        public virtual System.Nullable<long> Speed { get; set; }

        /// <summary>Output only. The id of the VLAN.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vlanId")]
        public virtual System.Nullable<long> VlanId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing NetworkMonitoringProvider resource.</summary>
    public class NetworkMonitoringProvider : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the NetworkMonitoringProvider was created.</summary>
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

        /// <summary>Output only. The list of error messages detected for the NetworkMonitoringProvider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errors")]
        public virtual System.Collections.Generic.IList<string> Errors { get; set; }

        /// <summary>
        /// Output only. Identifier. Name of the resource. Format:
        /// `projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Required. Type of the NetworkMonitoringProvider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerType")]
        public virtual string ProviderType { get; set; }

        /// <summary>Output only. Link to the provider's UI.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerUri")]
        public virtual string ProviderUri { get; set; }

        /// <summary>Output only. State of the NetworkMonitoringProvider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The time the NetworkMonitoringProvider was updated.</summary>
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

    /// <summary>Message describing NetworkPath resource.</summary>
    public class NetworkPath : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the NetworkPath was created.</summary>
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

        /// <summary>Output only. IP address or hostname of the network path destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destination")]
        public virtual string Destination { get; set; }

        /// <summary>Output only. Geographical location of the destination MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationGeoLocation")]
        public virtual GeoLocation DestinationGeoLocation { get; set; }

        /// <summary>
        /// Output only. Provider's UUID of the destination MonitoringPoint. This id may not point to a resource in the
        /// Google Cloud.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationMonitoringPointId")]
        public virtual string DestinationMonitoringPointId { get; set; }

        /// <summary>Output only. The display name of the network path.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. Indicates if the network path is dual ended. When true, the network path is measured both: from
        /// both source to destination, and from destination to source. When false, the network path is measured from
        /// the source through the destination back to the source (round trip measurement).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dualEnded")]
        public virtual System.Nullable<bool> DualEnded { get; set; }

        /// <summary>Output only. Is monitoring enabled for the network path.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringEnabled")]
        public virtual System.Nullable<bool> MonitoringEnabled { get; set; }

        /// <summary>Output only. Display name of the monitoring policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringPolicyDisplayName")]
        public virtual string MonitoringPolicyDisplayName { get; set; }

        /// <summary>Output only. ID of monitoring policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringPolicyId")]
        public virtual string MonitoringPolicyId { get; set; }

        /// <summary>Output only. The monitoring status of the network path.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringStatus")]
        public virtual string MonitoringStatus { get; set; }

        /// <summary>
        /// Identifier. Name of the resource. Format:
        /// `projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/networkPaths/{network_path}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. The network protocol of the network path.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkProtocol")]
        public virtual string NetworkProtocol { get; set; }

        /// <summary>Output only. The provider tags of the network path.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerTags")]
        public virtual System.Collections.Generic.IList<ProviderTag> ProviderTags { get; set; }

        /// <summary>Output only. Link to provider's UI; link shows the NetworkPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerUiUri")]
        public virtual string ProviderUiUri { get; set; }

        /// <summary>
        /// Output only. Provider's UUID of the source MonitoringPoint. This id may not point to a resource in the
        /// Google Cloud.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceMonitoringPointId")]
        public virtual string SourceMonitoringPointId { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The time the NetworkPath was updated.</summary>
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

    /// <summary>For display only. Metadata associated with a layer 7 packet inspection by the firewall.</summary>
    public class NgfwPacketInspectionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// URI of the security profile group associated with this firewall packet inspection. Format:
        /// `organizations/{organization}/locations/global/securityProfileGroups/{security_profile_group}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("securityProfileGroupUri")]
        public virtual string SecurityProfileGroupUri { get; set; }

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

    /// <summary>Metadata describing an Operation</summary>
    public class OperationMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>API version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiVersion")]
        public virtual string ApiVersion { get; set; }

        /// <summary>Specifies if cancellation was requested for the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cancelRequested")]
        public virtual System.Nullable<bool> CancelRequested { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>The time the operation was created.</summary>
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

        /// <summary>The time the operation finished running.</summary>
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

        /// <summary>Human-readable status of the operation, if any.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statusDetail")]
        public virtual string StatusDetail { get; set; }

        /// <summary>
        /// Target of the operation - for example projects/project-1/locations/global/connectivityTests/test-1
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual string Target { get; set; }

        /// <summary>Name of the verb executed by the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verb")]
        public virtual string Verb { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// An Identity and Access Management (IAM) policy, which specifies access controls for Google Cloud resources. A
    /// `Policy` is a collection of `bindings`. A `binding` binds one or more `members`, or principals, to a single
    /// `role`. Principals can be user accounts, service accounts, Google groups, and domains (such as G Suite). A
    /// `role` is a named list of permissions; each `role` can be an IAM predefined role or a user-created custom role.
    /// For some types of Google Cloud resources, a `binding` can also specify a `condition`, which is a logical
    /// expression that allows access to a resource only if the expression evaluates to `true`. A condition can add
    /// constraints based on attributes of the request, the resource, or both. To learn which resources support
    /// conditions in their IAM policies, see the [IAM
    /// documentation](https://cloud.google.com/iam/help/conditions/resource-policies). **JSON example:**
    /// ```
    /// {
    /// "bindings": [ { "role": "roles/resourcemanager.organizationAdmin", "members": [ "user:mike@example.com",
    /// "group:admins@example.com", "domain:google.com", "serviceAccount:my-project-id@appspot.gserviceaccount.com" ] },
    /// { "role": "roles/resourcemanager.organizationViewer", "members": [ "user:eve@example.com" ], "condition": {
    /// "title": "expirable access", "description": "Does not grant access after Sep 2020", "expression": "request.time
    /// &amp;lt; timestamp('2020-10-01T00:00:00.000Z')", } } ], "etag": "BwWWja0YfJA=", "version": 3 }
    /// ```
    /// **YAML
    /// example:**
    /// ```
    /// bindings: - members: - user:mike@example.com - group:admins@example.com - domain:google.com -
    /// serviceAccount:my-project-id@appspot.gserviceaccount.com role: roles/resourcemanager.organizationAdmin -
    /// members: - user:eve@example.com role: roles/resourcemanager.organizationViewer condition: title: expirable
    /// access description: Does not grant access after Sep 2020 expression: request.time &amp;lt;
    /// timestamp('2020-10-01T00:00:00.000Z') etag: BwWWja0YfJA= version: 3
    /// ```
    /// For a description of IAM and its
    /// features, see the [IAM documentation](https://cloud.google.com/iam/docs/).
    /// </summary>
    public class Policy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Specifies cloud audit logging configuration for this policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("auditConfigs")]
        public virtual System.Collections.Generic.IList<AuditConfig> AuditConfigs { get; set; }

        /// <summary>
        /// Associates a list of `members`, or principals, with a `role`. Optionally, may specify a `condition` that
        /// determines how and when the `bindings` are applied. Each of the `bindings` must contain at least one
        /// principal. The `bindings` in a `Policy` can refer to up to 1,500 principals; up to 250 of these principals
        /// can be Google groups. Each occurrence of a principal counts towards these limits. For example, if the
        /// `bindings` grant 50 different roles to `user:alice@example.com`, and not to any other principal, then you
        /// can add another 1,450 principals to the `bindings` in the `Policy`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bindings")]
        public virtual System.Collections.Generic.IList<Binding> Bindings { get; set; }

        /// <summary>
        /// `etag` is used for optimistic concurrency control as a way to help prevent simultaneous updates of a policy
        /// from overwriting each other. It is strongly suggested that systems make use of the `etag` in the
        /// read-modify-write cycle to perform policy updates in order to avoid race conditions: An `etag` is returned
        /// in the response to `getIamPolicy`, and systems are expected to put that etag in the request to
        /// `setIamPolicy` to ensure that their change will be applied to the same version of the policy. **Important:**
        /// If you use IAM Conditions, you must include the `etag` field whenever you call `setIamPolicy`. If you omit
        /// this field, then IAM allows you to overwrite a version `3` policy with a version `1` policy, and all of the
        /// conditions in the version `3` policy are lost.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Specifies the format of the policy. Valid values are `0`, `1`, and `3`. Requests that specify an invalid
        /// value are rejected. Any operation that affects conditional role bindings must specify version `3`. This
        /// requirement applies to the following operations: * Getting a policy that includes a conditional role binding
        /// * Adding a conditional role binding to a policy * Changing a conditional role binding in a policy * Removing
        /// any role binding, with or without a condition, from a policy that includes conditions **Important:** If you
        /// use IAM Conditions, you must include the `etag` field whenever you call `setIamPolicy`. If you omit this
        /// field, then IAM allows you to overwrite a version `3` policy with a version `1` policy, and all of the
        /// conditions in the version `3` policy are lost. If a policy does not include any conditions, operations on
        /// that policy may specify any valid version or leave the field unset. To learn which resources support
        /// conditions in their IAM policies, see the [IAM
        /// documentation](https://cloud.google.com/iam/help/conditions/resource-policies).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual System.Nullable<int> Version { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Private Connection.</summary>
    public class PrivateConnectionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// URI of the Private Connection in format
        /// "projects/{project}/locations/{location}/privateConnections/{private_connection}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Results of active probing from the last run of the test.</summary>
    public class ProbingDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The reason probing was aborted.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("abortCause")]
        public virtual string AbortCause { get; set; }

        /// <summary>
        /// The EdgeLocation from which a packet, destined to the internet, will egress the Google network. This will
        /// only be populated for a connectivity test which has an internet destination address. The absence of this
        /// field *must not* be used as an indication that the destination is part of the Google network.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationEgressLocation")]
        public virtual EdgeLocation DestinationEgressLocation { get; set; }

        /// <summary>Probing results for all edge devices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edgeResponses")]
        public virtual System.Collections.Generic.IList<SingleEdgeResponse> EdgeResponses { get; set; }

        /// <summary>
        /// The source and destination endpoints derived from the test input and used for active probing.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpointInfo")]
        public virtual EndpointInfo EndpointInfo { get; set; }

        /// <summary>Details about an internal failure or the cancellation of active probing.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual Status Error { get; set; }

        /// <summary>Whether all relevant edge devices were probed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("probedAllDevices")]
        public virtual System.Nullable<bool> ProbedAllDevices { get; set; }

        /// <summary>
        /// Latency as measured by active probing in one direction: from the source to the destination endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("probingLatency")]
        public virtual LatencyDistribution ProbingLatency { get; set; }

        /// <summary>The overall result of active probing.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("result")]
        public virtual string Result { get; set; }

        /// <summary>Number of probes sent.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sentProbeCount")]
        public virtual System.Nullable<int> SentProbeCount { get; set; }

        /// <summary>Number of probes that reached the destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("successfulProbeCount")]
        public virtual System.Nullable<int> SuccessfulProbeCount { get; set; }

        private string _verifyTimeRaw;

        private object _verifyTime;

        /// <summary>The time that reachability was assessed through active probing.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verifyTime")]
        public virtual string VerifyTimeRaw
        {
            get => _verifyTimeRaw;
            set
            {
                _verifyTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _verifyTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="VerifyTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use VerifyTimeDateTimeOffset instead.")]
        public virtual object VerifyTime
        {
            get => _verifyTime;
            set
            {
                _verifyTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _verifyTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="VerifyTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? VerifyTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(VerifyTimeRaw);
            set => VerifyTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing the provider tag.</summary>
    public class ProviderTag : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The category of the provider tag.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("category")]
        public virtual string Category { get; set; }

        /// <summary>Output only. The resource type of the provider tag.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        /// <summary>Output only. The value of the provider tag.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with ProxyConnection.</summary>
    public class ProxyConnectionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// URI of the VPC network where connection is proxied. Format: `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Destination IP address of a new connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newDestinationIp")]
        public virtual string NewDestinationIp { get; set; }

        /// <summary>Destination port of a new connection. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newDestinationPort")]
        public virtual System.Nullable<int> NewDestinationPort { get; set; }

        /// <summary>Source IP address of a new connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newSourceIp")]
        public virtual string NewSourceIp { get; set; }

        /// <summary>Source port of a new connection. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newSourcePort")]
        public virtual System.Nullable<int> NewSourcePort { get; set; }

        /// <summary>Destination IP address of an original connection</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldDestinationIp")]
        public virtual string OldDestinationIp { get; set; }

        /// <summary>Destination port of an original connection. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldDestinationPort")]
        public virtual System.Nullable<int> OldDestinationPort { get; set; }

        /// <summary>Source IP address of an original connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldSourceIp")]
        public virtual string OldSourceIp { get; set; }

        /// <summary>Source port of an original connection. Only valid when protocol is TCP or UDP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldSourcePort")]
        public virtual System.Nullable<int> OldSourcePort { get; set; }

        /// <summary>IP protocol in string format, for example: "TCP", "UDP", "ICMP".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protocol")]
        public virtual string Protocol { get; set; }

        /// <summary>
        /// URI of the proxy subnet. Format: `projects/{project}/regions/{region}/subnetworks/{subnetwork}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetUri")]
        public virtual string SubnetUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the `QueryVpcFlowLogsConfigs` method.</summary>
    public class QueryOrgVpcFlowLogsConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Page token to fetch the next set of configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached (when querying all locations with `-`).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>List of VPC Flow Log configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpcFlowLogsConfigs")]
        public virtual System.Collections.Generic.IList<VpcFlowLogsConfig> VpcFlowLogsConfigs { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Results of the configuration analysis from the last run of the test.</summary>
    public class ReachabilityDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The details of a failure or a cancellation of reachability analysis.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual Status Error { get; set; }

        /// <summary>The overall result of the test's configuration analysis.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("result")]
        public virtual string Result { get; set; }

        /// <summary>
        /// Result may contain a list of traces if a test has multiple possible paths in the network, such as when
        /// destination endpoint is a load balancer with multiple backends.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("traces")]
        public virtual System.Collections.Generic.IList<Trace> Traces { get; set; }

        private string _verifyTimeRaw;

        private object _verifyTime;

        /// <summary>The time of the configuration analysis.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verifyTime")]
        public virtual string VerifyTimeRaw
        {
            get => _verifyTimeRaw;
            set
            {
                _verifyTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _verifyTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="VerifyTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use VerifyTimeDateTimeOffset instead.")]
        public virtual object VerifyTime
        {
            get => _verifyTime;
            set
            {
                _verifyTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _verifyTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="VerifyTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? VerifyTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(VerifyTimeRaw);
            set => VerifyTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Redis Cluster.</summary>
    public class RedisClusterInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Discovery endpoint IP address of a Redis Cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryEndpointIpAddress")]
        public virtual string DiscoveryEndpointIpAddress { get; set; }

        /// <summary>Name of a Redis Cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Name of the region in which the Redis Cluster is defined. For example, "us-central1".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>
        /// URI of the network containing the Redis Cluster endpoints in format
        /// "projects/{project}/global/networks/{network}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Secondary endpoint IP address of a Redis Cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secondaryEndpointIpAddress")]
        public virtual string SecondaryEndpointIpAddress { get; set; }

        /// <summary>
        /// URI of a Redis Cluster in format "projects/{project}/locations/{location}/clusters/{cluster}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Cloud Redis Instance.</summary>
    public class RedisInstanceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a Cloud Redis Instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// URI of a Cloud Redis Instance network in format "projects/{project}/global/networks/{network}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Primary endpoint IP address of a Cloud Redis Instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryEndpointIp")]
        public virtual string PrimaryEndpointIp { get; set; }

        /// <summary>Read endpoint IP address of a Cloud Redis Instance (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readEndpointIp")]
        public virtual string ReadEndpointIp { get; set; }

        /// <summary>Region in which the Cloud Redis Instance is defined.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>
        /// URI of a Cloud Redis Instance in format "projects/{project}/locations/{location}/instances/{instance}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request for the `RerunConnectivityTest` method.</summary>
    public class RerunConnectivityTestRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Compute Engine route.</summary>
    public class RouteInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// For ADVERTISED routes, the URI of their next hop, i.e. the URI of the hybrid endpoint (VPN tunnel,
        /// Interconnect attachment, NCC router appliance) the advertised prefix is advertised through, or URI of the
        /// source peered network. Deprecated in favor of the next_hop_uri field, not used in new tests.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("advertisedRouteNextHopUri")]
        public virtual string AdvertisedRouteNextHopUri { get; set; }

        /// <summary>
        /// For ADVERTISED dynamic routes, the URI of the Cloud Router that advertised the corresponding IP prefix in
        /// format "projects/{project}/regions/{region}/routers/{router}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("advertisedRouteSourceRouterUri")]
        public virtual string AdvertisedRouteSourceRouterUri { get; set; }

        /// <summary>Destination IP range of the route.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destIpRange")]
        public virtual string DestIpRange { get; set; }

        /// <summary>Destination port ranges of the route. POLICY_BASED routes only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destPortRanges")]
        public virtual System.Collections.Generic.IList<string> DestPortRanges { get; set; }

        /// <summary>Name of a route.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Instance tags of the route.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceTags")]
        public virtual System.Collections.Generic.IList<string> InstanceTags { get; set; }

        /// <summary>
        /// For PEERING_SUBNET and PEERING_DYNAMIC routes that are advertised by NCC Hub, the URI of the corresponding
        /// route in NCC Hub's routing table. Format:
        /// `projects/{project}/locations/global/hubs/{hub}/routeTables/{route_table}/routes/{route}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nccHubRouteUri")]
        public virtual string NccHubRouteUri { get; set; }

        /// <summary>
        /// URI of the NCC Hub the route is advertised by in format "projects/{project}/locations/global/hubs/{hub}".
        /// PEERING_SUBNET and PEERING_DYNAMIC routes that are advertised by NCC Hub only.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nccHubUri")]
        public virtual string NccHubUri { get; set; }

        /// <summary>
        /// URI of the destination NCC Spoke in format "projects/{project}/locations/{location}/spokes/{spoke}"
        /// (regional) or "projects/{project}/locations/global/spokes/{spoke}" (global). PEERING_SUBNET and
        /// PEERING_DYNAMIC routes that are advertised by NCC Hub only.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nccSpokeUri")]
        public virtual string NccSpokeUri { get; set; }

        /// <summary>
        /// URI of a VPC network where route is located in format "projects/{project}/global/networks/{network}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>
        /// String type of the next hop of the route (for example, "VPN tunnel"). Deprecated in favor of the
        /// next_hop_type and next_hop_uri fields, not used in new tests.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextHop")]
        public virtual string NextHop { get; set; }

        /// <summary>
        /// URI of a VPC network where the next hop resource is located in format
        /// "projects/{project}/global/networks/{network}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextHopNetworkUri")]
        public virtual string NextHopNetworkUri { get; set; }

        /// <summary>Type of next hop.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextHopType")]
        public virtual string NextHopType { get; set; }

        /// <summary>URI of the next hop resource.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextHopUri")]
        public virtual string NextHopUri { get; set; }

        /// <summary>
        /// For PEERING_SUBNET, PEERING_STATIC and PEERING_DYNAMIC routes, the name of the originating
        /// SUBNET/STATIC/DYNAMIC route.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("originatingRouteDisplayName")]
        public virtual string OriginatingRouteDisplayName { get; set; }

        /// <summary>
        /// For PEERING_SUBNET and PEERING_STATIC routes, the URI of the originating SUBNET/STATIC route. Format:
        /// `projects/{project}/global/routes/{route}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("originatingRouteUri")]
        public virtual string OriginatingRouteUri { get; set; }

        /// <summary>Priority of the route.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priority")]
        public virtual System.Nullable<int> Priority { get; set; }

        /// <summary>Protocols of the route. POLICY_BASED routes only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protocols")]
        public virtual System.Collections.Generic.IList<string> Protocols { get; set; }

        /// <summary>
        /// Region of the route. DYNAMIC, PEERING_DYNAMIC, POLICY_BASED and ADVERTISED routes only. If set for
        /// POLICY_BASED route, this is a region of VLAN attachments for Cloud Interconnect the route applies to. If set
        /// to "all" for POLICY_BASED route, the route applies to VLAN attachments of Cloud Interconnect in all regions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>
        /// Indicates where route is applicable. Deprecated, routes with NCC_HUB scope are not included in the trace in
        /// new tests.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("routeScope")]
        public virtual string RouteScope { get; set; }

        /// <summary>Type of route.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("routeType")]
        public virtual string RouteType { get; set; }

        /// <summary>Source IP address range of the route. POLICY_BASED routes only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("srcIpRange")]
        public virtual string SrcIpRange { get; set; }

        /// <summary>Source port ranges of the route. POLICY_BASED routes only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("srcPortRanges")]
        public virtual System.Collections.Generic.IList<string> SrcPortRanges { get; set; }

        /// <summary>
        /// For SUBNET, STATIC and PEERING_SUBNET (only for peering network) URI of a route in format
        /// "projects/{project}/global/routes/{route}". For POLICY_BASED routes URI of a route in format
        /// "projects/{project}/locations/{location}/policyBasedRoutes/{route}". Not set for other route types.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with ARRIVE_AT_SERVERLESS_ENDPOINT state.</summary>
    public class ServerlessEndpointInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Type of the serverless endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpointType")]
        public virtual string EndpointType { get; set; }

        /// <summary>IP address of the serverless endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// URI of the serverless endpoint network. Format: `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>
        /// URI of the serverless endpoint. Currently only Cloud Run worker pool revisions are supported, in format:
        /// `projects/{project}/locations/{location}/revisions/{revision}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>URI of the worker pool that is parent to the revision (if relevant).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workerPoolUri")]
        public virtual string WorkerPoolUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a serverless public connection.</summary>
    public class ServerlessExternalConnectionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Selected starting IP address, from the Google dynamic address pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectedIpAddress")]
        public virtual string SelectedIpAddress { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with the serverless network endpoint group backend.</summary>
    public class ServerlessNegInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// URI of the serverless network endpoint group in format
        /// "projects/{project}/regions/{region}/networkEndpointGroups/{network_endpoint_group}".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("negUri")]
        public virtual string NegUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for `SetIamPolicy` method.</summary>
    public class SetIamPolicyRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// REQUIRED: The complete policy to be applied to the `resource`. The size of the policy is limited to a few
        /// 10s of KB. An empty policy is a valid policy but certain Google Cloud services (such as Projects) might
        /// reject them.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policy")]
        public virtual Policy Policy { get; set; }

        /// <summary>
        /// OPTIONAL: A FieldMask specifying which fields of the policy to modify. Only the fields in the mask will be
        /// modified. If no mask is provided, the following default mask is used: `paths: "bindings, etag"`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateMask")]
        public virtual object UpdateMask { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the `ShowEffectiveFlowLogsConfigs` method.</summary>
    public class ShowEffectiveFlowLogsConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of Effective Vpc Flow Logs configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveFlowLogsConfigs")]
        public virtual System.Collections.Generic.IList<EffectiveVpcFlowLogsConfig> EffectiveFlowLogsConfigs { get; set; }

        /// <summary>Page token to fetch the next set of configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached (when querying all locations with `-`).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Probing results for a single edge device.</summary>
    public class SingleEdgeResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The EdgeLocation from which a packet, destined to the internet, will egress the Google network. This will
        /// only be populated for a connectivity test which has an internet destination address. The absence of this
        /// field *must not* be used as an indication that the destination is part of the Google network.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationEgressLocation")]
        public virtual EdgeLocation DestinationEgressLocation { get; set; }

        /// <summary>Router name in the format '{router}.{metroshard}'. For example: pf01.aaa01, pr02.aaa01.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationRouter")]
        public virtual string DestinationRouter { get; set; }

        /// <summary>
        /// Latency as measured by active probing in one direction: from the source to the destination endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("probingLatency")]
        public virtual LatencyDistribution ProbingLatency { get; set; }

        /// <summary>The overall result of active probing for this egress device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("result")]
        public virtual string Result { get; set; }

        /// <summary>Number of probes sent.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sentProbeCount")]
        public virtual System.Nullable<int> SentProbeCount { get; set; }

        /// <summary>Number of probes that reached the destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("successfulProbeCount")]
        public virtual System.Nullable<int> SuccessfulProbeCount { get; set; }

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

    /// <summary>
    /// A simulated forwarding path is composed of multiple steps. Each step has a well-defined state and an associated
    /// configuration.
    /// </summary>
    public class Step : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Display information of the final state "abort" and reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("abort")]
        public virtual AbortInfo Abort { get; set; }

        /// <summary>Display information of an App Engine service version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appEngineVersion")]
        public virtual AppEngineVersionInfo AppEngineVersion { get; set; }

        /// <summary>This is a step that leads to the final state Drop.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("causesDrop")]
        public virtual System.Nullable<bool> CausesDrop { get; set; }

        /// <summary>Display information of a Cloud Function.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudFunction")]
        public virtual CloudFunctionInfo CloudFunction { get; set; }

        /// <summary>Display information of a Cloud Run job.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudRunJob")]
        public virtual CloudRunJobInfo CloudRunJob { get; set; }

        /// <summary>Display information of a Cloud Run revision.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudRunRevision")]
        public virtual CloudRunRevisionInfo CloudRunRevision { get; set; }

        /// <summary>Display information of a Cloud SQL instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudSqlInstance")]
        public virtual CloudSQLInstanceInfo CloudSqlInstance { get; set; }

        /// <summary>Display information of a Datastream Private Connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datastreamPrivateConnection")]
        public virtual PrivateConnectionInfo DatastreamPrivateConnection { get; set; }

        /// <summary>Display information of the final state "deliver" and reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deliver")]
        public virtual DeliverInfo Deliver { get; set; }

        /// <summary>A description of the step. Usually this is a summary of the state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Display information of a serverless direct VPC egress connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directVpcEgressConnection")]
        public virtual DirectVpcEgressConnectionInfo DirectVpcEgressConnection { get; set; }

        /// <summary>Display information of a serverless direct VPC ingress connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directVpcIngressConnection")]
        public virtual DirectVpcIngressConnectionInfo DirectVpcIngressConnection { get; set; }

        /// <summary>Display information of a DMS Private Connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dmsPrivateConnection")]
        public virtual PrivateConnectionInfo DmsPrivateConnection { get; set; }

        /// <summary>Display information of the final state "drop" and reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("drop")]
        public virtual DropInfo Drop { get; set; }

        /// <summary>
        /// Display information of the source and destination under analysis. The endpoint information in an
        /// intermediate state may differ with the initial input, as it might be modified by state like NAT, or
        /// Connection Proxy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpoint")]
        public virtual EndpointInfo Endpoint { get; set; }

        /// <summary>Display information of a Compute Engine firewall rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firewall")]
        public virtual FirewallInfo Firewall { get; set; }

        /// <summary>Display information of the final state "forward" and reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forward")]
        public virtual ForwardInfo Forward { get; set; }

        /// <summary>Display information of a Compute Engine forwarding rule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forwardingRule")]
        public virtual ForwardingRuleInfo ForwardingRule { get; set; }

        /// <summary>Display information of a Google Kubernetes Engine cluster master.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeMaster")]
        public virtual GKEMasterInfo GkeMaster { get; set; }

        /// <summary>Display information of a GKE Network Policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeNetworkPolicy")]
        public virtual GkeNetworkPolicyInfo GkeNetworkPolicy { get; set; }

        /// <summary>Display information of the reason why GKE Network Policy evaluation was skipped.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeNetworkPolicySkipped")]
        public virtual GkeNetworkPolicySkippedInfo GkeNetworkPolicySkipped { get; set; }

        /// <summary>Display information of a Google Kubernetes Engine Pod.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkePod")]
        public virtual GkePodInfo GkePod { get; set; }

        /// <summary>Display information of a Google-managed service.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleManagedService")]
        public virtual GoogleManagedServiceInfo GoogleManagedService { get; set; }

        /// <summary>Display information of a Google service</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleService")]
        public virtual GoogleServiceInfo GoogleService { get; set; }

        /// <summary>Display information of a hybrid subnet.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hybridSubnet")]
        public virtual HybridSubnetInfo HybridSubnet { get; set; }

        /// <summary>Display information of a Compute Engine instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instance")]
        public virtual InstanceInfo Instance { get; set; }

        /// <summary>Display information of an interconnect attachment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interconnectAttachment")]
        public virtual InterconnectAttachmentInfo InterconnectAttachment { get; set; }

        /// <summary>Display information of the reason why GKE Pod IP masquerading was skipped.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipMasqueradingSkipped")]
        public virtual IpMasqueradingSkippedInfo IpMasqueradingSkipped { get; set; }

        /// <summary>
        /// Display information of the load balancers. Deprecated in favor of the `load_balancer_backend_info` field,
        /// not used in new tests.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadBalancer")]
        public virtual LoadBalancerInfo LoadBalancer { get; set; }

        /// <summary>Display information of a specific load balancer backend.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadBalancerBackendInfo")]
        public virtual LoadBalancerBackendInfo LoadBalancerBackendInfo { get; set; }

        /// <summary>Display information of a NAT.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nat")]
        public virtual NatInfo Nat { get; set; }

        /// <summary>Display information of a Google Cloud network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual NetworkInfo Network { get; set; }

        /// <summary>Display information of a layer 7 packet inspection by the firewall.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ngfwPacketInspection")]
        public virtual NgfwPacketInspectionInfo NgfwPacketInspection { get; set; }

        /// <summary>Project ID that contains the configuration this step is validating.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>Display information of a ProxyConnection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("proxyConnection")]
        public virtual ProxyConnectionInfo ProxyConnection { get; set; }

        /// <summary>Display information of a Redis Cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("redisCluster")]
        public virtual RedisClusterInfo RedisCluster { get; set; }

        /// <summary>Display information of a Redis Instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("redisInstance")]
        public virtual RedisInstanceInfo RedisInstance { get; set; }

        /// <summary>Display information of a Compute Engine route.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("route")]
        public virtual RouteInfo Route { get; set; }

        /// <summary>Display information of a Serverless endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverlessEndpoint")]
        public virtual ServerlessEndpointInfo ServerlessEndpoint { get; set; }

        /// <summary>Display information of a serverless public (external) connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverlessExternalConnection")]
        public virtual ServerlessExternalConnectionInfo ServerlessExternalConnection { get; set; }

        /// <summary>
        /// Display information of a Serverless network endpoint group backend. Used only for return traces.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serverlessNeg")]
        public virtual ServerlessNegInfo ServerlessNeg { get; set; }

        /// <summary>Each step is in one of the pre-defined states.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Display information of a Storage Bucket. Used only for return traces.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageBucket")]
        public virtual StorageBucketInfo StorageBucket { get; set; }

        /// <summary>Display information of a step that is redacted due to missing permissions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("viewerPermissionMissingInfo")]
        public virtual ViewerPermissionMissingInfo ViewerPermissionMissingInfo { get; set; }

        /// <summary>Display information of a VPC connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpcConnector")]
        public virtual VpcConnectorInfo VpcConnector { get; set; }

        /// <summary>Display information of a Compute Engine VPN gateway.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpnGateway")]
        public virtual VpnGatewayInfo VpnGateway { get; set; }

        /// <summary>Display information of a Compute Engine VPN tunnel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpnTunnel")]
        public virtual VpnTunnelInfo VpnTunnel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with Storage Bucket.</summary>
    public class StorageBucketInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Cloud Storage Bucket name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bucket")]
        public virtual string Bucket { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for `TestIamPermissions` method.</summary>
    public class TestIamPermissionsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The set of permissions to check for the `resource`. Permissions with wildcards (such as `*` or `storage.*`)
        /// are not allowed. For more information see [IAM
        /// Overview](https://cloud.google.com/iam/docs/overview#permissions).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("permissions")]
        public virtual System.Collections.Generic.IList<string> Permissions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for `TestIamPermissions` method.</summary>
    public class TestIamPermissionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A subset of `TestPermissionsRequest.permissions` that the caller is allowed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("permissions")]
        public virtual System.Collections.Generic.IList<string> Permissions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Trace represents one simulated packet forwarding path. * Each trace contains multiple ordered steps. * Each step
    /// is in a particular state with associated configuration. * State is categorized as final or non-final states. *
    /// Each final state has a reason associated. * Each trace must end with a final state (the last step).
    /// ```
    /// |---------------------Trace----------------------| Step1(State) Step2(State) --- StepN(State(final))
    /// ```
    /// </summary>
    public class Trace : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Derived from the source and destination endpoints definition specified by user request, and validated by the
        /// data plane model. If there are multiple traces starting from different source locations, then the
        /// endpoint_info may be different between traces.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpointInfo")]
        public virtual EndpointInfo EndpointInfo { get; set; }

        /// <summary>
        /// ID of trace. For forward traces, this ID is unique for each trace. For return traces, it matches ID of
        /// associated forward trace. A single forward trace can be associated with none, one or more than one return
        /// trace.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forwardTraceId")]
        public virtual System.Nullable<int> ForwardTraceId { get; set; }

        /// <summary>
        /// A trace of a test contains multiple steps from the initial state to the final state (delivered, dropped,
        /// forwarded, or aborted). The steps are ordered by the processing sequence within the simulated network state
        /// machine. It is critical to preserve the order of the steps and avoid reordering or sorting them.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("steps")]
        public virtual System.Collections.Generic.IList<Step> Steps { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// For display only. Metadata associated with a step that was redacted due to missing permissions.
    /// </summary>
    public class ViewerPermissionMissingInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Types of the resources that the user does not have permission to view.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceTypes")]
        public virtual System.Collections.Generic.IList<string> ResourceTypes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a VPC connector.</summary>
    public class VpcConnectorInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a VPC connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Location in which the VPC connector is deployed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>
        /// URI of a VPC connector. Format: `projects/{project}/locations/{location}/connectors/{connector}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A configuration to generate VPC Flow Logs.</summary>
    public class VpcFlowLogsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The aggregation interval for the logs. Default value is INTERVAL_5_SEC.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aggregationInterval")]
        public virtual string AggregationInterval { get; set; }

        /// <summary>Optional. Configures whether connection logging is enabled for VPC Flow Logs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionLogging")]
        public virtual string ConnectionLogging { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the config was created.</summary>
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
        /// Optional. Determines whether to include cross project annotations in the logs. This field is available only
        /// for organization configurations. If not specified in org configs will be set to
        /// CROSS_PROJECT_METADATA_ENABLED.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crossProjectMetadata")]
        public virtual string CrossProjectMetadata { get; set; }

        /// <summary>
        /// Optional. The user-supplied description of the VPC Flow Logs configuration. Maximum of 512 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Optional. Export filter used to define which VPC Flow Logs should be logged.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("filterExpr")]
        public virtual string FilterExpr { get; set; }

        /// <summary>
        /// Optional. The value of the field must be in (0, 1]. The sampling rate of VPC Flow Logs where 1.0 means all
        /// collected logs are reported. Setting the sampling rate to 0.0 is not allowed. If you want to disable VPC
        /// Flow Logs, use the state field instead. Default value is 1.0.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flowSampling")]
        public virtual System.Nullable<float> FlowSampling { get; set; }

        /// <summary>
        /// Traffic will be logged from the Interconnect Attachment. Format:
        /// projects/{project_id}/regions/{region}/interconnectAttachments/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interconnectAttachment")]
        public virtual string InterconnectAttachment { get; set; }

        /// <summary>Optional. Resource labels to represent user-provided metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Optional. Configures whether all, none or a subset of metadata fields should be added to the reported VPC
        /// flow logs. Default value is INCLUDE_ALL_METADATA.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual string Metadata { get; set; }

        /// <summary>
        /// Optional. Custom metadata fields to include in the reported VPC flow logs. Can only be specified if
        /// "metadata" was set to CUSTOM_METADATA. If empty when "metadata" is CUSTOM_METADATA, only base fields are
        /// exported (matching EXCLUDE_ALL_METADATA).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadataFields")]
        public virtual System.Collections.Generic.IList<string> MetadataFields { get; set; }

        /// <summary>
        /// Identifier. Unique name of the configuration. The name can have one of the following forms: - For
        /// project-level configurations:
        /// `projects/{project_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}` - For
        /// organization-level configurations:
        /// `organizations/{organization_id}/locations/global/vpcFlowLogsConfigs/{vpc_flow_logs_config_id}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Traffic will be logged from VMs, VPN tunnels and Interconnect Attachments within the network. Format:
        /// projects/{project_id}/global/networks/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>
        /// Optional. The state of the VPC Flow Log configuration. Default value is ENABLED. When creating a new
        /// configuration, it must be enabled. Setting state=DISABLED will pause the log generation for this config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Traffic will be logged from VMs within the subnetwork. Format:
        /// projects/{project_id}/regions/{region}/subnetworks/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnet")]
        public virtual string Subnet { get; set; }

        /// <summary>
        /// Output only. Describes the state of the configured target resource for diagnostic purposes.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetResourceState")]
        public virtual string TargetResourceState { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The time the config was updated.</summary>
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

        /// <summary>
        /// Traffic will be logged from the VPN Tunnel. Format: projects/{project_id}/regions/{region}/vpnTunnels/{name}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpnTunnel")]
        public virtual string VpnTunnel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Compute Engine VPN gateway.</summary>
    public class VpnGatewayInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a VPN gateway.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>IP address of the VPN gateway.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// URI of the VPC network where the VPN gateway is configured. Format:
        /// `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Name of a Google Cloud region where this VPN gateway is configured.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>
        /// URI of the VPN gateway. Format: * `projects/{project}/regions/{region}/vpnGateways/{vpn_gateway}` (HA VPN
        /// gateway) * `projects/{project}/regions/{region}/targetVpnGateways/{target_vpn_gateway}` (Classic VPN
        /// gateway)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>
        /// URI of the VPN tunnel associated with the VPN gateway. There may be multiple VPN tunnels configured on a VPN
        /// gateway, and only the one relevant to the test is displayed. Format:
        /// `projects/{project}/regions/{region}/vpnTunnels/{vpn_tunnel}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpnTunnelUri")]
        public virtual string VpnTunnelUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>For display only. Metadata associated with a Compute Engine VPN tunnel.</summary>
    public class VpnTunnelInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of a VPN tunnel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// URI of the VPC network where the VPN tunnel is configured. Format:
        /// `projects/{project}/global/networks/{network}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkUri")]
        public virtual string NetworkUri { get; set; }

        /// <summary>Name of a Google Cloud region where this VPN tunnel is configured.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>
        /// URI of a VPN gateway at remote end of the tunnel. Format: *
        /// `projects/{project}/regions/{region}/vpnGateways/{vpn_gateway}` (GCP HA VPN gateway) *
        /// `projects/{project}/global/peerVpnGateways/{peer_vpn_gateway}` (GCP peer VPN gateway)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("remoteGateway")]
        public virtual string RemoteGateway { get; set; }

        /// <summary>Remote VPN gateway's IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("remoteGatewayIp")]
        public virtual string RemoteGatewayIp { get; set; }

        /// <summary>Type of the routing policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("routingType")]
        public virtual string RoutingType { get; set; }

        /// <summary>
        /// URI of the VPN gateway at local end of the tunnel. Format: *
        /// `projects/{project}/regions/{region}/vpnGateways/{vpn_gateway}` (HA VPN gateway) *
        /// `projects/{project}/regions/{region}/targetVpnGateways/{target_vpn_gateway}` (Classic VPN gateway)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceGateway")]
        public virtual string SourceGateway { get; set; }

        /// <summary>Local VPN gateway's IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceGatewayIp")]
        public virtual string SourceGatewayIp { get; set; }

        /// <summary>
        /// URI of the VPN tunnel. Format: `projects/{project}/regions/{region}/vpnTunnels/{vpn_tunnel}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing WebPath resource.</summary>
    public class WebPath : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the WebPath was created.</summary>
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

        /// <summary>Output only. Web monitoring target.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destination")]
        public virtual string Destination { get; set; }

        /// <summary>Output only. Geographical location of the destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationGeoLocation")]
        public virtual GeoLocation DestinationGeoLocation { get; set; }

        /// <summary>Output only. Display name of the WebPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. Monitoring interval.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interval")]
        public virtual object Interval { get; set; }

        /// <summary>Output only. Is monitoring enabled for the WebPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringEnabled")]
        public virtual System.Nullable<bool> MonitoringEnabled { get; set; }

        /// <summary>Output only. Display name of the monitoring policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringPolicyDisplayName")]
        public virtual string MonitoringPolicyDisplayName { get; set; }

        /// <summary>Output only. ID of the monitoring policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringPolicyId")]
        public virtual string MonitoringPolicyId { get; set; }

        /// <summary>Output only. The monitoring status of the WebPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringStatus")]
        public virtual string MonitoringStatus { get; set; }

        /// <summary>
        /// Identifier. Name of the resource. Format:
        /// `projects/{project}/locations/{location}/networkMonitoringProviders/{network_monitoring_provider}/webPaths/{web_path}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. The provider tags of the web path.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerTags")]
        public virtual System.Collections.Generic.IList<ProviderTag> ProviderTags { get; set; }

        /// <summary>Output only. Link to provider's UI; link shows the WebPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerUiUri")]
        public virtual string ProviderUiUri { get; set; }

        /// <summary>Output only. Provider's UUID of the related NetworkPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relatedNetworkPathId")]
        public virtual string RelatedNetworkPathId { get; set; }

        /// <summary>Output only. ID of the source MonitoringPoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceMonitoringPointId")]
        public virtual string SourceMonitoringPointId { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The time the WebPath was updated.</summary>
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

        /// <summary>Output only. The workflow type of the WebPath.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowType")]
        public virtual string WorkflowType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
