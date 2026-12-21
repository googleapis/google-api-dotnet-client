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

namespace Google.Apis.Container.v1beta1
{
    /// <summary>The Container Service.</summary>
    public class ContainerService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1beta1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public ContainerService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public ContainerService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://container.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://container.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "container";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Kubernetes Engine API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";

            /// <summary>
            /// See, edit, configure, and delete your Google Kubernetes Engine data and see the email address for your
            /// Google Account
            /// </summary>
            public static string Container = "https://www.googleapis.com/auth/container";

            /// <summary>See your Google Kubernetes Engine data and the email address of your Google Account</summary>
            public static string ContainerReadOnly = "https://www.googleapis.com/auth/container.read-only";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Kubernetes Engine API.</summary>
        public static class ScopeConstants
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public const string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";

            /// <summary>
            /// See, edit, configure, and delete your Google Kubernetes Engine data and see the email address for your
            /// Google Account
            /// </summary>
            public const string Container = "https://www.googleapis.com/auth/container";

            /// <summary>See your Google Kubernetes Engine data and the email address of your Google Account</summary>
            public const string ContainerReadOnly = "https://www.googleapis.com/auth/container.read-only";
        }

        /// <summary>Gets the Projects resource.</summary>
        public virtual ProjectsResource Projects { get; }
    }

    /// <summary>A base abstract class for Container requests.</summary>
    public abstract class ContainerBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new ContainerBaseServiceRequest instance.</summary>
        protected ContainerBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes Container parameter list.</summary>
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
            Aggregated = new AggregatedResource(service);
            Locations = new LocationsResource(service);
            Zones = new ZonesResource(service);
        }

        /// <summary>Gets the Aggregated resource.</summary>
        public virtual AggregatedResource Aggregated { get; }

        /// <summary>The "aggregated" collection of methods.</summary>
        public class AggregatedResource
        {
            private const string Resource = "aggregated";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public AggregatedResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                UsableSubnetworks = new UsableSubnetworksResource(service);
            }

            /// <summary>Gets the UsableSubnetworks resource.</summary>
            public virtual UsableSubnetworksResource UsableSubnetworks { get; }

            /// <summary>The "usableSubnetworks" collection of methods.</summary>
            public class UsableSubnetworksResource
            {
                private const string Resource = "usableSubnetworks";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public UsableSubnetworksResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Lists subnetworks that can be used for creating clusters in a project.</summary>
                /// <param name="parent">
                /// Required. The parent project where subnetworks are usable. Specified in the format `projects/*`.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists subnetworks that can be used for creating clusters in a project.</summary>
                public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListUsableSubnetworksResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent project where subnetworks are usable. Specified in the format `projects/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Filtering currently only supports equality on the networkProjectId and must be in the form:
                    /// "networkProjectId=[PROJECTID]", where `networkProjectId` is the project which owns the listed
                    /// subnetworks. This defaults to the parent project ID.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// The max number of results per page that should be returned. If the number of available results
                    /// is larger than `page_size`, a `next_page_token` is returned which can be used to get the next
                    /// page of results in subsequent requests. Acceptable values are 0 to 500, inclusive. (Default:
                    /// 500)
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Specifies a page token to use. Set this to the nextPageToken returned by previous list requests
                    /// to get the next page of results.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/aggregated/usableSubnetworks";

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
                            Pattern = @"^projects/[^/]+$",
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
                AcceleratorNetworkProfiles = new AcceleratorNetworkProfilesResource(service);
                Clusters = new ClustersResource(service);
                Operations = new OperationsResource(service);
            }

            /// <summary>Gets the AcceleratorNetworkProfiles resource.</summary>
            public virtual AcceleratorNetworkProfilesResource AcceleratorNetworkProfiles { get; }

            /// <summary>The "acceleratorNetworkProfiles" collection of methods.</summary>
            public class AcceleratorNetworkProfilesResource
            {
                private const string Resource = "acceleratorNetworkProfiles";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public AcceleratorNetworkProfilesResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>
                /// Creates a new AcceleratorNetworkProfile. The name of the profile must be unique within the specified
                /// location, even across different clusters.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The parent resource in which this profile will be created. Format:
                /// projects/{project}/locations/{location}
                /// </param>
                public virtual CreateRequest Create(Google.Apis.Container.v1beta1.Data.AcceleratorNetworkProfile body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>
                /// Creates a new AcceleratorNetworkProfile. The name of the profile must be unique within the specified
                /// location, even across different clusters.
                /// </summary>
                public class CreateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.AcceleratorNetworkProfile body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource in which this profile will be created. Format:
                    /// projects/{project}/locations/{location}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Required. The ID to use for the AcceleratorNetworkProfile, which will become the final component
                    /// of the profile's resource name. This ID must be unique within the project and location across
                    /// all clusters.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("acceleratorNetworkProfileId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string AcceleratorNetworkProfileId { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.AcceleratorNetworkProfile Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/acceleratorNetworkProfiles";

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
                        RequestParameters.Add("acceleratorNetworkProfileId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "acceleratorNetworkProfileId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a specific AcceleratorNetworkProfile.</summary>
                /// <param name="name">
                /// Required. The name of the AcceleratorNetworkProfile to delete. Format:
                /// projects/{project}/locations/{location}/acceleratorNetworkProfiles/{accelerator_network_profile}
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a specific AcceleratorNetworkProfile.</summary>
                public class DeleteRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the AcceleratorNetworkProfile to delete. Format:
                    /// projects/{project}/locations/{location}/acceleratorNetworkProfiles/{accelerator_network_profile}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/acceleratorNetworkProfiles/[^/]+$",
                        });
                    }
                }

                /// <summary>Gets the details of a specific AcceleratorNetworkProfile.</summary>
                /// <param name="name">
                /// Required. The name of the AcceleratorNetworkProfile to retrieve. Format:
                /// projects/{project}/locations/{location}/acceleratorNetworkProfiles/{accelerator_network_profile}
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets the details of a specific AcceleratorNetworkProfile.</summary>
                public class GetRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.AcceleratorNetworkProfile>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the AcceleratorNetworkProfile to retrieve. Format:
                    /// projects/{project}/locations/{location}/acceleratorNetworkProfiles/{accelerator_network_profile}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/acceleratorNetworkProfiles/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists all AcceleratorNetworkProfiles in a given project and location.</summary>
                /// <param name="parent">
                /// Required. The parent resource in which to list the profiles. Format:
                /// projects/{project}/locations/{location}
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists all AcceleratorNetworkProfiles in a given project and location.</summary>
                public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListAcceleratorNetworkProfilesResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource in which to list the profiles. Format:
                    /// projects/{project}/locations/{location}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. The maximum number of profiles to return. The service may return fewer than this
                    /// value. If unspecified, at most 50 profiles will be returned. The maximum value is 1000; values
                    /// above 1000 will be coerced to 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. A page token, received from a previous `ListAcceleratorNetworkProfiles` call.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/acceleratorNetworkProfiles";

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

            /// <summary>Gets the Clusters resource.</summary>
            public virtual ClustersResource Clusters { get; }

            /// <summary>The "clusters" collection of methods.</summary>
            public class ClustersResource
            {
                private const string Resource = "clusters";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public ClustersResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    NodePools = new NodePoolsResource(service);
                    WellKnown = new WellKnownResource(service);
                }

                /// <summary>Gets the NodePools resource.</summary>
                public virtual NodePoolsResource NodePools { get; }

                /// <summary>The "nodePools" collection of methods.</summary>
                public class NodePoolsResource
                {
                    private const string Resource = "nodePools";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public NodePoolsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>
                    /// CompleteNodePoolUpgrade will signal an on-going node pool upgrade to complete.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool id) of the node pool to complete upgrade.
                    /// Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual CompleteUpgradeRequest CompleteUpgrade(Google.Apis.Container.v1beta1.Data.CompleteNodePoolUpgradeRequest body, string name)
                    {
                        return new CompleteUpgradeRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// CompleteNodePoolUpgrade will signal an on-going node pool upgrade to complete.
                    /// </summary>
                    public class CompleteUpgradeRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Empty>
                    {
                        /// <summary>Constructs a new CompleteUpgrade request.</summary>
                        public CompleteUpgradeRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CompleteNodePoolUpgradeRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node pool to complete upgrade.
                        /// Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.CompleteNodePoolUpgradeRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "completeUpgrade";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:completeUpgrade";

                        /// <summary>Initializes CompleteUpgrade parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Creates a node pool for a cluster.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// The parent (project, location, cluster name) where the node pool will be created. Specified in
                    /// the format `projects/*/locations/*/clusters/*`.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.Container.v1beta1.Data.CreateNodePoolRequest body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a node pool for a cluster.</summary>
                    public class CreateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CreateNodePoolRequest body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// The parent (project, location, cluster name) where the node pool will be created. Specified
                        /// in the format `projects/*/locations/*/clusters/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.CreateNodePoolRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/nodePools";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Deletes a node pool from a cluster.</summary>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool id) of the node pool to delete. Specified in the
                    /// format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a node pool from a cluster.</summary>
                    public class DeleteRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node pool to delete. Specified in
                        /// the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                        /// field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ClusterId { get; set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool to delete. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string NodePoolId { get; set; }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ProjectId { get; set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Zone { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetch upgrade information of a specific node pool.</summary>
                    /// <param name="name">
                    /// Required. The name (project, location, cluster, node pool) of the node pool to get. Specified in
                    /// the format `projects/*/locations/*/clusters/*/nodePools/*` or
                    /// `projects/*/zones/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual FetchNodePoolUpgradeInfoRequest FetchNodePoolUpgradeInfo(string name)
                    {
                        return new FetchNodePoolUpgradeInfoRequest(this.service, name);
                    }

                    /// <summary>Fetch upgrade information of a specific node pool.</summary>
                    public class FetchNodePoolUpgradeInfoRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.NodePoolUpgradeInfo>
                    {
                        /// <summary>Constructs a new FetchNodePoolUpgradeInfo request.</summary>
                        public FetchNodePoolUpgradeInfoRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name (project, location, cluster, node pool) of the node pool to get.
                        /// Specified in the format `projects/*/locations/*/clusters/*/nodePools/*` or
                        /// `projects/*/zones/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>API request version that initiates this operation.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("version", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Version { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchNodePoolUpgradeInfo";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:fetchNodePoolUpgradeInfo";

                        /// <summary>Initializes FetchNodePoolUpgradeInfo parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                            RequestParameters.Add("version", new Google.Apis.Discovery.Parameter
                            {
                                Name = "version",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Retrieves the requested node pool.</summary>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool id) of the node pool to get. Specified in the
                    /// format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Retrieves the requested node pool.</summary>
                    public class GetRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.NodePool>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node pool to get. Specified in
                        /// the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                        /// field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ClusterId { get; set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool. This field has been deprecated and replaced by the
                        /// name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string NodePoolId { get; set; }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ProjectId { get; set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Zone { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Lists the node pools for a cluster.</summary>
                    /// <param name="parent">
                    /// The parent (project, location, cluster name) where the node pools will be listed. Specified in
                    /// the format `projects/*/locations/*/clusters/*`.
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists the node pools for a cluster.</summary>
                    public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListNodePoolsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// The parent (project, location, cluster name) where the node pools will be listed. Specified
                        /// in the format `projects/*/locations/*/clusters/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the
                        /// parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ClusterId { get; set; }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ProjectId { get; set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Zone { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/nodePools";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>
                    /// Rolls back a previously Aborted or Failed NodePool upgrade. This makes no changes if the last
                    /// upgrade successfully completed.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool id) of the node poll to rollback upgrade.
                    /// Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual RollbackRequest Rollback(Google.Apis.Container.v1beta1.Data.RollbackNodePoolUpgradeRequest body, string name)
                    {
                        return new RollbackRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Rolls back a previously Aborted or Failed NodePool upgrade. This makes no changes if the last
                    /// upgrade successfully completed.
                    /// </summary>
                    public class RollbackRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Rollback request.</summary>
                        public RollbackRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.RollbackNodePoolUpgradeRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node poll to rollback upgrade.
                        /// Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.RollbackNodePoolUpgradeRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "rollback";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:rollback";

                        /// <summary>Initializes Rollback parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Sets the autoscaling settings of a specific node pool.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool) of the node pool to set autoscaler settings.
                    /// Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual SetAutoscalingRequest SetAutoscaling(Google.Apis.Container.v1beta1.Data.SetNodePoolAutoscalingRequest body, string name)
                    {
                        return new SetAutoscalingRequest(this.service, body, name);
                    }

                    /// <summary>Sets the autoscaling settings of a specific node pool.</summary>
                    public class SetAutoscalingRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new SetAutoscaling request.</summary>
                        public SetAutoscalingRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNodePoolAutoscalingRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool) of the node pool to set autoscaler
                        /// settings. Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.SetNodePoolAutoscalingRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "setAutoscaling";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:setAutoscaling";

                        /// <summary>Initializes SetAutoscaling parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Sets the NodeManagement options for a node pool.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool id) of the node pool to set management
                    /// properties. Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual SetManagementRequest SetManagement(Google.Apis.Container.v1beta1.Data.SetNodePoolManagementRequest body, string name)
                    {
                        return new SetManagementRequest(this.service, body, name);
                    }

                    /// <summary>Sets the NodeManagement options for a node pool.</summary>
                    public class SetManagementRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new SetManagement request.</summary>
                        public SetManagementRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNodePoolManagementRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node pool to set management
                        /// properties. Specified in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.SetNodePoolManagementRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "setManagement";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:setManagement";

                        /// <summary>Initializes SetManagement parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// SetNodePoolSizeRequest sets the size of a node pool. The new size will be used for all replicas,
                    /// including future replicas created by modifying NodePool.locations.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool id) of the node pool to set size. Specified in
                    /// the format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual SetSizeRequest SetSize(Google.Apis.Container.v1beta1.Data.SetNodePoolSizeRequest body, string name)
                    {
                        return new SetSizeRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// SetNodePoolSizeRequest sets the size of a node pool. The new size will be used for all replicas,
                    /// including future replicas created by modifying NodePool.locations.
                    /// </summary>
                    public class SetSizeRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new SetSize request.</summary>
                        public SetSizeRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNodePoolSizeRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node pool to set size. Specified
                        /// in the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.SetNodePoolSizeRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "setSize";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:setSize";

                        /// <summary>Initializes SetSize parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Updates the version and/or image type of a specific node pool.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// The name (project, location, cluster, node pool) of the node pool to update. Specified in the
                    /// format `projects/*/locations/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual UpdateRequest Update(Google.Apis.Container.v1beta1.Data.UpdateNodePoolRequest body, string name)
                    {
                        return new UpdateRequest(this.service, body, name);
                    }

                    /// <summary>Updates the version and/or image type of a specific node pool.</summary>
                    public class UpdateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Update request.</summary>
                        public UpdateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.UpdateNodePoolRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// The name (project, location, cluster, node pool) of the node pool to update. Specified in
                        /// the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.UpdateNodePoolRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "update";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PUT";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}";

                        /// <summary>Initializes Update parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                        }
                    }
                }

                /// <summary>Gets the WellKnown resource.</summary>
                public virtual WellKnownResource WellKnown { get; }

                /// <summary>The "well-known" collection of methods.</summary>
                public class WellKnownResource
                {
                    private const string Resource = "wellKnown";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public WellKnownResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>
                    /// Gets the OIDC discovery document for the cluster. See the [OpenID Connect Discovery 1.0
                    /// specification](https://openid.net/specs/openid-connect-discovery-1_0.html) for details.
                    /// </summary>
                    /// <param name="parent">
                    /// The cluster (project, location, cluster name) to get the discovery document for. Specified in
                    /// the format `projects/*/locations/*/clusters/*`.
                    /// </param>
                    public virtual GetOpenidConfigurationRequest GetOpenidConfiguration(string parent)
                    {
                        return new GetOpenidConfigurationRequest(this.service, parent);
                    }

                    /// <summary>
                    /// Gets the OIDC discovery document for the cluster. See the [OpenID Connect Discovery 1.0
                    /// specification](https://openid.net/specs/openid-connect-discovery-1_0.html) for details.
                    /// </summary>
                    public class GetOpenidConfigurationRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.GetOpenIDConfigResponse>
                    {
                        /// <summary>Constructs a new GetOpenidConfiguration request.</summary>
                        public GetOpenidConfigurationRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// The cluster (project, location, cluster name) to get the discovery document for. Specified
                        /// in the format `projects/*/locations/*/clusters/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "getOpenid-configuration";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/.well-known/openid-configuration";

                        /// <summary>Initializes GetOpenidConfiguration parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                            });
                        }
                    }
                }

                /// <summary>
                /// Checks the cluster compatibility with Autopilot mode, and returns a list of compatibility issues.
                /// </summary>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to retrieve. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual CheckAutopilotCompatibilityRequest CheckAutopilotCompatibility(string name)
                {
                    return new CheckAutopilotCompatibilityRequest(this.service, name);
                }

                /// <summary>
                /// Checks the cluster compatibility with Autopilot mode, and returns a list of compatibility issues.
                /// </summary>
                public class CheckAutopilotCompatibilityRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.CheckAutopilotCompatibilityResponse>
                {
                    /// <summary>Constructs a new CheckAutopilotCompatibility request.</summary>
                    public CheckAutopilotCompatibilityRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to retrieve. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "checkAutopilotCompatibility";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:checkAutopilotCompatibility";

                    /// <summary>Initializes CheckAutopilotCompatibility parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// CompleteControlPlaneUpgrade completes the rollback-safe upgrade by performing the step two upgrade
                /// for a specific cluster.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to complete upgrade. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual CompleteControlPlaneUpgradeRequest CompleteControlPlaneUpgrade(Google.Apis.Container.v1beta1.Data.CompleteControlPlaneUpgradeRequest body, string name)
                {
                    return new CompleteControlPlaneUpgradeRequest(this.service, body, name);
                }

                /// <summary>
                /// CompleteControlPlaneUpgrade completes the rollback-safe upgrade by performing the step two upgrade
                /// for a specific cluster.
                /// </summary>
                public class CompleteControlPlaneUpgradeRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new CompleteControlPlaneUpgrade request.</summary>
                    public CompleteControlPlaneUpgradeRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CompleteControlPlaneUpgradeRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to complete upgrade. Specified in the
                    /// format `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CompleteControlPlaneUpgradeRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "completeControlPlaneUpgrade";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:completeControlPlaneUpgrade";

                    /// <summary>Initializes CompleteControlPlaneUpgrade parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Completes master IP rotation.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster name) of the cluster to complete IP rotation. Specified in the
                /// format `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual CompleteIpRotationRequest CompleteIpRotation(Google.Apis.Container.v1beta1.Data.CompleteIPRotationRequest body, string name)
                {
                    return new CompleteIpRotationRequest(this.service, body, name);
                }

                /// <summary>Completes master IP rotation.</summary>
                public class CompleteIpRotationRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new CompleteIpRotation request.</summary>
                    public CompleteIpRotationRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CompleteIPRotationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster name) of the cluster to complete IP rotation. Specified in
                    /// the format `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CompleteIPRotationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "completeIpRotation";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:completeIpRotation";

                    /// <summary>Initializes CompleteIpRotation parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Creates a cluster, consisting of the specified number and type of Google Compute Engine instances.
                /// By default, the cluster is created in the project's [default
                /// network](https://cloud.google.com/compute/docs/networks-and-firewalls#networks). One firewall is
                /// added for the cluster. After cluster creation, the kubelet creates routes for each node to allow the
                /// containers on that node to communicate with all other instances in the cluster. Finally, an entry is
                /// added to the project's global metadata indicating which CIDR range the cluster is using.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// The parent (project and location) where the cluster will be created. Specified in the format
                /// `projects/*/locations/*`.
                /// </param>
                public virtual CreateRequest Create(Google.Apis.Container.v1beta1.Data.CreateClusterRequest body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>
                /// Creates a cluster, consisting of the specified number and type of Google Compute Engine instances.
                /// By default, the cluster is created in the project's [default
                /// network](https://cloud.google.com/compute/docs/networks-and-firewalls#networks). One firewall is
                /// added for the cluster. After cluster creation, the kubelet creates routes for each node to allow the
                /// containers on that node to communicate with all other instances in the cluster. Finally, an entry is
                /// added to the project's global metadata indicating which CIDR range the cluster is using.
                /// </summary>
                public class CreateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CreateClusterRequest body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The parent (project and location) where the cluster will be created. Specified in the format
                    /// `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CreateClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/clusters";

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
                    }
                }

                /// <summary>
                /// Deletes the cluster, including the Kubernetes endpoint and all worker nodes. Firewalls and routes
                /// that were configured during cluster creation are also deleted. Other Google Compute Engine resources
                /// that might be in use by the cluster, such as load balancer resources, are not deleted if they
                /// weren't present when the cluster was initially created.
                /// </summary>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to delete. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>
                /// Deletes the cluster, including the Kubernetes endpoint and all worker nodes. Firewalls and routes
                /// that were configured during cluster creation are also deleted. Other Google Compute Engine resources
                /// that might be in use by the cluster, such as load balancer resources, are not deleted if they
                /// weren't present when the cluster was initially created.
                /// </summary>
                public class DeleteRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to delete. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to delete. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ClusterId { get; set; }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ProjectId { get; set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Zone { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Fetch upgrade information of a specific cluster.</summary>
                /// <param name="name">
                /// Required. The name (project, location, cluster) of the cluster to get. Specified in the format
                /// `projects/*/locations/*/clusters/*` or `projects/*/zones/*/clusters/*`.
                /// </param>
                public virtual FetchClusterUpgradeInfoRequest FetchClusterUpgradeInfo(string name)
                {
                    return new FetchClusterUpgradeInfoRequest(this.service, name);
                }

                /// <summary>Fetch upgrade information of a specific cluster.</summary>
                public class FetchClusterUpgradeInfoRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ClusterUpgradeInfo>
                {
                    /// <summary>Constructs a new FetchClusterUpgradeInfo request.</summary>
                    public FetchClusterUpgradeInfoRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name (project, location, cluster) of the cluster to get. Specified in the format
                    /// `projects/*/locations/*/clusters/*` or `projects/*/zones/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>API request version that initiates this operation.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("version", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Version { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "fetchClusterUpgradeInfo";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:fetchClusterUpgradeInfo";

                    /// <summary>Initializes FetchClusterUpgradeInfo parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                        RequestParameters.Add("version", new Google.Apis.Discovery.Parameter
                        {
                            Name = "version",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets the details for a specific cluster.</summary>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to retrieve. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets the details for a specific cluster.</summary>
                public class GetRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Cluster>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to retrieve. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to retrieve. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ClusterId { get; set; }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ProjectId { get; set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Zone { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets the public component of the cluster signing keys in JSON Web Key format.</summary>
                /// <param name="parent">
                /// The cluster (project, location, cluster name) to get keys for. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual GetJwksRequest GetJwks(string parent)
                {
                    return new GetJwksRequest(this.service, parent);
                }

                /// <summary>Gets the public component of the cluster signing keys in JSON Web Key format.</summary>
                public class GetJwksRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.GetJSONWebKeysResponse>
                {
                    /// <summary>Constructs a new GetJwks request.</summary>
                    public GetJwksRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// The cluster (project, location, cluster name) to get keys for. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "getJwks";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/jwks";

                    /// <summary>Initializes GetJwks parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists all clusters owned by a project in either the specified zone or all zones.</summary>
                /// <param name="parent">
                /// The parent (project and location) where the clusters will be listed. Specified in the format
                /// `projects/*/locations/*`. Location "-" matches all zones and all regions.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists all clusters owned by a project in either the specified zone or all zones.</summary>
                public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListClustersResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// The parent (project and location) where the clusters will be listed. Specified in the format
                    /// `projects/*/locations/*`. Location "-" matches all zones and all regions.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ProjectId { get; set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides, or
                    /// "-" for all zones. This field has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Zone { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/clusters";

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
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Sets the addons for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to set addons. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetAddonsRequest SetAddons(Google.Apis.Container.v1beta1.Data.SetAddonsConfigRequest body, string name)
                {
                    return new SetAddonsRequest(this.service, body, name);
                }

                /// <summary>Sets the addons for a specific cluster.</summary>
                public class SetAddonsRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetAddons request.</summary>
                    public SetAddonsRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetAddonsConfigRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to set addons. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetAddonsConfigRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setAddons";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setAddons";

                    /// <summary>Initializes SetAddons parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Enables or disables the ABAC authorization mechanism on a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster name) of the cluster to set legacy abac. Specified in the
                /// format `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetLegacyAbacRequest SetLegacyAbac(Google.Apis.Container.v1beta1.Data.SetLegacyAbacRequest body, string name)
                {
                    return new SetLegacyAbacRequest(this.service, body, name);
                }

                /// <summary>Enables or disables the ABAC authorization mechanism on a cluster.</summary>
                public class SetLegacyAbacRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetLegacyAbac request.</summary>
                    public SetLegacyAbacRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLegacyAbacRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster name) of the cluster to set legacy abac. Specified in the
                    /// format `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLegacyAbacRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setLegacyAbac";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setLegacyAbac";

                    /// <summary>Initializes SetLegacyAbac parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Sets the locations for a specific cluster. Deprecated. Use
                /// [projects.locations.clusters.update](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1beta1/projects.locations.clusters/update)
                /// instead.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to set locations. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetLocationsRequest SetLocations(Google.Apis.Container.v1beta1.Data.SetLocationsRequest body, string name)
                {
                    return new SetLocationsRequest(this.service, body, name);
                }

                /// <summary>
                /// Sets the locations for a specific cluster. Deprecated. Use
                /// [projects.locations.clusters.update](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1beta1/projects.locations.clusters/update)
                /// instead.
                /// </summary>
                public class SetLocationsRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetLocations request.</summary>
                    public SetLocationsRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLocationsRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to set locations. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLocationsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setLocations";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setLocations";

                    /// <summary>Initializes SetLocations parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Sets the logging service for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to set logging. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetLoggingRequest SetLogging(Google.Apis.Container.v1beta1.Data.SetLoggingServiceRequest body, string name)
                {
                    return new SetLoggingRequest(this.service, body, name);
                }

                /// <summary>Sets the logging service for a specific cluster.</summary>
                public class SetLoggingRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetLogging request.</summary>
                    public SetLoggingRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLoggingServiceRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to set logging. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLoggingServiceRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setLogging";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setLogging";

                    /// <summary>Initializes SetLogging parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Sets the maintenance policy for a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster name) of the cluster to set maintenance policy. Specified in
                /// the format `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetMaintenancePolicyRequest SetMaintenancePolicy(Google.Apis.Container.v1beta1.Data.SetMaintenancePolicyRequest body, string name)
                {
                    return new SetMaintenancePolicyRequest(this.service, body, name);
                }

                /// <summary>Sets the maintenance policy for a cluster.</summary>
                public class SetMaintenancePolicyRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetMaintenancePolicy request.</summary>
                    public SetMaintenancePolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetMaintenancePolicyRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster name) of the cluster to set maintenance policy. Specified
                    /// in the format `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetMaintenancePolicyRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setMaintenancePolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setMaintenancePolicy";

                    /// <summary>Initializes SetMaintenancePolicy parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Sets master auth materials. Currently supports changing the admin password or a specific cluster,
                /// either via password generation or explicitly setting the password.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to set auth. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetMasterAuthRequest SetMasterAuth(Google.Apis.Container.v1beta1.Data.SetMasterAuthRequest body, string name)
                {
                    return new SetMasterAuthRequest(this.service, body, name);
                }

                /// <summary>
                /// Sets master auth materials. Currently supports changing the admin password or a specific cluster,
                /// either via password generation or explicitly setting the password.
                /// </summary>
                public class SetMasterAuthRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetMasterAuth request.</summary>
                    public SetMasterAuthRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetMasterAuthRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to set auth. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetMasterAuthRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setMasterAuth";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setMasterAuth";

                    /// <summary>Initializes SetMasterAuth parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Sets the monitoring service for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to set monitoring. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetMonitoringRequest SetMonitoring(Google.Apis.Container.v1beta1.Data.SetMonitoringServiceRequest body, string name)
                {
                    return new SetMonitoringRequest(this.service, body, name);
                }

                /// <summary>Sets the monitoring service for a specific cluster.</summary>
                public class SetMonitoringRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetMonitoring request.</summary>
                    public SetMonitoringRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetMonitoringServiceRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to set monitoring. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetMonitoringServiceRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setMonitoring";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setMonitoring";

                    /// <summary>Initializes SetMonitoring parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Enables or disables Network Policy for a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster name) of the cluster to set networking policy. Specified in the
                /// format `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetNetworkPolicyRequest SetNetworkPolicy(Google.Apis.Container.v1beta1.Data.SetNetworkPolicyRequest body, string name)
                {
                    return new SetNetworkPolicyRequest(this.service, body, name);
                }

                /// <summary>Enables or disables Network Policy for a cluster.</summary>
                public class SetNetworkPolicyRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetNetworkPolicy request.</summary>
                    public SetNetworkPolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNetworkPolicyRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster name) of the cluster to set networking policy. Specified in
                    /// the format `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetNetworkPolicyRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setNetworkPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setNetworkPolicy";

                    /// <summary>Initializes SetNetworkPolicy parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Sets labels on a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster name) of the cluster to set labels. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual SetResourceLabelsRequest SetResourceLabels(Google.Apis.Container.v1beta1.Data.SetLabelsRequest body, string name)
                {
                    return new SetResourceLabelsRequest(this.service, body, name);
                }

                /// <summary>Sets labels on a cluster.</summary>
                public class SetResourceLabelsRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetResourceLabels request.</summary>
                    public SetResourceLabelsRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLabelsRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster name) of the cluster to set labels. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLabelsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setResourceLabels";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:setResourceLabels";

                    /// <summary>Initializes SetResourceLabels parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Starts master IP rotation.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster name) of the cluster to start IP rotation. Specified in the
                /// format `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual StartIpRotationRequest StartIpRotation(Google.Apis.Container.v1beta1.Data.StartIPRotationRequest body, string name)
                {
                    return new StartIpRotationRequest(this.service, body, name);
                }

                /// <summary>Starts master IP rotation.</summary>
                public class StartIpRotationRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new StartIpRotation request.</summary>
                    public StartIpRotationRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.StartIPRotationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster name) of the cluster to start IP rotation. Specified in the
                    /// format `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.StartIPRotationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "startIpRotation";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:startIpRotation";

                    /// <summary>Initializes StartIpRotation parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Updates the settings for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to update. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual UpdateRequest Update(Google.Apis.Container.v1beta1.Data.UpdateClusterRequest body, string name)
                {
                    return new UpdateRequest(this.service, body, name);
                }

                /// <summary>Updates the settings for a specific cluster.</summary>
                public class UpdateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Update request.</summary>
                    public UpdateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.UpdateClusterRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to update. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.UpdateClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "update";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PUT";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

                    /// <summary>Initializes Update parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Updates the master for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to update. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual UpdateMasterRequest UpdateMaster(Google.Apis.Container.v1beta1.Data.UpdateMasterRequest body, string name)
                {
                    return new UpdateMasterRequest(this.service, body, name);
                }

                /// <summary>Updates the master for a specific cluster.</summary>
                public class UpdateMasterRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new UpdateMaster request.</summary>
                    public UpdateMasterRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.UpdateMasterRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to update. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.UpdateMasterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "updateMaster";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:updateMaster";

                    /// <summary>Initializes UpdateMaster parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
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

                /// <summary>Cancels the specified operation.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, operation id) of the operation to cancel. Specified in the format
                /// `projects/*/locations/*/operations/*`.
                /// </param>
                public virtual CancelRequest Cancel(Google.Apis.Container.v1beta1.Data.CancelOperationRequest body, string name)
                {
                    return new CancelRequest(this.service, body, name);
                }

                /// <summary>Cancels the specified operation.</summary>
                public class CancelRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Empty>
                {
                    /// <summary>Constructs a new Cancel request.</summary>
                    public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CancelOperationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, operation id) of the operation to cancel. Specified in the format
                    /// `projects/*/locations/*/operations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CancelOperationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "cancel";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:cancel";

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

                /// <summary>Gets the specified operation.</summary>
                /// <param name="name">
                /// The name (project, location, operation id) of the operation to get. Specified in the format
                /// `projects/*/locations/*/operations/*`.
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets the specified operation.</summary>
                public class GetRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, operation id) of the operation to get. Specified in the format
                    /// `projects/*/locations/*/operations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Deprecated. The server-assigned `name` of the operation. This field has been deprecated and
                    /// replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("operationId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OperationId { get; set; }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ProjectId { get; set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Zone { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                        RequestParameters.Add("operationId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "operationId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Lists all operations in a project in the specified zone or all zones.</summary>
                /// <param name="parent">
                /// The parent (project and location) where the operations will be listed. Specified in the format
                /// `projects/*/locations/*`. Location "-" matches all zones and all regions.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists all operations in a project in the specified zone or all zones.</summary>
                public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListOperationsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// The parent (project and location) where the operations will be listed. Specified in the format
                    /// `projects/*/locations/*`. Location "-" matches all zones and all regions.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ProjectId { get; set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) to return operations for, or `-`
                    /// for all zones. This field has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Zone { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/operations";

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
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }

            /// <summary>Returns configuration info about the Google Kubernetes Engine service.</summary>
            /// <param name="name">
            /// The name (project and location) of the server config to get, specified in the format
            /// `projects/*/locations/*`.
            /// </param>
            public virtual GetServerConfigRequest GetServerConfig(string name)
            {
                return new GetServerConfigRequest(this.service, name);
            }

            /// <summary>Returns configuration info about the Google Kubernetes Engine service.</summary>
            public class GetServerConfigRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ServerConfig>
            {
                /// <summary>Constructs a new GetServerConfig request.</summary>
                public GetServerConfigRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// The name (project and location) of the server config to get, specified in the format
                /// `projects/*/locations/*`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string ProjectId { get; set; }

                /// <summary>
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) to return operations for. This field
                /// has been deprecated and replaced by the name field.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Zone { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "getServerConfig";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta1/{+name}/serverConfig";

                /// <summary>Initializes GetServerConfig parameter list.</summary>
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
                    RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "projectId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                    {
                        Name = "zone",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Fetches locations that offer Google Kubernetes Engine.</summary>
            /// <param name="parent">
            /// Required. Contains the name of the resource requested. Specified in the format `projects/*`.
            /// </param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>Fetches locations that offer Google Kubernetes Engine.</summary>
            public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListLocationsResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>
                /// Required. Contains the name of the resource requested. Specified in the format `projects/*`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta1/{+parent}/locations";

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
                        Pattern = @"^projects/[^/]+$",
                    });
                }
            }
        }

        /// <summary>Gets the Zones resource.</summary>
        public virtual ZonesResource Zones { get; }

        /// <summary>The "zones" collection of methods.</summary>
        public class ZonesResource
        {
            private const string Resource = "zones";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ZonesResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                Clusters = new ClustersResource(service);
                Operations = new OperationsResource(service);
            }

            /// <summary>Gets the Clusters resource.</summary>
            public virtual ClustersResource Clusters { get; }

            /// <summary>The "clusters" collection of methods.</summary>
            public class ClustersResource
            {
                private const string Resource = "clusters";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public ClustersResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    NodePools = new NodePoolsResource(service);
                }

                /// <summary>Gets the NodePools resource.</summary>
                public virtual NodePoolsResource NodePools { get; }

                /// <summary>The "nodePools" collection of methods.</summary>
                public class NodePoolsResource
                {
                    private const string Resource = "nodePools";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public NodePoolsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Sets the autoscaling settings of a specific node pool.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    /// <param name="nodePoolId">
                    /// Deprecated. The name of the node pool to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    public virtual AutoscalingRequest Autoscaling(Google.Apis.Container.v1beta1.Data.SetNodePoolAutoscalingRequest body, string projectId, string zone, string clusterId, string nodePoolId)
                    {
                        return new AutoscalingRequest(this.service, body, projectId, zone, clusterId, nodePoolId);
                    }

                    /// <summary>Sets the autoscaling settings of a specific node pool.</summary>
                    public class AutoscalingRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Autoscaling request.</summary>
                        public AutoscalingRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNodePoolAutoscalingRequest body, string projectId, string zone, string clusterId, string nodePoolId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            NodePoolId = nodePoolId;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool to upgrade. This field has been deprecated and
                        /// replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string NodePoolId { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.SetNodePoolAutoscalingRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "autoscaling";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools/{nodePoolId}/autoscaling";

                        /// <summary>Initializes Autoscaling parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Creates a node pool for a cluster.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the parent field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the parent field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the parent
                    /// field.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.Container.v1beta1.Data.CreateNodePoolRequest body, string projectId, string zone, string clusterId)
                    {
                        return new CreateRequest(this.service, body, projectId, zone, clusterId);
                    }

                    /// <summary>Creates a node pool for a cluster.</summary>
                    public class CreateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CreateNodePoolRequest body, string projectId, string zone, string clusterId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the
                        /// parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.CreateNodePoolRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools";

                        /// <summary>Initializes Create parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Deletes a node pool from a cluster.</summary>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                    /// field.
                    /// </param>
                    /// <param name="nodePoolId">
                    /// Deprecated. The name of the node pool to delete. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    public virtual DeleteRequest Delete(string projectId, string zone, string clusterId, string nodePoolId)
                    {
                        return new DeleteRequest(this.service, projectId, zone, clusterId, nodePoolId);
                    }

                    /// <summary>Deletes a node pool from a cluster.</summary>
                    public class DeleteRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string projectId, string zone, string clusterId, string nodePoolId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            NodePoolId = nodePoolId;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                        /// field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool to delete. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string NodePoolId { get; private set; }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node pool to delete. Specified in
                        /// the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Name { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools/{nodePoolId}";

                        /// <summary>Initializes Delete parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetch upgrade information of a specific node pool.</summary>
                    /// <param name="name">
                    /// Required. The name (project, location, cluster, node pool) of the node pool to get. Specified in
                    /// the format `projects/*/locations/*/clusters/*/nodePools/*` or
                    /// `projects/*/zones/*/clusters/*/nodePools/*`.
                    /// </param>
                    public virtual FetchNodePoolUpgradeInfoRequest FetchNodePoolUpgradeInfo(string name)
                    {
                        return new FetchNodePoolUpgradeInfoRequest(this.service, name);
                    }

                    /// <summary>Fetch upgrade information of a specific node pool.</summary>
                    public class FetchNodePoolUpgradeInfoRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.NodePoolUpgradeInfo>
                    {
                        /// <summary>Constructs a new FetchNodePoolUpgradeInfo request.</summary>
                        public FetchNodePoolUpgradeInfoRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name (project, location, cluster, node pool) of the node pool to get.
                        /// Specified in the format `projects/*/locations/*/clusters/*/nodePools/*` or
                        /// `projects/*/zones/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>API request version that initiates this operation.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("version", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Version { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchNodePoolUpgradeInfo";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:fetchNodePoolUpgradeInfo";

                        /// <summary>Initializes FetchNodePoolUpgradeInfo parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/zones/[^/]+/clusters/[^/]+/nodePools/[^/]+$",
                            });
                            RequestParameters.Add("version", new Google.Apis.Discovery.Parameter
                            {
                                Name = "version",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Retrieves the requested node pool.</summary>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                    /// field.
                    /// </param>
                    /// <param name="nodePoolId">
                    /// Deprecated. The name of the node pool. This field has been deprecated and replaced by the name
                    /// field.
                    /// </param>
                    public virtual GetRequest Get(string projectId, string zone, string clusterId, string nodePoolId)
                    {
                        return new GetRequest(this.service, projectId, zone, clusterId, nodePoolId);
                    }

                    /// <summary>Retrieves the requested node pool.</summary>
                    public class GetRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.NodePool>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string projectId, string zone, string clusterId, string nodePoolId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            NodePoolId = nodePoolId;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                        /// field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool. This field has been deprecated and replaced by the
                        /// name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string NodePoolId { get; private set; }

                        /// <summary>
                        /// The name (project, location, cluster, node pool id) of the node pool to get. Specified in
                        /// the format `projects/*/locations/*/clusters/*/nodePools/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Name { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools/{nodePoolId}";

                        /// <summary>Initializes Get parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Lists the node pools for a cluster.</summary>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the parent field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the parent field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the parent
                    /// field.
                    /// </param>
                    public virtual ListRequest List(string projectId, string zone, string clusterId)
                    {
                        return new ListRequest(this.service, projectId, zone, clusterId);
                    }

                    /// <summary>Lists the node pools for a cluster.</summary>
                    public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListNodePoolsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string projectId, string zone, string clusterId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the
                        /// parent field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// The parent (project, location, cluster name) where the node pools will be listed. Specified
                        /// in the format `projects/*/locations/*/clusters/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Parent { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools";

                        /// <summary>Initializes List parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>
                    /// Rolls back a previously Aborted or Failed NodePool upgrade. This makes no changes if the last
                    /// upgrade successfully completed.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster to rollback. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    /// <param name="nodePoolId">
                    /// Deprecated. The name of the node pool to rollback. This field has been deprecated and replaced
                    /// by the name field.
                    /// </param>
                    public virtual RollbackRequest Rollback(Google.Apis.Container.v1beta1.Data.RollbackNodePoolUpgradeRequest body, string projectId, string zone, string clusterId, string nodePoolId)
                    {
                        return new RollbackRequest(this.service, body, projectId, zone, clusterId, nodePoolId);
                    }

                    /// <summary>
                    /// Rolls back a previously Aborted or Failed NodePool upgrade. This makes no changes if the last
                    /// upgrade successfully completed.
                    /// </summary>
                    public class RollbackRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Rollback request.</summary>
                        public RollbackRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.RollbackNodePoolUpgradeRequest body, string projectId, string zone, string clusterId, string nodePoolId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            NodePoolId = nodePoolId;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster to rollback. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool to rollback. This field has been deprecated and
                        /// replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string NodePoolId { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.RollbackNodePoolUpgradeRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "rollback";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools/{nodePoolId}:rollback";

                        /// <summary>Initializes Rollback parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Sets the NodeManagement options for a node pool.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    /// <param name="nodePoolId">
                    /// Deprecated. The name of the node pool to update. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    public virtual SetManagementRequest SetManagement(Google.Apis.Container.v1beta1.Data.SetNodePoolManagementRequest body, string projectId, string zone, string clusterId, string nodePoolId)
                    {
                        return new SetManagementRequest(this.service, body, projectId, zone, clusterId, nodePoolId);
                    }

                    /// <summary>Sets the NodeManagement options for a node pool.</summary>
                    public class SetManagementRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new SetManagement request.</summary>
                        public SetManagementRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNodePoolManagementRequest body, string projectId, string zone, string clusterId, string nodePoolId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            NodePoolId = nodePoolId;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool to update. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string NodePoolId { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.SetNodePoolManagementRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "setManagement";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools/{nodePoolId}/setManagement";

                        /// <summary>Initializes SetManagement parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>
                    /// SetNodePoolSizeRequest sets the size of a node pool. The new size will be used for all replicas,
                    /// including future replicas created by modifying NodePool.locations.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    /// <param name="nodePoolId">
                    /// Deprecated. The name of the node pool to update. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    public virtual SetSizeRequest SetSize(Google.Apis.Container.v1beta1.Data.SetNodePoolSizeRequest body, string projectId, string zone, string clusterId, string nodePoolId)
                    {
                        return new SetSizeRequest(this.service, body, projectId, zone, clusterId, nodePoolId);
                    }

                    /// <summary>
                    /// SetNodePoolSizeRequest sets the size of a node pool. The new size will be used for all replicas,
                    /// including future replicas created by modifying NodePool.locations.
                    /// </summary>
                    public class SetSizeRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new SetSize request.</summary>
                        public SetSizeRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNodePoolSizeRequest body, string projectId, string zone, string clusterId, string nodePoolId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            NodePoolId = nodePoolId;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool to update. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string NodePoolId { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.SetNodePoolSizeRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "setSize";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools/{nodePoolId}/setSize";

                        /// <summary>Initializes SetSize parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Updates the version and/or image type of a specific node pool.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="projectId">
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="zone">
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </param>
                    /// <param name="clusterId">
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    /// <param name="nodePoolId">
                    /// Deprecated. The name of the node pool to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </param>
                    public virtual UpdateRequest Update(Google.Apis.Container.v1beta1.Data.UpdateNodePoolRequest body, string projectId, string zone, string clusterId, string nodePoolId)
                    {
                        return new UpdateRequest(this.service, body, projectId, zone, clusterId, nodePoolId);
                    }

                    /// <summary>Updates the version and/or image type of a specific node pool.</summary>
                    public class UpdateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new Update request.</summary>
                        public UpdateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.UpdateNodePoolRequest body, string projectId, string zone, string clusterId, string nodePoolId) : base(service)
                        {
                            ProjectId = projectId;
                            Zone = zone;
                            ClusterId = clusterId;
                            NodePoolId = nodePoolId;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Deprecated. The Google Developers Console [project ID or project
                        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This
                        /// field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ProjectId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the Google Compute Engine
                        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                        /// This field has been deprecated and replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Zone { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced
                        /// by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string ClusterId { get; private set; }

                        /// <summary>
                        /// Deprecated. The name of the node pool to upgrade. This field has been deprecated and
                        /// replaced by the name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("nodePoolId", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string NodePoolId { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Container.v1beta1.Data.UpdateNodePoolRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "update";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/nodePools/{nodePoolId}/update";

                        /// <summary>Initializes Update parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "projectId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                            {
                                Name = "zone",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "clusterId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("nodePoolId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "nodePoolId",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }
                }

                /// <summary>Sets the addons for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual AddonsRequest Addons(Google.Apis.Container.v1beta1.Data.SetAddonsConfigRequest body, string projectId, string zone, string clusterId)
                {
                    return new AddonsRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Sets the addons for a specific cluster.</summary>
                public class AddonsRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Addons request.</summary>
                    public AddonsRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetAddonsConfigRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetAddonsConfigRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "addons";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/addons";

                    /// <summary>Initializes Addons parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// CompleteControlPlaneUpgrade completes the rollback-safe upgrade by performing the step two upgrade
                /// for a specific cluster.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// The name (project, location, cluster) of the cluster to complete upgrade. Specified in the format
                /// `projects/*/locations/*/clusters/*`.
                /// </param>
                public virtual CompleteControlPlaneUpgradeRequest CompleteControlPlaneUpgrade(Google.Apis.Container.v1beta1.Data.CompleteControlPlaneUpgradeRequest body, string name)
                {
                    return new CompleteControlPlaneUpgradeRequest(this.service, body, name);
                }

                /// <summary>
                /// CompleteControlPlaneUpgrade completes the rollback-safe upgrade by performing the step two upgrade
                /// for a specific cluster.
                /// </summary>
                public class CompleteControlPlaneUpgradeRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new CompleteControlPlaneUpgrade request.</summary>
                    public CompleteControlPlaneUpgradeRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CompleteControlPlaneUpgradeRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to complete upgrade. Specified in the
                    /// format `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CompleteControlPlaneUpgradeRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "completeControlPlaneUpgrade";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:completeControlPlaneUpgrade";

                    /// <summary>Initializes CompleteControlPlaneUpgrade parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/zones/[^/]+/clusters/[^/]+$",
                        });
                    }
                }

                /// <summary>Completes master IP rotation.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
                /// </param>
                public virtual CompleteIpRotationRequest CompleteIpRotation(Google.Apis.Container.v1beta1.Data.CompleteIPRotationRequest body, string projectId, string zone, string clusterId)
                {
                    return new CompleteIpRotationRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Completes master IP rotation.</summary>
                public class CompleteIpRotationRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new CompleteIpRotation request.</summary>
                    public CompleteIpRotationRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CompleteIPRotationRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CompleteIPRotationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "completeIpRotation";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}:completeIpRotation";

                    /// <summary>Initializes CompleteIpRotation parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// Creates a cluster, consisting of the specified number and type of Google Compute Engine instances.
                /// By default, the cluster is created in the project's [default
                /// network](https://cloud.google.com/compute/docs/networks-and-firewalls#networks). One firewall is
                /// added for the cluster. After cluster creation, the kubelet creates routes for each node to allow the
                /// containers on that node to communicate with all other instances in the cluster. Finally, an entry is
                /// added to the project's global metadata indicating which CIDR range the cluster is using.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the parent field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the parent field.
                /// </param>
                public virtual CreateRequest Create(Google.Apis.Container.v1beta1.Data.CreateClusterRequest body, string projectId, string zone)
                {
                    return new CreateRequest(this.service, body, projectId, zone);
                }

                /// <summary>
                /// Creates a cluster, consisting of the specified number and type of Google Compute Engine instances.
                /// By default, the cluster is created in the project's [default
                /// network](https://cloud.google.com/compute/docs/networks-and-firewalls#networks). One firewall is
                /// added for the cluster. After cluster creation, the kubelet creates routes for each node to allow the
                /// containers on that node to communicate with all other instances in the cluster. Finally, an entry is
                /// added to the project's global metadata indicating which CIDR range the cluster is using.
                /// </summary>
                public class CreateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CreateClusterRequest body, string projectId, string zone) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CreateClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters";

                    /// <summary>Initializes Create parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// Deletes the cluster, including the Kubernetes endpoint and all worker nodes. Firewalls and routes
                /// that were configured during cluster creation are also deleted. Other Google Compute Engine resources
                /// that might be in use by the cluster, such as load balancer resources, are not deleted if they
                /// weren't present when the cluster was initially created.
                /// </summary>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to delete. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual DeleteRequest Delete(string projectId, string zone, string clusterId)
                {
                    return new DeleteRequest(this.service, projectId, zone, clusterId);
                }

                /// <summary>
                /// Deletes the cluster, including the Kubernetes endpoint and all worker nodes. Firewalls and routes
                /// that were configured during cluster creation are also deleted. Other Google Compute Engine resources
                /// that might be in use by the cluster, such as load balancer resources, are not deleted if they
                /// weren't present when the cluster was initially created.
                /// </summary>
                public class DeleteRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to delete. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to delete. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Name { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}";

                    /// <summary>Initializes Delete parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Fetch upgrade information of a specific cluster.</summary>
                /// <param name="name">
                /// Required. The name (project, location, cluster) of the cluster to get. Specified in the format
                /// `projects/*/locations/*/clusters/*` or `projects/*/zones/*/clusters/*`.
                /// </param>
                public virtual FetchClusterUpgradeInfoRequest FetchClusterUpgradeInfo(string name)
                {
                    return new FetchClusterUpgradeInfoRequest(this.service, name);
                }

                /// <summary>Fetch upgrade information of a specific cluster.</summary>
                public class FetchClusterUpgradeInfoRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ClusterUpgradeInfo>
                {
                    /// <summary>Constructs a new FetchClusterUpgradeInfo request.</summary>
                    public FetchClusterUpgradeInfoRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name (project, location, cluster) of the cluster to get. Specified in the format
                    /// `projects/*/locations/*/clusters/*` or `projects/*/zones/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>API request version that initiates this operation.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("version", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Version { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "fetchClusterUpgradeInfo";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:fetchClusterUpgradeInfo";

                    /// <summary>Initializes FetchClusterUpgradeInfo parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/zones/[^/]+/clusters/[^/]+$",
                        });
                        RequestParameters.Add("version", new Google.Apis.Discovery.Parameter
                        {
                            Name = "version",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets the details for a specific cluster.</summary>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to retrieve. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual GetRequest Get(string projectId, string zone, string clusterId)
                {
                    return new GetRequest(this.service, projectId, zone, clusterId);
                }

                /// <summary>Gets the details for a specific cluster.</summary>
                public class GetRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Cluster>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to retrieve. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>
                    /// The name (project, location, cluster) of the cluster to retrieve. Specified in the format
                    /// `projects/*/locations/*/clusters/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Name { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}";

                    /// <summary>Initializes Get parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Enables or disables the ABAC authorization mechanism on a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual LegacyAbacRequest LegacyAbac(Google.Apis.Container.v1beta1.Data.SetLegacyAbacRequest body, string projectId, string zone, string clusterId)
                {
                    return new LegacyAbacRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Enables or disables the ABAC authorization mechanism on a cluster.</summary>
                public class LegacyAbacRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new LegacyAbac request.</summary>
                    public LegacyAbacRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLegacyAbacRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLegacyAbacRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "legacyAbac";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/legacyAbac";

                    /// <summary>Initializes LegacyAbac parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Lists all clusters owned by a project in either the specified zone or all zones.</summary>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the parent field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides, or "-"
                /// for all zones. This field has been deprecated and replaced by the parent field.
                /// </param>
                public virtual ListRequest List(string projectId, string zone)
                {
                    return new ListRequest(this.service, projectId, zone);
                }

                /// <summary>Lists all clusters owned by a project in either the specified zone or all zones.</summary>
                public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListClustersResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string projectId, string zone) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides, or
                    /// "-" for all zones. This field has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// The parent (project and location) where the clusters will be listed. Specified in the format
                    /// `projects/*/locations/*`. Location "-" matches all zones and all regions.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Parent { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters";

                    /// <summary>Initializes List parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// Sets the locations for a specific cluster. Deprecated. Use
                /// [projects.locations.clusters.update](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1beta1/projects.locations.clusters/update)
                /// instead.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual LocationsRequest Locations(Google.Apis.Container.v1beta1.Data.SetLocationsRequest body, string projectId, string zone, string clusterId)
                {
                    return new LocationsRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>
                /// Sets the locations for a specific cluster. Deprecated. Use
                /// [projects.locations.clusters.update](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1beta1/projects.locations.clusters/update)
                /// instead.
                /// </summary>
                public class LocationsRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Locations request.</summary>
                    public LocationsRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLocationsRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLocationsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "locations";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/locations";

                    /// <summary>Initializes Locations parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Sets the logging service for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual LoggingRequest Logging(Google.Apis.Container.v1beta1.Data.SetLoggingServiceRequest body, string projectId, string zone, string clusterId)
                {
                    return new LoggingRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Sets the logging service for a specific cluster.</summary>
                public class LoggingRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Logging request.</summary>
                    public LoggingRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLoggingServiceRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLoggingServiceRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "logging";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/logging";

                    /// <summary>Initializes Logging parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Updates the master for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual MasterRequest Master(Google.Apis.Container.v1beta1.Data.UpdateMasterRequest body, string projectId, string zone, string clusterId)
                {
                    return new MasterRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Updates the master for a specific cluster.</summary>
                public class MasterRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Master request.</summary>
                    public MasterRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.UpdateMasterRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.UpdateMasterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "master";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/master";

                    /// <summary>Initializes Master parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Sets the monitoring service for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual MonitoringRequest Monitoring(Google.Apis.Container.v1beta1.Data.SetMonitoringServiceRequest body, string projectId, string zone, string clusterId)
                {
                    return new MonitoringRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Sets the monitoring service for a specific cluster.</summary>
                public class MonitoringRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Monitoring request.</summary>
                    public MonitoringRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetMonitoringServiceRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetMonitoringServiceRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "monitoring";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/monitoring";

                    /// <summary>Initializes Monitoring parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Sets labels on a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
                /// </param>
                public virtual ResourceLabelsRequest ResourceLabels(Google.Apis.Container.v1beta1.Data.SetLabelsRequest body, string projectId, string zone, string clusterId)
                {
                    return new ResourceLabelsRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Sets labels on a cluster.</summary>
                public class ResourceLabelsRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new ResourceLabels request.</summary>
                    public ResourceLabelsRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetLabelsRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetLabelsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "resourceLabels";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}/resourceLabels";

                    /// <summary>Initializes ResourceLabels parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Sets the maintenance policy for a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Required. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects).
                /// </param>
                /// <param name="zone">
                /// Required. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                /// </param>
                /// <param name="clusterId">Required. The name of the cluster to update.</param>
                public virtual SetMaintenancePolicyRequest SetMaintenancePolicy(Google.Apis.Container.v1beta1.Data.SetMaintenancePolicyRequest body, string projectId, string zone, string clusterId)
                {
                    return new SetMaintenancePolicyRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Sets the maintenance policy for a cluster.</summary>
                public class SetMaintenancePolicyRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetMaintenancePolicy request.</summary>
                    public SetMaintenancePolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetMaintenancePolicyRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Required. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>Required. The name of the cluster to update.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetMaintenancePolicyRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setMaintenancePolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}:setMaintenancePolicy";

                    /// <summary>Initializes SetMaintenancePolicy parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// Sets master auth materials. Currently supports changing the admin password or a specific cluster,
                /// either via password generation or explicitly setting the password.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual SetMasterAuthRequest SetMasterAuth(Google.Apis.Container.v1beta1.Data.SetMasterAuthRequest body, string projectId, string zone, string clusterId)
                {
                    return new SetMasterAuthRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>
                /// Sets master auth materials. Currently supports changing the admin password or a specific cluster,
                /// either via password generation or explicitly setting the password.
                /// </summary>
                public class SetMasterAuthRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetMasterAuth request.</summary>
                    public SetMasterAuthRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetMasterAuthRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetMasterAuthRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setMasterAuth";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}:setMasterAuth";

                    /// <summary>Initializes SetMasterAuth parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Enables or disables Network Policy for a cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
                /// </param>
                public virtual SetNetworkPolicyRequest SetNetworkPolicy(Google.Apis.Container.v1beta1.Data.SetNetworkPolicyRequest body, string projectId, string zone, string clusterId)
                {
                    return new SetNetworkPolicyRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Enables or disables Network Policy for a cluster.</summary>
                public class SetNetworkPolicyRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new SetNetworkPolicy request.</summary>
                    public SetNetworkPolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.SetNetworkPolicyRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.SetNetworkPolicyRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setNetworkPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}:setNetworkPolicy";

                    /// <summary>Initializes SetNetworkPolicy parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Starts master IP rotation.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
                /// </param>
                public virtual StartIpRotationRequest StartIpRotation(Google.Apis.Container.v1beta1.Data.StartIPRotationRequest body, string projectId, string zone, string clusterId)
                {
                    return new StartIpRotationRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Starts master IP rotation.</summary>
                public class StartIpRotationRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new StartIpRotation request.</summary>
                    public StartIpRotationRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.StartIPRotationRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.StartIPRotationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "startIpRotation";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}:startIpRotation";

                    /// <summary>Initializes StartIpRotation parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Updates the settings for a specific cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="clusterId">
                /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the
                /// name field.
                /// </param>
                public virtual UpdateRequest Update(Google.Apis.Container.v1beta1.Data.UpdateClusterRequest body, string projectId, string zone, string clusterId)
                {
                    return new UpdateRequest(this.service, body, projectId, zone, clusterId);
                }

                /// <summary>Updates the settings for a specific cluster.</summary>
                public class UpdateRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Update request.</summary>
                    public UpdateRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.UpdateClusterRequest body, string projectId, string zone, string clusterId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        ClusterId = clusterId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by
                    /// the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ClusterId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.UpdateClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "update";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PUT";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/clusters/{clusterId}";

                    /// <summary>Initializes Update parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
                            IsRequired = true,
                            ParameterType = "path",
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

                /// <summary>Cancels the specified operation.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the operation resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="operationId">
                /// Deprecated. The server-assigned `name` of the operation. This field has been deprecated and replaced
                /// by the name field.
                /// </param>
                public virtual CancelRequest Cancel(Google.Apis.Container.v1beta1.Data.CancelOperationRequest body, string projectId, string zone, string operationId)
                {
                    return new CancelRequest(this.service, body, projectId, zone, operationId);
                }

                /// <summary>Cancels the specified operation.</summary>
                public class CancelRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Empty>
                {
                    /// <summary>Constructs a new Cancel request.</summary>
                    public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.Container.v1beta1.Data.CancelOperationRequest body, string projectId, string zone, string operationId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        OperationId = operationId;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the operation resides.
                    /// This field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The server-assigned `name` of the operation. This field has been deprecated and
                    /// replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("operationId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string OperationId { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Container.v1beta1.Data.CancelOperationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "cancel";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/operations/{operationId}:cancel";

                    /// <summary>Initializes Cancel parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("operationId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "operationId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Gets the specified operation.</summary>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                /// field has been deprecated and replaced by the name field.
                /// </param>
                /// <param name="operationId">
                /// Deprecated. The server-assigned `name` of the operation. This field has been deprecated and replaced
                /// by the name field.
                /// </param>
                public virtual GetRequest Get(string projectId, string zone, string operationId)
                {
                    return new GetRequest(this.service, projectId, zone, operationId);
                }

                /// <summary>Gets the specified operation.</summary>
                public class GetRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string projectId, string zone, string operationId) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        OperationId = operationId;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This
                    /// field has been deprecated and replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// Deprecated. The server-assigned `name` of the operation. This field has been deprecated and
                    /// replaced by the name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("operationId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string OperationId { get; private set; }

                    /// <summary>
                    /// The name (project, location, operation id) of the operation to get. Specified in the format
                    /// `projects/*/locations/*/operations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Name { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/operations/{operationId}";

                    /// <summary>Initializes Get parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("operationId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "operationId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Lists all operations in a project in the specified zone or all zones.</summary>
                /// <param name="projectId">
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the parent field.
                /// </param>
                /// <param name="zone">
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) to return operations for, or `-` for
                /// all zones. This field has been deprecated and replaced by the parent field.
                /// </param>
                public virtual ListRequest List(string projectId, string zone)
                {
                    return new ListRequest(this.service, projectId, zone);
                }

                /// <summary>Lists all operations in a project in the specified zone or all zones.</summary>
                public class ListRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ListOperationsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string projectId, string zone) : base(service)
                    {
                        ProjectId = projectId;
                        Zone = zone;
                        InitParameters();
                    }

                    /// <summary>
                    /// Deprecated. The Google Developers Console [project ID or project
                    /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field
                    /// has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string ProjectId { get; private set; }

                    /// <summary>
                    /// Deprecated. The name of the Google Compute Engine
                    /// [zone](https://cloud.google.com/compute/docs/zones#available) to return operations for, or `-`
                    /// for all zones. This field has been deprecated and replaced by the parent field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Zone { get; private set; }

                    /// <summary>
                    /// The parent (project and location) where the operations will be listed. Specified in the format
                    /// `projects/*/locations/*`. Location "-" matches all zones and all regions.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Parent { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/operations";

                    /// <summary>Initializes List parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "projectId",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                        {
                            Name = "zone",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                        {
                            Name = "parent",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }

            /// <summary>Returns configuration info about the Google Kubernetes Engine service.</summary>
            /// <param name="projectId">
            /// Deprecated. The Google Developers Console [project ID or project
            /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
            /// deprecated and replaced by the name field.
            /// </param>
            /// <param name="zone">
            /// Deprecated. The name of the Google Compute Engine
            /// [zone](https://cloud.google.com/compute/docs/zones#available) to return operations for. This field has
            /// been deprecated and replaced by the name field.
            /// </param>
            public virtual GetServerconfigRequest GetServerconfig(string projectId, string zone)
            {
                return new GetServerconfigRequest(this.service, projectId, zone);
            }

            /// <summary>Returns configuration info about the Google Kubernetes Engine service.</summary>
            public class GetServerconfigRequest : ContainerBaseServiceRequest<Google.Apis.Container.v1beta1.Data.ServerConfig>
            {
                /// <summary>Constructs a new GetServerconfig request.</summary>
                public GetServerconfigRequest(Google.Apis.Services.IClientService service, string projectId, string zone) : base(service)
                {
                    ProjectId = projectId;
                    Zone = zone;
                    InitParameters();
                }

                /// <summary>
                /// Deprecated. The Google Developers Console [project ID or project
                /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has
                /// been deprecated and replaced by the name field.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("projectId", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string ProjectId { get; private set; }

                /// <summary>
                /// Deprecated. The name of the Google Compute Engine
                /// [zone](https://cloud.google.com/compute/docs/zones#available) to return operations for. This field
                /// has been deprecated and replaced by the name field.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("zone", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Zone { get; private set; }

                /// <summary>
                /// The name (project and location) of the server config to get, specified in the format
                /// `projects/*/locations/*`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Name { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "getServerconfig";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta1/projects/{projectId}/zones/{zone}/serverconfig";

                /// <summary>Initializes GetServerconfig parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("projectId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "projectId",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("zone", new Google.Apis.Discovery.Parameter
                    {
                        Name = "zone",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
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
namespace Google.Apis.Container.v1beta1.Data
{
    /// <summary>Settings for automatic network configuration based on machine type.</summary>
    public class AcceleratorAutoConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If true, automatically creates non-shareable VPCs for MRDMA. Not supported for bare-metal RDMA
        /// machine types, which require a pre-created MRDMA VPC in mrdma_network. For other MRDMA machine types, either
        /// provide mrdma_network or set auto_create_local_mrdma_network to true.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoCreateLocalMrdmaNetwork")]
        public virtual System.Nullable<bool> AutoCreateLocalMrdmaNetwork { get; set; }

        /// <summary>Optional. Whether to place all Host NICs in the default network of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostNicSameVpc")]
        public virtual System.Nullable<bool> HostNicSameVpc { get; set; }

        /// <summary>Optional. The target machine type (e.g., "a3-highgpu-8g").</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineType")]
        public virtual string MachineType { get; set; }

        /// <summary>
        /// Optional. Existing Compute Engine VPC to be used by all MRDMA NICs. Bare-metal RDMA machine types require a
        /// pre-created MRDMA VPC configured with a roce-metal network profile. For other MRDMA machine types, either
        /// provide mrdma_network or set auto_create_local_mrdma_network to true.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mrdmaNetwork")]
        public virtual string MrdmaNetwork { get; set; }

        /// <summary>Optional. Compute Engine Network Profile for MRDMA accelerator NICs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mrdmaNetworkProfile")]
        public virtual string MrdmaNetworkProfile { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AcceleratorConfig represents a Hardware Accelerator request.</summary>
    public class AcceleratorConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The number of the accelerator cards exposed to an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("acceleratorCount")]
        public virtual System.Nullable<long> AcceleratorCount { get; set; }

        /// <summary>
        /// The accelerator type resource name. List of supported accelerators
        /// [here](https://cloud.google.com/compute/docs/gpus)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("acceleratorType")]
        public virtual string AcceleratorType { get; set; }

        /// <summary>The configuration for auto installation of GPU driver.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gpuDriverInstallationConfig")]
        public virtual GPUDriverInstallationConfig GpuDriverInstallationConfig { get; set; }

        /// <summary>
        /// Size of partitions to create on the GPU. Valid values are described in the NVIDIA [mig user
        /// guide](https://docs.nvidia.com/datacenter/tesla/mig-user-guide/#partitioning).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gpuPartitionSize")]
        public virtual string GpuPartitionSize { get; set; }

        /// <summary>The configuration for GPU sharing options.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gpuSharingConfig")]
        public virtual GPUSharingConfig GpuSharingConfig { get; set; }

        /// <summary>The number of time-shared GPU resources to expose for each physical GPU.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxTimeSharedClientsPerGpu")]
        public virtual System.Nullable<long> MaxTimeSharedClientsPerGpu { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a network configuration profile for accelerator-optimized VMs, enabling features like multi-NIC,
    /// RDMA, etc. This resource is currently associated with a single GKE cluster.
    /// </summary>
    public class AcceleratorNetworkProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Annotations for client tools to store arbitrary metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>
        /// Optional. Configuration for automatically generated network settings based on the machine type.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoConfig")]
        public virtual AcceleratorAutoConfig AutoConfig { get; set; }

        /// <summary>Optional. Immutable. The name of the GKE cluster this profile is associated with.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cluster")]
        public virtual string Cluster { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. [Output Only] Timestamp when this resource was created.</summary>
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

        /// <summary>Optional. A human-readable description of the profile. Maximum length is 256 characters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>
        /// Output only. [Output Only] A human-readable message indicating details about the current state. This field
        /// is only used to save the reason why the resource is in a failed state.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorMessage")]
        public virtual string ErrorMessage { get; set; }

        /// <summary>Output only. A server-assigned unique identifier for this resource.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>Optional. Labels for organizing and filtering resources.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Output only. [Output Only] The current lifecycle state of this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lifecycleState")]
        public virtual string LifecycleState { get; set; }

        /// <summary>
        /// Optional. The maximum number of nodes that may use this profile. Guides the sizing of underlying network
        /// resources like subnets. If not specified, defaults to 65,536.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxNodeCount")]
        public virtual System.Nullable<int> MaxNodeCount { get; set; }

        /// <summary>
        /// Identifier. The resource name of the AcceleratorNetworkProfile. The identifier component (the final part of
        /// the name) must be unique within the specified location. Format:
        /// projects/{project}/locations/{location}/acceleratorNetworkProfiles/{accelerator_network_profile}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Optional. The list of network configurations that matches the NIC of the node VM.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nicConfigs")]
        public virtual System.Collections.Generic.IList<NicConfig> NicConfigs { get; set; }

        /// <summary>
        /// Optional. Immutable. Compute zones in which the profile's RDMA network fabric resources are provisioned.
        /// Required when creating a profile for an RDMA machine type in a regional `location`; rejected for machine
        /// types that do not support RDMA.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rdmaLocations")]
        public virtual System.Collections.Generic.IList<string> RdmaLocations { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. [Output Only] Timestamp when this resource was last updated.</summary>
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

    /// <summary>AccurateTimeConfig contains configuration for the accurate time synchronization feature.</summary>
    public class AccurateTimeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enables enhanced time synchronization using PTP-KVM.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enablePtpKvmTimeSync")]
        public virtual System.Nullable<bool> EnablePtpKvmTimeSync { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AdditionalIPRangesConfig is the configuration for individual additional subnetwork attached to the cluster
    /// </summary>
    public class AdditionalIPRangesConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// List of secondary ranges names within this subnetwork that can be used for pod IPs. Example1: gke-pod-range1
        /// Example2: gke-pod-range1,gke-pod-range2
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podIpv4RangeNames")]
        public virtual System.Collections.Generic.IList<string> PodIpv4RangeNames { get; set; }

        /// <summary>Draining status of the additional subnet.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>
        /// Name of the subnetwork. This can be the full path of the subnetwork or just the name. Example1: my-subnet
        /// Example2: projects/gke-project/regions/us-central1/subnetworks/my-subnet
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AdditionalNodeNetworkConfig is the configuration for additional node networks within the NodeNetworkConfig
    /// message
    /// </summary>
    public class AdditionalNodeNetworkConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of the VPC where the additional interface belongs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Optional. Additional NIC stack type, configured by the client.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stackType")]
        public virtual string StackType { get; set; }

        /// <summary>Name of the subnetwork where the additional interface belongs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AdditionalPodNetworkConfig is the configuration for additional pod networks within the NodeNetworkConfig message
    /// </summary>
    public class AdditionalPodNetworkConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The maximum number of pods per node which use this pod network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxPodsPerNode")]
        public virtual MaxPodsConstraint MaxPodsPerNode { get; set; }

        /// <summary>
        /// The name of the network attachment for pods to communicate to; cannot be specified along with subnetwork or
        /// secondary_pod_range.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkAttachment")]
        public virtual string NetworkAttachment { get; set; }

        /// <summary>
        /// The name of the secondary range on the subnet which provides IP address for this pod range.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secondaryPodRange")]
        public virtual string SecondaryPodRange { get; set; }

        /// <summary>Name of the subnetwork where the additional pod network belongs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AdditionalPodRangesConfig is the configuration for additional pod secondary ranges supporting the ClusterUpdate
    /// message.
    /// </summary>
    public class AdditionalPodRangesConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Information for additional pod range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podRangeInfo")]
        public virtual System.Collections.Generic.IList<RangeInfo> PodRangeInfo { get; set; }

        /// <summary>Name for pod secondary ipv4 range which has the actual range defined ahead.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podRangeNames")]
        public virtual System.Collections.Generic.IList<string> PodRangeNames { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration for the addons that can be automatically spun up in the cluster, enabling additional
    /// functionality.
    /// </summary>
    public class AddonsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Configuration for the AgentSandbox addon.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("agentSandboxConfig")]
        public virtual AgentSandboxConfig AgentSandboxConfig { get; set; }

        /// <summary>
        /// Configuration for the Cloud Run addon. The `IstioConfig` addon must be enabled in order to enable Cloud Run
        /// addon. This option can only be enabled at cluster creation time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudRunConfig")]
        public virtual CloudRunConfig CloudRunConfig { get; set; }

        /// <summary>
        /// Configuration for the ConfigConnector add-on, a Kubernetes extension to manage hosted Google Cloud services
        /// through the Kubernetes API.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("configConnectorConfig")]
        public virtual ConfigConnectorConfig ConfigConnectorConfig { get; set; }

        /// <summary>Configuration for NodeLocalDNS, a dns cache running on cluster nodes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsCacheConfig")]
        public virtual DnsCacheConfig DnsCacheConfig { get; set; }

        /// <summary>Configuration for the Compute Engine Persistent Disk CSI driver.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcePersistentDiskCsiDriverConfig")]
        public virtual GcePersistentDiskCsiDriverConfig GcePersistentDiskCsiDriverConfig { get; set; }

        /// <summary>Configuration for the Filestore CSI driver.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcpFilestoreCsiDriverConfig")]
        public virtual GcpFilestoreCsiDriverConfig GcpFilestoreCsiDriverConfig { get; set; }

        /// <summary>Configuration for the Cloud Storage Fuse CSI driver.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsFuseCsiDriverConfig")]
        public virtual GcsFuseCsiDriverConfig GcsFuseCsiDriverConfig { get; set; }

        /// <summary>Configuration for the Backup for GKE agent addon.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeBackupAgentConfig")]
        public virtual GkeBackupAgentConfig GkeBackupAgentConfig { get; set; }

        /// <summary>Configuration for the High Scale Checkpointing add-on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("highScaleCheckpointingConfig")]
        public virtual HighScaleCheckpointingConfig HighScaleCheckpointingConfig { get; set; }

        /// <summary>
        /// Configuration for the horizontal pod autoscaling feature, which increases or decreases the number of replica
        /// pods a replication controller has based on the resource usage of the existing pods.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("horizontalPodAutoscaling")]
        public virtual HorizontalPodAutoscaling HorizontalPodAutoscaling { get; set; }

        /// <summary>
        /// Configuration for the HTTP (L7) load balancing controller addon, which makes it easy to set up HTTP load
        /// balancers for services in a cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpLoadBalancing")]
        public virtual HttpLoadBalancing HttpLoadBalancing { get; set; }

        /// <summary>Configuration for Istio, an open platform to connect, manage, and secure microservices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("istioConfig")]
        public virtual IstioConfig IstioConfig { get; set; }

        /// <summary>Configuration for the KALM addon, which manages the lifecycle of k8s applications.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kalmConfig")]
        public virtual KalmConfig KalmConfig { get; set; }

        /// <summary>
        /// Configuration for the Kubernetes Dashboard. This addon is deprecated, and will be disabled in 1.15. It is
        /// recommended to use the Cloud Console to manage and monitor your Kubernetes clusters, workloads and
        /// applications. For more information, see: https://cloud.google.com/kubernetes-engine/docs/concepts/dashboards
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kubernetesDashboard")]
        public virtual KubernetesDashboard KubernetesDashboard { get; set; }

        /// <summary>Configuration for the Lustre CSI driver.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lustreCsiDriverConfig")]
        public virtual LustreCsiDriverConfig LustreCsiDriverConfig { get; set; }

        /// <summary>
        /// Configuration for NetworkPolicy. This only tracks whether the addon is enabled or not on the Master, it does
        /// not track whether network policy is enabled for the nodes.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkPolicyConfig")]
        public virtual NetworkPolicyConfig NetworkPolicyConfig { get; set; }

        /// <summary>Optional. Configuration for NodeReadinessController add-on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeReadinessConfig")]
        public virtual NodeReadinessConfig NodeReadinessConfig { get; set; }

        /// <summary>
        /// Deprecated: The Parallelstore CSI driver is no longer supported. Configuration for the Cloud Storage
        /// Parallelstore CSI driver.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("parallelstoreCsiDriverConfig")]
        public virtual ParallelstoreCsiDriverConfig ParallelstoreCsiDriverConfig { get; set; }

        /// <summary>Configuration for the Pod Snapshot feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podSnapshotConfig")]
        public virtual PodSnapshotConfig PodSnapshotConfig { get; set; }

        /// <summary>Optional. Configuration for Ray Operator addon.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rayOperatorConfig")]
        public virtual RayOperatorConfig RayOperatorConfig { get; set; }

        /// <summary>Optional. Configuration for the slice controller add-on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sliceControllerConfig")]
        public virtual SliceControllerConfig SliceControllerConfig { get; set; }

        /// <summary>Configuration for the Slurm Operator.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("slurmOperatorConfig")]
        public virtual SlurmOperatorConfig SlurmOperatorConfig { get; set; }

        /// <summary>Optional. Configuration for the StatefulHA add-on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statefulHaConfig")]
        public virtual StatefulHAConfig StatefulHaConfig { get; set; }

        /// <summary>Optional. Configuration for the Wiz Sensor add-on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wizSensorConfig")]
        public virtual WizSensorConfig WizSensorConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AdvancedDatapathObservabilityConfig specifies configuration of observability features of advanced datapath.
    /// </summary>
    public class AdvancedDatapathObservabilityConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Expose flow metrics on nodes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableMetrics")]
        public virtual System.Nullable<bool> EnableMetrics { get; set; }

        /// <summary>Enable Relay component</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableRelay")]
        public virtual System.Nullable<bool> EnableRelay { get; set; }

        /// <summary>Method used to make Relay available</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relayMode")]
        public virtual string RelayMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Specifies options for controlling advanced machine features.</summary>
    public class AdvancedMachineFeatures : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether or not to enable nested virtualization (defaults to false).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableNestedVirtualization")]
        public virtual System.Nullable<bool> EnableNestedVirtualization { get; set; }

        /// <summary>
        /// Type of Performance Monitoring Unit (PMU) requested on node pool instances. If unset, PMU will not be
        /// available to the node.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("performanceMonitoringUnit")]
        public virtual string PerformanceMonitoringUnit { get; set; }

        /// <summary>
        /// The number of threads per physical core. To disable simultaneous multithreading (SMT) set this to 1. If
        /// unset, the maximum number of threads supported per core by the underlying processor is assumed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("threadsPerCore")]
        public virtual System.Nullable<long> ThreadsPerCore { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the AgentSandbox addon.</summary>
    public class AgentSandboxConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether AgentSandbox is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AmbientNetworkingConfig contains the desired config of Ambient Networking on this cluster.</summary>
    public class AmbientNetworkingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. If true, enable ambient networking for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AnonymousAuthenticationConfig defines the settings needed to limit endpoints that allow anonymous
    /// authentication.
    /// </summary>
    public class AnonymousAuthenticationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Defines the mode of limiting anonymous access in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for returning group information from authenticators.</summary>
    public class AuthenticatorGroupsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether this cluster should return group membership lookups during authentication using a group of security
        /// groups.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The name of the security group-of-groups to be used. Only relevant if enabled = true.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("securityGroup")]
        public virtual string SecurityGroup { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AutoIpamConfig contains all information related to Auto IPAM</summary>
    public class AutoIpamConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The flag that enables Auto IPAM on this cluster</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AutoMonitoringConfig defines the configuration for GKE Workload Auto-Monitoring.</summary>
    public class AutoMonitoringConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Scope for GKE Workload Auto-Monitoring.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scope")]
        public virtual string Scope { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AutoUpgradeOptions defines the set of options for the user to control how the Auto Upgrades will proceed.
    /// </summary>
    public class AutoUpgradeOptions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. This field is set when upgrades are about to commence with the approximate start time for the
        /// upgrades, in [RFC3339](https://www.ietf.org/rfc/rfc3339.txt) text format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoUpgradeStartTime")]
        public virtual string AutoUpgradeStartTime { get; set; }

        /// <summary>
        /// Output only. This field is set when upgrades are about to commence with the description of the upgrade.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Autopilot is the configuration for Autopilot settings on the cluster.</summary>
    public class Autopilot : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>ClusterPolicyConfig denotes cluster level policies that are enforced for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterPolicyConfig")]
        public virtual ClusterPolicyConfig ClusterPolicyConfig { get; set; }

        /// <summary>Output only. ConversionStatus shows conversion status.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("conversionStatus")]
        public virtual AutopilotConversionStatus ConversionStatus { get; set; }

        /// <summary>Enable Autopilot</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>PrivilegedAdmissionConfig is the configuration related to privileged admission control.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privilegedAdmissionConfig")]
        public virtual PrivilegedAdmissionConfig PrivilegedAdmissionConfig { get; set; }

        /// <summary>WorkloadPolicyConfig is the configuration related to GCW workload policy</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadPolicyConfig")]
        public virtual WorkloadPolicyConfig WorkloadPolicyConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AutopilotCompatibilityIssue contains information about a specific compatibility issue with Autopilot mode.
    /// </summary>
    public class AutopilotCompatibilityIssue : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The constraint type of the issue.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("constraintType")]
        public virtual string ConstraintType { get; set; }

        /// <summary>The description of the issue.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>A URL to a public documentation, which addresses resolving this issue.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentationUrl")]
        public virtual string DocumentationUrl { get; set; }

        /// <summary>The incompatibility type of this issue.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("incompatibilityType")]
        public virtual string IncompatibilityType { get; set; }

        private string _lastObservationRaw;

        private object _lastObservation;

        /// <summary>The last time when this issue was observed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastObservation")]
        public virtual string LastObservationRaw
        {
            get => _lastObservationRaw;
            set
            {
                _lastObservation = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastObservationRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastObservationRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastObservationDateTimeOffset instead.")]
        public virtual object LastObservation
        {
            get => _lastObservation;
            set
            {
                _lastObservationRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastObservation = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastObservationRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastObservationDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastObservationRaw);
            set => LastObservationRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The name of the resources which are subject to this issue.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subjects")]
        public virtual System.Collections.Generic.IList<string> Subjects { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AutopilotConfig contains configuration of autopilot feature for this node pool.</summary>
    public class AutopilotConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Denotes that nodes belonging to this node pool are Autopilot nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AutopilotConversionStatus represents conversion status.</summary>
    public class AutopilotConversionStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The current state of the conversion.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>AutoprovisioningNodePoolDefaults contains defaults for a node pool created by NAP.</summary>
    public class AutoprovisioningNodePoolDefaults : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        ///  The Customer Managed Encryption Key used to encrypt the boot disk attached to each node in the node pool.
        /// This should be of the form
        /// projects/[KEY_PROJECT_ID]/locations/[LOCATION]/keyRings/[RING_NAME]/cryptoKeys/[KEY_NAME]. For more
        /// information about protecting resources with Cloud KMS Keys please see:
        /// https://cloud.google.com/compute/docs/disks/customer-managed-encryption
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootDiskKmsKey")]
        public virtual string BootDiskKmsKey { get; set; }

        /// <summary>
        /// Size of the disk attached to each node, specified in GB. The smallest allowed disk size is 15 GB for node
        /// pools running GKE versions 1.36.3-gke.1480000 or later. Or, for earlier versions, the smallest allowed disk
        /// size is 12 GB. If unspecified, the default disk size is 100GB.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskSizeGb")]
        public virtual System.Nullable<int> DiskSizeGb { get; set; }

        /// <summary>
        /// Type of the disk attached to each node (e.g. 'pd-standard', 'pd-ssd' or 'pd-balanced') If unspecified, the
        /// default disk type is 'pd-standard'
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskType")]
        public virtual string DiskType { get; set; }

        /// <summary>
        /// The image type to use for NAP created node. Please see
        /// https://cloud.google.com/kubernetes-engine/docs/concepts/node-images for available image types.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageType")]
        public virtual string ImageType { get; set; }

        /// <summary>DEPRECATED. Use NodePoolAutoConfig.NodeKubeletConfig instead.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insecureKubeletReadonlyPortEnabled")]
        public virtual System.Nullable<bool> InsecureKubeletReadonlyPortEnabled { get; set; }

        /// <summary>NodeManagement configuration for this NodePool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("management")]
        public virtual NodeManagement Management { get; set; }

        /// <summary>
        /// Deprecated. Minimum CPU platform to be used for NAP created node pools. The instance may be scheduled on the
        /// specified or newer CPU platform. Applicable values are the friendly names of CPU platforms, such as
        /// minCpuPlatform: Intel Haswell or minCpuPlatform: Intel Sandy Bridge. For more information, read [how to
        /// specify min CPU platform](https://cloud.google.com/compute/docs/instances/specify-min-cpu-platform). This
        /// field is deprecated, min_cpu_platform should be specified using
        /// `cloud.google.com/requested-min-cpu-platform` label selector on the pod. To unset the min cpu platform field
        /// pass "automatic" as field value.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minCpuPlatform")]
        public virtual string MinCpuPlatform { get; set; }

        /// <summary>
        /// The set of Google API scopes to be made available on all of the node VMs under the "default" service
        /// account. The following scopes are recommended, but not required, and by default are not included: *
        /// `https://www.googleapis.com/auth/compute` is required for mounting persistent storage on your nodes. *
        /// `https://www.googleapis.com/auth/devstorage.read_only` is required for communicating with **gcr.io** (the
        /// [Artifact Registry](https://cloud.google.com/artifact-registry/)). If unspecified, no scopes are added,
        /// unless Cloud Logging or Cloud Monitoring are enabled, in which case their required scopes will be added.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthScopes")]
        public virtual System.Collections.Generic.IList<string> OauthScopes { get; set; }

        /// <summary>
        /// The Google Cloud Platform Service Account to be used by the node VMs. Specify the email address of the
        /// Service Account; otherwise, if no Service Account is specified, the "default" service account is used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccount")]
        public virtual string ServiceAccount { get; set; }

        /// <summary>Shielded Instance options.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shieldedInstanceConfig")]
        public virtual ShieldedInstanceConfig ShieldedInstanceConfig { get; set; }

        /// <summary>Upgrade settings control disruption and speed of the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeSettings")]
        public virtual UpgradeSettings UpgradeSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// AutoprovisioningRestrictionConfig configures restrictions related to autoprovisioning settings.
    /// </summary>
    public class AutoprovisioningRestrictionConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Contains the list of service accounts allowed for autoprovisioned node pools / Custom
        /// ComputeClasses.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizedServiceAccounts")]
        public virtual System.Collections.Generic.IList<string> AuthorizedServiceAccounts { get; set; }

        /// <summary>
        /// Optional. Controls whether service account validation checks are enforced for autoprovisioning.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccountPermissionCheck")]
        public virtual string ServiceAccountPermissionCheck { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Autoscaled rollout policy utilizes the cluster autoscaler during blue-green upgrade to scale both the blue and
    /// green pools.
    /// </summary>
    public class AutoscaledRolloutPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Time to wait after cordoning the blue pool before draining the nodes. Defaults to 3 days. The
        /// value can be set between 0 and 7 days, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("waitForDrainDuration")]
        public virtual object WaitForDrainDuration { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Deprecated.</summary>
    public class AvailableVersion : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Reason for availability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reason")]
        public virtual string Reason { get; set; }

        /// <summary>Kubernetes version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Best effort provisioning.</summary>
    public class BestEffortProvisioning : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// When this is enabled, cluster/node pool creations will ignore non-fatal errors like stockout to best
        /// provision as many nodes as possible right now and eventually bring up all target number of nodes
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Minimum number of nodes to be provisioned to be considered as succeeded, and the rest of nodes will be
        /// provisioned gradually and eventually when stockout issue has been resolved.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minProvisionNodes")]
        public virtual System.Nullable<int> MinProvisionNodes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Parameters for using BigQuery as the destination of resource usage export.</summary>
    public class BigQueryDestination : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ID of a BigQuery Dataset.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datasetId")]
        public virtual string DatasetId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for Binary Authorization.</summary>
    public class BinaryAuthorization : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// This field is deprecated. Leave this unset and instead configure BinaryAuthorization using evaluation_mode.
        /// If evaluation_mode is set to anything other than EVALUATION_MODE_UNSPECIFIED, this field is ignored.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Mode of operation for binauthz policy evaluation. If unspecified, defaults to DISABLED.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("evaluationMode")]
        public virtual string EvaluationMode { get; set; }

        /// <summary>Optional. Binauthz policies that apply to this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyBindings")]
        public virtual System.Collections.Generic.IList<PolicyBinding> PolicyBindings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information relevant to blue-green upgrade.</summary>
    public class BlueGreenInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The resource URLs of the [managed instance groups]
        /// (/compute/docs/instance-groups/creating-groups-of-managed-instances) associated with blue pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("blueInstanceGroupUrls")]
        public virtual System.Collections.Generic.IList<string> BlueInstanceGroupUrls { get; set; }

        /// <summary>
        /// Time to start deleting blue pool to complete blue-green upgrade, in
        /// [RFC3339](https://www.ietf.org/rfc/rfc3339.txt) text format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bluePoolDeletionStartTime")]
        public virtual string BluePoolDeletionStartTime { get; set; }

        /// <summary>
        /// The resource URLs of the [managed instance groups]
        /// (/compute/docs/instance-groups/creating-groups-of-managed-instances) associated with green pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("greenInstanceGroupUrls")]
        public virtual System.Collections.Generic.IList<string> GreenInstanceGroupUrls { get; set; }

        /// <summary>Version of green pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("greenPoolVersion")]
        public virtual string GreenPoolVersion { get; set; }

        /// <summary>Current blue-green upgrade phase.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("phase")]
        public virtual string Phase { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Settings for blue-green upgrade.</summary>
    public class BlueGreenSettings : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Autoscaled policy for cluster autoscaler enabled blue-green upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoscaledRolloutPolicy")]
        public virtual AutoscaledRolloutPolicy AutoscaledRolloutPolicy { get; set; }

        /// <summary>
        /// Time needed after draining entire blue pool. After this period, blue pool will be cleaned up.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolSoakDuration")]
        public virtual object NodePoolSoakDuration { get; set; }

        /// <summary>Standard policy for the blue-green upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("standardRolloutPolicy")]
        public virtual StandardRolloutPolicy StandardRolloutPolicy { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>BootDisk specifies the boot disk configuration for node pools.</summary>
    public class BootDisk : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disk type of the boot disk. (i.e. Hyperdisk-Balanced, PD-Balanced, etc.)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskType")]
        public virtual string DiskType { get; set; }

        /// <summary>For Hyperdisk-Balanced only, the provisioned IOPS config value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provisionedIops")]
        public virtual System.Nullable<long> ProvisionedIops { get; set; }

        /// <summary>For Hyperdisk-Balanced only, the provisioned throughput config value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provisionedThroughput")]
        public virtual System.Nullable<long> ProvisionedThroughput { get; set; }

        /// <summary>Disk size in GB. Replaces NodeConfig.disk_size_gb</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sizeGb")]
        public virtual System.Nullable<long> SizeGb { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Swap on the node's boot disk.</summary>
    public class BootDiskProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Specifies the size of the swap space in gibibytes (GiB).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("swapSizeGib")]
        public virtual System.Nullable<long> SwapSizeGib { get; set; }

        /// <summary>Specifies the size of the swap space as a percentage of the boot disk size.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("swapSizePercent")]
        public virtual System.Nullable<int> SwapSizePercent { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CancelOperationRequest cancels a single operation.</summary>
    public class CancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The name (project, location, operation id) of the operation to cancel. Specified in the format
        /// `projects/*/locations/*/operations/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The server-assigned `name` of the operation. This field has been deprecated and replaced by the
        /// name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operationId")]
        public virtual string OperationId { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the operation resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// CertificateAuthorityDomainConfig configures one or more fully qualified domain names (FQDN) to a specific
    /// certificate.
    /// </summary>
    public class CertificateAuthorityDomainConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// List of fully qualified domain names (FQDN). Specifying port is supported. Wildcards are NOT supported.
        /// Examples: - `my.customdomain.com` - `10.0.1.2:5000`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fqdns")]
        public virtual System.Collections.Generic.IList<string> Fqdns { get; set; }

        /// <summary>Secret Manager certificate configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcpSecretManagerCertificateConfig")]
        public virtual GCPSecretManagerCertificateConfig GcpSecretManagerCertificateConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CertificateConfig configures certificate for the registry.</summary>
    public class CertificateConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The URI configures a secret from [Secret Manager](https://cloud.google.com/secret-manager) in the format
        /// "projects/$PROJECT_ID/secrets/$SECRET_NAME/versions/$VERSION" for global secret or
        /// "projects/$PROJECT_ID/locations/$REGION/secrets/$SECRET_NAME/versions/$VERSION" for regional secret. Version
        /// can be fixed (e.g. "2") or "latest"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcpSecretManagerSecretUri")]
        public virtual string GcpSecretManagerSecretUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// CertificateConfigPair configures pairs of certificates, which is used for client certificate and key pairs under
    /// a registry.
    /// </summary>
    public class CertificateConfigPair : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Cert configures the client certificate.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cert")]
        public virtual CertificateConfig Cert { get; set; }

        /// <summary>Key configures the client private key. Optional.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("key")]
        public virtual CertificateConfig Key { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CheckAutopilotCompatibilityResponse has a list of compatibility issues.</summary>
    public class CheckAutopilotCompatibilityResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of issues for the given operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("issues")]
        public virtual System.Collections.Generic.IList<AutopilotCompatibilityIssue> Issues { get; set; }

        /// <summary>The summary of the autopilot compatibility response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("summary")]
        public virtual string Summary { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CidrBlock contains an optional name and one CIDR block.</summary>
    public class CidrBlock : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>cidr_block must be specified in CIDR notation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cidrBlock")]
        public virtual string CidrBlockValue { get; set; }

        /// <summary>display_name is an optional field for users to identify CIDR blocks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for client certificates on the cluster.</summary>
    public class ClientCertificateConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Issue a client certificate.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("issueClientCertificate")]
        public virtual System.Nullable<bool> IssueClientCertificate { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration options for the Cloud Run feature.</summary>
    public class CloudRunConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether Cloud Run addon is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Which load balancer type is installed for Cloud Run.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadBalancerType")]
        public virtual string LoadBalancerType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A Google Kubernetes Engine cluster.</summary>
    public class Cluster : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Configurations for the various addons available to run in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("addonsConfig")]
        public virtual AddonsConfig AddonsConfig { get; set; }

        /// <summary>
        /// The list of user specified Kubernetes feature gates. Each string represents the activation status of a
        /// feature gate (e.g. "featureX=true" or "featureX=false")
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alphaClusterFeatureGates")]
        public virtual System.Collections.Generic.IList<string> AlphaClusterFeatureGates { get; set; }

        /// <summary>Configuration for limiting anonymous access to all endpoints except the health checks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("anonymousAuthenticationConfig")]
        public virtual AnonymousAuthenticationConfig AnonymousAuthenticationConfig { get; set; }

        /// <summary>Configuration controlling RBAC group membership information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authenticatorGroupsConfig")]
        public virtual AuthenticatorGroupsConfig AuthenticatorGroupsConfig { get; set; }

        /// <summary>Autopilot configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autopilot")]
        public virtual Autopilot Autopilot { get; set; }

        /// <summary>Cluster-level autoscaling configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoscaling")]
        public virtual ClusterAutoscaling Autoscaling { get; set; }

        /// <summary>Configuration for Binary Authorization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("binaryAuthorization")]
        public virtual BinaryAuthorization BinaryAuthorization { get; set; }

        /// <summary>
        /// The IP address range of the container pods in this cluster, in
        /// [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation (e.g. `10.96.0.0/14`). Leave
        /// blank to have one automatically chosen or specify a `/14` block in `10.0.0.0/8`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterIpv4Cidr")]
        public virtual string ClusterIpv4Cidr { get; set; }

        /// <summary>Telemetry integration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterTelemetry")]
        public virtual ClusterTelemetry ClusterTelemetry { get; set; }

        /// <summary>
        /// Optional. Deprecated: Compliance Posture is no longer supported. For more details, see
        /// https://cloud.google.com/kubernetes-engine/docs/deprecations/posture-management-deprecation. Enable/Disable
        /// Compliance Posture features for the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compliancePostureConfig")]
        public virtual CompliancePostureConfig CompliancePostureConfig { get; set; }

        /// <summary>Which conditions caused the current cluster state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("conditions")]
        public virtual System.Collections.Generic.IList<StatusCondition> Conditions { get; set; }

        /// <summary>
        /// Configuration of Confidential Nodes. All the nodes in the cluster will be Confidential VM once enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("confidentialNodes")]
        public virtual ConfidentialNodes ConfidentialNodes { get; set; }

        /// <summary>Configuration for control plane egress control.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("controlPlaneEgress")]
        public virtual ControlPlaneEgress ControlPlaneEgress { get; set; }

        /// <summary>Configuration for all cluster's control plane endpoints.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("controlPlaneEndpointsConfig")]
        public virtual ControlPlaneEndpointsConfig ControlPlaneEndpointsConfig { get; set; }

        /// <summary>Configuration for the fine-grained cost allocation feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("costManagementConfig")]
        public virtual CostManagementConfig CostManagementConfig { get; set; }

        /// <summary>
        /// Output only. The time the cluster was created, in [RFC3339](https://www.ietf.org/rfc/rfc3339.txt) text
        /// format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createTime")]
        public virtual string CreateTime { get; set; }

        /// <summary>
        /// Output only. The current emulated version of the master endpoint. The version is in minor version format,
        /// e.g. 1.30. No value or empty string means the cluster has no emulated version.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentEmulatedVersion")]
        public virtual string CurrentEmulatedVersion { get; set; }

        /// <summary>Output only. The current software version of the master endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentMasterVersion")]
        public virtual string CurrentMasterVersion { get; set; }

        /// <summary>
        /// Output only. The number of nodes currently in the cluster. Deprecated. Call Kubernetes API directly to
        /// retrieve node information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentNodeCount")]
        public virtual System.Nullable<int> CurrentNodeCount { get; set; }

        /// <summary>
        /// Output only. Deprecated, use
        /// [NodePool.version](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1beta1/projects.locations.clusters.nodePools)
        /// instead. The current version of the node software components. If they are currently at multiple versions
        /// because they're in the process of being upgraded, this reflects the minimum version of all nodes.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentNodeVersion")]
        public virtual string CurrentNodeVersion { get; set; }

        /// <summary>Configuration of etcd encryption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseEncryption")]
        public virtual DatabaseEncryption DatabaseEncryption { get; set; }

        /// <summary>
        /// The default constraint on the maximum number of pods that can be run simultaneously on a node in the node
        /// pool of this cluster. Only honored if cluster created with IP Alias support.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultMaxPodsConstraint")]
        public virtual MaxPodsConstraint DefaultMaxPodsConstraint { get; set; }

        /// <summary>An optional description of this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Kubernetes open source beta apis enabled on the cluster. Only beta apis.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableK8sBetaApis")]
        public virtual K8sBetaAPIConfig EnableK8sBetaApis { get; set; }

        /// <summary>
        /// Kubernetes alpha features are enabled on this cluster. This includes alpha API groups (e.g. v1beta1) and
        /// features that may not be production ready in the kubernetes version of the master and nodes. The cluster has
        /// no SLA for uptime and master/node upgrades are disabled. Alpha enabled clusters are automatically deleted
        /// thirty days after creation.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableKubernetesAlpha")]
        public virtual System.Nullable<bool> EnableKubernetesAlpha { get; set; }

        /// <summary>
        /// Enable the ability to use Cloud TPUs in this cluster. This field is deprecated, use tpu_config.enabled
        /// instead. This field is deprecated due to the deprecation of 2VM TPU. The end of life date for 2VM TPU is
        /// 2025-04-25.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableTpu")]
        public virtual System.Nullable<bool> EnableTpu { get; set; }

        /// <summary>
        /// Output only. The IP address of this cluster's master endpoint. The endpoint can be accessed from the
        /// internet at `https://username:password@endpoint/`. See the `masterAuth` property of this resource for
        /// username and password information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpoint")]
        public virtual string Endpoint { get; set; }

        /// <summary>
        /// GKE Enterprise Configuration. Deprecated: GKE Enterprise features are now available without an Enterprise
        /// tier.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enterpriseConfig")]
        public virtual EnterpriseConfig EnterpriseConfig { get; set; }

        /// <summary>
        /// This checksum is computed by the server based on the value of cluster fields, and may be sent on update
        /// requests to ensure the client has an up-to-date value before proceeding.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Output only. The time the cluster will be automatically deleted in
        /// [RFC3339](https://www.ietf.org/rfc/rfc3339.txt) text format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expireTime")]
        public virtual string ExpireTime { get; set; }

        /// <summary>Fleet information for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fleet")]
        public virtual Fleet Fleet { get; set; }

        /// <summary>Configuration for GKE auto upgrades.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeAutoUpgradeConfig")]
        public virtual GkeAutoUpgradeConfig GkeAutoUpgradeConfig { get; set; }

        /// <summary>Output only. Unique id for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>Configuration for Identity Service component.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("identityServiceConfig")]
        public virtual IdentityServiceConfig IdentityServiceConfig { get; set; }

        /// <summary>
        /// The initial Kubernetes version for this cluster. Valid versions are those found in validMasterVersions
        /// returned by getServerConfig. The version can be upgraded over time; such upgrades are reflected in
        /// currentMasterVersion and currentNodeVersion. Users may specify either explicit versions offered by
        /// Kubernetes Engine or version aliases, which have the following behavior: - "latest": picks the highest valid
        /// Kubernetes version - "1.X": picks the highest valid patch+gke.N patch in the 1.X version - "1.X.Y": picks
        /// the highest valid gke.N patch in the 1.X.Y version - "1.X.Y-gke.N": picks an explicit Kubernetes version -
        /// "","-": picks the default Kubernetes version
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialClusterVersion")]
        public virtual string InitialClusterVersion { get; set; }

        /// <summary>
        /// The number of nodes to create in this cluster. You must ensure that your Compute Engine [resource
        /// quota](https://cloud.google.com/compute/quotas) is sufficient for this number of instances. You must also
        /// have available firewall and routes quota. For requests, this field should only be used in lieu of a
        /// "node_pool" object, since this configuration (along with the "node_config") will be used to create a
        /// "NodePool" object with an auto-generated name. Do not use this and a node_pool at the same time. If this
        /// field is unset or 0 and no "node_pool" is specified, the cluster is created without any node pool on GKE
        /// versions that support it. On earlier versions, the request is rejected with an INVALID_ARGUMENT error. This
        /// field is deprecated, use node_pool.initial_node_count instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialNodeCount")]
        public virtual System.Nullable<int> InitialNodeCount { get; set; }

        /// <summary>Output only. Deprecated. Use node_pools.instance_group_urls.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceGroupUrls")]
        public virtual System.Collections.Generic.IList<string> InstanceGroupUrls { get; set; }

        /// <summary>Configuration for cluster IP allocation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAllocationPolicy")]
        public virtual IPAllocationPolicy IpAllocationPolicy { get; set; }

        /// <summary>The fingerprint of the set of labels for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labelFingerprint")]
        public virtual string LabelFingerprint { get; set; }

        /// <summary>Configuration for the legacy ABAC authorization mode.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("legacyAbac")]
        public virtual LegacyAbac LegacyAbac { get; set; }

        /// <summary>
        /// Output only. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/regions-zones/regions-zones#available) or
        /// [region](https://cloud.google.com/compute/docs/regions-zones/regions-zones#available) in which the cluster
        /// resides.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>
        /// The list of Google Compute Engine [zones](https://cloud.google.com/compute/docs/zones#available) in which
        /// the cluster's nodes should be located. This field provides a default value if
        /// [NodePool.Locations](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1/projects.locations.clusters.nodePools#NodePool.FIELDS.locations)
        /// are not specified during node pool creation. Warning: changing cluster locations will update the
        /// [NodePool.Locations](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1/projects.locations.clusters.nodePools#NodePool.FIELDS.locations)
        /// of all node pools and will result in nodes being added and/or removed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<string> Locations { get; set; }

        /// <summary>Logging configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loggingConfig")]
        public virtual LoggingConfig LoggingConfig { get; set; }

        /// <summary>
        /// The logging service the cluster should use to write logs. Currently available options: *
        /// `logging.googleapis.com/kubernetes` - The Cloud Logging service with a Kubernetes-native resource model *
        /// `logging.googleapis.com` - The legacy Cloud Logging service (no longer available as of GKE 1.15). * `none` -
        /// no logs will be exported from the cluster. If left as an empty string,`logging.googleapis.com/kubernetes`
        /// will be used for GKE 1.14+ or `logging.googleapis.com` for earlier versions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loggingService")]
        public virtual string LoggingService { get; set; }

        /// <summary>Configure the maintenance policy for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenancePolicy")]
        public virtual MaintenancePolicy MaintenancePolicy { get; set; }

        /// <summary>Configuration for managed machine learning diagnostics.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("managedMachineLearningDiagnosticsConfig")]
        public virtual ManagedMachineLearningDiagnosticsConfig ManagedMachineLearningDiagnosticsConfig { get; set; }

        /// <summary>Configuration for Managed OpenTelemetry pipeline.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("managedOpentelemetryConfig")]
        public virtual ManagedOpenTelemetryConfig ManagedOpentelemetryConfig { get; set; }

        /// <summary>Configuration for master components.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("master")]
        public virtual Master Master { get; set; }

        /// <summary>
        /// The authentication information for accessing the master endpoint. If unspecified, the defaults are used: For
        /// clusters before v1.12, if master_auth is unspecified, `username` will be set to "admin", a random password
        /// will be generated, and a client certificate will be issued.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("masterAuth")]
        public virtual MasterAuth MasterAuth { get; set; }

        /// <summary>
        /// The configuration options for master authorized networks feature. Deprecated: Use
        /// ControlPlaneEndpointsConfig.IPEndpointsConfig.authorized_networks_config instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("masterAuthorizedNetworksConfig")]
        public virtual MasterAuthorizedNetworksConfig MasterAuthorizedNetworksConfig { get; set; }

        /// <summary>
        /// The IP prefix in CIDR notation to use for the hosted master network. This prefix will be used for assigning
        /// private IP addresses to the master or set of masters, as well as the ILB VIP. This field is deprecated, use
        /// private_cluster_config.master_ipv4_cidr_block instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("masterIpv4CidrBlock")]
        public virtual string MasterIpv4CidrBlock { get; set; }

        /// <summary>Configuration for issuance of mTLS keys and certificates to Kubernetes pods.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("meshCertificates")]
        public virtual MeshCertificates MeshCertificates { get; set; }

        /// <summary>Monitoring configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringConfig")]
        public virtual MonitoringConfig MonitoringConfig { get; set; }

        /// <summary>
        /// The monitoring service the cluster should use to write metrics. Currently available options: *
        /// `monitoring.googleapis.com/kubernetes` - The Cloud Monitoring service with a Kubernetes-native resource
        /// model * `monitoring.googleapis.com` - The legacy Cloud Monitoring service (no longer available as of GKE
        /// 1.15). * `none` - No metrics will be exported from the cluster. If left as an empty
        /// string,`monitoring.googleapis.com/kubernetes` will be used for GKE 1.14+ or `monitoring.googleapis.com` for
        /// earlier versions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringService")]
        public virtual string MonitoringService { get; set; }

        /// <summary>
        /// The name of this cluster. The name must be unique within this project and location (e.g. zone or region),
        /// and can be up to 40 characters with the following restrictions: * Lowercase letters, numbers, and hyphens
        /// only. * Must start with a letter. * Must end with a number or a letter.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// The name of the Google Compute Engine
        /// [network](https://cloud.google.com/compute/docs/networks-and-firewalls#networks) to which the cluster is
        /// connected. If left unspecified, the `default` network will be used. On output this shows the network ID
        /// instead of the name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Configuration for cluster networking.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkConfig")]
        public virtual NetworkConfig NetworkConfig { get; set; }

        /// <summary>Configuration options for the NetworkPolicy feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkPolicy")]
        public virtual NetworkPolicy NetworkPolicy { get; set; }

        /// <summary>
        /// Parameters used in creating the cluster's nodes. For requests, this field should only be used in lieu of a
        /// "node_pool" object, since this configuration (along with the "initial_node_count") will be used to create a
        /// "NodePool" object with an auto-generated name. Do not use this and a node_pool at the same time. If no node
        /// pool is created (see "initial_node_count"), this field is ignored. For responses, this field will be
        /// populated with the node configuration of the first node pool, and is unset if the cluster has no node pools.
        /// (For configuration of each node pool, see `node_pool.config`) If unspecified, the defaults are used. This
        /// field is deprecated, use node_pool.config instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeConfig")]
        public virtual NodeConfig NodeConfig { get; set; }

        /// <summary>Optional. Configuration for Node Creation Mode.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeCreationConfig")]
        public virtual NodeCreationConfig NodeCreationConfig { get; set; }

        /// <summary>
        /// Output only. The size of the address space on each node for hosting containers. This is provisioned from
        /// within the `container_ipv4_cidr` range. This field will only be set when cluster is in route-based network
        /// mode.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeIpv4CidrSize")]
        public virtual System.Nullable<int> NodeIpv4CidrSize { get; set; }

        /// <summary>
        /// Node pool configs that apply to all auto-provisioned node pools in autopilot clusters and node
        /// auto-provisioning enabled clusters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolAutoConfig")]
        public virtual NodePoolAutoConfig NodePoolAutoConfig { get; set; }

        /// <summary>
        /// Default NodePool settings for the entire cluster. These settings are overridden if specified on the specific
        /// NodePool object.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolDefaults")]
        public virtual NodePoolDefaults NodePoolDefaults { get; set; }

        /// <summary>
        /// The node pool upgrade concurrency config of the cluster. This field is used for auto upgrade.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolUpgradeConcurrencyConfig")]
        public virtual NodePoolUpgradeConcurrencyConfig NodePoolUpgradeConcurrencyConfig { get; set; }

        /// <summary>
        /// The node pools associated with this cluster. This field should not be set if "node_config" or
        /// "initial_node_count" are specified. This list can be empty, for example for a cluster created without a node
        /// pool (see "initial_node_count").
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePools")]
        public virtual System.Collections.Generic.IList<NodePool> NodePools { get; set; }

        /// <summary>Notification configuration of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("notificationConfig")]
        public virtual NotificationConfig NotificationConfig { get; set; }

        /// <summary>
        /// The configuration of the parent product of the cluster. This field is used by Google internal products that
        /// are built on top of the GKE cluster and take the ownership of the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("parentProductConfig")]
        public virtual ParentProductConfig ParentProductConfig { get; set; }

        /// <summary>The config for pod autoscaling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podAutoscaling")]
        public virtual PodAutoscaling PodAutoscaling { get; set; }

        /// <summary>Configuration for the PodSecurityPolicy feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podSecurityPolicyConfig")]
        public virtual PodSecurityPolicyConfig PodSecurityPolicyConfig { get; set; }

        /// <summary>
        /// If this is a private cluster setup. Private clusters are clusters that, by default have no external IP
        /// addresses on the nodes and where nodes and the master communicate over private IP addresses. This field is
        /// deprecated, use private_cluster_config.enable_private_nodes instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateCluster")]
        public virtual System.Nullable<bool> PrivateCluster { get; set; }

        /// <summary>Configuration for private cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateClusterConfig")]
        public virtual PrivateClusterConfig PrivateClusterConfig { get; set; }

        /// <summary>
        /// Deprecated: Use SecurityPostureConfig instead. Enable/Disable Protect API features for the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protectConfig")]
        public virtual ProtectConfig ProtectConfig { get; set; }

        /// <summary>
        /// RBACBindingConfig allows user to restrict ClusterRoleBindings an RoleBindings that can be created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rbacBindingConfig")]
        public virtual RBACBindingConfig RbacBindingConfig { get; set; }

        /// <summary>
        /// Release channel configuration. If left unspecified on cluster creation and a version is specified, the
        /// cluster is enrolled in the most mature release channel where the version is available (first checking
        /// STABLE, then REGULAR, and finally RAPID). Otherwise, if no release channel configuration and no version is
        /// specified, the cluster is enrolled in the REGULAR channel with its default version.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("releaseChannel")]
        public virtual ReleaseChannel ReleaseChannel { get; set; }

        /// <summary>
        /// The resource labels for the cluster to use to annotate any related Google Compute Engine resources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceLabels")]
        public virtual System.Collections.Generic.IDictionary<string, string> ResourceLabels { get; set; }

        /// <summary>
        /// Configuration for exporting resource usages. Resource usage export is disabled when this config unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceUsageExportConfig")]
        public virtual ResourceUsageExportConfig ResourceUsageExportConfig { get; set; }

        /// <summary>
        /// The rollback safe upgrade information of the cluster. This field is used when user manually triggers a
        /// rollback safe upgrade.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rollbackSafeUpgrade")]
        public virtual RollbackSafeUpgrade RollbackSafeUpgrade { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzi")]
        public virtual System.Nullable<bool> SatisfiesPzi { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzs")]
        public virtual System.Nullable<bool> SatisfiesPzs { get; set; }

        /// <summary>Optional. Configuration for scheduled upgrades.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scheduleUpgradeConfig")]
        public virtual ScheduleUpgradeConfig ScheduleUpgradeConfig { get; set; }

        /// <summary>Secret CSI driver configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretManagerConfig")]
        public virtual SecretManagerConfig SecretManagerConfig { get; set; }

        /// <summary>Configuration for sync Secret Manager secrets as k8s secrets.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretSyncConfig")]
        public virtual SecretSyncConfig SecretSyncConfig { get; set; }

        /// <summary>Optional. Enable/Disable Security Posture API features for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("securityPostureConfig")]
        public virtual SecurityPostureConfig SecurityPostureConfig { get; set; }

        /// <summary>Output only. Server-defined URL for the resource.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selfLink")]
        public virtual string SelfLink { get; set; }

        /// <summary>
        /// Output only. The IP address range of the Kubernetes services in this cluster, in
        /// [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation (e.g. `1.2.3.4/29`). Service
        /// addresses are typically put in the last `/16` from the container CIDR.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("servicesIpv4Cidr")]
        public virtual string ServicesIpv4Cidr { get; set; }

        /// <summary>Shielded Nodes configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shieldedNodes")]
        public virtual ShieldedNodes ShieldedNodes { get; set; }

        /// <summary>Output only. The current status of this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>
        /// Output only. Deprecated. Use conditions instead. Additional information about the current status of this
        /// cluster, if available.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statusMessage")]
        public virtual string StatusMessage { get; set; }

        /// <summary>
        /// The name of the Google Compute Engine [subnetwork](https://cloud.google.com/compute/docs/subnetworks) to
        /// which the cluster is connected. On output this shows the subnetwork ID instead of the name.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>
        /// Optional. The cluster-level default node version to be used for newly created node pools where the node
        /// version is not explicitly specified. The node version is also used to reconcile existing node pools to this
        /// version.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetNodeVersion")]
        public virtual string TargetNodeVersion { get; set; }

        /// <summary>
        /// Configuration for Cloud TPU support; This field is deprecated due to the deprecation of 2VM TPU. The end of
        /// life date for 2VM TPU is 2025-04-25.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tpuConfig")]
        public virtual TpuConfig TpuConfig { get; set; }

        /// <summary>
        /// Output only. The IP address range of the Cloud TPUs in this cluster, in
        /// [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation (e.g. `1.2.3.4/29`). This
        /// field is deprecated due to the deprecation of 2VM TPU. The end of life date for 2VM TPU is 2025-04-25.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tpuIpv4CidrBlock")]
        public virtual string TpuIpv4CidrBlock { get; set; }

        /// <summary>The Custom keys configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userManagedKeysConfig")]
        public virtual UserManagedKeysConfig UserManagedKeysConfig { get; set; }

        /// <summary>Cluster-level Vertical Pod Autoscaling configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verticalPodAutoscaling")]
        public virtual VerticalPodAutoscaling VerticalPodAutoscaling { get; set; }

        /// <summary>
        /// Configuration for direct-path (via ALTS) with workload identity. This feature is not officially supported
        /// for external customers in Kubernetes Engine when using Workload Identity.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadAltsConfig")]
        public virtual WorkloadALTSConfig WorkloadAltsConfig { get; set; }

        /// <summary>Configuration for issuance of mTLS keys and certificates to Kubernetes pods.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadCertificates")]
        public virtual WorkloadCertificates WorkloadCertificates { get; set; }

        /// <summary>Configuration for the use of Kubernetes Service Accounts in IAM policies.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadIdentityConfig")]
        public virtual WorkloadIdentityConfig WorkloadIdentityConfig { get; set; }

        /// <summary>
        /// Output only. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field is
        /// deprecated, use location instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }
    }

    /// <summary>
    /// ClusterAutoscaling contains global, per-cluster information required by Cluster Autoscaler to automatically
    /// adjust the size of the cluster and create/delete node pools based on the current needs.
    /// </summary>
    public class ClusterAutoscaling : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Autopilot general profile for the cluster, which defines the configuration for the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autopilotGeneralProfile")]
        public virtual string AutopilotGeneralProfile { get; set; }

        /// <summary>
        /// The list of Google Compute Engine [zones](https://cloud.google.com/compute/docs/zones#available) in which
        /// the NodePool's nodes can be created by NAP.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoprovisioningLocations")]
        public virtual System.Collections.Generic.IList<string> AutoprovisioningLocations { get; set; }

        /// <summary>AutoprovisioningNodePoolDefaults contains defaults for a node pool created by NAP.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoprovisioningNodePoolDefaults")]
        public virtual AutoprovisioningNodePoolDefaults AutoprovisioningNodePoolDefaults { get; set; }

        /// <summary>Optional. Configures restrictions related to autoprovisioning settings.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoprovisioningRestrictionConfig")]
        public virtual AutoprovisioningRestrictionConfig AutoprovisioningRestrictionConfig { get; set; }

        /// <summary>Defines autoscaling behaviour.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoscalingProfile")]
        public virtual string AutoscalingProfile { get; set; }

        /// <summary>Default compute class is a configuration for default compute class.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultComputeClassConfig")]
        public virtual DefaultComputeClassConfig DefaultComputeClassConfig { get; set; }

        /// <summary>Enables automatic node pool creation and deletion.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableNodeAutoprovisioning")]
        public virtual System.Nullable<bool> EnableNodeAutoprovisioning { get; set; }

        /// <summary>
        /// Optional. Disable GKE managed autoscaling in the cluster. This setting disables the CA component in the
        /// cluster. It is used to enable self-hosting of GKE CA by customer.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("managedAutoscalingDisabled")]
        public virtual System.Nullable<bool> ManagedAutoscalingDisabled { get; set; }

        /// <summary>
        /// Contains global constraints regarding minimum and maximum amount of resources in the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceLimits")]
        public virtual System.Collections.Generic.IList<ResourceLimit> ResourceLimits { get; set; }

        /// <summary>Optional. Configuration for scale-to-zero.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scaleToZeroConfig")]
        public virtual ScaleToZeroConfig ScaleToZeroConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration of all network bandwidth tiers</summary>
    public class ClusterNetworkPerformanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Specifies the total network bandwidth tier for the NodePool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalEgressBandwidthTier")]
        public virtual string TotalEgressBandwidthTier { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ClusterPolicyConfig stores the configuration for cluster wide policies.</summary>
    public class ClusterPolicyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Denotes preventing standard node pools and requiring only autopilot node pools.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("noStandardNodePools")]
        public virtual System.Nullable<bool> NoStandardNodePools { get; set; }

        /// <summary>Denotes preventing impersonation and CSRs for GKE System users.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("noSystemImpersonation")]
        public virtual System.Nullable<bool> NoSystemImpersonation { get; set; }

        /// <summary>
        /// Denotes that preventing creation and mutation of resources in GKE managed namespaces and cluster-scoped GKE
        /// managed resources .
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("noSystemMutation")]
        public virtual System.Nullable<bool> NoSystemMutation { get; set; }

        /// <summary>Denotes preventing unsafe webhooks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("noUnsafeWebhooks")]
        public virtual System.Nullable<bool> NoUnsafeWebhooks { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Telemetry integration for the cluster.</summary>
    public class ClusterTelemetry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Type of the integration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// ClusterUpdate describes an update to the cluster. Exactly one update can be applied to a cluster with each
    /// request, so at most one field can be provided.
    /// </summary>
    public class ClusterUpdate : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The additional pod ranges to be added to the cluster. These pod ranges can be used by node pools to allocate
        /// pod IPs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalPodRangesConfig")]
        public virtual AdditionalPodRangesConfig AdditionalPodRangesConfig { get; set; }

        /// <summary>The desired config for additional subnetworks attached to the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAdditionalIpRangesConfig")]
        public virtual DesiredAdditionalIPRangesConfig DesiredAdditionalIpRangesConfig { get; set; }

        /// <summary>Configurations for the various addons available to run in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAddonsConfig")]
        public virtual AddonsConfig DesiredAddonsConfig { get; set; }

        /// <summary>Optional. The desired ambient networking configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAmbientNetworkingConfig")]
        public virtual AmbientNetworkingConfig DesiredAmbientNetworkingConfig { get; set; }

        /// <summary>Configuration for limiting anonymous access to all endpoints except the health checks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAnonymousAuthenticationConfig")]
        public virtual AnonymousAuthenticationConfig DesiredAnonymousAuthenticationConfig { get; set; }

        /// <summary>AuthenticatorGroupsConfig specifies the config for the cluster security groups settings.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAuthenticatorGroupsConfig")]
        public virtual AuthenticatorGroupsConfig DesiredAuthenticatorGroupsConfig { get; set; }

        /// <summary>AutoIpamConfig contains all information related to Auto IPAM</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAutoIpamConfig")]
        public virtual AutoIpamConfig DesiredAutoIpamConfig { get; set; }

        /// <summary>The desired autopilot cluster policies that to be enforced in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAutopilotClusterPolicyConfig")]
        public virtual ClusterPolicyConfig DesiredAutopilotClusterPolicyConfig { get; set; }

        /// <summary>WorkloadPolicyConfig is the configuration related to GCW workload policy</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredAutopilotWorkloadPolicyConfig")]
        public virtual WorkloadPolicyConfig DesiredAutopilotWorkloadPolicyConfig { get; set; }

        /// <summary>The desired configuration options for the Binary Authorization feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredBinaryAuthorization")]
        public virtual BinaryAuthorization DesiredBinaryAuthorization { get; set; }

        /// <summary>Cluster-level autoscaling configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredClusterAutoscaling")]
        public virtual ClusterAutoscaling DesiredClusterAutoscaling { get; set; }

        /// <summary>The desired telemetry integration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredClusterTelemetry")]
        public virtual ClusterTelemetry DesiredClusterTelemetry { get; set; }

        /// <summary>
        /// Deprecated: Compliance Posture is no longer supported. For more details, see
        /// https://cloud.google.com/kubernetes-engine/docs/deprecations/posture-management-deprecation. Enable/Disable
        /// Compliance Posture features for the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredCompliancePostureConfig")]
        public virtual CompliancePostureConfig DesiredCompliancePostureConfig { get; set; }

        /// <summary>The desired containerd config for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredContainerdConfig")]
        public virtual ContainerdConfig DesiredContainerdConfig { get; set; }

        /// <summary>The desired control plane egress control config for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredControlPlaneEgress")]
        public virtual ControlPlaneEgress DesiredControlPlaneEgress { get; set; }

        /// <summary>Control plane endpoints configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredControlPlaneEndpointsConfig")]
        public virtual ControlPlaneEndpointsConfig DesiredControlPlaneEndpointsConfig { get; set; }

        /// <summary>The desired configuration for the fine-grained cost allocation feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredCostManagementConfig")]
        public virtual CostManagementConfig DesiredCostManagementConfig { get; set; }

        /// <summary>Configuration of etcd encryption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredDatabaseEncryption")]
        public virtual DatabaseEncryption DesiredDatabaseEncryption { get; set; }

        /// <summary>The desired datapath provider for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredDatapathProvider")]
        public virtual string DesiredDatapathProvider { get; set; }

        /// <summary>
        /// Override the default setting of whether future created nodes have private IP addresses only, namely
        /// NetworkConfig.default_enable_private_nodes
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredDefaultEnablePrivateNodes")]
        public virtual System.Nullable<bool> DesiredDefaultEnablePrivateNodes { get; set; }

        /// <summary>The desired status of whether to disable default sNAT for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredDefaultSnatStatus")]
        public virtual DefaultSnatStatus DesiredDefaultSnatStatus { get; set; }

        /// <summary>Enable/Disable L4 LB VPC firewall reconciliation for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredDisableL4LbFirewallReconciliation")]
        public virtual System.Nullable<bool> DesiredDisableL4LbFirewallReconciliation { get; set; }

        /// <summary>DNSConfig contains clusterDNS config for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredDnsConfig")]
        public virtual DNSConfig DesiredDnsConfig { get; set; }

        /// <summary>Optional. The desired emulated version for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredEmulatedVersion")]
        public virtual string DesiredEmulatedVersion { get; set; }

        /// <summary>Enable/Disable Cilium Clusterwide Network Policy for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredEnableCiliumClusterwideNetworkPolicy")]
        public virtual System.Nullable<bool> DesiredEnableCiliumClusterwideNetworkPolicy { get; set; }

        /// <summary>Enable/Disable FQDN Network Policy for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredEnableFqdnNetworkPolicy")]
        public virtual System.Nullable<bool> DesiredEnableFqdnNetworkPolicy { get; set; }

        /// <summary>Enable/Disable Multi-Networking for the cluster</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredEnableMultiNetworking")]
        public virtual System.Nullable<bool> DesiredEnableMultiNetworking { get; set; }

        /// <summary>
        /// Enable/Disable private endpoint for the cluster's master. Deprecated: Use
        /// desired_control_plane_endpoints_config.ip_endpoints_config.enable_public_endpoint instead. Note that the
        /// value of enable_public_endpoint is reversed: if enable_private_endpoint is false, then
        /// enable_public_endpoint will be true.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredEnablePrivateEndpoint")]
        public virtual System.Nullable<bool> DesiredEnablePrivateEndpoint { get; set; }

        /// <summary>
        /// The desired enterprise configuration for the cluster. Deprecated: GKE Enterprise features are now available
        /// without an Enterprise tier.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredEnterpriseConfig")]
        public virtual DesiredEnterpriseConfig DesiredEnterpriseConfig { get; set; }

        /// <summary>The desired fleet configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredFleet")]
        public virtual Fleet DesiredFleet { get; set; }

        /// <summary>The desired config of Gateway API on this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredGatewayApiConfig")]
        public virtual GatewayAPIConfig DesiredGatewayApiConfig { get; set; }

        /// <summary>The desired GCFS config for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredGcfsConfig")]
        public virtual GcfsConfig DesiredGcfsConfig { get; set; }

        /// <summary>Optional. The desired Granular NAT configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredGranularNatConfig")]
        public virtual GranularNATConfig DesiredGranularNatConfig { get; set; }

        /// <summary>
        /// HostMaintenancePolicy contains the desired maintenance policy for the Google Compute Engine hosts.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredHostMaintenancePolicy")]
        public virtual HostMaintenancePolicy DesiredHostMaintenancePolicy { get; set; }

        /// <summary>The desired Identity Service component configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredIdentityServiceConfig")]
        public virtual IdentityServiceConfig DesiredIdentityServiceConfig { get; set; }

        /// <summary>
        /// The desired name of the image to use for this node. This is used to create clusters using a custom image.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredImage")]
        public virtual string DesiredImage { get; set; }

        /// <summary>
        /// The project containing the desired image to use for this node. This is used to create clusters using a
        /// custom image.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredImageProject")]
        public virtual string DesiredImageProject { get; set; }

        /// <summary>
        /// The desired image type for the node pool. NOTE: Set the "desired_node_pool" field as well.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredImageType")]
        public virtual string DesiredImageType { get; set; }

        /// <summary>
        /// Specify the details of in-transit encryption. Now named inter-node transparent encryption.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredInTransitEncryptionConfig")]
        public virtual string DesiredInTransitEncryptionConfig { get; set; }

        /// <summary>The desired config of Intra-node visibility.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredIntraNodeVisibilityConfig")]
        public virtual IntraNodeVisibilityConfig DesiredIntraNodeVisibilityConfig { get; set; }

        /// <summary>Beta APIs enabled for cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredK8sBetaApis")]
        public virtual K8sBetaAPIConfig DesiredK8sBetaApis { get; set; }

        /// <summary>The desired L4 Internal Load Balancer Subsetting configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredL4ilbSubsettingConfig")]
        public virtual ILBSubsettingConfig DesiredL4ilbSubsettingConfig { get; set; }

        /// <summary>
        /// The desired list of Google Compute Engine [zones](https://cloud.google.com/compute/docs/zones#available) in
        /// which the cluster's nodes should be located. This list must always include the cluster's primary zone.
        /// Warning: changing cluster locations will update the locations of all node pools and will result in nodes
        /// being added and/or removed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredLocations")]
        public virtual System.Collections.Generic.IList<string> DesiredLocations { get; set; }

        /// <summary>The desired logging configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredLoggingConfig")]
        public virtual LoggingConfig DesiredLoggingConfig { get; set; }

        /// <summary>
        /// The logging service the cluster should use to write logs. Currently available options: *
        /// `logging.googleapis.com/kubernetes` - The Cloud Logging service with a Kubernetes-native resource model *
        /// `logging.googleapis.com` - The legacy Cloud Logging service (no longer available as of GKE 1.15). * `none` -
        /// no logs will be exported from the cluster. If left as an empty string,`logging.googleapis.com/kubernetes`
        /// will be used for GKE 1.14+ or `logging.googleapis.com` for earlier versions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredLoggingService")]
        public virtual string DesiredLoggingService { get; set; }

        /// <summary>The desired managed machine learning diagnostics configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredManagedMachineLearningDiagnosticsConfig")]
        public virtual ManagedMachineLearningDiagnosticsConfig DesiredManagedMachineLearningDiagnosticsConfig { get; set; }

        /// <summary>The desired managed open telemetry configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredManagedOpentelemetryConfig")]
        public virtual ManagedOpenTelemetryConfig DesiredManagedOpentelemetryConfig { get; set; }

        /// <summary>Configuration for master components.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredMaster")]
        public virtual Master DesiredMaster { get; set; }

        /// <summary>
        /// The desired configuration options for master authorized networks feature. Deprecated: Use
        /// desired_control_plane_endpoints_config.ip_endpoints_config.authorized_networks_config instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredMasterAuthorizedNetworksConfig")]
        public virtual MasterAuthorizedNetworksConfig DesiredMasterAuthorizedNetworksConfig { get; set; }

        /// <summary>
        /// The Kubernetes version to change the master to. The only valid value is the latest supported version. Users
        /// may specify either explicit versions offered by Kubernetes Engine or version aliases, which have the
        /// following behavior: - "latest": picks the highest valid Kubernetes version - "1.X": picks the highest valid
        /// patch+gke.N patch in the 1.X version - "1.X.Y": picks the highest valid gke.N patch in the 1.X.Y version -
        /// "1.X.Y-gke.N": picks an explicit Kubernetes version - "-": picks the default Kubernetes version
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredMasterVersion")]
        public virtual string DesiredMasterVersion { get; set; }

        /// <summary>Configuration for issuance of mTLS keys and certificates to Kubernetes pods.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredMeshCertificates")]
        public virtual MeshCertificates DesiredMeshCertificates { get; set; }

        /// <summary>The desired monitoring configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredMonitoringConfig")]
        public virtual MonitoringConfig DesiredMonitoringConfig { get; set; }

        /// <summary>
        /// The monitoring service the cluster should use to write metrics. Currently available options: *
        /// `monitoring.googleapis.com/kubernetes` - The Cloud Monitoring service with a Kubernetes-native resource
        /// model * `monitoring.googleapis.com` - The legacy Cloud Monitoring service (no longer available as of GKE
        /// 1.15). * `none` - No metrics will be exported from the cluster. If left as an empty
        /// string,`monitoring.googleapis.com/kubernetes` will be used for GKE 1.14+ or `monitoring.googleapis.com` for
        /// earlier versions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredMonitoringService")]
        public virtual string DesiredMonitoringService { get; set; }

        /// <summary>The desired network performance config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNetworkPerformanceConfig")]
        public virtual ClusterNetworkPerformanceConfig DesiredNetworkPerformanceConfig { get; set; }

        /// <summary>Optional. The desired network suite tier for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNetworkSuite")]
        public virtual string DesiredNetworkSuite { get; set; }

        /// <summary>The desired network tier configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNetworkTierConfig")]
        public virtual NetworkTierConfig DesiredNetworkTierConfig { get; set; }

        /// <summary>Optional. The desired NodeCreationConfig for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodeCreationConfig")]
        public virtual NodeCreationConfig DesiredNodeCreationConfig { get; set; }

        /// <summary>The desired node kubelet config for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodeKubeletConfig")]
        public virtual NodeKubeletConfig DesiredNodeKubeletConfig { get; set; }

        /// <summary>
        /// The desired node kubelet config for all auto-provisioned node pools in autopilot clusters and node
        /// auto-provisioning enabled clusters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolAutoConfigKubeletConfig")]
        public virtual NodeKubeletConfig DesiredNodePoolAutoConfigKubeletConfig { get; set; }

        /// <summary>
        /// The desired Linux node config for all auto-provisioned node pools in autopilot clusters and node
        /// auto-provisioning enabled clusters. Currently only `cgroup_mode` can be set here.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolAutoConfigLinuxNodeConfig")]
        public virtual LinuxNodeConfig DesiredNodePoolAutoConfigLinuxNodeConfig { get; set; }

        /// <summary>
        /// The desired network tags that apply to all auto-provisioned node pools in autopilot clusters and node
        /// auto-provisioning enabled clusters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolAutoConfigNetworkTags")]
        public virtual NetworkTags DesiredNodePoolAutoConfigNetworkTags { get; set; }

        /// <summary>
        /// The desired resource manager tags that apply to all auto-provisioned node pools in autopilot clusters and
        /// node auto-provisioning enabled clusters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolAutoConfigResourceManagerTags")]
        public virtual ResourceManagerTags DesiredNodePoolAutoConfigResourceManagerTags { get; set; }

        /// <summary>
        /// Autoscaler configuration for the node pool specified in desired_node_pool_id. If there is only one pool in
        /// the cluster and desired_node_pool_id is not provided then the change applies to that single node pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolAutoscaling")]
        public virtual NodePoolAutoscaling DesiredNodePoolAutoscaling { get; set; }

        /// <summary>
        /// The node pool to be upgraded. This field is mandatory if "desired_node_version", "desired_image_family",
        /// "desired_node_pool_autoscaling", or "desired_workload_metadata_config" is specified and there is more than
        /// one node pool on the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolId")]
        public virtual string DesiredNodePoolId { get; set; }

        /// <summary>The desired node pool logging configuration defaults for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolLoggingConfig")]
        public virtual NodePoolLoggingConfig DesiredNodePoolLoggingConfig { get; set; }

        /// <summary>The desired node pool upgrade concurrency configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodePoolUpgradeConcurrencyConfig")]
        public virtual NodePoolUpgradeConcurrencyConfig DesiredNodePoolUpgradeConcurrencyConfig { get; set; }

        /// <summary>
        /// The Kubernetes version to change the nodes to (typically an upgrade). Users may specify either explicit
        /// versions offered by Kubernetes Engine or version aliases, which have the following behavior: - "latest":
        /// picks the highest valid Kubernetes version - "1.X": picks the highest valid patch+gke.N patch in the 1.X
        /// version - "1.X.Y": picks the highest valid gke.N patch in the 1.X.Y version - "1.X.Y-gke.N": picks an
        /// explicit Kubernetes version - "-": picks the Kubernetes master version
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNodeVersion")]
        public virtual string DesiredNodeVersion { get; set; }

        /// <summary>The desired notification configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredNotificationConfig")]
        public virtual NotificationConfig DesiredNotificationConfig { get; set; }

        /// <summary>The desired parent product config for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredParentProductConfig")]
        public virtual ParentProductConfig DesiredParentProductConfig { get; set; }

        /// <summary>The desired config for pod autoscaling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredPodAutoscaling")]
        public virtual PodAutoscaling DesiredPodAutoscaling { get; set; }

        /// <summary>The desired configuration options for the PodSecurityPolicy feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredPodSecurityPolicyConfig")]
        public virtual PodSecurityPolicyConfig DesiredPodSecurityPolicyConfig { get; set; }

        /// <summary>
        /// The desired private cluster configuration. master_global_access_config is the only field that can be changed
        /// via this field. See also ClusterUpdate.desired_enable_private_endpoint for modifying other fields within
        /// PrivateClusterConfig. Deprecated: Use
        /// desired_control_plane_endpoints_config.ip_endpoints_config.global_access instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredPrivateClusterConfig")]
        public virtual PrivateClusterConfig DesiredPrivateClusterConfig { get; set; }

        /// <summary>The desired state of IPv6 connectivity to Google Services.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredPrivateIpv6GoogleAccess")]
        public virtual string DesiredPrivateIpv6GoogleAccess { get; set; }

        /// <summary>The desired privileged admission config for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredPrivilegedAdmissionConfig")]
        public virtual PrivilegedAdmissionConfig DesiredPrivilegedAdmissionConfig { get; set; }

        /// <summary>
        /// Deprecated: Use DesiredSecurityPostureConfig instead. Enable/Disable Protect API features for the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredProtectConfig")]
        public virtual ProtectConfig DesiredProtectConfig { get; set; }

        /// <summary>
        /// RBACBindingConfig allows user to restrict ClusterRoleBindings an RoleBindings that can be created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredRbacBindingConfig")]
        public virtual RBACBindingConfig DesiredRbacBindingConfig { get; set; }

        /// <summary>The desired release channel configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredReleaseChannel")]
        public virtual ReleaseChannel DesiredReleaseChannel { get; set; }

        /// <summary>The desired configuration for exporting resource usage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredResourceUsageExportConfig")]
        public virtual ResourceUsageExportConfig DesiredResourceUsageExportConfig { get; set; }

        /// <summary>The desired rollback safe upgrade configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredRollbackSafeUpgrade")]
        public virtual RollbackSafeUpgrade DesiredRollbackSafeUpgrade { get; set; }

        /// <summary>Optional. The desired scheduled upgrades configuration for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredScheduleUpgradeConfig")]
        public virtual ScheduleUpgradeConfig DesiredScheduleUpgradeConfig { get; set; }

        /// <summary>Enable/Disable Secret Manager Config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredSecretManagerConfig")]
        public virtual SecretManagerConfig DesiredSecretManagerConfig { get; set; }

        /// <summary>Configuration for sync Secret Manager secrets as k8s secrets.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredSecretSyncConfig")]
        public virtual SecretSyncConfig DesiredSecretSyncConfig { get; set; }

        /// <summary>Enable/Disable Security Posture API features for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredSecurityPostureConfig")]
        public virtual SecurityPostureConfig DesiredSecurityPostureConfig { get; set; }

        /// <summary>
        /// ServiceExternalIPsConfig specifies the config for the use of Services with ExternalIPs field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredServiceExternalIpsConfig")]
        public virtual ServiceExternalIPsConfig DesiredServiceExternalIpsConfig { get; set; }

        /// <summary>Configuration for Shielded Nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredShieldedNodes")]
        public virtual ShieldedNodes DesiredShieldedNodes { get; set; }

        /// <summary>
        /// The desired stack type of the cluster. If a stack type is provided and does not match the current stack type
        /// of the cluster, update will attempt to change the stack type to the new type.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredStackType")]
        public virtual string DesiredStackType { get; set; }

        /// <summary>Optional. The desired target node version for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredTargetNodeVersion")]
        public virtual string DesiredTargetNodeVersion { get; set; }

        /// <summary>
        /// The desired Cloud TPU configuration. This field is deprecated due to the deprecation of 2VM TPU. The end of
        /// life date for 2VM TPU is 2025-04-25.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredTpuConfig")]
        public virtual TpuConfig DesiredTpuConfig { get; set; }

        /// <summary>The desired user managed keys config for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredUserManagedKeysConfig")]
        public virtual UserManagedKeysConfig DesiredUserManagedKeysConfig { get; set; }

        /// <summary>Cluster-level Vertical Pod Autoscaling configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredVerticalPodAutoscaling")]
        public virtual VerticalPodAutoscaling DesiredVerticalPodAutoscaling { get; set; }

        /// <summary>
        /// Configuration for direct-path (via ALTS) with workload identity. This feature is not officially supported
        /// for external customers in Kubernetes Engine when using Workload Identity.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredWorkloadAltsConfig")]
        public virtual WorkloadALTSConfig DesiredWorkloadAltsConfig { get; set; }

        /// <summary>Configuration for issuance of mTLS keys and certificates to Kubernetes pods.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredWorkloadCertificates")]
        public virtual WorkloadCertificates DesiredWorkloadCertificates { get; set; }

        /// <summary>Configuration for Workload Identity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredWorkloadIdentityConfig")]
        public virtual WorkloadIdentityConfig DesiredWorkloadIdentityConfig { get; set; }

        /// <summary>Kubernetes open source beta apis enabled on the cluster. Only beta apis</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableK8sBetaApis")]
        public virtual K8sBetaAPIConfig EnableK8sBetaApis { get; set; }

        /// <summary>
        /// The current etag of the cluster. If an etag is provided and does not match the current etag of the cluster,
        /// update will be blocked and an ABORTED error will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Configuration for GKE auto upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeAutoUpgradeConfig")]
        public virtual GkeAutoUpgradeConfig GkeAutoUpgradeConfig { get; set; }

        /// <summary>
        /// The desired private cluster configuration. Has no effect. Use desired_private_cluster_config instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateClusterConfig")]
        public virtual PrivateClusterConfig PrivateClusterConfig { get; set; }

        /// <summary>
        /// The additional pod ranges that are to be removed from the cluster. The pod ranges specified here must have
        /// been specified earlier in the 'additional_pod_ranges_config' argument.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("removedAdditionalPodRangesConfig")]
        public virtual AdditionalPodRangesConfig RemovedAdditionalPodRangesConfig { get; set; }

        /// <summary>
        /// The Custom keys configuration for the cluster. This field is deprecated. Use
        /// ClusterUpdate.desired_user_managed_keys_config instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userManagedKeysConfig")]
        public virtual UserManagedKeysConfig UserManagedKeysConfig { get; set; }
    }

    /// <summary>ClusterUpgradeInfo contains the upgrade information of a cluster.</summary>
    public class ClusterUpgradeInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The auto upgrade status.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoUpgradeStatus")]
        public virtual System.Collections.Generic.IList<string> AutoUpgradeStatus { get; set; }

        /// <summary>The cluster's current minor version's end of extended support timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endOfExtendedSupportTimestamp")]
        public virtual string EndOfExtendedSupportTimestamp { get; set; }

        /// <summary>The cluster's current minor version's end of standard support timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endOfStandardSupportTimestamp")]
        public virtual string EndOfStandardSupportTimestamp { get; set; }

        /// <summary>minor_target_version indicates the target version for minor upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minorTargetVersion")]
        public virtual string MinorTargetVersion { get; set; }

        /// <summary>patch_target_version indicates the target version for patch upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("patchTargetVersion")]
        public virtual string PatchTargetVersion { get; set; }

        /// <summary>The auto upgrade paused reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pausedReason")]
        public virtual System.Collections.Generic.IList<string> PausedReason { get; set; }

        /// <summary>The cluster's rollback-safe upgrade status.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rollbackSafeUpgradeStatus")]
        public virtual RollbackSafeUpgradeStatus RollbackSafeUpgradeStatus { get; set; }

        /// <summary>The list of past auto upgrades.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeDetails")]
        public virtual System.Collections.Generic.IList<UpgradeDetails> UpgradeDetails { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CompatibilityStatus is the status regarding the control plane's compatibility.</summary>
    public class CompatibilityStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The GKE version that the cluster can be safely downgraded to if the cluster is emulating the
        /// previous minor version. It is usually the cluster's previous version before a minor version upgrade.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("downgradableVersion")]
        public virtual string DowngradableVersion { get; set; }

        private string _emulatedVersionTimeRaw;

        private object _emulatedVersionTime;

        /// <summary>
        /// Output only. Last time the control plane became available after a minor version binary upgrade with emulated
        /// version set. It indicates the last time the cluster entered the rollback safe mode.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("emulatedVersionTime")]
        public virtual string EmulatedVersionTimeRaw
        {
            get => _emulatedVersionTimeRaw;
            set
            {
                _emulatedVersionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _emulatedVersionTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="EmulatedVersionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use EmulatedVersionTimeDateTimeOffset instead.")]
        public virtual object EmulatedVersionTime
        {
            get => _emulatedVersionTime;
            set
            {
                _emulatedVersionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _emulatedVersionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="EmulatedVersionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? EmulatedVersionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(EmulatedVersionTimeRaw);
            set => EmulatedVersionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CompleteControlPlaneUpgradeRequest sets the name of target cluster to complete upgrade.</summary>
    public class CompleteControlPlaneUpgradeRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>API request version that initiates this operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CompleteIPRotationRequest moves the cluster master back into single-IP mode.</summary>
    public class CompleteIPRotationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster name) of the cluster to complete IP rotation. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CompleteNodePoolUpgradeRequest sets the name of target node pool to complete upgrade.</summary>
    public class CompleteNodePoolUpgradeRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Deprecated: Compliance Posture is no longer supported. For more details, see
    /// https://cloud.google.com/kubernetes-engine/docs/deprecations/posture-management-deprecation.
    /// CompliancePostureConfig defines the settings needed to enable/disable features for the Compliance Posture.
    /// </summary>
    public class CompliancePostureConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of enabled compliance standards.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("complianceStandards")]
        public virtual System.Collections.Generic.IList<ComplianceStandard> ComplianceStandards { get; set; }

        /// <summary>Defines the enablement mode for Compliance Posture.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Defines the details of a compliance standard.</summary>
    public class ComplianceStandard : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Name of the compliance standard.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("standard")]
        public virtual string Standard { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// ConfidentialNodes is configuration for the confidential nodes feature, which makes nodes run on confidential
    /// VMs.
    /// </summary>
    public class ConfidentialNodes : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Defines the type of technology used by the confidential node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("confidentialInstanceType")]
        public virtual string ConfidentialInstanceType { get; set; }

        /// <summary>Whether Confidential Nodes feature is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration options for the Config Connector add-on.</summary>
    public class ConfigConnectorConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether Cloud Connector is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Parameters for controlling consumption metering.</summary>
    public class ConsumptionMeteringConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether to enable consumption metering for this cluster. If enabled, a second BigQuery table will be created
        /// to hold resource consumption records.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ContainerdConfig contains configuration to customize containerd.</summary>
    public class ContainerdConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// PrivateRegistryAccessConfig is used to configure access configuration for private container registries.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateRegistryAccessConfig")]
        public virtual PrivateRegistryAccessConfig PrivateRegistryAccessConfig { get; set; }

        /// <summary>
        /// RegistryHostConfig configures containerd registry host configuration. Each registry_hosts represents a
        /// hosts.toml file. At most 25 registry_hosts are allowed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("registryHosts")]
        public virtual System.Collections.Generic.IList<RegistryHostConfig> RegistryHosts { get; set; }

        /// <summary>Optional. WritableCgroups defines writable cgroups configuration for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("writableCgroups")]
        public virtual WritableCgroups WritableCgroups { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ControlPlaneEgress defines the settings needed to enable control plane egress control.</summary>
    public class ControlPlaneEgress : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Defines the mode of control plane egress.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for all of the cluster's control plane endpoints.</summary>
    public class ControlPlaneEndpointsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>DNS endpoint configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsEndpointConfig")]
        public virtual DNSEndpointConfig DnsEndpointConfig { get; set; }

        /// <summary>IP endpoints configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipEndpointsConfig")]
        public virtual IPEndpointsConfig IpEndpointsConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for fine-grained cost allocation feature.</summary>
    public class CostManagementConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the feature is enabled or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains config to modify node-level parameters for container restart behavior.</summary>
    public class CrashLoopBackOffConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The maximum duration the backoff delay can accrue to for container restarts, minimum 1 second,
        /// maximum 300 seconds. If not set, defaults to the internal crashloopbackoff maximum. The string must be a
        /// sequence of decimal numbers, each with optional fraction and a unit suffix, such as "300ms". Valid time
        /// units are "ns", "us" (or "µs"), "ms", "s", "m", "h". See
        /// https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#configurable-container-restart-delay for
        /// more details.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxContainerRestartPeriod")]
        public virtual string MaxContainerRestartPeriod { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CreateClusterRequest creates a cluster.</summary>
    public class CreateClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. A [cluster
        /// resource](https://cloud.google.com/container-engine/reference/rest/v1beta1/projects.locations.clusters)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cluster")]
        public virtual Cluster Cluster { get; set; }

        /// <summary>
        /// The parent (project and location) where the cluster will be created. Specified in the format
        /// `projects/*/locations/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("parent")]
        public virtual string Parent { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the parent field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the parent field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CreateNodePoolRequest creates a node pool for a cluster.</summary>
    public class CreateNodePoolRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the parent field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>Required. The node pool to create.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePool")]
        public virtual NodePool NodePool { get; set; }

        /// <summary>
        /// The parent (project, location, cluster name) where the node pool will be created. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("parent")]
        public virtual string Parent { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the parent field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the parent field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CustomImageConfig contains the information r</summary>
    public class CustomImageConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The name of the image to use for this node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("image")]
        public virtual string Image { get; set; }

        /// <summary>The project containing the image to use for this node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageProject")]
        public virtual string ImageProject { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains the custom image info for a node pool.</summary>
    public class CustomImageInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The human-readable upgrade message for the custom image.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeMessage")]
        public virtual string UpgradeMessage { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Support for running custom init code while bootstrapping nodes.</summary>
    public class CustomNodeInit : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The init script to be executed on the node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initScript")]
        public virtual InitScript InitScript { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DNSConfig contains the desired set of options for configuring clusterDNS.</summary>
    public class DNSConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The domain used in Additive VPC scope.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additiveVpcScopeDnsDomain")]
        public virtual string AdditiveVpcScopeDnsDomain { get; set; }

        /// <summary>cluster_dns indicates which in-cluster DNS provider should be used.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterDns")]
        public virtual string ClusterDns { get; set; }

        /// <summary>cluster_dns_domain is the suffix used for all cluster service records.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterDnsDomain")]
        public virtual string ClusterDnsDomain { get; set; }

        /// <summary>cluster_dns_scope indicates the scope of access to cluster DNS records.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterDnsScope")]
        public virtual string ClusterDnsScope { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes the configuration of a DNS endpoint.</summary>
    public class DNSEndpointConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Controls whether user traffic is allowed over this endpoint. Note that Google-managed services may still use
        /// the endpoint even if this is false.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allowExternalTraffic")]
        public virtual System.Nullable<bool> AllowExternalTraffic { get; set; }

        /// <summary>Controls whether the k8s certs auth is allowed via DNS.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableK8sCertsViaDns")]
        public virtual System.Nullable<bool> EnableK8sCertsViaDns { get; set; }

        /// <summary>Controls whether the k8s token auth is allowed via DNS.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableK8sTokensViaDns")]
        public virtual System.Nullable<bool> EnableK8sTokensViaDns { get; set; }

        /// <summary>
        /// Output only. The cluster's DNS endpoint configuration. A DNS format address. This is accessible from the
        /// public internet. Ex: uid.us-central1.gke.goog. Always present, but the behavior may change according to the
        /// value of DNSEndpointConfig.allow_external_traffic.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpoint")]
        public virtual string Endpoint { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Time window specified for daily maintenance operations.</summary>
    public class DailyMaintenanceWindow : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Duration of the time window, automatically chosen to be smallest possible in the given
        /// scenario.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("duration")]
        public virtual string Duration { get; set; }

        /// <summary>
        /// Time within the maintenance window to start the maintenance operations. It must be in format "HH:MM", where
        /// HH : [00-23] and MM : [00-59] GMT.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startTime")]
        public virtual string StartTime { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration of etcd encryption.</summary>
    public class DatabaseEncryption : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The current state of etcd encryption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentState")]
        public virtual string CurrentState { get; set; }

        /// <summary>
        /// Output only. Keys in use by the cluster for decrypting existing objects, in addition to the key in
        /// `key_name`. Each item is a CloudKMS key resource.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("decryptionKeys")]
        public virtual System.Collections.Generic.IList<string> DecryptionKeys { get; set; }

        /// <summary>
        /// Name of CloudKMS key to use for the encryption of secrets in etcd. Ex.
        /// projects/my-project/locations/global/keyRings/my-ring/cryptoKeys/my-key
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyName")]
        public virtual string KeyName { get; set; }

        /// <summary>Output only. Records errors seen during DatabaseEncryption update operations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastOperationErrors")]
        public virtual System.Collections.Generic.IList<OperationError> LastOperationErrors { get; set; }

        /// <summary>The desired state of etcd encryption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DataplaneV2Config is the configuration for DPv2.</summary>
    public class DataplaneV2Config : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Scalability mode for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scalabilityMode")]
        public virtual string ScalabilityMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a whole or partial calendar date, such as a birthday. The time of day and time zone are either
    /// specified elsewhere or are insignificant. The date is relative to the Gregorian Calendar. This can represent one
    /// of the following: * A full date, with non-zero year, month, and day values. * A month and day, with a zero year
    /// (for example, an anniversary). * A year on its own, with a zero month and a zero day. * A year and month, with a
    /// zero day (for example, a credit card expiration date). Related types: * google.type.TimeOfDay *
    /// google.type.DateTime * google.protobuf.Timestamp
    /// </summary>
    public class Date : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Day of a month. Must be from 1 to 31 and valid for the year and month, or 0 to specify a year by itself or a
        /// year and month where the day isn't significant.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("day")]
        public virtual System.Nullable<int> Day { get; set; }

        /// <summary>Month of a year. Must be from 1 to 12, or 0 to specify a year without a month and day.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("month")]
        public virtual System.Nullable<int> Month { get; set; }

        /// <summary>Year of the date. Must be from 1 to 9999, or 0 to specify a date without a year.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("year")]
        public virtual System.Nullable<int> Year { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Provisions a new, separate local NVMe SSD exclusively for swap.</summary>
    public class DedicatedLocalSsdProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The number of physical local NVMe SSD disks to attach.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskCount")]
        public virtual System.Nullable<long> DiskCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DefaultComputeClassConfig defines default compute class configuration.</summary>
    public class DefaultComputeClassConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Name of the default compute class.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("computeClass")]
        public virtual string ComputeClass { get; set; }

        /// <summary>Enables default compute class.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// DefaultSnatStatus contains the desired state of whether default sNAT should be disabled on the cluster.
    /// </summary>
    public class DefaultSnatStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disables cluster default sNAT rules.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// DesiredAdditionalIPRangesConfig is a wrapper used for cluster update operation and contains multiple
    /// AdditionalIPRangesConfigs.
    /// </summary>
    public class DesiredAdditionalIPRangesConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// List of additional IP ranges configs where each AdditionalIPRangesConfig corresponds to one subnetwork's IP
        /// ranges
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalIpRangesConfigs")]
        public virtual System.Collections.Generic.IList<AdditionalIPRangesConfig> AdditionalIpRangesConfigs { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// DesiredEnterpriseConfig is a wrapper used for updating enterprise_config. Deprecated: GKE Enterprise features
    /// are now available without an Enterprise tier.
    /// </summary>
    public class DesiredEnterpriseConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>desired_tier specifies the desired tier of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredTier")]
        public virtual string DesiredTier { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DiskIoScheduler contains the configuration for the disk IO scheduler.</summary>
    public class DiskIoScheduler : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Configures the IO scheduler for the attached disks. Supported values are `mq-deadline`, `bfq`,
        /// `kyber`, `none`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeAttachedDiskIoScheduler")]
        public virtual string NodeAttachedDiskIoScheduler { get; set; }

        /// <summary>
        /// Optional. Configures the IO scheduler for the boot disk or ephemeral lssd that runs node system workloads.
        /// Supported values are `mq-deadline`, `bfq`, `kyber`, `none`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeSystemIoScheduler")]
        public virtual string NodeSystemIoScheduler { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DisruptionBudget defines the upgrade disruption budget for the cluster control plane.</summary>
    public class DisruptionBudget : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _lastDisruptionTimeRaw;

        private object _lastDisruptionTime;

        /// <summary>Output only. The last time a disruption was performed on the control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastDisruptionTime")]
        public virtual string LastDisruptionTimeRaw
        {
            get => _lastDisruptionTimeRaw;
            set
            {
                _lastDisruptionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastDisruptionTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastDisruptionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastDisruptionTimeDateTimeOffset instead.")]
        public virtual object LastDisruptionTime
        {
            get => _lastDisruptionTime;
            set
            {
                _lastDisruptionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastDisruptionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastDisruptionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastDisruptionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastDisruptionTimeRaw);
            set => LastDisruptionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastMinorVersionDisruptionTimeRaw;

        private object _lastMinorVersionDisruptionTime;

        /// <summary>Output only. The last time a minor version upgrade was performed on the control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastMinorVersionDisruptionTime")]
        public virtual string LastMinorVersionDisruptionTimeRaw
        {
            get => _lastMinorVersionDisruptionTimeRaw;
            set
            {
                _lastMinorVersionDisruptionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastMinorVersionDisruptionTimeRaw = value;
            }
        }

        /// <summary>
        /// <seealso cref="object"/> representation of <see cref="LastMinorVersionDisruptionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastMinorVersionDisruptionTimeDateTimeOffset instead.")]
        public virtual object LastMinorVersionDisruptionTime
        {
            get => _lastMinorVersionDisruptionTime;
            set
            {
                _lastMinorVersionDisruptionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastMinorVersionDisruptionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastMinorVersionDisruptionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastMinorVersionDisruptionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastMinorVersionDisruptionTimeRaw);
            set => LastMinorVersionDisruptionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Optional. The minimum duration between two minor version upgrades of the control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minorVersionDisruptionInterval")]
        public virtual object MinorVersionDisruptionInterval { get; set; }

        /// <summary>Optional. The minimum duration between two patch version upgrades of the control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("patchVersionDisruptionInterval")]
        public virtual object PatchVersionDisruptionInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DisruptionEvent is a notification sent to customers about the disruption event of a resource.</summary>
    public class DisruptionEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The type of the disruption event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disruptionType")]
        public virtual string DisruptionType { get; set; }

        /// <summary>
        /// The node whose drain is blocked by PDB. This field is set for both POD_PDB_VIOLATION and POD_NOT_ENOUGH_PDB
        /// event.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pdbBlockedNode")]
        public virtual string PdbBlockedNode { get; set; }

        /// <summary>
        /// The pods whose evictions are blocked by PDB. This field is set for both POD_PDB_VIOLATION and
        /// POD_NOT_ENOUGH_PDB event.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pdbBlockedPod")]
        public virtual System.Collections.Generic.IList<PdbBlockedPod> PdbBlockedPod { get; set; }

        /// <summary>
        /// The timeout in seconds for which the node drain is blocked by PDB. After this timeout, pods are forcefully
        /// evicted. This field is only populated when event_type is POD_PDB_VIOLATION.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pdbViolationTimeout")]
        public virtual object PdbViolationTimeout { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for NodeLocal DNSCache</summary>
    public class DnsCacheConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether NodeLocal DNSCache is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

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

    /// <summary>Defines encryption settings for the swap space.</summary>
    public class EncryptionConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. If true, swap space will not be encrypted. Defaults to false (encrypted).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// EnterpriseConfig is the cluster enterprise configuration. Deprecated: GKE Enterprise features are now available
    /// without an Enterprise tier.
    /// </summary>
    public class EnterpriseConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. cluster_tier indicates the effective tier of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterTier")]
        public virtual string ClusterTier { get; set; }

        /// <summary>desired_tier specifies the desired tier of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("desiredTier")]
        public virtual string DesiredTier { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Swap on the local SSD shared with pod ephemeral storage.</summary>
    public class EphemeralLocalSsdProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Specifies the size of the swap space in gibibytes (GiB).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("swapSizeGib")]
        public virtual System.Nullable<long> SwapSizeGib { get; set; }

        /// <summary>Specifies the size of the swap space as a percentage of the ephemeral local SSD capacity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("swapSizePercent")]
        public virtual System.Nullable<int> SwapSizePercent { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>EphemeralStorageConfig contains configuration for the ephemeral storage filesystem.</summary>
    public class EphemeralStorageConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Number of local SSDs to use to back ephemeral storage. Uses NVMe interfaces. The limit for this value is
        /// dependent upon the maximum number of disk available on a machine per zone. See:
        /// https://cloud.google.com/compute/docs/disks/local-ssd for more information. A zero (or unset) value has
        /// different meanings depending on machine type being used: 1. For pre-Gen3 machines, which support flexible
        /// numbers of local ssds, zero (or unset) means to disable using local SSDs as ephemeral storage. 2. For Gen3
        /// machines which dictate a specific number of local ssds, zero (or unset) means to use the default number of
        /// local ssds that goes with that machine type. For example, for a c3-standard-8-lssd machine, 2 local ssds
        /// would be provisioned. For c3-standard-8 (which doesn't support local ssds), 0 will be provisioned. See
        /// https://cloud.google.com/compute/docs/disks/local-ssd#choose_number_local_ssds for more info.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("localSsdCount")]
        public virtual System.Nullable<int> LocalSsdCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// EphemeralStorageLocalSsdConfig contains configuration for the node ephemeral storage using Local SSDs.
    /// </summary>
    public class EphemeralStorageLocalSsdConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of local SSDs to use for GKE Data Cache.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataCacheCount")]
        public virtual System.Nullable<int> DataCacheCount { get; set; }

        /// <summary>
        /// Capacity set aside for Ephemeral Storage if using mixed Local SSD modes. The remaining capacity is Raw
        /// Block.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ephemeralCapacityGb")]
        public virtual System.Nullable<long> EphemeralCapacityGb { get; set; }

        /// <summary>
        /// Number of local SSDs to use to back ephemeral storage. Uses NVMe interfaces. A zero (or unset) value has
        /// different meanings depending on machine type being used: 1. For pre-Gen3 machines, which support flexible
        /// numbers of local ssds, zero (or unset) means to disable using local SSDs as ephemeral storage. The limit for
        /// this value is dependent upon the maximum number of disk available on a machine per zone. See:
        /// https://cloud.google.com/compute/docs/disks/local-ssd for more information. 2. For Gen3 machines which
        /// dictate a specific number of local ssds, zero (or unset) means to use the default number of local ssds that
        /// goes with that machine type. For example, for a c3-standard-8-lssd machine, 2 local ssds would be
        /// provisioned. For c3-standard-8 (which doesn't support local ssds), 0 will be provisioned. See
        /// https://cloud.google.com/compute/docs/disks/local-ssd#choose_number_local_ssds for more info.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("localSsdCount")]
        public virtual System.Nullable<int> LocalSsdCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Additional entries to be added to /etc/hosts.</summary>
    public class EtcHostsEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The hostname of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>The IPv4 or IPv6 address of the host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ip")]
        public virtual string Ip { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Eviction grace periods are grace periods for each eviction signal.</summary>
    public class EvictionGracePeriod : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Grace period for eviction due to imagefs available signal. Sample format: "10s". Must be &amp;gt;=
        /// 0. See https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imagefsAvailable")]
        public virtual string ImagefsAvailable { get; set; }

        /// <summary>
        /// Optional. Grace period for eviction due to imagefs inodes free signal. Sample format: "10s". Must be
        /// &amp;gt;= 0. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imagefsInodesFree")]
        public virtual string ImagefsInodesFree { get; set; }

        /// <summary>
        /// Optional. Grace period for eviction due to memory available signal. Sample format: "10s". Must be &amp;gt;=
        /// 0. See https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryAvailable")]
        public virtual string MemoryAvailable { get; set; }

        /// <summary>
        /// Optional. Grace period for eviction due to nodefs available signal. Sample format: "10s". Must be &amp;gt;=
        /// 0. See https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodefsAvailable")]
        public virtual string NodefsAvailable { get; set; }

        /// <summary>
        /// Optional. Grace period for eviction due to nodefs inodes free signal. Sample format: "10s". Must be
        /// &amp;gt;= 0. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodefsInodesFree")]
        public virtual string NodefsInodesFree { get; set; }

        /// <summary>
        /// Optional. Grace period for eviction due to pid available signal. Sample format: "10s". Must be &amp;gt;= 0.
        /// See https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pidAvailable")]
        public virtual string PidAvailable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Eviction minimum reclaims are the resource amounts of minimum reclaims for each eviction signal.
    /// </summary>
    public class EvictionMinimumReclaim : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Minimum reclaim for eviction due to imagefs available signal. Only take percentage value for now.
        /// Sample format: "10%". Must be &amp;lt;=10%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imagefsAvailable")]
        public virtual string ImagefsAvailable { get; set; }

        /// <summary>
        /// Optional. Minimum reclaim for eviction due to imagefs inodes free signal. Only take percentage value for
        /// now. Sample format: "10%". Must be &amp;lt;=10%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imagefsInodesFree")]
        public virtual string ImagefsInodesFree { get; set; }

        /// <summary>
        /// Optional. Minimum reclaim for eviction due to memory available signal. Only take percentage value for now.
        /// Sample format: "10%". Must be &amp;lt;=10%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryAvailable")]
        public virtual string MemoryAvailable { get; set; }

        /// <summary>
        /// Optional. Minimum reclaim for eviction due to nodefs available signal. Only take percentage value for now.
        /// Sample format: "10%". Must be &amp;lt;=10%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodefsAvailable")]
        public virtual string NodefsAvailable { get; set; }

        /// <summary>
        /// Optional. Minimum reclaim for eviction due to nodefs inodes free signal. Only take percentage value for now.
        /// Sample format: "10%". Must be &amp;lt;=10%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodefsInodesFree")]
        public virtual string NodefsInodesFree { get; set; }

        /// <summary>
        /// Optional. Minimum reclaim for eviction due to pid available signal. Only take percentage value for now.
        /// Sample format: "10%". Must be &amp;lt;=10%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pidAvailable")]
        public virtual string PidAvailable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Eviction signals are the current state of a particular resource at a specific point in time. The kubelet uses
    /// eviction signals to make eviction decisions by comparing the signals to eviction thresholds, which are the
    /// minimum amount of the resource that should be available on the node.
    /// </summary>
    public class EvictionSignals : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Amount of storage available on filesystem that container runtime uses for storing images layers.
        /// If the container filesystem and image filesystem are not separate, then imagefs can store both image layers
        /// and writeable layers. Defines the amount of "imagefs.available" signal in kubelet. Default is unset, if not
        /// specified in the kubelet config. Sample format: "30%". Must be &amp;gt;= 15%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imagefsAvailable")]
        public virtual string ImagefsAvailable { get; set; }

        /// <summary>
        /// Optional. Amount of inodes available on filesystem that container runtime uses for storing images layers.
        /// Defines the amount of "imagefs.inodesFree" signal in kubelet. Default is unset, if not specified in the
        /// kubelet config. Linux only. Sample format: "30%". Must be &amp;gt;= 5%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imagefsInodesFree")]
        public virtual string ImagefsInodesFree { get; set; }

        /// <summary>
        /// Optional. Memory available (i.e. capacity - workingSet), in bytes. Defines the amount of "memory.available"
        /// signal in kubelet. Default is unset, if not specified in the kubelet config. Format: positive number + unit,
        /// e.g. 100Ki, 10Mi, 5Gi. Valid units are Ki, Mi, Gi. Must be &amp;gt;= 100Mi and &amp;lt;= 50% of the node's
        /// memory. See https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryAvailable")]
        public virtual string MemoryAvailable { get; set; }

        /// <summary>
        /// Optional. Amount of storage available on filesystem that kubelet uses for volumes, daemon logs, etc. Defines
        /// the amount of "nodefs.available" signal in kubelet. Default is unset, if not specified in the kubelet
        /// config. Sample format: "30%". Must be &amp;gt;= 10%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodefsAvailable")]
        public virtual string NodefsAvailable { get; set; }

        /// <summary>
        /// Optional. Amount of inodes available on filesystem that kubelet uses for volumes, daemon logs, etc. Defines
        /// the amount of "nodefs.inodesFree" signal in kubelet. Default is unset, if not specified in the kubelet
        /// config. Linux only. It takses percentage value for now. Sample format: "30%". Must be &amp;gt;= 5% and
        /// &amp;lt;= 50%. See
        /// https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodefsInodesFree")]
        public virtual string NodefsInodesFree { get; set; }

        /// <summary>
        /// Optional. Amount of PID available for pod allocation. Defines the amount of "pid.available" signal in
        /// kubelet. Default is unset, if not specified in the kubelet config. Sample format: "30%". Must be &amp;gt;=
        /// 10%. See https://kubernetes.io/docs/concepts/scheduling-eviction/node-pressure-eviction/#eviction-signals
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pidAvailable")]
        public virtual string PidAvailable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Defines the maintenance exclusion for the node pool.</summary>
    public class ExclusionUntilEndOfSupport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Indicates whether the exclusion is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        private string _endTimeRaw;

        private object _endTime;

        /// <summary>
        /// Output only. The end time of the maintenance exclusion. It is output only. It is the cluster control plane
        /// version's end of support time, or end of extended support time when the cluster is on extended support
        /// channel.
        /// </summary>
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

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>
        /// Output only. The start time of the maintenance exclusion. It is output only. It is the exclusion creation
        /// time.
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

    /// <summary>Configuration of Fast Socket feature.</summary>
    public class FastSocket : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether Fast Socket features are enabled in the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Allows filtering to one or more specific event types. If event types are present, those and only those event
    /// types will be transmitted to the cluster. Other types will be skipped. If no filter is specified, or no event
    /// types are present, all event types will be sent
    /// </summary>
    public class Filter : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Event types to allowlist.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventType")]
        public virtual System.Collections.Generic.IList<string> EventType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Fleet is the fleet configuration for the cluster.</summary>
    public class Fleet : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The full resource name of the registered fleet membership of the cluster, in the format
        /// `//gkehub.googleapis.com/projects/*/locations/*/memberships/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("membership")]
        public virtual string Membership { get; set; }

        /// <summary>The type of the cluster's fleet membership.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("membershipType")]
        public virtual string MembershipType { get; set; }

        /// <summary>Output only. Whether the cluster has been registered through the fleet API.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("preRegistered")]
        public virtual System.Nullable<bool> PreRegistered { get; set; }

        /// <summary>
        /// The Fleet host project(project ID or project number) where this cluster will be registered to. This field
        /// cannot be changed after the cluster has been registered.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("project")]
        public virtual string Project { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// GCPSecretManagerCertificateConfig configures a secret from [Secret
    /// Manager](https://cloud.google.com/secret-manager).
    /// </summary>
    public class GCPSecretManagerCertificateConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Secret URI, in the form "projects/$PROJECT_ID/secrets/$SECRET_NAME/versions/$VERSION". Version can be fixed
        /// (e.g. "2") or "latest"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secretUri")]
        public virtual string SecretUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GPUDirectConfig specifies the GPU direct strategy on the node pool.</summary>
    public class GPUDirectConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The type of GPU direct strategy to enable on the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gpuDirectStrategy")]
        public virtual string GpuDirectStrategy { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GPUDriverInstallationConfig specifies the version of GPU driver to be auto installed.</summary>
    public class GPUDriverInstallationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Mode for how the GPU driver is installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gpuDriverVersion")]
        public virtual string GpuDriverVersion { get; set; }

        /// <summary>
        /// Optional. The specific version of the GPU driver to install. Use this field only with gpu_driver_version set
        /// to SPECIFIC. Otherwise, an error will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("specificVersion")]
        public virtual string SpecificVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GPUSharingConfig represents the GPU sharing configuration for Hardware Accelerators.</summary>
    public class GPUSharingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The type of GPU sharing strategy to enable on the GPU node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gpuSharingStrategy")]
        public virtual string GpuSharingStrategy { get; set; }

        /// <summary>The max number of containers that can share a physical GPU.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxSharedClientsPerGpu")]
        public virtual System.Nullable<long> MaxSharedClientsPerGpu { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GatewayAPIConfig contains the desired config of Gateway API on this cluster.</summary>
    public class GatewayAPIConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The Gateway API release channel to use for Gateway API.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channel")]
        public virtual string Channel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Compute Engine PD CSI driver.</summary>
    public class GcePersistentDiskCsiDriverConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Compute Engine PD CSI driver is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GcfsConfig contains configurations of Google Container File System.</summary>
    public class GcfsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether to use GCFS.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Filestore CSI driver.</summary>
    public class GcpFilestoreCsiDriverConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Filestore CSI driver is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Cloud Storage Fuse CSI driver.</summary>
    public class GcsFuseCsiDriverConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Cloud Storage Fuse CSI driver is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GetJSONWebKeysResponse is a valid JSON Web Key Set as specified in rfc 7517</summary>
    public class GetJSONWebKeysResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// For HTTP requests, this field is automatically extracted into the Cache-Control HTTP header.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cacheHeader")]
        public virtual HttpCacheControlResponseHeader CacheHeader { get; set; }

        /// <summary>The public component of the keys used by the cluster to sign token requests.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keys")]
        public virtual System.Collections.Generic.IList<Jwk> Keys { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// GetOpenIDConfigResponse is an OIDC discovery document for the cluster. See the OpenID Connect Discovery 1.0
    /// specification for details.
    /// </summary>
    public class GetOpenIDConfigResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// For HTTP requests, this field is automatically extracted into the Cache-Control HTTP header.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cacheHeader")]
        public virtual HttpCacheControlResponseHeader CacheHeader { get; set; }

        /// <summary>Supported claims.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("claims_supported")]
        public virtual System.Collections.Generic.IList<string> ClaimsSupported { get; set; }

        /// <summary>Supported grant types.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("grant_types")]
        public virtual System.Collections.Generic.IList<string> GrantTypes { get; set; }

        /// <summary>supported ID Token signing Algorithms.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id_token_signing_alg_values_supported")]
        public virtual System.Collections.Generic.IList<string> IdTokenSigningAlgValuesSupported { get; set; }

        /// <summary>OIDC Issuer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("issuer")]
        public virtual string Issuer { get; set; }

        /// <summary>JSON Web Key uri.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jwks_uri")]
        public virtual string JwksUri { get; set; }

        /// <summary>Supported response types.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("response_types_supported")]
        public virtual System.Collections.Generic.IList<string> ResponseTypesSupported { get; set; }

        /// <summary>Supported subject types.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subject_types_supported")]
        public virtual System.Collections.Generic.IList<string> SubjectTypesSupported { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GkeAutoUpgradeConfig is the configuration for GKE auto upgrades.</summary>
    public class GkeAutoUpgradeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>PatchMode specifies how auto upgrade patch builds should be selected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("patchMode")]
        public virtual string PatchMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Backup for GKE Agent.</summary>
    public class GkeBackupAgentConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Backup for GKE agent is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>GranularNATConfig contains the configuration of Granular NAT for the cluster.</summary>
    public class GranularNATConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Enables Granular NAT for this cluster if true.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the High Scale Checkpointing.</summary>
    public class HighScaleCheckpointingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the High Scale Checkpointing is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration options for the horizontal pod autoscaling feature, which increases or decreases the number of
    /// replica pods a replication controller has based on the resource usage of the existing pods.
    /// </summary>
    public class HorizontalPodAutoscaling : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether the Horizontal Pod Autoscaling feature is enabled in the cluster. When enabled, it ensures that
        /// metrics are collected into Stackdriver Monitoring.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>HostConfig configures the registry host under a given Server.</summary>
    public class HostConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>CA configures the registry host certificate.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ca")]
        public virtual System.Collections.Generic.IList<CertificateConfig> Ca { get; set; }

        /// <summary>
        /// Capabilities represent the capabilities of the registry host, specifying what operations a host is capable
        /// of performing. If not set, containerd enables all capabilities by default.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("capabilities")]
        public virtual System.Collections.Generic.IList<string> Capabilities { get; set; }

        /// <summary>Client configures the registry host client certificate and key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("client")]
        public virtual System.Collections.Generic.IList<CertificateConfigPair> Client { get; set; }

        /// <summary>
        /// Specifies the maximum duration allowed for a connection attempt to complete. A shorter timeout helps reduce
        /// delays when falling back to the original registry if the mirror is unreachable. Maximum allowed value is
        /// 180s. If not set, containerd sets default 30s. The value should be a decimal number of seconds with an `s`
        /// suffix.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dialTimeout")]
        public virtual object DialTimeout { get; set; }

        /// <summary>Header configures the registry host headers.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("header")]
        public virtual System.Collections.Generic.IList<RegistryHeader> Header { get; set; }

        /// <summary>
        /// Host configures the registry host/mirror. It supports fully qualified domain names (FQDNs) and IP addresses.
        /// Specifying scheme, port or path is supported. Scheme can only be http or https. Wildcards are NOT supported.
        /// Examples: - `my.customdomain.com` - `https://my.customdomain.com/path` - `10.0.1.2:5000`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>
        /// OverridePath is used to indicate the host's API root endpoint is defined in the URL path rather than by the
        /// API specification. This may be used with non-compliant OCI registries which are missing the /v2 prefix. If
        /// not set, containerd sets default false.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("overridePath")]
        public virtual System.Nullable<bool> OverridePath { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// HostMaintenancePolicy contains the maintenance policy for the hosts on which the GKE VMs run on.
    /// </summary>
    public class HostMaintenancePolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Specifies the frequency of planned maintenance events.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceInterval")]
        public virtual string MaintenanceInterval { get; set; }

        /// <summary>Strategy that will trigger maintenance on behalf of the customer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("opportunisticMaintenanceStrategy")]
        public virtual OpportunisticMaintenanceStrategy OpportunisticMaintenanceStrategy { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RFC-2616: cache control support</summary>
    public class HttpCacheControlResponseHeader : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>14.6 response cache age, in seconds since the response is generated</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("age")]
        public virtual System.Nullable<long> Age { get; set; }

        /// <summary>14.9 request and response directives</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directive")]
        public virtual string Directive { get; set; }

        /// <summary>14.21 response cache expires, in RFC 1123 date format</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expires")]
        public virtual string Expires { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration options for the HTTP (L7) load balancing controller addon, which makes it easy to set up HTTP load
    /// balancers for services in a cluster.
    /// </summary>
    public class HttpLoadBalancing : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether the HTTP Load Balancing controller is enabled in the cluster. When enabled, it runs a small pod in
        /// the cluster that manages the load balancers.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Hugepages amount in both 2m and 1g size</summary>
    public class HugepagesConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Amount of 1G hugepages</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hugepageSize1g")]
        public virtual System.Nullable<int> HugepageSize1g { get; set; }

        /// <summary>Optional. Amount of 2M hugepages</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hugepageSize2m")]
        public virtual System.Nullable<int> HugepageSize2m { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// ILBSubsettingConfig contains the desired config of L4 Internal LoadBalancer subsetting on this cluster.
    /// </summary>
    public class ILBSubsettingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enables l4 ILB subsetting for this cluster</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for controlling how IPs are allocated in the cluster.</summary>
    public class IPAllocationPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The additional IP ranges that are added to the cluster. These IP ranges can be used by new node
        /// pools to allocate node and pod IPs automatically. Each AdditionalIPRangesConfig corresponds to a single
        /// subnetwork. Once a range is removed it will not show up in IPAllocationPolicy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalIpRangesConfigs")]
        public virtual System.Collections.Generic.IList<AdditionalIPRangesConfig> AdditionalIpRangesConfigs { get; set; }

        /// <summary>
        /// Output only. The additional pod ranges that are added to the cluster. These pod ranges can be used by new
        /// node pools to allocate pod IPs automatically. Once the range is removed it will not show up in
        /// IPAllocationPolicy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalPodRangesConfig")]
        public virtual AdditionalPodRangesConfig AdditionalPodRangesConfig { get; set; }

        /// <summary>
        /// If true, allow allocation of cluster CIDR ranges that overlap with certain kinds of network routes. By
        /// default we do not allow cluster CIDR ranges to intersect with any user declared routes. With
        /// allow_route_overlap == true, we allow overlapping with CIDR ranges that are larger than the cluster CIDR
        /// range. If this field is set to true, then cluster and services CIDRs must be fully-specified (e.g.
        /// `10.96.0.0/14`, but not `/14`), which means: 1) When `use_ip_aliases` is true, `cluster_ipv4_cidr_block` and
        /// `services_ipv4_cidr_block` must be fully-specified. 2) When `use_ip_aliases` is false,
        /// `cluster.cluster_ipv4_cidr` muse be fully-specified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allowRouteOverlap")]
        public virtual System.Nullable<bool> AllowRouteOverlap { get; set; }

        /// <summary>Optional. AutoIpamConfig contains all information related to Auto IPAM</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoIpamConfig")]
        public virtual AutoIpamConfig AutoIpamConfig { get; set; }

        /// <summary>This field is deprecated, use cluster_ipv4_cidr_block.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterIpv4Cidr")]
        public virtual string ClusterIpv4Cidr { get; set; }

        /// <summary>
        /// The IP address range for the cluster pod IPs. If this field is set, then `cluster.cluster_ipv4_cidr` must be
        /// left blank. This field is only applicable when `use_ip_aliases` is true. Set to blank to have a range chosen
        /// with the default size. Set to /netmask (e.g. `/14`) to have a range chosen with a specific netmask. Set to a
        /// [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation (e.g. `10.96.0.0/14`) from the
        /// RFC-1918 private networks (e.g. `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`) to pick a specific range to
        /// use.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterIpv4CidrBlock")]
        public virtual string ClusterIpv4CidrBlock { get; set; }

        /// <summary>
        /// The name of the secondary range to be used for the cluster CIDR block. The secondary range will be used for
        /// pod IP addresses. This must be an existing secondary range associated with the cluster subnetwork. This
        /// field is only applicable with use_ip_aliases and create_subnetwork is false.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterSecondaryRangeName")]
        public virtual string ClusterSecondaryRangeName { get; set; }

        /// <summary>
        /// Whether a new subnetwork will be created automatically for the cluster. This field is only applicable when
        /// `use_ip_aliases` is true.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createSubnetwork")]
        public virtual System.Nullable<bool> CreateSubnetwork { get; set; }

        /// <summary>
        /// Output only. The utilization of the cluster default IPv4 range for the pod. The ratio is Usage/[Total number
        /// of IPs in the secondary range], Usage=numNodes*numZones*podIPsPerNode.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultPodIpv4RangeUtilization")]
        public virtual System.Nullable<double> DefaultPodIpv4RangeUtilization { get; set; }

        /// <summary>The ipv6 access type (internal or external) when create_subnetwork is true</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipv6AccessType")]
        public virtual string Ipv6AccessType { get; set; }

        /// <summary>
        /// Cluster-level network tier configuration is used to determine the default network tier for external IP
        /// addresses on cluster resources, such as node pools and load balancers.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkTierConfig")]
        public virtual NetworkTierConfig NetworkTierConfig { get; set; }

        /// <summary>This field is deprecated, use node_ipv4_cidr_block.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeIpv4Cidr")]
        public virtual string NodeIpv4Cidr { get; set; }

        /// <summary>
        /// The IP address range of the instance IPs in this cluster. This is applicable only if `create_subnetwork` is
        /// true. Set to blank to have a range chosen with the default size. Set to /netmask (e.g. `/14`) to have a
        /// range chosen with a specific netmask. Set to a
        /// [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation (e.g. `10.96.0.0/14`) from the
        /// RFC-1918 private networks (e.g. `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`) to pick a specific range to
        /// use.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeIpv4CidrBlock")]
        public virtual string NodeIpv4CidrBlock { get; set; }

        /// <summary>
        /// [PRIVATE FIELD] Pod CIDR size overprovisioning config for the cluster. Pod CIDR size per node depends on
        /// max_pods_per_node. By default, the value of max_pods_per_node is doubled and then rounded off to next power
        /// of 2 to get the size of pod CIDR block per node. Example: max_pods_per_node of 30 would result in 64 IPs
        /// (/26). This config can disable the doubling of IPs (we still round off to next power of 2) Example:
        /// max_pods_per_node of 30 will result in 32 IPs (/27) when overprovisioning is disabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podCidrOverprovisionConfig")]
        public virtual PodCIDROverprovisionConfig PodCidrOverprovisionConfig { get; set; }

        /// <summary>This field is deprecated, use services_ipv4_cidr_block.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("servicesIpv4Cidr")]
        public virtual string ServicesIpv4Cidr { get; set; }

        /// <summary>
        /// The IP address range of the services IPs in this cluster. If blank, a range will be automatically chosen
        /// with the default size. This field is only applicable when `use_ip_aliases` is true. Set to blank to have a
        /// range chosen with the default size. Set to /netmask (e.g. `/14`) to have a range chosen with a specific
        /// netmask. Set to a [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation (e.g.
        /// `10.96.0.0/14`) from the RFC-1918 private networks (e.g. `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`) to
        /// pick a specific range to use.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("servicesIpv4CidrBlock")]
        public virtual string ServicesIpv4CidrBlock { get; set; }

        /// <summary>Output only. The services IPv6 CIDR block for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("servicesIpv6CidrBlock")]
        public virtual string ServicesIpv6CidrBlock { get; set; }

        /// <summary>
        /// The name of the secondary range to be used as for the services CIDR block. The secondary range will be used
        /// for service ClusterIPs. This must be an existing secondary range associated with the cluster subnetwork.
        /// This field is only applicable with use_ip_aliases and create_subnetwork is false.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("servicesSecondaryRangeName")]
        public virtual string ServicesSecondaryRangeName { get; set; }

        /// <summary>IP stack type</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stackType")]
        public virtual string StackType { get; set; }

        /// <summary>Output only. The subnet's IPv6 CIDR block used by nodes and pods.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetIpv6CidrBlock")]
        public virtual string SubnetIpv6CidrBlock { get; set; }

        /// <summary>
        /// A custom subnetwork name to be used if `create_subnetwork` is true. If this field is empty, then an
        /// automatic name will be chosen for the new subnetwork.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetworkName")]
        public virtual string SubnetworkName { get; set; }

        /// <summary>
        /// The IP address range of the Cloud TPUs in this cluster. If unspecified, a range will be automatically chosen
        /// with the default size. This field is only applicable when `use_ip_aliases` is true. If unspecified, the
        /// range will use the default size. Set to /netmask (e.g. `/14`) to have a range chosen with a specific
        /// netmask. Set to a [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation (e.g.
        /// `10.96.0.0/14`) from the RFC-1918 private networks (e.g. `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`) to
        /// pick a specific range to use. This field is deprecated, use cluster.tpu_config.ipv4_cidr_block instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tpuIpv4CidrBlock")]
        public virtual string TpuIpv4CidrBlock { get; set; }

        /// <summary>
        /// Whether alias IPs will be used for pod IPs in the cluster. This is used in conjunction with use_routes. It
        /// cannot be true if use_routes is true. If both use_ip_aliases and use_routes are false, then the server picks
        /// the default IP allocation mode
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("useIpAliases")]
        public virtual System.Nullable<bool> UseIpAliases { get; set; }

        /// <summary>
        /// Whether routes will be used for pod IPs in the cluster. This is used in conjunction with use_ip_aliases. It
        /// cannot be true if use_ip_aliases is true. If both use_ip_aliases and use_routes are false, then the server
        /// picks the default IP allocation mode
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("useRoutes")]
        public virtual System.Nullable<bool> UseRoutes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>IP endpoints configuration.</summary>
    public class IPEndpointsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Configuration of authorized networks. If enabled, restricts access to the control plane based on source IP.
        /// It is invalid to specify both Cluster.masterAuthorizedNetworksConfig and this field at the same time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizedNetworksConfig")]
        public virtual MasterAuthorizedNetworksConfig AuthorizedNetworksConfig { get; set; }

        /// <summary>
        /// Controls whether the control plane allows access through a public IP. It is invalid to specify both
        /// PrivateClusterConfig.enablePrivateEndpoint and this field at the same time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enablePublicEndpoint")]
        public virtual System.Nullable<bool> EnablePublicEndpoint { get; set; }

        /// <summary>Controls whether to allow direct IP access.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Controls whether the control plane's private endpoint is accessible from sources in other regions. It is
        /// invalid to specify both PrivateClusterMasterGlobalAccessConfig.enabled and this field at the same time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("globalAccess")]
        public virtual System.Nullable<bool> GlobalAccess { get; set; }

        /// <summary>
        /// Output only. The internal IP address of this cluster's control plane. Only populated if enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateEndpoint")]
        public virtual string PrivateEndpoint { get; set; }

        /// <summary>
        /// Subnet to provision the master's private endpoint during cluster creation. Specified in
        /// projects/*/regions/*/subnetworks/* format. It is invalid to specify both
        /// PrivateClusterConfig.privateEndpointSubnetwork and this field at the same time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateEndpointSubnetwork")]
        public virtual string PrivateEndpointSubnetwork { get; set; }

        /// <summary>
        /// Output only. The external IP address of this cluster's control plane. Only populated if enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicEndpoint")]
        public virtual string PublicEndpoint { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// IdentityServiceConfig is configuration for Identity Service which allows customers to use external identity
    /// providers with the K8S API
    /// </summary>
    public class IdentityServiceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether to enable the Identity Service component</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>InitScript provide a simply bash script to be executed on the node.</summary>
    public class InitScript : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The optional arguments line to be passed to the init script.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("args")]
        public virtual System.Collections.Generic.IList<string> Args { get; set; }

        /// <summary>
        /// The resource name of the secret manager secret hosting the init script. Both global and regional secrets are
        /// supported with format below: Global secret: projects/{project}/secrets/{secret}/versions/{version} Regional
        /// secret: projects/{project}/locations/{location}/secrets/{secret}/versions/{version} Example:
        /// projects/1234567890/secrets/script_1/versions/1. Accept version number only, not support version alias. User
        /// can't configure both gcp_secret_manager_secret_uri and gcs_uri.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcpSecretManagerSecretUri")]
        public virtual string GcpSecretManagerSecretUri { get; set; }

        /// <summary>
        /// The generation of the init script stored in Gloud Storage. This is the required field to identify the
        /// version of the init script. User can get the genetaion from `gcloud storage objects describe
        /// gs://BUCKET_NAME/OBJECT_NAME --format="value(generation)"` or from the "Version history" tab of the object
        /// in the Cloud Console UI.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsGeneration")]
        public virtual System.Nullable<long> GcsGeneration { get; set; }

        /// <summary>
        /// The Cloud Storage URI for storing the init script. Format: gs://BUCKET_NAME/OBJECT_NAME The service account
        /// on the node pool must have read access to the object. User can't configure both gcs_uri and
        /// gcp_secret_manager_secret_uri.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsUri")]
        public virtual string GcsUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// IntraNodeVisibilityConfig contains the desired config of the intra-node visibility on this cluster.
    /// </summary>
    public class IntraNodeVisibilityConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enables intra node visibility for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration options for Istio addon.</summary>
    public class IstioConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The specified Istio auth mode, either none, or mutual TLS.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("auth")]
        public virtual string Auth { get; set; }

        /// <summary>Whether Istio is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Jwk is a JSON Web Key as specified in RFC 7517</summary>
    public class Jwk : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Algorithm.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alg")]
        public virtual string Alg { get; set; }

        /// <summary>Used for ECDSA keys.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crv")]
        public virtual string Crv { get; set; }

        /// <summary>Used for RSA keys.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("e")]
        public virtual string E { get; set; }

        /// <summary>Key ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kid")]
        public virtual string Kid { get; set; }

        /// <summary>Key Type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kty")]
        public virtual string Kty { get; set; }

        /// <summary>Used for RSA keys.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("n")]
        public virtual string N { get; set; }

        /// <summary>Permitted uses for the public keys.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("use")]
        public virtual string Use { get; set; }

        /// <summary>Used for ECDSA keys.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("x")]
        public virtual string X { get; set; }

        /// <summary>Used for ECDSA keys.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("y")]
        public virtual string Y { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Kubernetes open source beta apis enabled on the cluster.</summary>
    public class K8sBetaAPIConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>api name, e.g. storage.k8s.io/v1beta1/csistoragecapacities.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabledApis")]
        public virtual System.Collections.Generic.IList<string> EnabledApis { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration options for the KALM addon.</summary>
    public class KalmConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether KALM is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Definition of possible additional kernel command line arguments to be configured to the kernel.
    /// </summary>
    public class KernelCommandlineOverrides : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Defines the change of init_on_alloc.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initOnAlloc")]
        public virtual string InitOnAlloc { get; set; }

        /// <summary>Optional. Defines the change of spec_rstack_overflow.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("specRstackOverflow")]
        public virtual string SpecRstackOverflow { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Parameters that can be configured on the kernel.</summary>
    public class KernelOverrides : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Allow setting for optional kernel command line arguments overrides.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kernelCommandlineOverrides")]
        public virtual KernelCommandlineOverrides KernelCommandlineOverrides { get; set; }

        /// <summary>Optional. lrugen (Multi-Gen LRU) options</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lruGen")]
        public virtual LRUGen LruGen { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains expiry information about the kubelet certificate.</summary>
    public class KubeletCertInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _nonTpmBootstrapCertExpireTimeRaw;

        private object _nonTpmBootstrapCertExpireTime;

        /// <summary>Output only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nonTpmBootstrapCertExpireTime")]
        public virtual string NonTpmBootstrapCertExpireTimeRaw
        {
            get => _nonTpmBootstrapCertExpireTimeRaw;
            set
            {
                _nonTpmBootstrapCertExpireTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _nonTpmBootstrapCertExpireTimeRaw = value;
            }
        }

        /// <summary>
        /// <seealso cref="object"/> representation of <see cref="NonTpmBootstrapCertExpireTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use NonTpmBootstrapCertExpireTimeDateTimeOffset instead.")]
        public virtual object NonTpmBootstrapCertExpireTime
        {
            get => _nonTpmBootstrapCertExpireTime;
            set
            {
                _nonTpmBootstrapCertExpireTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _nonTpmBootstrapCertExpireTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="NonTpmBootstrapCertExpireTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? NonTpmBootstrapCertExpireTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(NonTpmBootstrapCertExpireTimeRaw);
            set => NonTpmBootstrapCertExpireTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _tpmBootstrapCertExpireTimeRaw;

        private object _tpmBootstrapCertExpireTime;

        /// <summary>Output only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tpmBootstrapCertExpireTime")]
        public virtual string TpmBootstrapCertExpireTimeRaw
        {
            get => _tpmBootstrapCertExpireTimeRaw;
            set
            {
                _tpmBootstrapCertExpireTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _tpmBootstrapCertExpireTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="TpmBootstrapCertExpireTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use TpmBootstrapCertExpireTimeDateTimeOffset instead.")]
        public virtual object TpmBootstrapCertExpireTime
        {
            get => _tpmBootstrapCertExpireTime;
            set
            {
                _tpmBootstrapCertExpireTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _tpmBootstrapCertExpireTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="TpmBootstrapCertExpireTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? TpmBootstrapCertExpireTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(TpmBootstrapCertExpireTimeRaw);
            set => TpmBootstrapCertExpireTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Kubernetes Dashboard.</summary>
    public class KubernetesDashboard : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Kubernetes Dashboard is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>lrugen (Multi-Gen LRU) options See https://docs.kernel.org/admin-guide/mm/multigen_lru.html</summary>
    public class LRUGen : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Enable lrugen.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Optional. Users can write N to min_ttl_ms to prevent the working set of N milliseconds from getting evicted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minTtlMs")]
        public virtual System.Nullable<int> MinTtlMs { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the legacy Attribute Based Access Control authorization mode.</summary>
    public class LegacyAbac : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether the ABAC authorizer is enabled for this cluster. When enabled, identities in the system, including
        /// service accounts, nodes, and controllers, will have statically granted permissions beyond those provided by
        /// the RBAC configuration or IAM.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Parameters that can be configured on Linux nodes.</summary>
    public class LinuxNodeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The accurate time configuration for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("accurateTimeConfig")]
        public virtual AccurateTimeConfig AccurateTimeConfig { get; set; }

        /// <summary>Optional. Additional entries to be added to /etc/hosts.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalEtcHosts")]
        public virtual System.Collections.Generic.IList<EtcHostsEntry> AdditionalEtcHosts { get; set; }

        /// <summary>Optional. Additional entries to be added to /etc/resolv.conf.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalEtcResolvConf")]
        public virtual System.Collections.Generic.IList<ResolvedConfEntry> AdditionalEtcResolvConf { get; set; }

        /// <summary>Optional. Additional entries to be added to /etc/systemd/resolved.conf.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalEtcSystemdResolvedConf")]
        public virtual System.Collections.Generic.IList<ResolvedConfEntry> AdditionalEtcSystemdResolvedConf { get; set; }

        /// <summary>cgroup_mode specifies the cgroup mode to be used on the node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cgroupMode")]
        public virtual string CgroupMode { get; set; }

        /// <summary>Optional. Allow users to run arbitrary bash script or container on the node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customNodeInit")]
        public virtual CustomNodeInit CustomNodeInit { get; set; }

        /// <summary>Optional. Controls the configuration for the disk IO scheduler.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskIoScheduler")]
        public virtual DiskIoScheduler DiskIoScheduler { get; set; }

        /// <summary>Optional. Amounts for 2M and 1G hugepages</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hugepages")]
        public virtual HugepagesConfig Hugepages { get; set; }

        /// <summary>
        /// Optional. Defines the kernel overrides to be applied to the nodes. Note: sysctl changes are defined
        /// separately in the sysctls fields.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kernelOverrides")]
        public virtual KernelOverrides KernelOverrides { get; set; }

        /// <summary>
        /// Optional. Configuration for kernel module loading on nodes. When enabled, the node pool will be provisioned
        /// with a Container-Optimized OS image that enforces kernel module signature verification.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeKernelModuleLoading")]
        public virtual NodeKernelModuleLoading NodeKernelModuleLoading { get; set; }

        /// <summary>Optional. Contains VFIO-related configurations for this node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeVfioConfig")]
        public virtual NodeVfioConfig NodeVfioConfig { get; set; }

        /// <summary>Optional. Enables and configures swap space on nodes. If omitted, swap is disabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("swapConfig")]
        public virtual SwapConfig SwapConfig { get; set; }

        /// <summary>
        /// The Linux kernel parameters to be applied to the nodes and all pods running on the nodes. The following
        /// parameters are supported. net.core.busy_poll net.core.busy_read net.core.netdev_max_backlog
        /// net.core.rmem_max net.core.rmem_default net.core.wmem_default net.core.wmem_max net.core.optmem_max
        /// net.core.somaxconn net.ipv4.neigh.default.gc_thresh1 net.ipv4.neigh.default.gc_thresh2
        /// net.ipv4.neigh.default.gc_thresh3 net.ipv4.tcp_rmem net.ipv4.tcp_wmem net.ipv4.tcp_tw_reuse
        /// net.ipv4.tcp_mtu_probing net.ipv4.tcp_max_orphans net.ipv4.tcp_max_tw_buckets net.ipv4.tcp_syn_retries
        /// net.ipv4.tcp_ecn net.ipv4.tcp_congestion_control net.netfilter.nf_conntrack_max
        /// net.netfilter.nf_conntrack_buckets net.netfilter.nf_conntrack_tcp_timeout_close_wait
        /// net.netfilter.nf_conntrack_tcp_timeout_time_wait net.netfilter.nf_conntrack_tcp_timeout_established
        /// net.netfilter.nf_conntrack_acct kernel.keys.maxkeys kernel.keys.maxbytes kernel.shmmni kernel.shmmax
        /// kernel.shmall kernel.core_pattern kernel.perf_event_paranoid kernel.sched_rt_runtime_us
        /// kernel.softlockup_panic kernel.yama.ptrace_scope kernel.kptr_restrict kernel.dmesg_restrict kernel.sysrq
        /// fs.aio-max-nr fs.file-max fs.inotify.max_user_instances fs.inotify.max_user_watches fs.nr_open
        /// vm.dirty_background_ratio vm.dirty_background_bytes vm.dirty_expire_centisecs vm.dirty_ratio vm.dirty_bytes
        /// vm.dirty_writeback_centisecs vm.max_map_count vm.overcommit_memory vm.overcommit_ratio vm.vfs_cache_pressure
        /// vm.swappiness vm.watermark_scale_factor vm.min_free_kbytes
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sysctls")]
        public virtual System.Collections.Generic.IDictionary<string, string> Sysctls { get; set; }

        /// <summary>Optional. Configures the timezone of the node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual string TimeZone { get; set; }

        /// <summary>
        /// Optional. Defines the transparent hugepage defrag configuration on the node. VM hugepage allocation can be
        /// managed by either limiting defragmentation for delayed allocation or skipping it entirely for immediate
        /// allocation only. See https://docs.kernel.org/admin-guide/mm/transhuge.html for more details.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transparentHugepageDefrag")]
        public virtual string TransparentHugepageDefrag { get; set; }

        /// <summary>
        /// Optional. Transparent hugepage support for anonymous memory can be entirely disabled (mostly for debugging
        /// purposes) or only enabled inside MADV_HUGEPAGE regions (to avoid the risk of consuming more memory
        /// resources) or enabled system wide. See https://docs.kernel.org/admin-guide/mm/transhuge.html for more
        /// details.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transparentHugepageEnabled")]
        public virtual string TransparentHugepageEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for listing AcceleratorNetworkProfiles.</summary>
    public class ListAcceleratorNetworkProfilesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of AcceleratorNetworkProfile resources in the specified parent.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("acceleratorNetworkProfiles")]
        public virtual System.Collections.Generic.IList<AcceleratorNetworkProfile> AcceleratorNetworkProfiles { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ListClustersResponse is the result of ListClustersRequest.</summary>
    public class ListClustersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of clusters in the project in the specified zone, or across all ones.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusters")]
        public virtual System.Collections.Generic.IList<Cluster> Clusters { get; set; }

        /// <summary>If any zones are listed here, the list of clusters returned may be missing those zones.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("missingZones")]
        public virtual System.Collections.Generic.IList<string> MissingZones { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ListLocationsResponse returns the list of all GKE locations and their recommendation state.</summary>
    public class ListLocationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A full list of GKE locations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<Location> Locations { get; set; }

        /// <summary>
        /// Only return ListLocationsResponse that occur after the page_token. This value should be populated from the
        /// ListLocationsResponse.next_page_token if that response token was set (which happens when listing more
        /// Locations than fit in a single ListLocationsResponse).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ListNodePoolsResponse is the result of ListNodePoolsRequest.</summary>
    public class ListNodePoolsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of node pools for a cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePools")]
        public virtual System.Collections.Generic.IList<NodePool> NodePools { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ListOperationsResponse is the result of ListOperationsRequest.</summary>
    public class ListOperationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// If any zones are listed here, the list of operations returned may be missing the operations from those
        /// zones.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("missingZones")]
        public virtual System.Collections.Generic.IList<string> MissingZones { get; set; }

        /// <summary>A list of operations in the project in the specified zone.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operations")]
        public virtual System.Collections.Generic.IList<Operation> Operations { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ListUsableSubnetworksResponse is the response of ListUsableSubnetworksRequest.</summary>
    public class ListUsableSubnetworksResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// This token allows you to get the next page of results for list requests. If the number of results is larger
        /// than `page_size`, use the `next_page_token` as a value for the query parameter `page_token` in the next
        /// request. The value will become empty when there are no more pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>A list of usable subnetworks in the specified network project.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetworks")]
        public virtual System.Collections.Generic.IList<UsableSubnetwork> Subnetworks { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>LocalNvmeSsdBlockConfig contains configuration for using raw-block local NVMe SSDs</summary>
    public class LocalNvmeSsdBlockConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Number of local NVMe SSDs to use. The limit for this value is dependent upon the maximum number of disk
        /// available on a machine per zone. See: https://cloud.google.com/compute/docs/disks/local-ssd for more
        /// information. A zero (or unset) value has different meanings depending on machine type being used: 1. For
        /// pre-Gen3 machines, which support flexible numbers of local ssds, zero (or unset) means to disable using
        /// local SSDs as ephemeral storage. 2. For Gen3 machines which dictate a specific number of local ssds, zero
        /// (or unset) means to use the default number of local ssds that goes with that machine type. For example, for
        /// a c3-standard-8-lssd machine, 2 local ssds would be provisioned. For c3-standard-8 (which doesn't support
        /// local ssds), 0 will be provisioned. See
        /// https://cloud.google.com/compute/docs/disks/local-ssd#choose_number_local_ssds for more info.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("localSsdCount")]
        public virtual System.Nullable<int> LocalSsdCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Location returns the location name, and if the location is recommended for GKE cluster scheduling.
    /// </summary>
    public class Location : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Contains the name of the resource requested. Specified in the format `projects/*/locations/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Whether the location is recommended for GKE cluster scheduling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommended")]
        public virtual System.Nullable<bool> Recommended { get; set; }

        /// <summary>Contains the type of location this Location is for. Regional or Zonal.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>LoggingComponentConfig is cluster logging component configuration.</summary>
    public class LoggingComponentConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Select components to collect logs. An empty set would disable all logging.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableComponents")]
        public virtual System.Collections.Generic.IList<string> EnableComponents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>LoggingConfig is cluster logging configuration.</summary>
    public class LoggingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Logging components configuration</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("componentConfig")]
        public virtual LoggingComponentConfig ComponentConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>LoggingVariantConfig specifies the behaviour of the logging component.</summary>
    public class LoggingVariantConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Logging variant deployed on nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("variant")]
        public virtual string Variant { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Lustre CSI driver.</summary>
    public class LustreCsiDriverConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// When set to true, this disables multi-NIC support for the Lustre CSI driver. By default, GKE enables
        /// multi-NIC support, which allows the Lustre CSI driver to automatically detect and configure all suitable
        /// network interfaces on a node to maximize I/O performance for demanding workloads.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disableMultiNic")]
        public virtual System.Nullable<bool> DisableMultiNic { get; set; }

        /// <summary>
        /// If set to true, the Lustre CSI driver will install Lustre kernel modules using port 6988. This serves as a
        /// workaround for a port conflict with the gke-metadata-server. This field is required ONLY under the following
        /// conditions: 1. The GKE node version is older than 1.33.2-gke.4655000. 2. You're connecting to a Lustre
        /// instance that has the 'gke-support-enabled' flag. Deprecated: This flag is no longer required as of GKE node
        /// version 1.33.2-gke.4655000, unless you are connecting to a Lustre instance that has the
        /// `gke-support-enabled` flag.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableLegacyLustrePort")]
        public virtual System.Nullable<bool> EnableLegacyLustrePort { get; set; }

        /// <summary>Whether the Lustre CSI driver is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the Maintenance exclusion option.</summary>
    public class MaintenanceExclusionOptions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>EndTimeBehavior specifies the behavior of the exclusion end time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endTimeBehavior")]
        public virtual string EndTimeBehavior { get; set; }

        /// <summary>Scope specifies the upgrade scope which upgrades are blocked by the exclusion.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scope")]
        public virtual string Scope { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MaintenancePolicy defines the maintenance policy to be used for the cluster.</summary>
    public class MaintenancePolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The upgrade disruption budget for the cluster control plane.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disruptionBudget")]
        public virtual DisruptionBudget DisruptionBudget { get; set; }

        /// <summary>
        /// A hash identifying the version of this policy, so that updates to fields of the policy won't accidentally
        /// undo intermediate changes (and so that users of the API unaware of some fields won't accidentally remove
        /// other fields). Make a `get()` request to the cluster to get the current resource version and include it with
        /// requests to set the policy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceVersion")]
        public virtual string ResourceVersion { get; set; }

        /// <summary>Specifies the maintenance window in which maintenance may be performed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("window")]
        public virtual MaintenanceWindow Window { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MaintenanceWindow defines the maintenance window to be used for the cluster.</summary>
    public class MaintenanceWindow : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>DailyMaintenanceWindow specifies a daily maintenance operation window.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dailyMaintenanceWindow")]
        public virtual DailyMaintenanceWindow DailyMaintenanceWindow { get; set; }

        /// <summary>
        /// Exceptions to maintenance window. Non-emergency maintenance should not occur in these windows.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceExclusions")]
        public virtual System.Collections.Generic.IDictionary<string, TimeWindow> MaintenanceExclusions { get; set; }

        /// <summary>
        /// RecurringMaintenanceWindow specifies some number of recurring time periods for maintenance to occur. The
        /// time windows may be overlapping. If no maintenance windows are set, maintenance can occur at any time.
        /// Alternative to RecurringWindow, with renamed fields.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recurringMaintenanceWindow")]
        public virtual RecurringMaintenanceWindow RecurringMaintenanceWindow { get; set; }

        /// <summary>
        /// RecurringWindow specifies some number of recurring time periods for maintenance to occur. The time windows
        /// may be overlapping. If no maintenance windows are set, maintenance can occur at any time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recurringWindow")]
        public virtual RecurringTimeWindow RecurringWindow { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// ManagedMachineLearningDiagnosticsConfig is the configuration for the GKE Managed Machine Learning Diagnostics
    /// pipeline.
    /// </summary>
    public class ManagedMachineLearningDiagnosticsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enable/Disable Managed Machine Learning Diagnostics.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ManagedOpenTelemetryConfig is the configuration for the GKE Managed OpenTelemetry pipeline.</summary>
    public class ManagedOpenTelemetryConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Scope of the Managed OpenTelemetry pipeline.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scope")]
        public virtual string Scope { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// ManagedPrometheusConfig defines the configuration for Google Cloud Managed Service for Prometheus.
    /// </summary>
    public class ManagedPrometheusConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>GKE Workload Auto-Monitoring Configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoMonitoringConfig")]
        public virtual AutoMonitoringConfig AutoMonitoringConfig { get; set; }

        /// <summary>Enable Managed Collection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Master is the configuration for components on master.</summary>
    public class Master : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The compatibility status of the control plane. It should be empty if the cluster does not have
        /// emulated version.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compatibilityStatus")]
        public virtual CompatibilityStatus CompatibilityStatus { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The authentication information for accessing the master endpoint. Authentication can be done using HTTP basic
    /// auth or using client certificates.
    /// </summary>
    public class MasterAuth : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Base64-encoded public certificate used by clients to authenticate to the cluster endpoint.
        /// Issued only if client_certificate_config is set.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCertificate")]
        public virtual string ClientCertificate { get; set; }

        /// <summary>
        /// Configuration for client certificate authentication on the cluster. For clusters before v1.12, if no
        /// configuration is specified, a client certificate is issued.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientCertificateConfig")]
        public virtual ClientCertificateConfig ClientCertificateConfig { get; set; }

        /// <summary>
        /// Output only. Base64-encoded private key used by clients to authenticate to the cluster endpoint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientKey")]
        public virtual string ClientKey { get; set; }

        /// <summary>Output only. Base64-encoded public certificate that is the root of trust for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterCaCertificate")]
        public virtual string ClusterCaCertificate { get; set; }

        /// <summary>
        /// The password to use for HTTP basic authentication to the master endpoint. Because the master endpoint is
        /// open to the Internet, you should create a strong password. If a password is provided for cluster creation,
        /// username must be non-empty. Warning: basic authentication is deprecated, and will be removed in GKE control
        /// plane versions 1.19 and newer. For a list of recommended authentication methods, see:
        /// https://cloud.google.com/kubernetes-engine/docs/how-to/api-server-authentication
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>
        /// The username to use for HTTP basic authentication to the master endpoint. For clusters v1.6.0 and later,
        /// basic authentication can be disabled by leaving username unspecified (or setting it to the empty string).
        /// Warning: basic authentication is deprecated, and will be removed in GKE control plane versions 1.19 and
        /// newer. For a list of recommended authentication methods, see:
        /// https://cloud.google.com/kubernetes-engine/docs/how-to/api-server-authentication
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("username")]
        public virtual string Username { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration options for the master authorized networks feature. Enabled master authorized networks will
    /// disallow all external traffic to access Kubernetes master through HTTPS except traffic from the given CIDR
    /// blocks, Google Compute Engine Public IPs and Google Prod IPs.
    /// </summary>
    public class MasterAuthorizedNetworksConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// cidr_blocks define up to 10 external networks that could access Kubernetes master through HTTPS.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cidrBlocks")]
        public virtual System.Collections.Generic.IList<CidrBlock> CidrBlocks { get; set; }

        /// <summary>Whether or not master authorized networks is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Whether master is accessible via Google Compute Engine Public IP addresses.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcpPublicCidrsAccessEnabled")]
        public virtual System.Nullable<bool> GcpPublicCidrsAccessEnabled { get; set; }

        /// <summary>Whether master authorized networks is enforced on private endpoint or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateEndpointEnforcementEnabled")]
        public virtual System.Nullable<bool> PrivateEndpointEnforcementEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Constraints applied to pods.</summary>
    public class MaxPodsConstraint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Constraint enforced on the max num of pods per node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxPodsPerNode")]
        public virtual System.Nullable<long> MaxPodsPerNode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The option enables the Kubernetes NUMA-aware Memory Manager feature. Detailed description about the feature can
    /// be found [here](https://kubernetes.io/docs/tasks/administer-cluster/memory-manager/).
    /// </summary>
    public class MemoryManager : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Controls the memory management policy on the Node. See
        /// https://kubernetes.io/docs/tasks/administer-cluster/memory-manager/#policies The following values are
        /// allowed. * "none" * "static" The default value is 'none' if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policy")]
        public virtual string Policy { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for issuance of mTLS keys and certificates to Kubernetes pods.</summary>
    public class MeshCertificates : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// enable_certificates controls issuance of workload mTLS certificates. If set, the GKE Workload Identity
        /// Certificates controller and node agent will be deployed in the cluster, which can then be configured by
        /// creating a WorkloadCertificateConfig Custom Resource. Requires Workload Identity (workload_pool must be
        /// non-empty).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableCertificates")]
        public virtual System.Nullable<bool> EnableCertificates { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Progress metric is (string, int|float|string) pair.</summary>
    public class Metric : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>For metrics with floating point value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("doubleValue")]
        public virtual System.Nullable<double> DoubleValue { get; set; }

        /// <summary>For metrics with integer value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("intValue")]
        public virtual System.Nullable<long> IntValue { get; set; }

        /// <summary>Required. Metric name, e.g., "nodes total", "percent done".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>For metrics with custom values (ratios, visual progress, etc.).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stringValue")]
        public virtual string StringValue { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MonitoringComponentConfig is cluster monitoring component configuration.</summary>
    public class MonitoringComponentConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Select components to collect metrics. An empty set would disable all monitoring.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableComponents")]
        public virtual System.Collections.Generic.IList<string> EnableComponents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MonitoringConfig is cluster monitoring configuration.</summary>
    public class MonitoringConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Configuration of Advanced Datapath Observability features.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("advancedDatapathObservabilityConfig")]
        public virtual AdvancedDatapathObservabilityConfig AdvancedDatapathObservabilityConfig { get; set; }

        /// <summary>Monitoring components configuration</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("componentConfig")]
        public virtual MonitoringComponentConfig ComponentConfig { get; set; }

        /// <summary>Enable Google Cloud Managed Service for Prometheus in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("managedPrometheusConfig")]
        public virtual ManagedPrometheusConfig ManagedPrometheusConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NetworkConfig reports the relative names of network &amp; subnetwork.</summary>
    public class NetworkConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Contains the desired config of Ambient Networking mode on this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ambientNetworkingConfig")]
        public virtual AmbientNetworkingConfig AmbientNetworkingConfig { get; set; }

        /// <summary>
        /// The desired datapath provider for this cluster. By default, uses the IPTables-based kube-proxy
        /// implementation.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datapathProvider")]
        public virtual string DatapathProvider { get; set; }

        /// <summary>Optional. DataplaneV2Config specifies the DPv2 configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataplaneV2Config")]
        public virtual DataplaneV2Config DataplaneV2Config { get; set; }

        /// <summary>
        /// Controls whether by default nodes have private IP addresses only. It is invalid to specify both
        /// PrivateClusterConfig.enablePrivateNodes and this field at the same time. To update the default setting, use
        /// ClusterUpdate.desired_default_enable_private_nodes
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultEnablePrivateNodes")]
        public virtual System.Nullable<bool> DefaultEnablePrivateNodes { get; set; }

        /// <summary>
        /// Whether the cluster disables default in-node sNAT rules. In-node sNAT rules will be disabled when
        /// default_snat_status is disabled. When disabled is set to false, default IP masquerade rules will be applied
        /// to the nodes to prevent sNAT on cluster internal traffic.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultSnatStatus")]
        public virtual DefaultSnatStatus DefaultSnatStatus { get; set; }

        /// <summary>Disable L4 load balancer VPC firewalls to enable firewall policies.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disableL4LbFirewallReconciliation")]
        public virtual System.Nullable<bool> DisableL4LbFirewallReconciliation { get; set; }

        /// <summary>DNSConfig contains clusterDNS config for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsConfig")]
        public virtual DNSConfig DnsConfig { get; set; }

        /// <summary>Whether CiliumClusterWideNetworkPolicy is enabled on this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableCiliumClusterwideNetworkPolicy")]
        public virtual System.Nullable<bool> EnableCiliumClusterwideNetworkPolicy { get; set; }

        /// <summary>Whether FQDN Network Policy is enabled on this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableFqdnNetworkPolicy")]
        public virtual System.Nullable<bool> EnableFqdnNetworkPolicy { get; set; }

        /// <summary>
        /// Whether Intra-node visibility is enabled for this cluster. This makes same node pod to pod traffic visible
        /// for VPC network.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableIntraNodeVisibility")]
        public virtual System.Nullable<bool> EnableIntraNodeVisibility { get; set; }

        /// <summary>Whether L4ILB Subsetting is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableL4ilbSubsetting")]
        public virtual System.Nullable<bool> EnableL4ilbSubsetting { get; set; }

        /// <summary>Whether multi-networking is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableMultiNetworking")]
        public virtual System.Nullable<bool> EnableMultiNetworking { get; set; }

        /// <summary>GatewayAPIConfig contains the desired config of Gateway API on this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gatewayApiConfig")]
        public virtual GatewayAPIConfig GatewayApiConfig { get; set; }

        /// <summary>Optional. Configuration of Granular NAT for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("granularNatConfig")]
        public virtual GranularNATConfig GranularNatConfig { get; set; }

        /// <summary>Specify the details of in-transit encryption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("inTransitEncryptionConfig")]
        public virtual string InTransitEncryptionConfig { get; set; }

        /// <summary>
        /// Output only. The relative name of the Google Compute Engine
        /// [network](https://cloud.google.com/compute/docs/networks-and-firewalls#networks) to which the cluster is
        /// connected. Example: projects/my-project/global/networks/my-network
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Network bandwidth tier configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkPerformanceConfig")]
        public virtual ClusterNetworkPerformanceConfig NetworkPerformanceConfig { get; set; }

        /// <summary>Optional. The network suite tier for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkSuite")]
        public virtual string NetworkSuite { get; set; }

        /// <summary>
        /// The desired state of IPv6 connectivity to Google Services. By default, no private IPv6 access to or from
        /// Google Services (all access will be via IPv4)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateIpv6GoogleAccess")]
        public virtual string PrivateIpv6GoogleAccess { get; set; }

        /// <summary>ServiceExternalIPsConfig specifies if services with externalIPs field are blocked or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceExternalIpsConfig")]
        public virtual ServiceExternalIPsConfig ServiceExternalIpsConfig { get; set; }

        /// <summary>
        /// Output only. The relative name of the Google Compute Engine
        /// [subnetwork](https://cloud.google.com/compute/docs/vpc) to which the cluster is connected. Example:
        /// projects/my-project/regions/us-central1/subnetworks/my-subnet
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration of all network bandwidth tiers</summary>
    public class NetworkPerformanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Specifies the network bandwidth tier for the NodePool for traffic to external/public IP addresses.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalIpEgressBandwidthTier")]
        public virtual string ExternalIpEgressBandwidthTier { get; set; }

        /// <summary>Specifies the total network bandwidth tier for the NodePool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalEgressBandwidthTier")]
        public virtual string TotalEgressBandwidthTier { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration options for the NetworkPolicy feature.
    /// https://kubernetes.io/docs/concepts/services-networking/networkpolicies/
    /// </summary>
    public class NetworkPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether network policy is enabled on the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The selected network policy provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provider")]
        public virtual string Provider { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration for NetworkPolicy. This only tracks whether the addon is enabled or not on the Master, it does not
    /// track whether network policy is enabled for the nodes.
    /// </summary>
    public class NetworkPolicyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether NetworkPolicy is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Collection of Compute Engine network tags that can be applied to a node's underlying VM instance. (See `tags`
    /// field in [`NodeConfig`](/kubernetes-engine/docs/reference/rest/v1/NodeConfig)).
    /// </summary>
    public class NetworkTags : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of network tags.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NetworkTierConfig contains network tier information.</summary>
    public class NetworkTierConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Network tier configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkTier")]
        public virtual string NetworkTier { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for each network interface.</summary>
    public class NicConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The full resource name of the Compute Engine Internal Range for allocating the subnet's primary
        /// range. This field is OUTPUT_ONLY in the current phase as the network configuration is automatically managed
        /// based on the AcceleratorAutoConfig settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalRange")]
        public virtual string InternalRange { get; set; }

        /// <summary>
        /// Optional. MTU of the NIC. This field is OUTPUT_ONLY in the current phase as the network configuration is
        /// automatically managed based on the AcceleratorAutoConfig settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mtu")]
        public virtual System.Nullable<int> Mtu { get; set; }

        /// <summary>
        /// Optional. The full resource name of the Compute Engine VPC to attach this NIC to. This field is OUTPUT_ONLY
        /// in the current phase as the network configuration is automatically managed based on the
        /// AcceleratorAutoConfig settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>
        /// Optional. Compute Engine Network Profile URL/ID attached to the network. This field is OUTPUT_ONLY in the
        /// current phase as the network configuration is automatically managed based on the AcceleratorAutoConfig
        /// settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkProfile")]
        public virtual string NetworkProfile { get; set; }

        /// <summary>
        /// Optional. IP stack type for the NIC. This field is OUTPUT_ONLY in the current phase as the network
        /// configuration is automatically managed based on the AcceleratorAutoConfig settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stackType")]
        public virtual string StackType { get; set; }

        /// <summary>
        /// Optional. The full resource name of the Compute Engine subnetwork to attach this NIC to. This field is
        /// OUTPUT_ONLY in the current phase as the network configuration is automatically managed based on the
        /// AcceleratorAutoConfig settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>
        /// Optional. The type of the NIC. Currently supports GVNIC, IRDMA, MRDMA and IDPF. This field is OUTPUT_ONLY in
        /// the current phase as the network configuration is automatically managed based on the AcceleratorAutoConfig
        /// settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Specifies the NodeAffinity key, values, and affinity operator according to [shared sole tenant node group
    /// affinities](https://cloud.google.com/compute/docs/nodes/sole-tenant-nodes#node_affinity_and_anti-affinity).
    /// </summary>
    public class NodeAffinity : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Key for NodeAffinity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("key")]
        public virtual string Key { get; set; }

        /// <summary>Operator for NodeAffinity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operator")]
        public virtual string Operator__ { get; set; }

        /// <summary>Values for NodeAffinity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("values")]
        public virtual System.Collections.Generic.IList<string> Values { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Parameters that describe the nodes in a cluster. GKE Autopilot clusters do not recognize parameters in
    /// `NodeConfig`. Use AutoprovisioningNodePoolDefaults instead.
    /// </summary>
    public class NodeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A list of hardware accelerators to be attached to each node. See https://cloud.google.com/compute/docs/gpus
        /// for more information about support for GPUs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("accelerators")]
        public virtual System.Collections.Generic.IList<AcceleratorConfig> Accelerators { get; set; }

        /// <summary>Advanced features for the Compute Engine VM.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("advancedMachineFeatures")]
        public virtual AdvancedMachineFeatures AdvancedMachineFeatures { get; set; }

        /// <summary>Boot disk configuration for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootDisk")]
        public virtual BootDisk BootDisk { get; set; }

        /// <summary>
        ///  The Customer Managed Encryption Key used to encrypt the boot disk attached to each node in the node pool.
        /// This should be of the form
        /// projects/[KEY_PROJECT_ID]/locations/[LOCATION]/keyRings/[RING_NAME]/cryptoKeys/[KEY_NAME]. For more
        /// information about protecting resources with Cloud KMS Keys please see:
        /// https://cloud.google.com/compute/docs/disks/customer-managed-encryption
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootDiskKmsKey")]
        public virtual string BootDiskKmsKey { get; set; }

        /// <summary>
        /// Confidential nodes config. All the nodes in the node pool will be Confidential VM once enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("confidentialNodes")]
        public virtual ConfidentialNodes ConfidentialNodes { get; set; }

        /// <summary>
        /// Consolidation delay defines duration after which the Cluster Autoscaler can scale down underutilized nodes.
        /// If not set, nodes are scaled down by default behavior, i.e. according to the chosen autoscaling profile.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("consolidationDelay")]
        public virtual object ConsolidationDelay { get; set; }

        /// <summary>Parameters for containerd customization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerdConfig")]
        public virtual ContainerdConfig ContainerdConfig { get; set; }

        /// <summary>
        /// Size of the disk attached to each node, specified in GB. The smallest allowed disk size is 15 GB for node
        /// pools running GKE versions 1.36.2-gke.2933000 or later. Or, for earlier versions, the smallest allowed disk
        /// size is 12 GB. If unspecified, the default disk size is 100GB.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskSizeGb")]
        public virtual System.Nullable<int> DiskSizeGb { get; set; }

        /// <summary>
        /// Type of the disk attached to each node (e.g. 'pd-standard', 'pd-ssd' or 'pd-balanced') If unspecified, the
        /// default disk type is 'pd-standard'
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskType")]
        public virtual string DiskType { get; set; }

        /// <summary>
        /// Output only. effective_cgroup_mode is the cgroup mode actually used by the node pool. It is determined by
        /// the cgroup mode specified in the LinuxNodeConfig or the default cgroup mode based on the cluster creation
        /// version.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveCgroupMode")]
        public virtual string EffectiveCgroupMode { get; set; }

        /// <summary>Optional. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableConfidentialStorage")]
        public virtual System.Nullable<bool> EnableConfidentialStorage { get; set; }

        /// <summary>
        /// Parameters for the ephemeral storage filesystem. If unspecified, ephemeral storage is backed by the boot
        /// disk.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ephemeralStorageConfig")]
        public virtual EphemeralStorageConfig EphemeralStorageConfig { get; set; }

        /// <summary>
        /// Parameters for the node ephemeral storage using Local SSDs. If unspecified, ephemeral storage is backed by
        /// the boot disk. This field is functionally equivalent to the ephemeral_storage_config
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ephemeralStorageLocalSsdConfig")]
        public virtual EphemeralStorageLocalSsdConfig EphemeralStorageLocalSsdConfig { get; set; }

        /// <summary>Enable or disable NCCL fast socket for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fastSocket")]
        public virtual FastSocket FastSocket { get; set; }

        /// <summary>Flex Start flag for enabling Flex Start VM.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flexStart")]
        public virtual System.Nullable<bool> FlexStart { get; set; }

        /// <summary>GCFS (Google Container File System) configs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcfsConfig")]
        public virtual GcfsConfig GcfsConfig { get; set; }

        /// <summary>The configuration for GPU Direct</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gpuDirectConfig")]
        public virtual GPUDirectConfig GpuDirectConfig { get; set; }

        /// <summary>Enable or disable gvnic on the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gvnic")]
        public virtual VirtualNIC Gvnic { get; set; }

        /// <summary>
        /// HostMaintenancePolicy contains the desired maintenance policy for the Google Compute Engine hosts.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostMaintenancePolicy")]
        public virtual HostMaintenancePolicy HostMaintenancePolicy { get; set; }

        /// <summary>
        /// The image type to use for this node. Note that for a given image type, the latest version of it will be
        /// used. Please see https://cloud.google.com/kubernetes-engine/docs/concepts/node-images for available image
        /// types.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageType")]
        public virtual string ImageType { get; set; }

        /// <summary>Node kubelet configs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kubeletConfig")]
        public virtual NodeKubeletConfig KubeletConfig { get; set; }

        /// <summary>
        /// The Kubernetes labels (key/value pairs) to apply to each node. The values in this field are added to the set
        /// of default labels Kubernetes applies to nodes. This field has the following restrictions: * Labels must use
        /// a valid Kubernetes syntax and character set, as defined in
        /// https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/#syntax-and-character-set. * This
        /// field supports up to 1,024 total characters in a single request. Depending on the Kubernetes version, keys
        /// in this field might conflict with the keys of the default labels, which might change which of your labels
        /// are applied to the nodes. Assume that the behavior is unpredictable and avoid label key conflicts. For more
        /// information about the default labels, see: https://kubernetes.io/docs/reference/labels-annotations-taints/
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Parameters that can be configured on Linux nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("linuxNodeConfig")]
        public virtual LinuxNodeConfig LinuxNodeConfig { get; set; }

        /// <summary>Parameters for using raw-block Local NVMe SSDs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("localNvmeSsdBlockConfig")]
        public virtual LocalNvmeSsdBlockConfig LocalNvmeSsdBlockConfig { get; set; }

        /// <summary>
        /// The number of local SSD disks to be attached to the node. The limit for this value is dependent upon the
        /// maximum number of disks available on a machine per zone. See:
        /// https://cloud.google.com/compute/docs/disks/local-ssd for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("localSsdCount")]
        public virtual System.Nullable<int> LocalSsdCount { get; set; }

        /// <summary>Specifies which method should be used for encrypting the Local SSDs attached to the node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("localSsdEncryptionMode")]
        public virtual string LocalSsdEncryptionMode { get; set; }

        /// <summary>Logging configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loggingConfig")]
        public virtual NodePoolLoggingConfig LoggingConfig { get; set; }

        /// <summary>
        /// The name of a Google Compute Engine [machine type](https://cloud.google.com/compute/docs/machine-types). If
        /// unspecified, the default machine type is `e2-medium`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineType")]
        public virtual string MachineType { get; set; }

        /// <summary>
        /// The maximum duration for the nodes to exist. If unspecified, the nodes can exist indefinitely.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxRunDuration")]
        public virtual object MaxRunDuration { get; set; }

        /// <summary>
        /// The metadata key/value pairs assigned to instances in the cluster. Keys must conform to the regexp
        /// `[a-zA-Z0-9-_]+` and be less than 128 bytes in length. These are reflected as part of a URL in the metadata
        /// server. Additionally, to avoid ambiguity, keys must not conflict with any other metadata keys for the
        /// project or be one of the reserved keys: - "cluster-location" - "cluster-name" - "cluster-uid" -
        /// "configure-sh" - "containerd-configure-sh" - "enable-oslogin" - "gci-ensure-gke-docker" -
        /// "gci-metrics-enabled" - "gci-update-strategy" - "instance-template" - "kube-env" - "startup-script" -
        /// "user-data" - "disable-address-manager" - "windows-startup-script-ps1" - "common-psm1" -
        /// "k8s-node-setup-psm1" - "install-ssh-psm1" - "user-profile-psm1" Values are free-form strings, and only have
        /// meaning as interpreted by the image running in the instance. The only restriction placed on them is that
        /// each value's size must be less than or equal to 32 KB. The total size of all keys and values must be less
        /// than 512 KB.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual System.Collections.Generic.IDictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Minimum CPU platform to be used by this instance. The instance may be scheduled on the specified or newer
        /// CPU platform. Applicable values are the friendly names of CPU platforms, such as `minCpuPlatform: "Intel
        /// Haswell"` or `minCpuPlatform: "Intel Sandy Bridge"`. For more information, read [how to specify min CPU
        /// platform](https://cloud.google.com/compute/docs/instances/specify-min-cpu-platform).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minCpuPlatform")]
        public virtual string MinCpuPlatform { get; set; }

        /// <summary>
        /// Setting this field will assign instances of this pool to run on the specified node group. This is useful for
        /// running workloads on [sole tenant nodes](https://cloud.google.com/compute/docs/nodes/sole-tenant-nodes).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeGroup")]
        public virtual string NodeGroup { get; set; }

        /// <summary>
        /// The node image configuration to use for this node pool. Note that this is only applicable for node pools
        /// using image_type=CUSTOM.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeImageConfig")]
        public virtual CustomImageConfig NodeImageConfig { get; set; }

        /// <summary>
        /// The set of Google API scopes to be made available on all of the node VMs under the "default" service
        /// account. The following scopes are recommended, but not required, and by default are not included: *
        /// `https://www.googleapis.com/auth/compute` is required for mounting persistent storage on your nodes. *
        /// `https://www.googleapis.com/auth/devstorage.read_only` is required for communicating with **gcr.io** (the
        /// [Artifact Registry](https://cloud.google.com/artifact-registry/)). If unspecified, no scopes are added,
        /// unless Cloud Logging or Cloud Monitoring are enabled, in which case their required scopes will be added.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthScopes")]
        public virtual System.Collections.Generic.IList<string> OauthScopes { get; set; }

        /// <summary>
        /// Whether the nodes are created as preemptible VM instances. See:
        /// https://cloud.google.com/compute/docs/instances/preemptible for more information about preemptible VM
        /// instances.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("preemptible")]
        public virtual System.Nullable<bool> Preemptible { get; set; }

        /// <summary>
        /// The optional reservation affinity. Setting this field will apply the specified [Zonal Compute
        /// Reservation](https://cloud.google.com/compute/docs/instances/reserving-zonal-resources) to this node pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reservationAffinity")]
        public virtual ReservationAffinity ReservationAffinity { get; set; }

        /// <summary>
        /// The resource labels for the node pool to use to annotate any related Google Compute Engine resources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceLabels")]
        public virtual System.Collections.Generic.IDictionary<string, string> ResourceLabels { get; set; }

        /// <summary>A map of resource manager tag keys and values to be attached to the nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceManagerTags")]
        public virtual ResourceManagerTags ResourceManagerTags { get; set; }

        /// <summary>Sandbox configuration for this node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sandboxConfig")]
        public virtual SandboxConfig SandboxConfig { get; set; }

        /// <summary>Secondary boot disk update strategy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secondaryBootDiskUpdateStrategy")]
        public virtual SecondaryBootDiskUpdateStrategy SecondaryBootDiskUpdateStrategy { get; set; }

        /// <summary>List of secondary boot disks attached to the nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secondaryBootDisks")]
        public virtual System.Collections.Generic.IList<SecondaryBootDisk> SecondaryBootDisks { get; set; }

        /// <summary>
        /// The Google Cloud Platform Service Account to be used by the node VMs. Specify the email address of the
        /// Service Account; otherwise, if no Service Account is specified, the "default" service account is used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccount")]
        public virtual string ServiceAccount { get; set; }

        /// <summary>Shielded Instance options.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shieldedInstanceConfig")]
        public virtual ShieldedInstanceConfig ShieldedInstanceConfig { get; set; }

        /// <summary>Parameters for node pools to be backed by shared sole tenant node groups.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("soleTenantConfig")]
        public virtual SoleTenantConfig SoleTenantConfig { get; set; }

        /// <summary>Spot flag for enabling Spot VM, which is a rebrand of the existing preemptible flag.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("spot")]
        public virtual System.Nullable<bool> Spot { get; set; }

        /// <summary>List of Storage Pools where boot disks are provisioned.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storagePools")]
        public virtual System.Collections.Generic.IList<string> StoragePools { get; set; }

        /// <summary>
        /// The list of instance tags applied to all nodes. Tags are used to identify valid sources or targets for
        /// network firewalls and are specified by the client during cluster or node pool creation. Each tag within the
        /// list must comply with RFC1035.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>Optional. The taint configuration for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("taintConfig")]
        public virtual TaintConfig TaintConfig { get; set; }

        /// <summary>
        /// List of kubernetes taints to be applied to each node. For more information, including usage and the valid
        /// values, see: https://kubernetes.io/docs/concepts/configuration/taint-and-toleration/
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("taints")]
        public virtual System.Collections.Generic.IList<NodeTaint> Taints { get; set; }

        /// <summary>Parameters that can be configured on Windows nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowsNodeConfig")]
        public virtual WindowsNodeConfig WindowsNodeConfig { get; set; }

        /// <summary>The workload metadata configuration for this node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadMetadataConfig")]
        public virtual WorkloadMetadataConfig WorkloadMetadataConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Subset of NodeConfig message that has defaults.</summary>
    public class NodeConfigDefaults : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Parameters for containerd customization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerdConfig")]
        public virtual ContainerdConfig ContainerdConfig { get; set; }

        /// <summary>GCFS (Google Container File System, also known as Riptide) options.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcfsConfig")]
        public virtual GcfsConfig GcfsConfig { get; set; }

        /// <summary>
        /// HostMaintenancePolicy contains the desired maintenance policy for the Google Compute Engine hosts.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostMaintenancePolicy")]
        public virtual HostMaintenancePolicy HostMaintenancePolicy { get; set; }

        /// <summary>Logging configuration for node pools.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loggingConfig")]
        public virtual NodePoolLoggingConfig LoggingConfig { get; set; }

        /// <summary>
        /// NodeKubeletConfig controls the defaults for new node-pools. Currently only
        /// `insecure_kubelet_readonly_port_enabled` can be set here.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeKubeletConfig")]
        public virtual NodeKubeletConfig NodeKubeletConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NodeCreationConfig defines the settings of node creation mode.</summary>
    public class NodeCreationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The mode of node creation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeCreationMode")]
        public virtual string NodeCreationMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NodeDrainConfig contains the node drain related configurations for this node pool.</summary>
    public class NodeDrainConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The duration of the grace termination period for node drain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("graceTerminationDuration")]
        public virtual object GraceTerminationDuration { get; set; }

        /// <summary>The duration of the PDB timeout period for node drain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pdbTimeoutDuration")]
        public virtual object PdbTimeoutDuration { get; set; }

        /// <summary>Whether to respect PDB during node pool deletion.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("respectPdbDuringNodePoolDeletion")]
        public virtual System.Nullable<bool> RespectPdbDuringNodePoolDeletion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for kernel module loading on nodes.</summary>
    public class NodeKernelModuleLoading : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Set the node module loading policy for nodes in the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policy")]
        public virtual string Policy { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Node kubelet configs.</summary>
    public class NodeKubeletConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Defines a comma-separated allowlist of unsafe sysctls or sysctl patterns (ending in `*`). The
        /// unsafe namespaced sysctl groups are `kernel.shm*`, `kernel.msg*`, `kernel.sem`, `fs.mqueue.*`, and `net.*`.
        /// Leaving this allowlist empty means they cannot be set on Pods. To allow certain sysctls or sysctl patterns
        /// to be set on Pods, list them separated by commas. For example: `kernel.msg*,net.ipv4.route.min_pmtu`. See
        /// https://kubernetes.io/docs/tasks/administer-cluster/sysctl-cluster/ for more details.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allowedUnsafeSysctls")]
        public virtual System.Collections.Generic.IList<string> AllowedUnsafeSysctls { get; set; }

        /// <summary>
        /// Optional. Defines the maximum number of container log files that can be present for a container. See
        /// https://kubernetes.io/docs/concepts/cluster-administration/logging/#log-rotation The value must be an
        /// integer between 2 and 10, inclusive. The default value is 5 if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerLogMaxFiles")]
        public virtual System.Nullable<int> ContainerLogMaxFiles { get; set; }

        /// <summary>
        /// Optional. Defines the maximum size of the container log file before it is rotated. See
        /// https://kubernetes.io/docs/concepts/cluster-administration/logging/#log-rotation Valid format is positive
        /// number + unit, e.g. 100Ki, 10Mi. Valid units are Ki, Mi, Gi. The value must be between 10Mi and 500Mi,
        /// inclusive. Note that the total container log size (container_log_max_size * container_log_max_files) cannot
        /// exceed 1% of the total storage of the node, to avoid disk pressure caused by log files. The default value is
        /// 10Mi if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerLogMaxSize")]
        public virtual string ContainerLogMaxSize { get; set; }

        /// <summary>
        /// Optional. Defines the maximum number of concurrent workers to rotate container log files. See
        /// https://kubernetes.io/docs/concepts/cluster-administration/logging/#log-rotation The value must be an
        /// integer between 1 and 10, inclusive. The default value is 1 if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerLogMaxWorkers")]
        public virtual System.Nullable<int> ContainerLogMaxWorkers { get; set; }

        /// <summary>
        /// Optional. Specifies the interval at which the container logs are monitored for performing the log rotate
        /// operation. The value must be a positive interval between 3s and 300s, inclusive. The default value is "10s"
        /// if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerLogMonitorInterval")]
        public virtual object ContainerLogMonitorInterval { get; set; }

        /// <summary>
        /// Enable CPU CFS quota enforcement for containers that specify CPU limits. This option is enabled by default
        /// which makes kubelet use CFS quota (https://www.kernel.org/doc/Documentation/scheduler/sched-bwc.txt) to
        /// enforce container CPU limits. Otherwise, CPU limits will not be enforced at all. Disable this option to
        /// mitigate CPU throttling problems while still having your pods to be in Guaranteed QoS class by specifying
        /// the CPU limits. The default value is 'true' if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuCfsQuota")]
        public virtual System.Nullable<bool> CpuCfsQuota { get; set; }

        /// <summary>
        /// Set the CPU CFS quota period value 'cpu.cfs_period_us'. The string must be a sequence of decimal numbers,
        /// each with optional fraction and a unit suffix, such as "300ms". Valid time units are "ns", "us" (or "µs"),
        /// "ms", "s", "m", "h". The value must be a positive duration between 1ms and 1 second, inclusive.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuCfsQuotaPeriod")]
        public virtual string CpuCfsQuotaPeriod { get; set; }

        /// <summary>
        /// Control the CPU management policy on the node. See
        /// https://kubernetes.io/docs/tasks/administer-cluster/cpu-management-policies/ The following values are
        /// allowed. * "none": the default, which represents the existing scheduling behavior. * "static": allows pods
        /// with certain resource characteristics to be granted increased CPU affinity and exclusivity on the node. The
        /// default value is 'none' if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuManagerPolicy")]
        public virtual string CpuManagerPolicy { get; set; }

        /// <summary>
        /// Optional. Contains configuration options to modify node-level parameters for container restart behavior.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crashLoopBackOff")]
        public virtual CrashLoopBackOffConfig CrashLoopBackOff { get; set; }

        /// <summary>
        /// Optional. eviction_max_pod_grace_period_seconds is the maximum allowed grace period (in seconds) to use when
        /// terminating pods in response to a soft eviction threshold being met. This value effectively caps the Pod's
        /// terminationGracePeriodSeconds value during soft evictions. Default: 0. Range: [0, 300].
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("evictionMaxPodGracePeriodSeconds")]
        public virtual System.Nullable<int> EvictionMaxPodGracePeriodSeconds { get; set; }

        /// <summary>
        /// Optional. eviction_minimum_reclaim is a map of signal names to quantities that defines minimum reclaims,
        /// which describe the minimum amount of a given resource the kubelet will reclaim when performing a pod
        /// eviction while that resource is under pressure.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("evictionMinimumReclaim")]
        public virtual EvictionMinimumReclaim EvictionMinimumReclaim { get; set; }

        /// <summary>
        /// Optional. eviction_soft is a map of signal names to quantities that defines soft eviction thresholds. Each
        /// signal is compared to its corresponding threshold to determine if a pod eviction should occur.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("evictionSoft")]
        public virtual EvictionSignals EvictionSoft { get; set; }

        /// <summary>
        /// Optional. eviction_soft_grace_period is a map of signal names to quantities that defines grace periods for
        /// each soft eviction signal. The grace period is the amount of time that a pod must be under pressure before
        /// an eviction occurs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("evictionSoftGracePeriod")]
        public virtual EvictionGracePeriod EvictionSoftGracePeriod { get; set; }

        /// <summary>
        /// Optional. Defines the percent of disk usage after which image garbage collection is always run. The percent
        /// is calculated as this field value out of 100. The value must be between 10 and 85, inclusive and greater
        /// than image_gc_low_threshold_percent. The default value is 85 if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageGcHighThresholdPercent")]
        public virtual System.Nullable<int> ImageGcHighThresholdPercent { get; set; }

        /// <summary>
        /// Optional. Defines the percent of disk usage before which image garbage collection is never run. Lowest disk
        /// usage to garbage collect to. The percent is calculated as this field value out of 100. The value must be
        /// between 10 and 85, inclusive and smaller than image_gc_high_threshold_percent. The default value is 80 if
        /// unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageGcLowThresholdPercent")]
        public virtual System.Nullable<int> ImageGcLowThresholdPercent { get; set; }

        /// <summary>
        /// Optional. Defines the maximum age an image can be unused before it is garbage collected. The string must be
        /// a sequence of decimal numbers, each with optional fraction and a unit suffix, such as "300s", "1.5h", and
        /// "2h45m". Valid time units are "ns", "us" (or "µs"), "ms", "s", "m", "h". The value must be a positive
        /// duration greater than image_minimum_gc_age or "0s". The default value is "0s" if unspecified, which disables
        /// this field, meaning images won't be garbage collected based on being unused for too long.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageMaximumGcAge")]
        public virtual string ImageMaximumGcAge { get; set; }

        /// <summary>
        /// Optional. Defines the minimum age for an unused image before it is garbage collected. The string must be a
        /// sequence of decimal numbers, each with optional fraction and a unit suffix, such as "300s", "1.5h", and
        /// "2h45m". Valid time units are "ns", "us" (or "µs"), "ms", "s", "m", "h". The value must be a positive
        /// duration less than or equal to 2 minutes. The default value is "2m0s" if unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageMinimumGcAge")]
        public virtual string ImageMinimumGcAge { get; set; }

        /// <summary>Enable or disable Kubelet read only port.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insecureKubeletReadonlyPortEnabled")]
        public virtual System.Nullable<bool> InsecureKubeletReadonlyPortEnabled { get; set; }

        /// <summary>
        /// Optional. Defines the maximum number of image pulls in parallel. The range is 2 to 5, inclusive. The default
        /// value is 2 or 3 depending on the disk type. See
        /// https://kubernetes.io/docs/concepts/containers/images/#maximum-parallel-image-pulls for more details.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxParallelImagePulls")]
        public virtual System.Nullable<int> MaxParallelImagePulls { get; set; }

        /// <summary>
        /// Optional. Controls NUMA-aware Memory Manager configuration on the node. For more information, see:
        /// https://kubernetes.io/docs/tasks/administer-cluster/memory-manager/
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryManager")]
        public virtual MemoryManager MemoryManager { get; set; }

        /// <summary>
        /// Set the Pod PID limits. See https://kubernetes.io/docs/concepts/policy/pid-limiting/#pod-pid-limits Controls
        /// the maximum number of processes allowed to run in a pod. The value must be greater than or equal to 1024 and
        /// less than 4194304.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podPidsLimit")]
        public virtual System.Nullable<long> PodPidsLimit { get; set; }

        /// <summary>
        /// Optional. Controls the reserved resources on the node. Only included if any fields are specified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reservedResourcesConfig")]
        public virtual ReservedResourcesConfig ReservedResourcesConfig { get; set; }

        /// <summary>
        /// Optional. The reserved_system_cpus option specifies the CPU list reserved for the host system services.
        /// Format: a list of CPU IDs (e.g. "0-3", "0,1") that can be parsed as a cpuset.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reservedSystemCpus")]
        public virtual string ReservedSystemCpus { get; set; }

        /// <summary>
        /// Optional. shutdown_grace_period_critical_pods_seconds is the maximum allowed grace period (in seconds) used
        /// to terminate critical pods during a node shutdown. This value should be &amp;lt;=
        /// shutdown_grace_period_seconds, and is only valid if shutdown_grace_period_seconds is set.
        /// https://kubernetes.io/docs/concepts/cluster-administration/node-shutdown/ Range: [0, 120].
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shutdownGracePeriodCriticalPodsSeconds")]
        public virtual System.Nullable<int> ShutdownGracePeriodCriticalPodsSeconds { get; set; }

        /// <summary>
        /// Optional. shutdown_grace_period_seconds is the maximum allowed grace period (in seconds) the total duration
        /// that the node should delay the shutdown during a graceful shutdown. This is the total grace period for pod
        /// termination for both regular and critical pods.
        /// https://kubernetes.io/docs/concepts/cluster-administration/node-shutdown/ If set to 0, node will not enable
        /// the graceful node shutdown functionality. This field is only valid for Spot VMs. Allowed values: 0, 30, 120.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shutdownGracePeriodSeconds")]
        public virtual System.Nullable<int> ShutdownGracePeriodSeconds { get; set; }

        /// <summary>
        /// Optional. Defines whether to enable single process OOM killer. If true, will prevent the memory.oom.group
        /// flag from being set for container cgroups in cgroups v2. This causes processes in the container to be OOM
        /// killed individually instead of as a group.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("singleProcessOomKill")]
        public virtual System.Nullable<bool> SingleProcessOomKill { get; set; }

        /// <summary>
        /// Optional. Controls Topology Manager configuration on the node. For more information, see:
        /// https://kubernetes.io/docs/tasks/administer-cluster/topology-manager/
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("topologyManager")]
        public virtual TopologyManager TopologyManager { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Collection of node-level [Kubernetes
    /// labels](https://kubernetes.io/docs/concepts/overview/working-with-objects/labels).
    /// </summary>
    public class NodeLabels : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Map of node label keys and node label values.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NodeManagement defines the set of node management services turned on for the node pool.</summary>
    public class NodeManagement : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the nodes will be automatically repaired.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoRepair")]
        public virtual System.Nullable<bool> AutoRepair { get; set; }

        /// <summary>Whether the nodes will be automatically upgraded.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoUpgrade")]
        public virtual System.Nullable<bool> AutoUpgrade { get; set; }

        /// <summary>Specifies the Auto Upgrade knobs for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeOptions")]
        public virtual AutoUpgradeOptions UpgradeOptions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Parameters for node pool-level network config.</summary>
    public class NodeNetworkConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Immutable. The accelerator network profile for the node pool. Set to "auto" to have GKE create and manage a
        /// profile for the node pool's machine type, or set to the name of an existing AcceleratorNetworkProfile that
        /// belongs to the same cluster. If specified, the network configuration of the nodes in this node pool is
        /// managed by the profile.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("acceleratorNetworkProfile")]
        public virtual string AcceleratorNetworkProfile { get; set; }

        /// <summary>
        /// We specify the additional node networks for this node pool using this list. Each node network corresponds to
        /// an additional interface
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalNodeNetworkConfigs")]
        public virtual System.Collections.Generic.IList<AdditionalNodeNetworkConfig> AdditionalNodeNetworkConfigs { get; set; }

        /// <summary>
        /// We specify the additional pod networks for this node pool using this list. Each pod network corresponds to
        /// an additional alias IP range for the node
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalPodNetworkConfigs")]
        public virtual System.Collections.Generic.IList<AdditionalPodNetworkConfig> AdditionalPodNetworkConfigs { get; set; }

        /// <summary>
        /// Input only. Whether to create a new range for pod IPs in this node pool. Defaults are provided for
        /// `pod_range` and `pod_ipv4_cidr_block` if they are not specified. If neither `create_pod_range` or
        /// `pod_range` are specified, the cluster-level default (`ip_allocation_policy.cluster_ipv4_cidr_block`) is
        /// used. Only applicable if `ip_allocation_policy.use_ip_aliases` is true. This field cannot be changed after
        /// the node pool has been created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createPodRange")]
        public virtual System.Nullable<bool> CreatePodRange { get; set; }

        /// <summary>The datapath provider for this node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("datapathProvider")]
        public virtual string DatapathProvider { get; set; }

        /// <summary>
        /// Whether nodes have internal IP addresses only. If enable_private_nodes is not specified, then the value is
        /// derived from Cluster.NetworkConfig.default_enable_private_nodes
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enablePrivateNodes")]
        public virtual System.Nullable<bool> EnablePrivateNodes { get; set; }

        /// <summary>Optional. Immutable. The VPC network for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Network bandwidth tier configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkPerformanceConfig")]
        public virtual NetworkPerformanceConfig NetworkPerformanceConfig { get; set; }

        /// <summary>
        /// Output only. The network tier configuration for the node pool inherits from the cluster-level configuration
        /// and remains immutable throughout the node pool's lifecycle, including during upgrades.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkTierConfig")]
        public virtual NetworkTierConfig NetworkTierConfig { get; set; }

        /// <summary>
        /// [PRIVATE FIELD] Pod CIDR size overprovisioning config for the node pool. Pod CIDR size per node depends on
        /// max_pods_per_node. By default, the value of max_pods_per_node is rounded off to next power of 2 and we then
        /// double that to get the size of pod CIDR block per node. Example: max_pods_per_node of 30 would result in 64
        /// IPs (/26). This config can disable the doubling of IPs (we still round off to next power of 2) Example:
        /// max_pods_per_node of 30 will result in 32 IPs (/27) when overprovisioning is disabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podCidrOverprovisionConfig")]
        public virtual PodCIDROverprovisionConfig PodCidrOverprovisionConfig { get; set; }

        /// <summary>
        /// The IP address range for pod IPs in this node pool. Only applicable if `create_pod_range` is true. Set to
        /// blank to have a range chosen with the default size. Set to /netmask (e.g. `/14`) to have a range chosen with
        /// a specific netmask. Set to a [CIDR](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) notation
        /// (e.g. `10.96.0.0/14`) to pick a specific range to use. Only applicable if
        /// `ip_allocation_policy.use_ip_aliases` is true. This field cannot be changed after the node pool has been
        /// created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podIpv4CidrBlock")]
        public virtual string PodIpv4CidrBlock { get; set; }

        /// <summary>
        /// Output only. The utilization of the IPv4 range for the pod. The ratio is Usage/[Total number of IPs in the
        /// secondary range], Usage=numNodes*numZones*podIPsPerNode.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podIpv4RangeUtilization")]
        public virtual System.Nullable<double> PodIpv4RangeUtilization { get; set; }

        /// <summary>
        /// The ID of the secondary range for pod IPs. If `create_pod_range` is true, this ID is used for the new range.
        /// If `create_pod_range` is false, uses an existing secondary range with this ID. Only applicable if
        /// `ip_allocation_policy.use_ip_aliases` is true. This field cannot be changed after the node pool has been
        /// created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podRange")]
        public virtual string PodRange { get; set; }

        /// <summary>
        /// Optional. The subnetwork name/path for the node pool. Format:
        /// projects/{project}/regions/{region}/subnetworks/{subnetwork} If the cluster is associated with multiple
        /// subnetworks, the subnetwork can be either: - A user supplied subnetwork name during node pool creation
        /// (e.g., `my-subnet`). The name must be between 1 and 63 characters long, start with a letter, contain only
        /// letters, numbers, and hyphens, and end with a letter or a number. - A full subnetwork path during node pool
        /// creation, such as `projects/gke-project/regions/us-central1/subnetworks/my-subnet` - A subnetwork path
        /// picked based on the IP utilization during node pool creation and is immutable.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// NodePool contains the name and configuration for a cluster's node pool. Node pools are a set of nodes (i.e.
    /// VM's), with a common configuration and specification, under the control of the cluster master. They may have a
    /// set of Kubernetes labels applied to them, which may be used to reference them during pod scheduling. They may
    /// also be resized up or down, to accommodate the workload.
    /// </summary>
    public class NodePool : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Specifies the autopilot configuration for this node pool. This field is exclusively reserved for Cluster
        /// Autoscaler.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autopilotConfig")]
        public virtual AutopilotConfig AutopilotConfig { get; set; }

        /// <summary>
        /// Autoscaler configuration for this NodePool. Autoscaler is enabled only if a valid configuration is present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoscaling")]
        public virtual NodePoolAutoscaling Autoscaling { get; set; }

        /// <summary>Enable best effort provisioning for nodes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bestEffortProvisioning")]
        public virtual BestEffortProvisioning BestEffortProvisioning { get; set; }

        /// <summary>Which conditions caused the current node pool state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("conditions")]
        public virtual System.Collections.Generic.IList<StatusCondition> Conditions { get; set; }

        /// <summary>The node configuration of the pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("config")]
        public virtual NodeConfig Config { get; set; }

        /// <summary>
        /// This checksum is computed by the server based on the value of node pool fields, and may be sent on update
        /// requests to ensure the client has an up-to-date value before proceeding.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// The initial node count for the pool. You must ensure that your Compute Engine [resource
        /// quota](https://cloud.google.com/compute/quotas) is sufficient for this number of instances. You must also
        /// have available firewall and routes quota.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialNodeCount")]
        public virtual System.Nullable<int> InitialNodeCount { get; set; }

        /// <summary>
        /// Output only. The resource URLs of the [managed instance
        /// groups](https://cloud.google.com/compute/docs/instance-groups/creating-groups-of-managed-instances)
        /// associated with this node pool. During the node pool blue-green upgrade operation, the URLs contain both
        /// blue and green resources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceGroupUrls")]
        public virtual System.Collections.Generic.IList<string> InstanceGroupUrls { get; set; }

        /// <summary>Output only. Contains expiry information about the kubelet certificate.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kubeletCertInfo")]
        public virtual KubeletCertInfo KubeletCertInfo { get; set; }

        /// <summary>
        /// The list of Google Compute Engine [zones](https://cloud.google.com/compute/docs/zones#available) in which
        /// the NodePool's nodes should be located. If this value is unspecified during node pool creation, the
        /// [Cluster.Locations](https://cloud.google.com/kubernetes-engine/docs/reference/rest/v1/projects.locations.clusters#Cluster.FIELDS.locations)
        /// value will be used, instead. Warning: changing node pool locations will result in nodes being added and/or
        /// removed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<string> Locations { get; set; }

        /// <summary>Optional. Specifies the maintenance policy for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenancePolicy")]
        public virtual NodePoolMaintenancePolicy MaintenancePolicy { get; set; }

        /// <summary>NodeManagement configuration for this NodePool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("management")]
        public virtual NodeManagement Management { get; set; }

        /// <summary>
        /// The constraint on the maximum number of pods that can be run simultaneously on a node in the node pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxPodsConstraint")]
        public virtual MaxPodsConstraint MaxPodsConstraint { get; set; }

        /// <summary>The name of the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Networking configuration for this NodePool. If specified, it overrides the cluster-level defaults.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkConfig")]
        public virtual NodeNetworkConfig NetworkConfig { get; set; }

        /// <summary>Specifies the node drain configuration for this node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeDrainConfig")]
        public virtual NodeDrainConfig NodeDrainConfig { get; set; }

        /// <summary>Specifies the node placement policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("placementPolicy")]
        public virtual PlacementPolicy PlacementPolicy { get; set; }

        /// <summary>Output only. The pod CIDR block size per node in this node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("podIpv4CidrSize")]
        public virtual System.Nullable<int> PodIpv4CidrSize { get; set; }

        /// <summary>Specifies the configuration of queued provisioning.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queuedProvisioning")]
        public virtual QueuedProvisioning QueuedProvisioning { get; set; }

        /// <summary>Output only. Server-defined URL for the resource.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selfLink")]
        public virtual string SelfLink { get; set; }

        /// <summary>Output only. The status of the nodes in this pool instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>
        /// Output only. Deprecated. Use conditions instead. Additional information about the current status of this
        /// node pool instance, if available.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statusMessage")]
        public virtual string StatusMessage { get; set; }

        /// <summary>Output only. Update info contains relevant information during a node pool update.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateInfo")]
        public virtual UpdateInfo UpdateInfo { get; set; }

        /// <summary>Upgrade settings control disruption and speed of the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeSettings")]
        public virtual UpgradeSettings UpgradeSettings { get; set; }

        /// <summary>
        /// The version of Kubernetes running on this NodePool's nodes. If unspecified, it defaults as described
        /// [here](https://cloud.google.com/kubernetes-engine/versioning#specifying_node_version).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }
    }

    /// <summary>
    /// node pool configs that apply to all auto-provisioned node pools in autopilot clusters and node auto-provisioning
    /// enabled clusters
    /// </summary>
    public class NodePoolAutoConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Configuration options for Linux nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("linuxNodeConfig")]
        public virtual LinuxNodeConfig LinuxNodeConfig { get; set; }

        /// <summary>
        /// The list of instance tags applied to all nodes. Tags are used to identify valid sources or targets for
        /// network firewalls and are specified by the client during cluster creation. Each tag within the list must
        /// comply with RFC1035.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkTags")]
        public virtual NetworkTags NetworkTags { get; set; }

        /// <summary>
        /// NodeKubeletConfig controls the defaults for autoprovisioned node-pools. Currently only
        /// `insecure_kubelet_readonly_port_enabled` can be set here.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeKubeletConfig")]
        public virtual NodeKubeletConfig NodeKubeletConfig { get; set; }

        /// <summary>
        /// Resource manager tag keys and values to be attached to the nodes for managing Compute Engine firewalls using
        /// Network Firewall Policies.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceManagerTags")]
        public virtual ResourceManagerTags ResourceManagerTags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// NodePoolAutoscaling contains information required by cluster autoscaler to adjust the size of the node pool to
    /// the current cluster usage.
    /// </summary>
    public class NodePoolAutoscaling : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Can this node pool be deleted automatically.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoprovisioned")]
        public virtual System.Nullable<bool> Autoprovisioned { get; set; }

        /// <summary>Is autoscaling enabled for this node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Location policy used when scaling up a node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locationPolicy")]
        public virtual string LocationPolicy { get; set; }

        /// <summary>
        /// Maximum number of nodes for one location in the node pool. Must be &amp;gt;= min_node_count. There has to be
        /// enough quota to scale up the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxNodeCount")]
        public virtual System.Nullable<int> MaxNodeCount { get; set; }

        /// <summary>
        /// Minimum number of nodes for one location in the node pool. Must be greater than or equal to 0 and less than
        /// or equal to max_node_count.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minNodeCount")]
        public virtual System.Nullable<int> MinNodeCount { get; set; }

        /// <summary>
        /// Maximum number of nodes in the node pool. Must be greater than or equal to total_min_node_count. There has
        /// to be enough quota to scale up the cluster. The total_*_node_count fields are mutually exclusive with the
        /// *_node_count fields.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalMaxNodeCount")]
        public virtual System.Nullable<int> TotalMaxNodeCount { get; set; }

        /// <summary>
        /// Minimum number of nodes in the node pool. Must be greater than or equal to 0 and less than or equal to
        /// total_max_node_count. The total_*_node_count fields are mutually exclusive with the *_node_count fields.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalMinNodeCount")]
        public virtual System.Nullable<int> TotalMinNodeCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Subset of Nodepool message that has defaults.</summary>
    public class NodePoolDefaults : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Subset of NodeConfig message that has defaults.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeConfigDefaults")]
        public virtual NodeConfigDefaults NodeConfigDefaults { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NodePoolLoggingConfig specifies logging configuration for node pools.</summary>
    public class NodePoolLoggingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Logging variant configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("variantConfig")]
        public virtual LoggingVariantConfig VariantConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Defines the maintenance policy for the node pool.</summary>
    public class NodePoolMaintenancePolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The exclusion until end of support for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exclusionUntilEndOfSupport")]
        public virtual ExclusionUntilEndOfSupport ExclusionUntilEndOfSupport { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// NodePoolUpgradeConcurrencyConfig is the configuration for the node pool auto upgrade concurrency.
    /// </summary>
    public class NodePoolUpgradeConcurrencyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>If set, no more than max_count node pools can be upgraded concurrently.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxCount")]
        public virtual System.Nullable<long> MaxCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NodePoolUpgradeInfo contains the upgrade information of a node pool.</summary>
    public class NodePoolUpgradeInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The auto upgrade status.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoUpgradeStatus")]
        public virtual System.Collections.Generic.IList<string> AutoUpgradeStatus { get; set; }

        /// <summary>Output only. Upgrade info for the node pool specific to the usage of custom images.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customImageInfo")]
        public virtual CustomImageInfo CustomImageInfo { get; set; }

        /// <summary>The node pool's current minor version's end of extended support timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endOfExtendedSupportTimestamp")]
        public virtual string EndOfExtendedSupportTimestamp { get; set; }

        /// <summary>The node pool's current minor version's end of standard support timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endOfStandardSupportTimestamp")]
        public virtual string EndOfStandardSupportTimestamp { get; set; }

        /// <summary>minor_target_version indicates the target version for minor upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minorTargetVersion")]
        public virtual string MinorTargetVersion { get; set; }

        /// <summary>patch_target_version indicates the target version for patch upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("patchTargetVersion")]
        public virtual string PatchTargetVersion { get; set; }

        /// <summary>The auto upgrade paused reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pausedReason")]
        public virtual System.Collections.Generic.IList<string> PausedReason { get; set; }

        /// <summary>The list of past auto upgrades.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeDetails")]
        public virtual System.Collections.Generic.IList<UpgradeDetails> UpgradeDetails { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the GKE Node Readiness Controller.</summary>
    public class NodeReadinessConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether the GKE Node Readiness Controller is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Kubernetes taint is composed of three fields: key, value, and effect. Effect can only be one of three types:
    /// NoSchedule, PreferNoSchedule or NoExecute. See
    /// [here](https://kubernetes.io/docs/concepts/configuration/taint-and-toleration) for more information, including
    /// usage and the valid values.
    /// </summary>
    public class NodeTaint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Effect for taint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effect")]
        public virtual string Effect { get; set; }

        /// <summary>Key for taint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("key")]
        public virtual string Key { get; set; }

        /// <summary>Value for taint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Collection of Kubernetes [node taints](https://kubernetes.io/docs/concepts/configuration/taint-and-toleration).
    /// </summary>
    public class NodeTaints : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of node taints.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("taints")]
        public virtual System.Collections.Generic.IList<NodeTaint> Taints { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration settings for VFIO (Virtual Function I/O) on a node. VFIO allows safe, unprivileged, userspace
    /// drivers to access I/O devices.
    /// </summary>
    public class NodeVfioConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Specifies the maximum number of DMA entries (pages) that can be mapped by the VFIO IOMMU type 1
        /// driver for a container. This limit affects the total amount of host memory that can be pinned for direct
        /// device access, which is often critical for high-performance devices like TPUs and GPUs. This setting
        /// corresponds to the kernel parameter at: `/sys/module/vfio_iommu_type1/parameters/dma_entry_limit`. The
        /// default value in the kernel is `65535`. Higher values may be needed for workloads mapping large memory
        /// regions. Supported values are integers between `65535` and `4194304`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dmaEntryLimit")]
        public virtual System.Nullable<int> DmaEntryLimit { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>NotificationConfig is the configuration of notifications.</summary>
    public class NotificationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Notification config for Pub/Sub.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pubsub")]
        public virtual PubSub Pubsub { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// This operation resource represents operations that may have happened or are happening on the cluster. All fields
    /// are output only.
    /// </summary>
    public class Operation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Which conditions caused the current cluster state. Deprecated. Use field error instead.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterConditions")]
        public virtual System.Collections.Generic.IList<StatusCondition> ClusterConditions { get; set; }

        /// <summary>Output only. Detailed operation progress, if available.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detail")]
        public virtual string Detail { get; set; }

        /// <summary>
        /// Output only. The time the operation completed, in [RFC3339](https://www.ietf.org/rfc/rfc3339.txt) text
        /// format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endTime")]
        public virtual string EndTime { get; set; }

        /// <summary>The error result of the operation in case of failure.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual Status Error { get; set; }

        /// <summary>
        /// Output only. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/regions-zones/regions-zones#available) or
        /// [region](https://cloud.google.com/compute/docs/regions-zones/regions-zones#available) in which the cluster
        /// resides.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>Output only. The server-assigned ID for the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Which conditions caused the current node pool state. Deprecated. Use field error instead.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodepoolConditions")]
        public virtual System.Collections.Generic.IList<StatusCondition> NodepoolConditions { get; set; }

        /// <summary>Output only. The operation type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operationType")]
        public virtual string OperationType { get; set; }

        /// <summary>Output only. Progress information for an operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("progress")]
        public virtual OperationProgress Progress { get; set; }

        /// <summary>
        /// Output only. Server-defined URI for the operation. Example:
        /// `https://container.googleapis.com/v1alpha1/projects/123/locations/us-central1/operations/operation-123`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selfLink")]
        public virtual string SelfLink { get; set; }

        /// <summary>
        /// Output only. The time the operation started, in [RFC3339](https://www.ietf.org/rfc/rfc3339.txt) text format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startTime")]
        public virtual string StartTime { get; set; }

        /// <summary>Output only. The current status of the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>
        /// Output only. If an error has occurred, a textual description of the error. Deprecated. Use field error
        /// instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statusMessage")]
        public virtual string StatusMessage { get; set; }

        /// <summary>
        /// Output only. Server-defined URI for the target of the operation. The format of this is a URI to the resource
        /// being modified (such as a cluster, node pool, or node). For node pool repairs, there may be multiple nodes
        /// being repaired, but only one will be the target. Examples: - ##
        /// `https://container.googleapis.com/v1/projects/123/locations/us-central1/clusters/my-cluster` ##
        /// `https://container.googleapis.com/v1/projects/123/zones/us-central1-c/clusters/my-cluster/nodePools/my-np`
        /// `https://container.googleapis.com/v1/projects/123/zones/us-central1-c/clusters/my-cluster/nodePools/my-np/node/my-node`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetLink")]
        public virtual string TargetLink { get; set; }

        /// <summary>
        /// Output only. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the operation is taking place. This
        /// field is deprecated, use location instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// OperationError records errors seen from CloudKMS keys encountered during updates to DatabaseEncryption
    /// configuration.
    /// </summary>
    public class OperationError : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Description of the error seen during the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorMessage")]
        public virtual string ErrorMessage { get; set; }

        /// <summary>CloudKMS key resource that had the error.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyName")]
        public virtual string KeyName { get; set; }

        private string _timestampRaw;

        private object _timestamp;

        /// <summary>Time when the CloudKMS error was seen.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timestamp")]
        public virtual string TimestampRaw
        {
            get => _timestampRaw;
            set
            {
                _timestamp = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _timestampRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="TimestampRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use TimestampDateTimeOffset instead.")]
        public virtual object Timestamp
        {
            get => _timestamp;
            set
            {
                _timestampRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _timestamp = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="TimestampRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? TimestampDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(TimestampRaw);
            set => TimestampRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information about operation (or operation stage) progress.</summary>
    public class OperationProgress : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Progress metric bundle, for example: metrics: [{name: "nodes done", int_value: 15}, {name: "nodes total",
        /// int_value: 32}] or metrics: [{name: "progress", double_value: 0.56}, {name: "progress scale", double_value:
        /// 1.0}]
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metrics")]
        public virtual System.Collections.Generic.IList<Metric> Metrics { get; set; }

        /// <summary>
        /// A non-parameterized string describing an operation stage. Unset for single-stage operations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Substages of an operation or a stage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stages")]
        public virtual System.Collections.Generic.IList<OperationProgress> Stages { get; set; }

        /// <summary>Status of an operation stage. Unset for single-stage operations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Strategy that will trigger maintenance on behalf of the customer.</summary>
    public class OpportunisticMaintenanceStrategy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The window of time that opportunistic maintenance can run. Example: A setting of 14 days implies that
        /// opportunistic maintenance can only be ran in the 2 weeks leading up to the scheduled maintenance date.
        /// Setting 28 days allows opportunistic maintenance to run at any time in the scheduled maintenance window (all
        /// `PERIODIC` maintenance is set 28 days in advance).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceAvailabilityWindow")]
        public virtual object MaintenanceAvailabilityWindow { get; set; }

        /// <summary>
        /// The minimum nodes required to be available in a pool. Blocks maintenance if it would cause the number of
        /// running nodes to dip below this value.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minNodesPerPool")]
        public virtual System.Nullable<long> MinNodesPerPool { get; set; }

        /// <summary>
        /// The amount of time that a node can remain idle (no customer owned workloads running), before triggering
        /// maintenance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeIdleTimeWindow")]
        public virtual object NodeIdleTimeWindow { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Deprecated: The Parallelstore CSI driver is no longer supported. Configuration for the Cloud Storage
    /// Parallelstore CSI driver.
    /// </summary>
    public class ParallelstoreCsiDriverConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Cloud Storage Parallelstore CSI driver is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// ParentProductConfig is the configuration of the parent product of the cluster. This field is used by Google
    /// internal products that are built on top of a GKE cluster and take the ownership of the cluster.
    /// </summary>
    public class ParentProductConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Labels contain the configuration of the parent product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Name of the parent product associated with the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productName")]
        public virtual string ProductName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The namespace/name of the pod whose eviction is blocked by PDB.</summary>
    public class PdbBlockedPod : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The name of the pod.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The namespace of the pod.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("namespace")]
        public virtual string Namespace__ { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PlacementPolicy defines the placement policy used by the node pool.</summary>
    public class PlacementPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// If set, refers to the name of a custom resource policy supplied by the user. The resource policy must be in
        /// the same project and region as the node pool. If not found, InvalidArgument error is returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyName")]
        public virtual string PolicyName { get; set; }

        /// <summary>
        /// TPU placement topology for pod slice node pool.
        /// https://cloud.google.com/tpu/docs/types-topologies#tpu_topologies
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tpuTopology")]
        public virtual string TpuTopology { get; set; }

        /// <summary>The type of placement.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PodAutoscaling is used for configuration of parameters for workload autoscaling.</summary>
    public class PodAutoscaling : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Selected Horizontal Pod Autoscaling profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hpaProfile")]
        public virtual string HpaProfile { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>[PRIVATE FIELD] Config for pod CIDR size overprovisioning.</summary>
    public class PodCIDROverprovisionConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether Pod CIDR overprovisioning is disabled. Note: Pod CIDR overprovisioning is enabled by default.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disable")]
        public virtual System.Nullable<bool> Disable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the PodSecurityPolicy feature.</summary>
    public class PodSecurityPolicyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Enable the PodSecurityPolicy controller for this cluster. If enabled, pods must be valid under a
        /// PodSecurityPolicy to be created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PodSnapshotConfig is the configuration for GKE Pod Snapshots feature.</summary>
    public class PodSnapshotConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether or not the Pod Snapshots feature is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Binauthz policy that applies to this cluster.</summary>
    public class PolicyBinding : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The relative resource name of the binauthz platform policy to evaluate. GKE platform policies have the
        /// following format: `projects/{project_number}/platforms/gke/policies/{policy_id}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration options for private clusters.</summary>
    public class PrivateClusterConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether the master's internal IP address is used as the cluster endpoint. Use
        /// ControlPlaneEndpointsConfig.IPEndpointsConfig.enable_public_endpoint instead. Note that the value of
        /// enable_public_endpoint is reversed: if enable_private_endpoint is false, then enable_public_endpoint will be
        /// true.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enablePrivateEndpoint")]
        public virtual System.Nullable<bool> EnablePrivateEndpoint { get; set; }

        /// <summary>
        /// Whether nodes have internal IP addresses only. If enabled, all nodes are given only RFC 1918 private
        /// addresses and communicate with the master via private networking. Deprecated: Use
        /// NetworkConfig.default_enable_private_nodes instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enablePrivateNodes")]
        public virtual System.Nullable<bool> EnablePrivateNodes { get; set; }

        /// <summary>
        /// Controls master global access settings. Deprecated: Use
        /// ControlPlaneEndpointsConfig.IPEndpointsConfig.enable_global_access instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("masterGlobalAccessConfig")]
        public virtual PrivateClusterMasterGlobalAccessConfig MasterGlobalAccessConfig { get; set; }

        /// <summary>
        /// The IP range in CIDR notation to use for the hosted master network. This range will be used for assigning
        /// internal IP addresses to the master or set of masters, as well as the ILB VIP. This range must not overlap
        /// with any other ranges in use within the cluster's network.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("masterIpv4CidrBlock")]
        public virtual string MasterIpv4CidrBlock { get; set; }

        /// <summary>Output only. The peering name in the customer VPC used by this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("peeringName")]
        public virtual string PeeringName { get; set; }

        /// <summary>
        /// Output only. The internal IP address of this cluster's master endpoint. Deprecated: Use
        /// ControlPlaneEndpointsConfig.IPEndpointsConfig.private_endpoint instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateEndpoint")]
        public virtual string PrivateEndpoint { get; set; }

        /// <summary>
        /// Subnet to provision the master's private endpoint during cluster creation. Specified in
        /// projects/*/regions/*/subnetworks/* format. Deprecated: Use
        /// ControlPlaneEndpointsConfig.IPEndpointsConfig.private_endpoint_subnetwork instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateEndpointSubnetwork")]
        public virtual string PrivateEndpointSubnetwork { get; set; }

        /// <summary>
        /// Output only. The external IP address of this cluster's master endpoint. Deprecated: Use
        /// ControlPlaneEndpointsConfig.IPEndpointsConfig.public_endpoint instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicEndpoint")]
        public virtual string PublicEndpoint { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for controlling master global access settings.</summary>
    public class PrivateClusterMasterGlobalAccessConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whenever master is accessible globally or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PrivateRegistryAccessConfig contains access configuration for private container registries.</summary>
    public class PrivateRegistryAccessConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Private registry access configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificateAuthorityDomainConfig")]
        public virtual System.Collections.Generic.IList<CertificateAuthorityDomainConfig> CertificateAuthorityDomainConfig { get; set; }

        /// <summary>Private registry access is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PrivilegedAdmissionConfig stores the list of authorized allowlist paths for the cluster.</summary>
    public class PrivilegedAdmissionConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The customer allowlist Cloud Storage paths for the cluster. These paths are used with the
        /// `--autopilot-privileged-admission` flag to authorize privileged workloads in Autopilot clusters. Paths can
        /// be GKE-owned, in the format `gke:////`, or customer-owned, in the format `gs:///`. Wildcards (`*`) are
        /// supported to authorize all allowlists under specific paths or directories. Example: `gs://my-bucket/*` will
        /// authorize all allowlists under the `my-bucket` bucket.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allowlistPaths")]
        public virtual System.Collections.Generic.IList<string> AllowlistPaths { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ProtectConfig defines the flags needed to enable/disable features for the Protect API.</summary>
    public class ProtectConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>WorkloadConfig defines which actions are enabled for a cluster's workload configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadConfig")]
        public virtual WorkloadConfig WorkloadConfig { get; set; }

        /// <summary>
        /// Deprecated: Vulnerability scanning is no longer supported. For more details, see
        /// https://cloud.google.com/kubernetes-engine/docs/deprecations/posture-management-deprecation. Sets which mode
        /// to use for Protect workload vulnerability scanning feature.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadVulnerabilityMode")]
        public virtual string WorkloadVulnerabilityMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Pub/Sub specific notification config.</summary>
    public class PubSub : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enable notifications for Pub/Sub.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Allows filtering to one or more specific event types. If no filter is specified, or if a filter is specified
        /// with no event types, all event types will be sent
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("filter")]
        public virtual Filter Filter { get; set; }

        /// <summary>
        /// The desired Pub/Sub topic to which notifications will be sent by GKE. Format is
        /// `projects/{project}/topics/{topic}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("topic")]
        public virtual string Topic { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>QueuedProvisioning defines the queued provisioning used by the node pool.</summary>
    public class QueuedProvisioning : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Denotes that this node pool is QRM specific, meaning nodes can be only obtained through queuing via the
        /// Cluster Autoscaler ProvisioningRequest API.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// RBACBindingConfig allows user to restrict ClusterRoleBindings an RoleBindings that can be created.
    /// </summary>
    public class RBACBindingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Setting this to true will allow any ClusterRoleBinding and RoleBinding with subjects system:authenticated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableInsecureBindingSystemAuthenticated")]
        public virtual System.Nullable<bool> EnableInsecureBindingSystemAuthenticated { get; set; }

        /// <summary>
        /// Setting this to true will allow any ClusterRoleBinding and RoleBinding with subjets system:anonymous or
        /// system:unauthenticated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableInsecureBindingSystemUnauthenticated")]
        public virtual System.Nullable<bool> EnableInsecureBindingSystemUnauthenticated { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RangeInfo contains the range name and the range utilization by this cluster.</summary>
    public class RangeInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Name of a range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rangeName")]
        public virtual string RangeName { get; set; }

        /// <summary>Output only. The utilization of the range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("utilization")]
        public virtual System.Nullable<double> Utilization { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RayClusterLoggingConfig specifies logging configuration for Ray clusters.</summary>
    public class RayClusterLoggingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enable log collection for Ray clusters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RayClusterMonitoringConfig specifies monitoring configuration for Ray clusters.</summary>
    public class RayClusterMonitoringConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enable metrics collection for Ray clusters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration options for the Ray Operator add-on.</summary>
    public class RayOperatorConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Ray addon is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Optional. Logging configuration for Ray clusters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rayClusterLoggingConfig")]
        public virtual RayClusterLoggingConfig RayClusterLoggingConfig { get; set; }

        /// <summary>Optional. Monitoring configuration for Ray clusters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rayClusterMonitoringConfig")]
        public virtual RayClusterMonitoringConfig RayClusterMonitoringConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents an arbitrary window of time that recurs. Alternative to RecurringTimeWindow, with renamed fields.
    /// </summary>
    public class RecurringMaintenanceWindow : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Windows will not be scheduled before that day. Depending on the recurrence, this may be the date
        /// the first window appears. Days are measured in the UTC timezone. This setting must be used when
        /// INTERVAL&amp;gt;1 or FREQ=WEEKLY/MONTHLY and no BYDAY specified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("delayUntil")]
        public virtual Date DelayUntil { get; set; }

        /// <summary>
        /// Required. An RRULE (https://tools.ietf.org/html/rfc5545#section-3.8.5.3) for how this window reccurs. For
        /// example, to have something repeat every weekday, you'd use: `FREQ=WEEKLY;BYDAY=MO,TU,WE,TH,FR` To repeat
        /// some window daily (equivalent to the DailyMaintenanceWindow): `FREQ=DAILY` For the first weekend of every
        /// month: `FREQ=MONTHLY;BYSETPOS=1;BYDAY=SA,SU` The FREQ values of HOURLY, MINUTELY, and SECONDLY are not
        /// supported.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recurrence")]
        public virtual string Recurrence { get; set; }

        /// <summary>Required. Duration of the window.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowDuration")]
        public virtual object WindowDuration { get; set; }

        /// <summary>Required. Start time of the window on days that it is scheduled, assuming UTC timezone.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowStartTime")]
        public virtual TimeOfDay WindowStartTime { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an arbitrary window of time that recurs.</summary>
    public class RecurringTimeWindow : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// An RRULE (https://tools.ietf.org/html/rfc5545#section-3.8.5.3) for how this window reccurs. They go on for
        /// the span of time between the start and end time. For example, to have something repeat every weekday, you'd
        /// use: `FREQ=WEEKLY;BYDAY=MO,TU,WE,TH,FR` To repeat some window daily (equivalent to the
        /// DailyMaintenanceWindow): `FREQ=DAILY` For the first weekend of every month:
        /// `FREQ=MONTHLY;BYSETPOS=1;BYDAY=SA,SU` This specifies how frequently the window starts. Eg, if you wanted to
        /// have a 9-5 UTC-4 window every weekday, you'd use something like:
        /// ```
        /// start time = 2019-01-01T09:00:00-0400
        /// end time = 2019-01-01T17:00:00-0400 recurrence = FREQ=WEEKLY;BYDAY=MO,TU,WE,TH,FR
        /// ```
        /// Windows can span
        /// multiple days. Eg, to make the window encompass every weekend from midnight Saturday till the last minute of
        /// Sunday UTC:
        /// ```
        /// start time = 2019-01-05T00:00:00Z end time = 2019-01-07T23:59:00Z recurrence =
        /// FREQ=WEEKLY;BYDAY=SA
        /// ```
        /// Note the start and end time's specific dates are largely arbitrary except to
        /// specify duration of the window and when it first starts. The FREQ values of HOURLY, MINUTELY, and SECONDLY
        /// are not supported.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recurrence")]
        public virtual string Recurrence { get; set; }

        /// <summary>The window of the first recurrence.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("window")]
        public virtual TimeWindow Window { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RegistryHeader configures headers for the registry.</summary>
    public class RegistryHeader : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Key configures the header key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("key")]
        public virtual string Key { get; set; }

        /// <summary>Value configures the header value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Collections.Generic.IList<string> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// RegistryHostConfig configures the top-level structure for a single containerd registry server's configuration,
    /// which represents one hosts.toml file on the node. It will override the same fqdns in
    /// PrivateRegistryAccessConfig.
    /// </summary>
    public class RegistryHostConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// HostConfig configures a list of host-specific configurations for the server. Each server can have at most 10
        /// host configurations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hosts")]
        public virtual System.Collections.Generic.IList<HostConfig> Hosts { get; set; }

        /// <summary>
        /// Defines the host name of the registry server, which will be used to create configuration file as
        /// /etc/containerd/hosts.d//hosts.toml. It supports fully qualified domain names (FQDN) and IP addresses:
        /// Specifying port is supported, while scheme and path are NOT supported. Wildcards are NOT supported.
        /// Examples: - `my.customdomain.com` - `10.0.1.2:5000`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("server")]
        public virtual string Server { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// ReleaseChannel indicates which release channel a cluster is subscribed to. Release channels are arranged in
    /// order of risk. When a cluster is subscribed to a release channel, Google maintains both the master version and
    /// the node version. Node auto-upgrade defaults to true and cannot be disabled.
    /// </summary>
    public class ReleaseChannel : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>channel specifies which release channel the cluster is subscribed to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channel")]
        public virtual string Channel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ReleaseChannelConfig exposes configuration for a release channel.</summary>
    public class ReleaseChannelConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Deprecated. This field has been deprecated and replaced with the valid_versions field.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availableVersions")]
        public virtual System.Collections.Generic.IList<AvailableVersion> AvailableVersions { get; set; }

        /// <summary>The release channel this configuration applies to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channel")]
        public virtual string Channel { get; set; }

        /// <summary>Output only. List of custom versions for the channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customVersions")]
        public virtual System.Collections.Generic.IList<string> CustomVersions { get; set; }

        /// <summary>The default version for newly created clusters on the channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultVersion")]
        public virtual string DefaultVersion { get; set; }

        /// <summary>Output only. List of preview versions for the channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("previewVersions")]
        public virtual System.Collections.Generic.IList<string> PreviewVersions { get; set; }

        /// <summary>The auto upgrade target version for clusters on the channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeTargetVersion")]
        public virtual string UpgradeTargetVersion { get; set; }

        /// <summary>List of valid versions for the channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validVersions")]
        public virtual System.Collections.Generic.IList<string> ValidVersions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// [ReservationAffinity](https://cloud.google.com/compute/docs/instances/reserving-zonal-resources) is the
    /// configuration of desired reservation which instances could take capacity from.
    /// </summary>
    public class ReservationAffinity : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Corresponds to the type of reservation consumption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("consumeReservationType")]
        public virtual string ConsumeReservationType { get; set; }

        /// <summary>
        /// Corresponds to the label key of a reservation resource. To target a SPECIFIC_RESERVATION by name, specify
        /// "compute.googleapis.com/reservation-name" as the key and specify the name of your reservation as its value.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("key")]
        public virtual string Key { get; set; }

        /// <summary>Corresponds to the label value(s) of reservation resource(s).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("values")]
        public virtual System.Collections.Generic.IList<string> Values { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ReservedResourcesConfig contains the configuration for the reserved resources on the node.</summary>
    public class ReservedResourcesConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The amount of CPU to reserve for system daemons. This is a user-specified value. If unspecified,
        /// GKE decides the default based on node version using different formula.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuReservedMillicore")]
        public virtual System.Nullable<long> CpuReservedMillicore { get; set; }

        /// <summary>
        /// Output only. The effective amount of CPU reserved for system daemons. If `cpu_reserved_millicore` is
        /// specified, user-specified value is used. Otherwise the GKE default is applied.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveCpuReservedMillicore")]
        public virtual System.Nullable<long> EffectiveCpuReservedMillicore { get; set; }

        /// <summary>
        /// Output only. The effective amount of memory reserved for system daemons. If `memory_reserved_mib` is
        /// specified, the user-specified value is used. Otherwise the GKE default is applied.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveMemoryReservedMib")]
        public virtual System.Nullable<long> EffectiveMemoryReservedMib { get; set; }

        /// <summary>
        /// Optional. The amount of memory to reserve for system daemons (in MiB). This is a user-specified value. If
        /// unspecified, GKE decides the default based on node version using different formula.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryReservedMib")]
        public virtual System.Nullable<long> MemoryReservedMib { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Additional entries to be added to resolved.conf.</summary>
    public class ResolvedConfEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The key of resolved.conf</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("key")]
        public virtual string Key { get; set; }

        /// <summary>Optional. The value of resolved.conf</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Collections.Generic.IList<string> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Collection of [Resource Manager
    /// labels](https://cloud.google.com/resource-manager/docs/creating-managing-labels).
    /// </summary>
    public class ResourceLabels : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Map of node label keys and node label values.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Contains information about amount of some resource in the cluster. For memory, value should be in GB.
    /// </summary>
    public class ResourceLimit : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Maximum amount of the resource in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maximum")]
        public virtual System.Nullable<long> Maximum { get; set; }

        /// <summary>Minimum amount of the resource in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minimum")]
        public virtual System.Nullable<long> Minimum { get; set; }

        /// <summary>Resource name "cpu", "memory" or gpu-specific string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A map of resource manager tag keys and values to be attached to the nodes for managing Compute Engine firewalls
    /// using Network Firewall Policies. Tags must be according to specifications in
    /// https://cloud.google.com/vpc/docs/tags-firewalls-overview#specifications. A maximum of 5 tag key-value pairs can
    /// be specified. Existing tags will be replaced with new values.
    /// </summary>
    public class ResourceManagerTags : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Tags must be in one of the following formats ([KEY]=[VALUE]) 1.
        /// `tagKeys/{tag_key_id}=tagValues/{tag_value_id}` 2. `{org_id}/{tag_key_name}={tag_value_name}` 3.
        /// `{project_id}/{tag_key_name}={tag_value_name}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IDictionary<string, string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for exporting cluster resource usages.</summary>
    public class ResourceUsageExportConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Configuration to use BigQuery as usage export destination.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryDestination")]
        public virtual BigQueryDestination BigqueryDestination { get; set; }

        /// <summary>Configuration to enable resource consumption metering.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("consumptionMeteringConfig")]
        public virtual ConsumptionMeteringConfig ConsumptionMeteringConfig { get; set; }

        /// <summary>
        /// Whether to enable network egress metering for this cluster. If enabled, a daemonset will be created in the
        /// cluster to meter network egress traffic.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableNetworkEgressMetering")]
        public virtual System.Nullable<bool> EnableNetworkEgressMetering { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// RollbackNodePoolUpgradeRequest rollbacks the previously Aborted or Failed NodePool upgrade. This will be an
    /// no-op if the last upgrade successfully completed.
    /// </summary>
    public class RollbackNodePoolUpgradeRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to rollback. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster, node pool id) of the node poll to rollback upgrade. Specified in the
        /// format `projects/*/locations/*/clusters/*/nodePools/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The name of the node pool to rollback. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolId")]
        public virtual string NodePoolId { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>Option for rollback to ignore the PodDisruptionBudget. Default value is false.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("respectPdb")]
        public virtual System.Nullable<bool> RespectPdb { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RollbackSafeUpgrade is the configuration for the rollback safe upgrade.</summary>
    public class RollbackSafeUpgrade : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A user-defined period for the cluster remains in the rollbackable state. ex: {seconds: 21600}.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("controlPlaneSoakDuration")]
        public virtual object ControlPlaneSoakDuration { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RollbackSafeUpgradeStatus contains the rollback-safe upgrade status of a cluster.</summary>
    public class RollbackSafeUpgradeStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _controlPlaneUpgradeRollbackEndTimeRaw;

        private object _controlPlaneUpgradeRollbackEndTime;

        /// <summary>The rollback-safe mode expiration time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("controlPlaneUpgradeRollbackEndTime")]
        public virtual string ControlPlaneUpgradeRollbackEndTimeRaw
        {
            get => _controlPlaneUpgradeRollbackEndTimeRaw;
            set
            {
                _controlPlaneUpgradeRollbackEndTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _controlPlaneUpgradeRollbackEndTimeRaw = value;
            }
        }

        /// <summary>
        /// <seealso cref="object"/> representation of <see cref="ControlPlaneUpgradeRollbackEndTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ControlPlaneUpgradeRollbackEndTimeDateTimeOffset instead.")]
        public virtual object ControlPlaneUpgradeRollbackEndTime
        {
            get => _controlPlaneUpgradeRollbackEndTime;
            set
            {
                _controlPlaneUpgradeRollbackEndTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _controlPlaneUpgradeRollbackEndTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of
        /// <see cref="ControlPlaneUpgradeRollbackEndTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ControlPlaneUpgradeRollbackEndTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ControlPlaneUpgradeRollbackEndTimeRaw);
            set => ControlPlaneUpgradeRollbackEndTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The mode of the rollback-safe upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>The GKE version that the cluster previously used before step-one upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("previousVersion")]
        public virtual string PreviousVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>RotationConfig is config for secret manager auto rotation.</summary>
    public class RotationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the rotation is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The interval between two consecutive rotations. Default rotation interval is 2 minutes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rotationInterval")]
        public virtual object RotationInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SandboxConfig contains configurations of the sandbox to use for the node.</summary>
    public class SandboxConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Type of the sandbox to use for the node (e.g. 'gvisor')</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sandboxType")]
        public virtual string SandboxType { get; set; }

        /// <summary>Type of the sandbox to use for the node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ScaleToZeroConfig contains configuration for cluster scale-to-zero.</summary>
    public class ScaleToZeroConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Delay before cluster is scaled down to 0 nodes by Cluster Autoscaler. Must be between `0` seconds
        /// and `3` hours, inclusive. Default value is `3` hours. On Standard clusters, `delay` can only be set when
        /// `enabled` is `true`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("delay")]
        public virtual object Delay { get; set; }

        /// <summary>
        /// Optional. Specifies whether Cluster Autoscaler should scale down the cluster to 0 nodes when there are no
        /// non-system workloads running. Defaults to `false` on Standard clusters. On Autopilot clusters, scale-to-zero
        /// is always enabled and `enabled` can't be set to `false`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for scheduled upgrades on the cluster.</summary>
    public class ScheduleUpgradeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether or not scheduled upgrades are enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// SecondaryBootDisk represents a persistent disk attached to a node with special configurations based on its mode.
    /// </summary>
    public class SecondaryBootDisk : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Fully-qualified resource ID for an existing disk image.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskImage")]
        public virtual string DiskImage { get; set; }

        /// <summary>Disk mode (container image cache, etc.)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// SecondaryBootDiskUpdateStrategy is a placeholder which will be extended in the future to define different
    /// options for updating secondary boot disks.
    /// </summary>
    public class SecondaryBootDiskUpdateStrategy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SecretManagerConfig is config for secret manager enablement.</summary>
    public class SecretManagerConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enable/Disable Secret Manager Config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Rotation config for secret manager.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rotationConfig")]
        public virtual RotationConfig RotationConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for sync Secret Manager secrets as k8s secrets.</summary>
    public class SecretSyncConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enable/Disable Secret Sync Config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Rotation config for secret manager.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rotationConfig")]
        public virtual SyncRotationConfig RotationConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// SecurityBulletinEvent is a notification sent to customers when a security bulletin has been posted that they are
    /// vulnerable to.
    /// </summary>
    public class SecurityBulletinEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The GKE minor versions affected by this vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("affectedSupportedMinors")]
        public virtual System.Collections.Generic.IList<string> AffectedSupportedMinors { get; set; }

        /// <summary>
        /// A brief description of the bulletin. See the bulletin pointed to by the bulletin_uri field for an expanded
        /// description.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("briefDescription")]
        public virtual string BriefDescription { get; set; }

        /// <summary>The ID of the bulletin corresponding to the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bulletinId")]
        public virtual string BulletinId { get; set; }

        /// <summary>The URI link to the bulletin on the website for more information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bulletinUri")]
        public virtual string BulletinUri { get; set; }

        /// <summary>The CVEs associated with this bulletin.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cveIds")]
        public virtual System.Collections.Generic.IList<string> CveIds { get; set; }

        /// <summary>
        /// If this field is specified, it means there are manual steps that the user must take to make their clusters
        /// safe.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manualStepsRequired")]
        public virtual System.Nullable<bool> ManualStepsRequired { get; set; }

        /// <summary>The GKE versions where this vulnerability is mitigated.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mitigatedVersions")]
        public virtual System.Collections.Generic.IList<string> MitigatedVersions { get; set; }

        /// <summary>The GKE versions where this vulnerability is patched.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("patchedVersions")]
        public virtual System.Collections.Generic.IList<string> PatchedVersions { get; set; }

        /// <summary>
        /// The resource type (node/control plane) that has the vulnerability. Multiple notifications (1 notification
        /// per resource type) will be sent for a vulnerability that affects &amp;gt; 1 resource type.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceTypeAffected")]
        public virtual string ResourceTypeAffected { get; set; }

        /// <summary>The severity of this bulletin as it relates to GKE.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>
        /// This represents a version selected from the patched_versions field that the cluster receiving this
        /// notification should most likely want to upgrade to based on its current version. Note that if this
        /// notification is being received by a given cluster, it means that this version is currently available as an
        /// upgrade target in that cluster's location.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("suggestedUpgradeTarget")]
        public virtual string SuggestedUpgradeTarget { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// SecurityPostureConfig defines the flags needed to enable/disable features for the Security Posture API.
    /// </summary>
    public class SecurityPostureConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Sets which mode to use for Security Posture features.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>
        /// Deprecated: Vulnerability scanning is no longer supported. For more details, see
        /// https://cloud.google.com/kubernetes-engine/docs/deprecations/posture-management-deprecation. Sets which mode
        /// to use for vulnerability scanning.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vulnerabilityMode")]
        public virtual string VulnerabilityMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Kubernetes Engine service configuration.</summary>
    public class ServerConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of release channel configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channels")]
        public virtual System.Collections.Generic.IList<ReleaseChannelConfig> Channels { get; set; }

        /// <summary>Version of Kubernetes the service deploys by default.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultClusterVersion")]
        public virtual string DefaultClusterVersion { get; set; }

        /// <summary>Default image type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultImageType")]
        public virtual string DefaultImageType { get; set; }

        /// <summary>List of valid image types.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validImageTypes")]
        public virtual System.Collections.Generic.IList<string> ValidImageTypes { get; set; }

        /// <summary>List of valid master versions, in descending order.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validMasterVersions")]
        public virtual System.Collections.Generic.IList<string> ValidMasterVersions { get; set; }

        /// <summary>List of valid node upgrade target versions, in descending order.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validNodeVersions")]
        public virtual System.Collections.Generic.IList<string> ValidNodeVersions { get; set; }

        /// <summary>Maps of Kubernetes version and supported Windows server versions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowsVersionMaps")]
        public virtual System.Collections.Generic.IDictionary<string, WindowsVersions> WindowsVersionMaps { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Config to block services with externalIPs field.</summary>
    public class ServiceExternalIPsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether Services with ExternalIPs field are allowed or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetAddonsRequest sets the addons associated with the cluster.</summary>
    public class SetAddonsConfigRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The desired configurations for the various addons available to run in the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("addonsConfig")]
        public virtual AddonsConfig AddonsConfig { get; set; }

        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster) of the cluster to set addons. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// SetLabelsRequest sets the Google Cloud Platform labels on a Google Container Engine cluster, which will in turn
    /// set them for Google Compute Engine resources used by that cluster
    /// </summary>
    public class SetLabelsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// Required. The fingerprint of the previous set of labels for this resource, used to detect conflicts. The
        /// fingerprint is initially generated by Kubernetes Engine and changes after every request to modify or update
        /// labels. You must always provide an up-to-date fingerprint hash when updating or changing labels. Make a
        /// `get()` request to the resource to get the latest fingerprint.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labelFingerprint")]
        public virtual string LabelFingerprint { get; set; }

        /// <summary>
        /// The name (project, location, cluster name) of the cluster to set labels. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>Required. The labels to set for that cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceLabels")]
        public virtual System.Collections.Generic.IDictionary<string, string> ResourceLabels { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetLegacyAbacRequest enables or disables the ABAC authorization mechanism for a cluster.</summary>
    public class SetLegacyAbacRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>Required. Whether ABAC authorization will be enabled in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// The name (project, location, cluster name) of the cluster to set legacy abac. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetLocationsRequest sets the locations of the cluster.</summary>
    public class SetLocationsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// Required. The desired list of Google Compute Engine
        /// [zones](https://cloud.google.com/compute/docs/zones#available) in which the cluster's nodes should be
        /// located. Changing the locations a cluster is in will result in nodes being either created or removed from
        /// the cluster, depending on whether locations are being added or removed. This list must always include the
        /// cluster's primary zone.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<string> Locations { get; set; }

        /// <summary>
        /// The name (project, location, cluster) of the cluster to set locations. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetLoggingServiceRequest sets the logging service of a cluster.</summary>
    public class SetLoggingServiceRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// Required. The logging service the cluster should use to write logs. Currently available options: *
        /// `logging.googleapis.com/kubernetes` - The Cloud Logging service with a Kubernetes-native resource model *
        /// `logging.googleapis.com` - The legacy Cloud Logging service (no longer available as of GKE 1.15). * `none` -
        /// no logs will be exported from the cluster. If left as an empty string,`logging.googleapis.com/kubernetes`
        /// will be used for GKE 1.14+ or `logging.googleapis.com` for earlier versions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loggingService")]
        public virtual string LoggingService { get; set; }

        /// <summary>
        /// The name (project, location, cluster) of the cluster to set logging. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetMaintenancePolicyRequest sets the maintenance policy for a cluster.</summary>
    public class SetMaintenancePolicyRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The name of the cluster to update.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// Required. The maintenance policy to be set for the cluster. An empty field clears the existing maintenance
        /// policy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenancePolicy")]
        public virtual MaintenancePolicy MaintenancePolicy { get; set; }

        /// <summary>
        /// The name (project, location, cluster name) of the cluster to set maintenance policy. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Required. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Required. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetMasterAuthRequest updates the admin password of a cluster.</summary>
    public class SetMasterAuthRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The exact form of action to be taken on the master auth.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("action")]
        public virtual string Action { get; set; }

        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster) of the cluster to set auth. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>Required. A description of the update.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("update")]
        public virtual MasterAuth Update { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetMonitoringServiceRequest sets the monitoring service of a cluster.</summary>
    public class SetMonitoringServiceRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// Required. The monitoring service the cluster should use to write metrics. Currently available options: *
        /// `monitoring.googleapis.com/kubernetes` - The Cloud Monitoring service with a Kubernetes-native resource
        /// model * `monitoring.googleapis.com` - The legacy Cloud Monitoring service (no longer available as of GKE
        /// 1.15). * `none` - No metrics will be exported from the cluster. If left as an empty
        /// string,`monitoring.googleapis.com/kubernetes` will be used for GKE 1.14+ or `monitoring.googleapis.com` for
        /// earlier versions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("monitoringService")]
        public virtual string MonitoringService { get; set; }

        /// <summary>
        /// The name (project, location, cluster) of the cluster to set monitoring. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetNetworkPolicyRequest enables/disables network policy for a cluster.</summary>
    public class SetNetworkPolicyRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster name) of the cluster to set networking policy. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Required. Configuration options for the NetworkPolicy feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkPolicy")]
        public virtual NetworkPolicy NetworkPolicy { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetNodePoolAutoscalingRequest sets the autoscaler settings of a node pool.</summary>
    public class SetNodePoolAutoscalingRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Autoscaling configuration for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoscaling")]
        public virtual NodePoolAutoscaling Autoscaling { get; set; }

        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster, node pool) of the node pool to set autoscaler settings. Specified in
        /// the format `projects/*/locations/*/clusters/*/nodePools/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The name of the node pool to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolId")]
        public virtual string NodePoolId { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetNodePoolManagementRequest sets the node management properties of a node pool.</summary>
    public class SetNodePoolManagementRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>Required. NodeManagement configuration for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("management")]
        public virtual NodeManagement Management { get; set; }

        /// <summary>
        /// The name (project, location, cluster, node pool id) of the node pool to set management properties. Specified
        /// in the format `projects/*/locations/*/clusters/*/nodePools/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The name of the node pool to update. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolId")]
        public virtual string NodePoolId { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetNodePoolSizeRequest sets the size of a node pool.</summary>
    public class SetNodePoolSizeRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to update. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster, node pool id) of the node pool to set size. Specified in the format
        /// `projects/*/locations/*/clusters/*/nodePools/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Required. The desired node count for the pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeCount")]
        public virtual System.Nullable<int> NodeCount { get; set; }

        /// <summary>
        /// Deprecated. The name of the node pool to update. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolId")]
        public virtual string NodePoolId { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A set of Shielded Instance options.</summary>
    public class ShieldedInstanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Defines whether the instance has integrity monitoring enabled. Enables monitoring and attestation of the
        /// boot integrity of the instance. The attestation is performed against the integrity policy baseline. This
        /// baseline is initially derived from the implicitly trusted boot image when the instance is created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableIntegrityMonitoring")]
        public virtual System.Nullable<bool> EnableIntegrityMonitoring { get; set; }

        /// <summary>
        /// Defines whether the instance has Secure Boot enabled. Secure Boot helps ensure that the system only runs
        /// authentic software by verifying the digital signature of all boot components, and halting the boot process
        /// if signature verification fails.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableSecureBoot")]
        public virtual System.Nullable<bool> EnableSecureBoot { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration of Shielded Nodes feature.</summary>
    public class ShieldedNodes : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether Shielded Nodes features are enabled on all nodes in this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Slice Controller.</summary>
    public class SliceControllerConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Indicates whether Slice Controller is enabled in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Slurm Operator.</summary>
    public class SlurmOperatorConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Slurm Operator is enabled in the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// SoleTenantConfig contains the NodeAffinities to specify what shared sole tenant node groups should back the node
    /// pool.
    /// </summary>
    public class SoleTenantConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The minimum number of virtual CPUs this instance will consume when running on a sole-tenant node.
        /// This field can only be set if the node pool is created in a shared sole-tenant node group.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minNodeCpus")]
        public virtual System.Nullable<int> MinNodeCpus { get; set; }

        /// <summary>NodeAffinities used to match to a shared sole tenant node group.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeAffinities")]
        public virtual System.Collections.Generic.IList<NodeAffinity> NodeAffinities { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Standard rollout policy is the default policy for blue-green.</summary>
    public class StandardRolloutPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of blue nodes to drain in a batch.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("batchNodeCount")]
        public virtual System.Nullable<int> BatchNodeCount { get; set; }

        /// <summary>
        /// Percentage of the blue pool nodes to drain in a batch. The range of this field should be (0.0, 1.0].
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("batchPercentage")]
        public virtual System.Nullable<float> BatchPercentage { get; set; }

        /// <summary>Soak time after each batch gets drained. Default to zero.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("batchSoakDuration")]
        public virtual object BatchSoakDuration { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// StartIPRotationRequest creates a new IP for the cluster and then performs a node upgrade on each node pool to
    /// point to the new IP.
    /// </summary>
    public class StartIPRotationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster. This field has been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster name) of the cluster to start IP rotation. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>Whether to rotate credentials during IP rotation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rotateCredentials")]
        public virtual System.Nullable<bool> RotateCredentials { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Stateful HA add-on.</summary>
    public class StatefulHAConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the Stateful HA add-on is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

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
    /// StatusCondition describes why a cluster or a node pool has a certain status (e.g., ERROR or DEGRADED).
    /// </summary>
    public class StatusCondition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Canonical code of the condition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("canonicalCode")]
        public virtual string CanonicalCode { get; set; }

        /// <summary>Machine-friendly representation of the condition Deprecated. Use canonical_code instead.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>Human-friendly representation of the condition</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for swap memory on a node pool.</summary>
    public class SwapConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Swap on the node's boot disk.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootDiskProfile")]
        public virtual BootDiskProfile BootDiskProfile { get; set; }

        /// <summary>Provisions a new, separate local NVMe SSD exclusively for swap.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dedicatedLocalSsdProfile")]
        public virtual DedicatedLocalSsdProfile DedicatedLocalSsdProfile { get; set; }

        /// <summary>Optional. Enables or disables swap for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Optional. If omitted, swap space is encrypted by default.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionConfig")]
        public virtual EncryptionConfig EncryptionConfig { get; set; }

        /// <summary>Swap on the local SSD shared with pod ephemeral storage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ephemeralLocalSsdProfile")]
        public virtual EphemeralLocalSsdProfile EphemeralLocalSsdProfile { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SyncRotationConfig is config for secret manager auto rotation.</summary>
    public class SyncRotationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the rotation is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The interval between two consecutive rotations. Default rotation interval is 2 minutes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rotationInterval")]
        public virtual object RotationInterval { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>TaintConfig contains the configuration for the taints of the node pool.</summary>
    public class TaintConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Controls architecture tainting behavior.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("architectureTaintBehavior")]
        public virtual string ArchitectureTaintBehavior { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a time of day. The date and time zone are either not significant or are specified elsewhere. An API
    /// may choose to allow leap seconds. Related types are google.type.Date and `google.protobuf.Timestamp`.
    /// </summary>
    public class TimeOfDay : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Hours of a day in 24 hour format. Must be greater than or equal to 0 and typically must be less than or
        /// equal to 23. An API may choose to allow the value "24:00:00" for scenarios like business closing time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hours")]
        public virtual System.Nullable<int> Hours { get; set; }

        /// <summary>Minutes of an hour. Must be greater than or equal to 0 and less than or equal to 59.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minutes")]
        public virtual System.Nullable<int> Minutes { get; set; }

        /// <summary>
        /// Fractions of seconds, in nanoseconds. Must be greater than or equal to 0 and less than or equal to
        /// 999,999,999.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nanos")]
        public virtual System.Nullable<int> Nanos { get; set; }

        /// <summary>
        /// Seconds of a minute. Must be greater than or equal to 0 and typically must be less than or equal to 59. An
        /// API may allow the value 60 if it allows leap-seconds.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("seconds")]
        public virtual System.Nullable<int> Seconds { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an arbitrary window of time.</summary>
    public class TimeWindow : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _endTimeRaw;

        private object _endTime;

        /// <summary>The time that the window ends. The end time should take place after the start time.</summary>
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

        /// <summary>MaintenanceExclusionOptions provides maintenance exclusion related options.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceExclusionOptions")]
        public virtual MaintenanceExclusionOptions MaintenanceExclusionOptions { get; set; }

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>The time that the window first starts.</summary>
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

    /// <summary>
    /// TopologyManager defines the configuration options for the [`kubelet` Topology Manager
    /// component](https://kubernetes.io/docs/tasks/administer-cluster/topology-manager/). For more information about
    /// the supported machine types and versions for the Topology Manager in GKE, see [Customizing node system
    /// configuration](https://docs.cloud.google.com/kubernetes-engine/docs/how-to/node-system-config#kubelet-resource-managers).
    /// </summary>
    public class TopologyManager : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Configures the strategy for resource alignment. Allowed values are: * none: the default policy, and does not
        /// perform any topology alignment. * restricted: the topology manager stores the preferred NUMA node affinity
        /// for the container, and will reject the pod if the affinity if not preferred. * best-effort: the topology
        /// manager stores the preferred NUMA node affinity for the container. If the affinity is not preferred, the
        /// topology manager will admit the pod to the node anyway. * single-numa-node: the topology manager determines
        /// if the single NUMA node affinity is possible. If it is, Topology Manager will store this and the Hint
        /// Providers can then use this information when making the resource allocation decision. If, however, this is
        /// not possible then the Topology Manager will reject the pod from the node. This will result in a pod in a
        /// Terminated state with a pod admission failure. The default policy value is 'none' if unspecified. Details
        /// about each strategy can be found
        /// [here](https://kubernetes.io/docs/tasks/administer-cluster/topology-manager/#topology-manager-policies).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policy")]
        public virtual string Policy { get; set; }

        /// <summary>
        /// The Topology Manager aligns resources in following scopes: * container * pod The default scope is
        /// 'container' if unspecified. See
        /// https://kubernetes.io/docs/tasks/administer-cluster/topology-manager/#topology-manager-scopes
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scope")]
        public virtual string Scope { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration for Cloud TPU. This message is deprecated due to the deprecation of 2VM TPU. The end of life date
    /// for 2VM TPU is 2025-04-25.
    /// </summary>
    public class TpuConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether Cloud TPU integration is enabled or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>IPv4 CIDR block reserved for Cloud TPU in the VPC.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipv4CidrBlock")]
        public virtual string Ipv4CidrBlock { get; set; }

        /// <summary>Whether to use service networking for Cloud TPU or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("useServiceNetworking")]
        public virtual System.Nullable<bool> UseServiceNetworking { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>UpdateClusterRequest updates the settings of a cluster.</summary>
    public class UpdateClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// The name (project, location, cluster) of the cluster to update. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>Required. A description of the update.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("update")]
        public virtual ClusterUpdate Update { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// UpdateInfo contains resource (instance groups, etc), status and other intermediate information relevant to a
    /// node pool upgrade.
    /// </summary>
    public class UpdateInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Information of a blue-green upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("blueGreenInfo")]
        public virtual BlueGreenInfo BlueGreenInfo { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>UpdateMasterRequest updates the master of the cluster.</summary>
    public class UpdateMasterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// Required. The Kubernetes version to change the master to. Users may specify either explicit versions offered
        /// by Kubernetes Engine or version aliases, which have the following behavior: - "latest": picks the highest
        /// valid Kubernetes version - "1.X": picks the highest valid patch+gke.N patch in the 1.X version - "1.X.Y":
        /// picks the highest valid gke.N patch in the 1.X.Y version - "1.X.Y-gke.N": picks an explicit Kubernetes
        /// version - "-": picks the default Kubernetes version
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("masterVersion")]
        public virtual string MasterVersion { get; set; }

        /// <summary>
        /// The name (project, location, cluster) of the cluster to update. Specified in the format
        /// `projects/*/locations/*/clusters/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SetNodePoolVersionRequest updates the version of a node pool.</summary>
    public class UpdateNodePoolRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A list of hardware accelerators to be attached to each node. See https://cloud.google.com/compute/docs/gpus
        /// for more information about support for GPUs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("accelerators")]
        public virtual System.Collections.Generic.IList<AcceleratorConfig> Accelerators { get; set; }

        /// <summary>
        /// The desired boot disk config for nodes in the node pool. Initiates an upgrade operation that migrates the
        /// nodes in the node pool to the specified boot disk config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootDisk")]
        public virtual BootDisk BootDisk { get; set; }

        /// <summary>
        /// Deprecated. The name of the cluster to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// Confidential nodes config. All the nodes in the node pool will be Confidential VM once enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("confidentialNodes")]
        public virtual ConfidentialNodes ConfidentialNodes { get; set; }

        /// <summary>
        /// Consolidation delay defines duration after which the Cluster Autoscaler can scale down underutilized nodes.
        /// If not set, nodes are scaled down by default behavior, i.e. according to the chosen autoscaling profile.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("consolidationDelay")]
        public virtual object ConsolidationDelay { get; set; }

        /// <summary>
        /// The desired containerd config for nodes in the node pool. Initiates an upgrade operation that recreates the
        /// nodes with the new config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containerdConfig")]
        public virtual ContainerdConfig ContainerdConfig { get; set; }

        /// <summary>
        /// Optional. The desired disk size for nodes in the node pool. Initiates an upgrade operation that migrates the
        /// nodes in the node pool to the specified disk size.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskSizeGb")]
        public virtual System.Nullable<long> DiskSizeGb { get; set; }

        /// <summary>
        /// Optional. The desired disk type for nodes in the node pool. Initiates an upgrade operation that migrates the
        /// nodes in the node pool to the specified disk type.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("diskType")]
        public virtual string DiskType { get; set; }

        /// <summary>
        /// The current etag of the node pool. If an etag is provided and does not match the current etag of the node
        /// pool, update will be blocked and an ABORTED error will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Enable or disable NCCL fast socket for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fastSocket")]
        public virtual FastSocket FastSocket { get; set; }

        /// <summary>Flex Start flag for enabling Flex Start VM.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flexStart")]
        public virtual System.Nullable<bool> FlexStart { get; set; }

        /// <summary>GCFS config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcfsConfig")]
        public virtual GcfsConfig GcfsConfig { get; set; }

        /// <summary>Enable or disable gvnic on the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gvnic")]
        public virtual VirtualNIC Gvnic { get; set; }

        /// <summary>
        /// The desired name of the image name to use for this node. This is used to create clusters using a custom
        /// image.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("image")]
        public virtual string Image { get; set; }

        /// <summary>
        /// The project containing the desired image to use for this node pool. This is used to create clusters using a
        /// custom image.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageProject")]
        public virtual string ImageProject { get; set; }

        /// <summary>
        /// Required. The desired image type for the node pool. Please see
        /// https://cloud.google.com/kubernetes-engine/docs/concepts/node-images for available image types.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageType")]
        public virtual string ImageType { get; set; }

        /// <summary>Node kubelet configs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kubeletConfig")]
        public virtual NodeKubeletConfig KubeletConfig { get; set; }

        /// <summary>
        /// The desired node labels to be applied to all nodes in the node pool. If this field is not present, the
        /// labels will not be changed. Otherwise, the existing node labels will be *replaced* with the provided labels.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual NodeLabels Labels { get; set; }

        /// <summary>Parameters that can be configured on Linux nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("linuxNodeConfig")]
        public virtual LinuxNodeConfig LinuxNodeConfig { get; set; }

        /// <summary>
        /// The desired list of Google Compute Engine [zones](https://cloud.google.com/compute/docs/zones#available) in
        /// which the node pool's nodes should be located. Changing the locations for a node pool will result in nodes
        /// being either created or removed from the node pool, depending on whether locations are being added or
        /// removed. Warning: It is recommended to update node pool locations in a standalone API call. Do not combine a
        /// location update with changes to other fields (such as `tags`, `labels`, `taints`, etc.) in the same request.
        /// Otherwise, the API performs a structural modification where changes to other fields will only apply to newly
        /// created nodes and will not be applied to existing nodes in the node pool. To ensure all nodes are updated
        /// consistently, use a separate API call for location changes.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<string> Locations { get; set; }

        /// <summary>Logging configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loggingConfig")]
        public virtual NodePoolLoggingConfig LoggingConfig { get; set; }

        /// <summary>
        /// Optional. The desired machine type for nodes in the node pool. Initiates an upgrade operation that migrates
        /// the nodes in the node pool to the specified machine type.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineType")]
        public virtual string MachineType { get; set; }

        /// <summary>
        /// Optional. Specifies the maintenance policy for the node pool, including maintenance exclusion options.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenancePolicy")]
        public virtual NodePoolMaintenancePolicy MaintenancePolicy { get; set; }

        /// <summary>
        /// The maximum duration for the nodes to exist. If unspecified, the nodes can exist indefinitely.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxRunDuration")]
        public virtual object MaxRunDuration { get; set; }

        /// <summary>
        /// The name (project, location, cluster, node pool) of the node pool to update. Specified in the format
        /// `projects/*/locations/*/clusters/*/nodePools/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Optional. Option to specify the rollout strategy to apply node pool configuration updates. If unspecified,
        /// standard rolling update strategy with VM recreation is used as the default behavior.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeConfigUpdateMode")]
        public virtual string NodeConfigUpdateMode { get; set; }

        /// <summary>The desired node drain configuration for nodes in the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeDrainConfig")]
        public virtual NodeDrainConfig NodeDrainConfig { get; set; }

        /// <summary>Node network config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeNetworkConfig")]
        public virtual NodeNetworkConfig NodeNetworkConfig { get; set; }

        /// <summary>
        /// Deprecated. The name of the node pool to upgrade. This field has been deprecated and replaced by the name
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodePoolId")]
        public virtual string NodePoolId { get; set; }

        /// <summary>
        /// Required. The Kubernetes version to change the nodes to (typically an upgrade). Users may specify either
        /// explicit versions offered by Kubernetes Engine or version aliases, which have the following behavior: -
        /// "latest": picks the highest valid Kubernetes version - "1.X": picks the highest valid patch+gke.N patch in
        /// the 1.X version - "1.X.Y": picks the highest valid gke.N patch in the 1.X.Y version - "1.X.Y-gke.N": picks
        /// an explicit Kubernetes version - "-": picks the Kubernetes master version
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeVersion")]
        public virtual string NodeVersion { get; set; }

        /// <summary>
        /// Optional. The nodes to upgrade. The field can only be used together with the node_version field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodes")]
        public virtual System.Collections.Generic.IList<string> Nodes { get; set; }

        /// <summary>
        /// Deprecated. The Google Developers Console [project ID or project
        /// number](https://cloud.google.com/resource-manager/docs/creating-managing-projects). This field has been
        /// deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("projectId")]
        public virtual string ProjectId { get; set; }

        /// <summary>Specifies the configuration of queued provisioning.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queuedProvisioning")]
        public virtual QueuedProvisioning QueuedProvisioning { get; set; }

        /// <summary>
        /// The resource labels for the node pool to use to annotate any related Google Compute Engine resources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceLabels")]
        public virtual ResourceLabels ResourceLabels { get; set; }

        /// <summary>
        /// Desired resource manager tag keys and values to be attached to the nodes for managing Compute Engine
        /// firewalls using Network Firewall Policies. Existing tags will be replaced with new values.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceManagerTags")]
        public virtual ResourceManagerTags ResourceManagerTags { get; set; }

        /// <summary>
        /// List of Storage Pools where boot disks are provisioned. Existing Storage Pools will be replaced with
        /// storage-pools.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storagePools")]
        public virtual System.Collections.Generic.IList<string> StoragePools { get; set; }

        /// <summary>
        /// The desired network tags to be applied to all nodes in the node pool. If this field is not present, the tags
        /// will not be changed. Otherwise, the existing network tags will be *replaced* with the provided tags.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual NetworkTags Tags { get; set; }

        /// <summary>The taint configuration for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("taintConfig")]
        public virtual TaintConfig TaintConfig { get; set; }

        /// <summary>
        /// The desired node taints to be applied to all nodes in the node pool. If this field is not present, the
        /// taints will not be changed. Otherwise, the existing node taints will be *replaced* with the provided taints.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("taints")]
        public virtual NodeTaints Taints { get; set; }

        /// <summary>Upgrade settings control disruption and speed of the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeSettings")]
        public virtual UpgradeSettings UpgradeSettings { get; set; }

        /// <summary>Parameters that can be configured on Windows nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowsNodeConfig")]
        public virtual WindowsNodeConfig WindowsNodeConfig { get; set; }

        /// <summary>The desired workload metadata config for the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadMetadataConfig")]
        public virtual WorkloadMetadataConfig WorkloadMetadataConfig { get; set; }

        /// <summary>
        /// Deprecated. The name of the Google Compute Engine
        /// [zone](https://cloud.google.com/compute/docs/zones#available) in which the cluster resides. This field has
        /// been deprecated and replaced by the name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }
    }

    /// <summary>
    /// UpgradeAvailableEvent is a notification sent to customers when a new available version is released.
    /// </summary>
    public class UpgradeAvailableEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The release channel of the version. If empty, it means a non-channel release.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("releaseChannel")]
        public virtual ReleaseChannel ReleaseChannel { get; set; }

        /// <summary>Optional relative path to the resource. For example, the relative path of the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resource")]
        public virtual string Resource { get; set; }

        /// <summary>The resource type of the release version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        /// <summary>The release version available for upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>Windows node versions info.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowsVersions")]
        public virtual WindowsVersions WindowsVersions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>UpgradeDetails contains detailed information of each individual upgrade operation.</summary>
    public class UpgradeDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _endTimeRaw;

        private object _endTime;

        /// <summary>The end timestamp of the upgrade.</summary>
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

        /// <summary>The emulated version before the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialEmulatedVersion")]
        public virtual string InitialEmulatedVersion { get; set; }

        /// <summary>The version before the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialVersion")]
        public virtual string InitialVersion { get; set; }

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>The start timestamp of the upgrade.</summary>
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

        /// <summary>The start type of the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startType")]
        public virtual string StartType { get; set; }

        /// <summary>Output only. The state of the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The emulated version after the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetEmulatedVersion")]
        public virtual string TargetEmulatedVersion { get; set; }

        /// <summary>The version after the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetVersion")]
        public virtual string TargetVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// UpgradeEvent is a notification sent to customers by the cluster server when a resource is upgrading.
    /// </summary>
    public class UpgradeEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The current emulated version before the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentEmulatedVersion")]
        public virtual string CurrentEmulatedVersion { get; set; }

        /// <summary>The current version before the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentVersion")]
        public virtual string CurrentVersion { get; set; }

        /// <summary>The operation associated with this upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operation")]
        public virtual string Operation { get; set; }

        private string _operationStartTimeRaw;

        private object _operationStartTime;

        /// <summary>The time when the operation was started.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operationStartTime")]
        public virtual string OperationStartTimeRaw
        {
            get => _operationStartTimeRaw;
            set
            {
                _operationStartTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _operationStartTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="OperationStartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use OperationStartTimeDateTimeOffset instead.")]
        public virtual object OperationStartTime
        {
            get => _operationStartTime;
            set
            {
                _operationStartTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _operationStartTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="OperationStartTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? OperationStartTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(OperationStartTimeRaw);
            set => OperationStartTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Optional relative path to the resource. For example in node pool upgrades, the relative path of the node
        /// pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resource")]
        public virtual string Resource { get; set; }

        /// <summary>The resource type that is upgrading.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        /// <summary>The target emulated version for the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetEmulatedVersion")]
        public virtual string TargetEmulatedVersion { get; set; }

        /// <summary>The target version for the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetVersion")]
        public virtual string TargetVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// UpgradeInfoEvent is a notification sent to customers about the upgrade information of a resource.
    /// </summary>
    public class UpgradeInfoEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The current emulated version before the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentEmulatedVersion")]
        public virtual string CurrentEmulatedVersion { get; set; }

        /// <summary>The current version before the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentVersion")]
        public virtual string CurrentVersion { get; set; }

        /// <summary>A brief description of the event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>
        /// The information about the disruption event. This field is only populated when event_type is
        /// DISRUPTION_EVENT.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disruptionEvent")]
        public virtual DisruptionEvent DisruptionEvent { get; set; }

        private string _endTimeRaw;

        private object _endTime;

        /// <summary>The time when the operation ended.</summary>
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

        /// <summary>The type of the event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventType")]
        public virtual string EventType { get; set; }

        private string _extendedSupportEndTimeRaw;

        private object _extendedSupportEndTime;

        /// <summary>The end of extended support timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extendedSupportEndTime")]
        public virtual string ExtendedSupportEndTimeRaw
        {
            get => _extendedSupportEndTimeRaw;
            set
            {
                _extendedSupportEndTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _extendedSupportEndTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExtendedSupportEndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExtendedSupportEndTimeDateTimeOffset instead.")]
        public virtual object ExtendedSupportEndTime
        {
            get => _extendedSupportEndTime;
            set
            {
                _extendedSupportEndTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _extendedSupportEndTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="ExtendedSupportEndTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExtendedSupportEndTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExtendedSupportEndTimeRaw);
            set => ExtendedSupportEndTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The operation associated with this upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operation")]
        public virtual string Operation { get; set; }

        /// <summary>
        /// Optional relative path to the resource. For example in node pool upgrades, the relative path of the node
        /// pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resource")]
        public virtual string Resource { get; set; }

        /// <summary>The resource type associated with the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        private string _standardSupportEndTimeRaw;

        private object _standardSupportEndTime;

        /// <summary>The end of standard support timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("standardSupportEndTime")]
        public virtual string StandardSupportEndTimeRaw
        {
            get => _standardSupportEndTimeRaw;
            set
            {
                _standardSupportEndTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _standardSupportEndTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="StandardSupportEndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use StandardSupportEndTimeDateTimeOffset instead.")]
        public virtual object StandardSupportEndTime
        {
            get => _standardSupportEndTime;
            set
            {
                _standardSupportEndTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _standardSupportEndTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="StandardSupportEndTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? StandardSupportEndTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(StandardSupportEndTimeRaw);
            set => StandardSupportEndTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>The time when the operation was started.</summary>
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

        /// <summary>Output only. The state of the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The target emulated version for the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetEmulatedVersion")]
        public virtual string TargetEmulatedVersion { get; set; }

        /// <summary>The target version for the upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetVersion")]
        public virtual string TargetVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// These upgrade settings control the level of parallelism and the level of disruption caused by an upgrade.
    /// maxUnavailable controls the number of nodes that can be simultaneously unavailable. maxSurge controls the number
    /// of additional nodes that can be added to the node pool temporarily for the time of the upgrade to increase the
    /// number of available nodes. (maxUnavailable + maxSurge) determines the level of parallelism (how many nodes are
    /// being upgraded at the same time). Note: upgrades inevitably introduce some disruption since workloads need to be
    /// moved from old nodes to new, upgraded ones. Even if maxUnavailable=0, this holds true. (Disruption stays within
    /// the limits of PodDisruptionBudget, if it is configured.) Consider a hypothetical node pool with 5 nodes having
    /// maxSurge=2, maxUnavailable=1. This means the upgrade process upgrades 3 nodes simultaneously. It creates 2
    /// additional (upgraded) nodes, then it brings down 3 old (not yet upgraded) nodes at the same time. This ensures
    /// that there are always at least 4 nodes available. These upgrade settings configure the upgrade strategy for the
    /// node pool. Use strategy to switch between the strategies applied to the node pool. If the strategy is SURGE, use
    /// max_surge and max_unavailable to control the level of parallelism and the level of disruption caused by upgrade.
    /// 1. maxSurge controls the number of additional nodes that can be added to the node pool temporarily for the time
    /// of the upgrade to increase the number of available nodes. 2. maxUnavailable controls the number of nodes that
    /// can be simultaneously unavailable. 3. (maxUnavailable + maxSurge) determines the level of parallelism (how many
    /// nodes are being upgraded at the same time). If the strategy is BLUE_GREEN, use blue_green_settings to configure
    /// the blue-green upgrade related settings. 1. standard_rollout_policy is the default policy. The policy is used to
    /// control the way blue pool gets drained. The draining is executed in the batch mode. The batch size could be
    /// specified as either percentage of the node pool size or the number of nodes. batch_soak_duration is the soak
    /// time after each batch gets drained. 2. node_pool_soak_duration is the soak time after all blue nodes are
    /// drained. After this period, the blue pool nodes will be deleted.
    /// </summary>
    public class UpgradeSettings : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Settings for blue-green upgrade strategy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("blueGreenSettings")]
        public virtual BlueGreenSettings BlueGreenSettings { get; set; }

        /// <summary>
        /// The maximum number of nodes that can be created beyond the current size of the node pool during the upgrade
        /// process.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxSurge")]
        public virtual System.Nullable<int> MaxSurge { get; set; }

        /// <summary>
        /// The maximum number of nodes that can be simultaneously unavailable during the upgrade process. A node is
        /// considered available if its status is Ready.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxUnavailable")]
        public virtual System.Nullable<int> MaxUnavailable { get; set; }

        /// <summary>Update strategy of the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("strategy")]
        public virtual string Strategy { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// UsableSubnetwork resource returns the subnetwork name, its associated network and the primary CIDR range.
    /// </summary>
    public class UsableSubnetwork : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The range of internal addresses that are owned by this subnetwork.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipCidrRange")]
        public virtual string IpCidrRange { get; set; }

        /// <summary>Network Name. Example: projects/my-project/global/networks/my-network</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Secondary IP ranges.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secondaryIpRanges")]
        public virtual System.Collections.Generic.IList<UsableSubnetworkSecondaryRange> SecondaryIpRanges { get; set; }

        /// <summary>
        /// A human readable status message representing the reasons for cases where the caller cannot use the secondary
        /// ranges under the subnet. For example if the secondary_ip_ranges is empty due to a permission issue, an
        /// insufficient permission message will be given by status_message.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statusMessage")]
        public virtual string StatusMessage { get; set; }

        /// <summary>Subnetwork Name. Example: projects/my-project/regions/us-central1/subnetworks/my-subnet</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subnetwork")]
        public virtual string Subnetwork { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Secondary IP range of a usable subnetwork.</summary>
    public class UsableSubnetworkSecondaryRange : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The range of IP addresses belonging to this subnetwork secondary range.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipCidrRange")]
        public virtual string IpCidrRange { get; set; }

        /// <summary>
        /// The name associated with this subnetwork secondary range, used when adding an alias IP range to a VM
        /// instance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rangeName")]
        public virtual string RangeName { get; set; }

        /// <summary>This field is to determine the status of the secondary range programmably.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// UserManagedKeysConfig holds the resource address to Keys which are used for signing certs and token that are
    /// used for communication within cluster.
    /// </summary>
    public class UserManagedKeysConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The Certificate Authority Service caPool to use for the aggregation CA in this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aggregationCa")]
        public virtual string AggregationCa { get; set; }

        /// <summary>The Certificate Authority Service caPool to use for the cluster CA in this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterCa")]
        public virtual string ClusterCa { get; set; }

        /// <summary>The Cloud KMS cryptoKey to use for Confidential Hyperdisk on the control plane nodes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("controlPlaneDiskEncryptionKey")]
        public virtual string ControlPlaneDiskEncryptionKey { get; set; }

        /// <summary>
        /// Output only. All of the versions of the Cloud KMS cryptoKey that are used by Confidential Hyperdisks on the
        /// control plane nodes.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("controlPlaneDiskEncryptionKeyVersions")]
        public virtual System.Collections.Generic.IList<string> ControlPlaneDiskEncryptionKeyVersions { get; set; }

        /// <summary>
        /// Resource path of the Certificate Authority Service caPool to use for the etcd API CA in this cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etcdApiCa")]
        public virtual string EtcdApiCa { get; set; }

        /// <summary>
        /// Resource path of the Certificate Authority Service caPool to use for the etcd peer CA in this cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etcdPeerCa")]
        public virtual string EtcdPeerCa { get; set; }

        /// <summary>Resource path of the Cloud KMS cryptoKey to use for encryption of internal etcd backups.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gkeopsEtcdBackupEncryptionKey")]
        public virtual string GkeopsEtcdBackupEncryptionKey { get; set; }

        /// <summary>
        /// The Cloud KMS cryptoKeyVersions to use for signing service account JWTs issued by this cluster. Format:
        /// `projects/{project}/locations/{location}/keyRings/{keyring}/cryptoKeys/{cryptoKey}/cryptoKeyVersions/{cryptoKeyVersion}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccountSigningKeys")]
        public virtual System.Collections.Generic.IList<string> ServiceAccountSigningKeys { get; set; }

        /// <summary>
        /// The Cloud KMS cryptoKeyVersions to use for verifying service account JWTs issued by this cluster. Format:
        /// `projects/{project}/locations/{location}/keyRings/{keyring}/cryptoKeys/{cryptoKey}/cryptoKeyVersions/{cryptoKeyVersion}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccountVerificationKeys")]
        public virtual System.Collections.Generic.IList<string> ServiceAccountVerificationKeys { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// VerticalPodAutoscaling contains global, per-cluster information required by Vertical Pod Autoscaler to
    /// automatically adjust the resources of pods controlled by it.
    /// </summary>
    public class VerticalPodAutoscaling : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Enables vertical pod autoscaling.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration of gVNIC feature.</summary>
    public class VirtualNIC : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether gVNIC features are enabled in the node pool.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Parameters that can be configured on Windows nodes. Windows Node Config that define the parameters that will be
    /// used to configure the Windows node pool settings.
    /// </summary>
    public class WindowsNodeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>OSVersion specifies the Windows node config to be used on the node.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osVersion")]
        public virtual string OsVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Windows server version.</summary>
    public class WindowsVersion : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Windows server image type</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageType")]
        public virtual string ImageType { get; set; }

        /// <summary>Windows server build number</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osVersion")]
        public virtual string OsVersion { get; set; }

        /// <summary>Mainstream support end date</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("supportEndDate")]
        public virtual Date SupportEndDate { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Windows server versions.</summary>
    public class WindowsVersions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of Windows server versions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowsVersions")]
        public virtual System.Collections.Generic.IList<WindowsVersion> WindowsVersionsValue { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the Wiz Sensor add-on.</summary>
    public class WizSensorConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The GCP Secret Manager URI for the Wiz API key secret. Format:
        /// "projects/{project_id}/secrets/{secret_name}/versions/{version}" or Format:
        /// "projects/{project_id}/locations/{location_id}/secrets/{secret_name}/versions/{version}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiKeySecretUri")]
        public virtual string ApiKeySecretUri { get; set; }

        /// <summary>
        /// Output only. The image tag GKE runs for the Wiz Sensor: "v1" when `image_tag` is unset, otherwise
        /// `image_tag`, unless a pinned version is below GKE's minimum supported sensor version, in which case it is
        /// that minimum.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveImageTag")]
        public virtual string EffectiveImageTag { get; set; }

        /// <summary>Optional. Whether the Wiz Sensor add-on is enabled for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Optional. The Wiz Sensor image tag to run. Use "v1" or "v1-prev" to follow Wiz's auto-update tags, or a
        /// sensor version such as "1.0.12603" to pin the sensor to that release. If unset, the sensor runs the "v1"
        /// tag; GKE doesn't fill in this field. If a pinned version is below GKE's minimum supported sensor version,
        /// GKE runs the minimum instead and reports it in `effective_image_tag`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageTag")]
        public virtual string ImageTag { get; set; }

        /// <summary>
        /// Optional. The GCP Secret Manager URI for the Wiz proxy configuration. Format:
        /// "projects/{project_id}/secrets/{secret_name}/versions/{version}" or Format:
        /// "projects/{project_id}/locations/{location_id}/secrets/{secret_name}/versions/{version}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("proxySecretUri")]
        public virtual string ProxySecretUri { get; set; }

        /// <summary>
        /// Optional. The GCP Secret Manager URI for the Wiz registry secret. Format:
        /// "projects/{project_id}/secrets/{secret_name}/versions/{version}" or Format:
        /// "projects/{project_id}/locations/{location_id}/secrets/{secret_name}/versions/{version}"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("registrySecretUri")]
        public virtual string RegistrySecretUri { get; set; }

        /// <summary>
        /// Optional. When true, the Wiz Sensor DaemonSet runs with the system-node-critical priority class, so it can
        /// preempt lower-priority pods to get scheduled and is among the last pods evicted under node pressure.
        /// Defaults to false.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("systemCriticalPriorityEnabled")]
        public virtual System.Nullable<bool> SystemCriticalPriorityEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration for direct-path (via ALTS) with workload identity. This feature is not officially supported for
    /// external customers in Kubernetes Engine when using Workload Identity.
    /// </summary>
    public class WorkloadALTSConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// enable_alts controls whether the alts handshaker should be enabled or not for direct-path. Requires Workload
        /// Identity (workload_pool must be non-empty).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableAlts")]
        public virtual System.Nullable<bool> EnableAlts { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for issuance of mTLS keys and certificates to Kubernetes pods.</summary>
    public class WorkloadCertificates : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// enable_certificates controls issuance of workload mTLS certificates. If set, the GKE Workload Identity
        /// Certificates controller and node agent will be deployed in the cluster, which can then be configured by
        /// creating a WorkloadCertificateConfig Custom Resource. Requires Workload Identity (workload_pool must be
        /// non-empty).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableCertificates")]
        public virtual System.Nullable<bool> EnableCertificates { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// WorkloadConfig defines the flags to enable or disable the workload configurations for the cluster.
    /// </summary>
    public class WorkloadConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Sets which mode of auditing should be used for the cluster's workloads.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("auditMode")]
        public virtual string AuditMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for the use of Kubernetes Service Accounts in IAM policies.</summary>
    public class WorkloadIdentityConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>IAM Identity Namespace to attach all Kubernetes Service Accounts to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("identityNamespace")]
        public virtual string IdentityNamespace { get; set; }

        /// <summary>identity provider is the third party identity provider.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("identityProvider")]
        public virtual string IdentityProvider { get; set; }

        /// <summary>The workload pool to attach all Kubernetes service accounts to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workloadPool")]
        public virtual string WorkloadPool { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// WorkloadMetadataConfig defines the metadata configuration to expose to workloads on the node pool.
    /// </summary>
    public class WorkloadMetadataConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Mode is the configuration for how to expose metadata to workloads running on the node pool.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>
        /// NodeMetadata is the configuration for how to expose metadata to the workloads running on the node.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeMetadata")]
        public virtual string NodeMetadata { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>WorkloadPolicyConfig is the configuration related to GCW workload policy</summary>
    public class WorkloadPolicyConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>If true, workloads can use NET_ADMIN capability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allowNetAdmin")]
        public virtual System.Nullable<bool> AllowNetAdmin { get; set; }

        /// <summary>If true, enables the GCW Auditor that audits workloads on standard clusters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autopilotCompatibilityAuditingEnabled")]
        public virtual System.Nullable<bool> AutopilotCompatibilityAuditingEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Defines writable cgroups configuration.</summary>
    public class WritableCgroups : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether writable cgroups is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
