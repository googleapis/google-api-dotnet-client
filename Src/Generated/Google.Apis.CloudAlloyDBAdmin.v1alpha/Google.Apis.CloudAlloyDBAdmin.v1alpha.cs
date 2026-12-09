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

namespace Google.Apis.CloudAlloyDBAdmin.v1alpha
{
    /// <summary>The CloudAlloyDBAdmin Service.</summary>
    public class CloudAlloyDBAdminService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1alpha";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public CloudAlloyDBAdminService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public CloudAlloyDBAdminService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://alloydb.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://alloydb.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "alloydb";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the AlloyDB API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the AlloyDB API.</summary>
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

    /// <summary>A base abstract class for CloudAlloyDBAdmin requests.</summary>
    public abstract class CloudAlloyDBAdminBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new CloudAlloyDBAdminBaseServiceRequest instance.</summary>
        protected CloudAlloyDBAdminBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes CloudAlloyDBAdmin parameter list.</summary>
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
                Backups = new BackupsResource(service);
                Clusters = new ClustersResource(service);
                Endpoints = new EndpointsResource(service);
                Operations = new OperationsResource(service);
                SupportedDatabaseFlags = new SupportedDatabaseFlagsResource(service);
            }

            /// <summary>Gets the Backups resource.</summary>
            public virtual BackupsResource Backups { get; }

            /// <summary>The "backups" collection of methods.</summary>
            public class BackupsResource
            {
                private const string Resource = "backups";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public BackupsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Creates a new Backup in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">Required. Value for parent.</param>
                public virtual CreateRequest Create(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Backup body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new Backup in a given project and location.</summary>
                public class CreateRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Backup body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. Value for parent.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. ID of the requesting object.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("backupId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string BackupId { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Backup Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/backups";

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
                        RequestParameters.Add("backupId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "backupId",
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

                /// <summary>Deletes a single Backup.</summary>
                /// <param name="name">
                /// Required. Name of the resource. For the required format, see the comment on the Backup.name field.
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Backup.</summary>
                public class DeleteRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Name of the resource. For the required format, see the comment on the Backup.name
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The current etag of the Backup. If an etag is provided and does not match the current
                    /// etag of the Backup, deletion will be blocked and an ABORTED error will be returned.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Etag { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/backups/[^/]+$",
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

                /// <summary>Gets details of a single Backup.</summary>
                /// <param name="name">Required. Name of the resource</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets details of a single Backup.</summary>
                public class GetRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Backup>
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

                    /// <summary>Optional. The view of the backup to return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("view", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<ViewEnum> View { get; set; }

                    /// <summary>Optional. The view of the backup to return.</summary>
                    public enum ViewEnum
                    {
                        /// <summary>Value unspecified, equivalent to BASIC.</summary>
                        [Google.Apis.Util.StringValueAttribute("BACKUP_VIEW_UNSPECIFIED")]
                        BACKUPVIEWUNSPECIFIED = 0,

                        /// <summary>
                        /// Responses include all fields that aren't explicitly gated behind another view.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("BACKUP_VIEW_BASIC")]
                        BACKUPVIEWBASIC = 1,

                        /// <summary>
                        /// Response include all the field from BASIC plus the field cluster_deleted, which specifies if
                        /// the cluster corresponding to this backup is deleted.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("BACKUP_VIEW_CLUSTER_DELETED")]
                        BACKUPVIEWCLUSTERDELETED = 2,
                    }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/backups/[^/]+$",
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

                /// <summary>Lists Backups in a given project and location.</summary>
                /// <param name="parent">
                /// Required. The name of the parent resource. For the required format, see the comment on the
                /// `Backup.name` field. Additionally, you can perform an aggregated list operation by specifying a
                /// value with the following format: * `projects/{project}/locations/-`
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists Backups in a given project and location.</summary>
                public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ListBackupsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the parent resource. For the required format, see the comment on the
                    /// `Backup.name` field. Additionally, you can perform an aggregated list operation by specifying a
                    /// value with the following format: * `projects/{project}/locations/-`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Filtering results</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Hint for how to order the results</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Requested page size. Server may return fewer items than requested. If unspecified, server will
                    /// pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>A token identifying a page of results the server should return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Optional. The view of the backup to return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("view", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<ViewEnum> View { get; set; }

                    /// <summary>Optional. The view of the backup to return.</summary>
                    public enum ViewEnum
                    {
                        /// <summary>Value unspecified, equivalent to BASIC.</summary>
                        [Google.Apis.Util.StringValueAttribute("BACKUP_VIEW_UNSPECIFIED")]
                        BACKUPVIEWUNSPECIFIED = 0,

                        /// <summary>
                        /// Responses include all fields that aren't explicitly gated behind another view.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("BACKUP_VIEW_BASIC")]
                        BACKUPVIEWBASIC = 1,

                        /// <summary>
                        /// Response include all the field from BASIC plus the field cluster_deleted, which specifies if
                        /// the cluster corresponding to this backup is deleted.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("BACKUP_VIEW_CLUSTER_DELETED")]
                        BACKUPVIEWCLUSTERDELETED = 2,
                    }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/backups";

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

                /// <summary>Updates the parameters of a single Backup.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Output only. The name of the backup resource with the format: *
                /// projects/{project}/locations/{region}/backups/{backup_id} where the cluster and backup ID segments
                /// should satisfy the regex expression `[a-z]([a-z0-9-]{0,61}[a-z0-9])?`, e.g. 1-63 characters of
                /// lowercase letters, numbers, and dashes, starting with a letter, and ending with a letter or number.
                /// For more details see https://google.aip.dev/122. The prefix of the backup resource name is the name
                /// of the parent resource: * projects/{project}/locations/{region}
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Backup body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates the parameters of a single Backup.</summary>
                public class PatchRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Backup body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Output only. The name of the backup resource with the format: *
                    /// projects/{project}/locations/{region}/backups/{backup_id} where the cluster and backup ID
                    /// segments should satisfy the regex expression `[a-z]([a-z0-9-]{0,61}[a-z0-9])?`, e.g. 1-63
                    /// characters of lowercase letters, numbers, and dashes, starting with a letter, and ending with a
                    /// letter or number. For more details see https://google.aip.dev/122. The prefix of the backup
                    /// resource name is the name of the parent resource: * projects/{project}/locations/{region}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, update succeeds even if instance is not found. In that case, a new
                    /// backup is created and `update_mask` is ignored.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> AllowMissing { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. Field mask is used to specify the fields to be overwritten in the Backup resource by
                    /// the update. The fields specified in the update_mask are relative to the resource, not the full
                    /// request. A field will be overwritten if it is in the mask. If the user does not provide a mask
                    /// then all fields will be overwritten.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>
                    /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Backup Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/backups/[^/]+$",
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
                    Instances = new InstancesResource(service);
                    Users = new UsersResource(service);
                }

                /// <summary>Gets the Instances resource.</summary>
                public virtual InstancesResource Instances { get; }

                /// <summary>The "instances" collection of methods.</summary>
                public class InstancesResource
                {
                    private const string Resource = "instances";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public InstancesResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Creates a new Instance in a given project and location.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The name of the parent resource. For the required format, see the comment on the
                    /// Instance.name field.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new Instance in a given project and location.</summary>
                    public class CreateRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the parent resource. For the required format, see the comment on the
                        /// Instance.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Required. ID of the requesting object.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("instanceId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string InstanceId { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>
                        /// Optional. If set, performs request validation, for example, permission checks and any other
                        /// type of validation, but does not actually execute the create request.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+parent}/instances";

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
                            RequestParameters.Add("instanceId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "instanceId",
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

                    /// <summary>Creates a new SECONDARY Instance in a given project and location.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The name of the parent resource. For the required format, see the comment on the
                    /// Instance.name field.
                    /// </param>
                    public virtual CreatesecondaryRequest Createsecondary(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance body, string parent)
                    {
                        return new CreatesecondaryRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new SECONDARY Instance in a given project and location.</summary>
                    public class CreatesecondaryRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                    {
                        /// <summary>Constructs a new Createsecondary request.</summary>
                        public CreatesecondaryRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the parent resource. For the required format, see the comment on the
                        /// Instance.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Required. ID of the requesting object.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("instanceId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string InstanceId { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>
                        /// Optional. If set, performs request validation, for example, permission checks and any other
                        /// type of validation, but does not actually execute the create request.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "createsecondary";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+parent}/instances:createsecondary";

                        /// <summary>Initializes Createsecondary parameter list.</summary>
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
                            RequestParameters.Add("instanceId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "instanceId",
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

                    /// <summary>Deletes a single Instance.</summary>
                    /// <param name="name">
                    /// Required. The name of the resource. For the required format, see the comment on the
                    /// Instance.name field.
                    /// </param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single Instance.</summary>
                    public class DeleteRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the resource. For the required format, see the comment on the
                        /// Instance.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. The current etag of the Instance. If an etag is provided and does not match the
                        /// current etag of the Instance, deletion will be blocked and an ABORTED error will be
                        /// returned.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Etag { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>
                        /// Optional. If set, performs request validation, for example, permission checks and any other
                        /// type of validation, but does not actually execute the create request.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/instances/[^/]+$",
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
                    /// Forces a Failover for a highly available instance. Failover promotes the HA standby instance as
                    /// the new primary. Imperative only.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The name of the resource. For the required format, see the comment on the
                    /// Instance.name field.
                    /// </param>
                    public virtual FailoverRequest Failover(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.FailoverInstanceRequest body, string name)
                    {
                        return new FailoverRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Forces a Failover for a highly available instance. Failover promotes the HA standby instance as
                    /// the new primary. Imperative only.
                    /// </summary>
                    public class FailoverRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                    {
                        /// <summary>Constructs a new Failover request.</summary>
                        public FailoverRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.FailoverInstanceRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the resource. For the required format, see the comment on the
                        /// Instance.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.FailoverInstanceRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "failover";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}:failover";

                        /// <summary>Initializes Failover parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/instances/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Gets details of a single Instance.</summary>
                    /// <param name="name">
                    /// Required. The name of the resource. For the required format, see the comment on the
                    /// Instance.name field.
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets details of a single Instance.</summary>
                    public class GetRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the resource. For the required format, see the comment on the
                        /// Instance.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>The view of the instance to return.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("view", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<ViewEnum> View { get; set; }

                        /// <summary>The view of the instance to return.</summary>
                        public enum ViewEnum
                        {
                            /// <summary>INSTANCE_VIEW_UNSPECIFIED Not specified, equivalent to BASIC.</summary>
                            [Google.Apis.Util.StringValueAttribute("INSTANCE_VIEW_UNSPECIFIED")]
                            INSTANCEVIEWUNSPECIFIED = 0,

                            /// <summary>
                            /// BASIC server responses for a primary or read instance include all the relevant instance
                            /// details, excluding the details of each node in the instance. The default value.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("INSTANCE_VIEW_BASIC")]
                            INSTANCEVIEWBASIC = 1,

                            /// <summary>
                            /// FULL response is equivalent to BASIC for primary instance (for now). For read pool
                            /// instance, this includes details of each node in the pool.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("INSTANCE_VIEW_FULL")]
                            INSTANCEVIEWFULL = 2,
                        }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/instances/[^/]+$",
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

                    /// <summary>Get instance metadata used for a connection.</summary>
                    /// <param name="parent">
                    /// Required. The name of the parent resource. The required format is:
                    /// projects/{project}/locations/{location}/clusters/{cluster}/instances/{instance}
                    /// </param>
                    public virtual GetConnectionInfoRequest GetConnectionInfo(string parent)
                    {
                        return new GetConnectionInfoRequest(this.service, parent);
                    }

                    /// <summary>Get instance metadata used for a connection.</summary>
                    public class GetConnectionInfoRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ConnectionInfo>
                    {
                        /// <summary>Constructs a new GetConnectionInfo request.</summary>
                        public GetConnectionInfoRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the parent resource. The required format is:
                        /// projects/{project}/locations/{location}/clusters/{cluster}/instances/{instance}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "getConnectionInfo";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+parent}/connectionInfo";

                        /// <summary>Initializes GetConnectionInfo parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/instances/[^/]+$",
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

                    /// <summary>Injects fault in an instance. Imperative only.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The name of the resource. For the required format, see the comment on the
                    /// Instance.name field.
                    /// </param>
                    public virtual InjectFaultRequest InjectFault(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.InjectFaultRequest body, string name)
                    {
                        return new InjectFaultRequest(this.service, body, name);
                    }

                    /// <summary>Injects fault in an instance. Imperative only.</summary>
                    public class InjectFaultRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                    {
                        /// <summary>Constructs a new InjectFault request.</summary>
                        public InjectFaultRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.InjectFaultRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the resource. For the required format, see the comment on the
                        /// Instance.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.InjectFaultRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "injectFault";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}:injectFault";

                        /// <summary>Initializes InjectFault parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/instances/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists Instances in a given project and location.</summary>
                    /// <param name="parent">
                    /// Required. The name of the parent resource. For the required format, see the comment on the
                    /// Instance.name field. Additionally, you can perform an aggregated list operation by specifying a
                    /// value with one of the following formats: * projects/{project}/locations/-/clusters/- *
                    /// projects/{project}/locations/{region}/clusters/-
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists Instances in a given project and location.</summary>
                    public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ListInstancesResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the parent resource. For the required format, see the comment on the
                        /// Instance.name field. Additionally, you can perform an aggregated list operation by
                        /// specifying a value with one of the following formats: *
                        /// projects/{project}/locations/-/clusters/- * projects/{project}/locations/{region}/clusters/-
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Filtering results</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>Optional. Hint for how to order the results</summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                        /// server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>A token identifying a page of results the server should return.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+parent}/instances";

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

                    /// <summary>Updates the parameters of a single Instance.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Output only. The name of the instance resource with the format: *
                    /// projects/{project}/locations/{region}/clusters/{cluster_id}/instances/{instance_id} where the
                    /// cluster and instance ID segments should satisfy the regex expression
                    /// `[a-z]([a-z0-9-]{0,61}[a-z0-9])?`, e.g. 1-63 characters of lowercase letters, numbers, and
                    /// dashes, starting with a letter, and ending with a letter or number. For more details see
                    /// https://google.aip.dev/122. The prefix of the instance resource name is the name of the parent
                    /// resource: * projects/{project}/locations/{region}/clusters/{cluster_id}
                    /// </param>
                    public virtual PatchRequest Patch(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance body, string name)
                    {
                        return new PatchRequest(this.service, body, name);
                    }

                    /// <summary>Updates the parameters of a single Instance.</summary>
                    public class PatchRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                    {
                        /// <summary>Constructs a new Patch request.</summary>
                        public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Output only. The name of the instance resource with the format: *
                        /// projects/{project}/locations/{region}/clusters/{cluster_id}/instances/{instance_id} where
                        /// the cluster and instance ID segments should satisfy the regex expression
                        /// `[a-z]([a-z0-9-]{0,61}[a-z0-9])?`, e.g. 1-63 characters of lowercase letters, numbers, and
                        /// dashes, starting with a letter, and ending with a letter or number. For more details see
                        /// https://google.aip.dev/122. The prefix of the instance resource name is the name of the
                        /// parent resource: * projects/{project}/locations/{region}/clusters/{cluster_id}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. If set to true, update succeeds even if instance is not found. In that case, a new
                        /// instance is created and `update_mask` is ignored.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> AllowMissing { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>
                        /// Optional. Field mask is used to specify the fields to be overwritten in the Instance
                        /// resource by the update. The fields specified in the update_mask are relative to the
                        /// resource, not the full request. A field will be overwritten if it is in the mask. If the
                        /// user does not provide a mask then all fields will be overwritten.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual object UpdateMask { get; set; }

                        /// <summary>
                        /// Optional. If set, performs request validation, for example, permission checks and any other
                        /// type of validation, but does not actually execute the create request.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Instance Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "patch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PATCH";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/instances/[^/]+$",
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

                    /// <summary>Restart an Instance in a cluster. Imperative only.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The name of the resource. For the required format, see the comment on the
                    /// Instance.name field.
                    /// </param>
                    public virtual RestartRequest Restart(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestartInstanceRequest body, string name)
                    {
                        return new RestartRequest(this.service, body, name);
                    }

                    /// <summary>Restart an Instance in a cluster. Imperative only.</summary>
                    public class RestartRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                    {
                        /// <summary>Constructs a new Restart request.</summary>
                        public RestartRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestartInstanceRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the resource. For the required format, see the comment on the
                        /// Instance.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestartInstanceRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "restart";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}:restart";

                        /// <summary>Initializes Restart parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/instances/[^/]+$",
                            });
                        }
                    }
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

                    /// <summary>Creates a new User in a given project, location, and cluster.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">Required. Value for parent.</param>
                    public virtual CreateRequest Create(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new User in a given project, location, and cluster.</summary>
                    public class CreateRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User body, string parent) : base(service)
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
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>Required. ID of the requesting object.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("userId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string UserId { get; set; }

                        /// <summary>
                        /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+parent}/users";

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
                            RequestParameters.Add("requestId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "requestId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("userId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "userId",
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

                    /// <summary>Deletes a single User.</summary>
                    /// <param name="name">
                    /// Required. The name of the resource. For the required format, see the comment on the User.name
                    /// field.
                    /// </param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single User.</summary>
                    public class DeleteRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Empty>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the resource. For the required format, see the comment on the
                        /// User.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>
                        /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "delete";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "DELETE";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/users/[^/]+$",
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

                    /// <summary>Gets details of a single User.</summary>
                    /// <param name="name">
                    /// Required. The name of the resource. For the required format, see the comment on the User.name
                    /// field.
                    /// </param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Gets details of a single User.</summary>
                    public class GetRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The name of the resource. For the required format, see the comment on the
                        /// User.name field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "get";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/users/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists Users in a given project and location.</summary>
                    /// <param name="parent">Required. Parent value for ListUsersRequest</param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists Users in a given project and location.</summary>
                    public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ListUsersResponse>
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

                        /// <summary>Optional. Filtering results</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>Optional. Hint for how to order the results</summary>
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
                        public override string RestPath => "v1alpha/{+parent}/users";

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

                    /// <summary>Updates the parameters of a single User.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Output only. Name of the resource in the form of
                    /// projects/{project}/locations/{location}/cluster/{cluster}/users/{user}.
                    /// </param>
                    public virtual PatchRequest Patch(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User body, string name)
                    {
                        return new PatchRequest(this.service, body, name);
                    }

                    /// <summary>Updates the parameters of a single User.</summary>
                    public class PatchRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User>
                    {
                        /// <summary>Constructs a new Patch request.</summary>
                        public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Output only. Name of the resource in the form of
                        /// projects/{project}/locations/{location}/cluster/{cluster}/users/{user}.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Optional. Allow missing fields in the update mask.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> AllowMissing { get; set; }

                        /// <summary>
                        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that
                        /// if you must retry your request, the server ignores the request if it has already been
                        /// completed. The server guarantees that for at least 60 minutes since the first request. For
                        /// example, consider a situation where you make an initial request and the request times out.
                        /// If you make the request again with the same request ID, the server can check if the original
                        /// operation with the same request ID was received, and if so, ignores the second request. This
                        /// prevents clients from accidentally creating duplicate commitments. The request ID must be a
                        /// valid UUID with the exception that zero UUID is not supported
                        /// (00000000-0000-0000-0000-000000000000).
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RequestId { get; set; }

                        /// <summary>
                        /// Optional. Field mask is used to specify the fields to be overwritten in the User resource by
                        /// the update. The fields specified in the update_mask are relative to the resource, not the
                        /// full request. A field will be overwritten if it is in the mask. If the user does not provide
                        /// a mask then all fields will be overwritten.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual object UpdateMask { get; set; }

                        /// <summary>
                        /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<bool> ValidateOnly { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.User Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "patch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PATCH";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1alpha/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+/users/[^/]+$",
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

                /// <summary>Creates a new Cluster in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The location of the new cluster. For the required format, see the comment on the
                /// Cluster.name field.
                /// </param>
                public virtual CreateRequest Create(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new Cluster in a given project and location.</summary>
                public class CreateRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location of the new cluster. For the required format, see the comment on the
                    /// Cluster.name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. ID of the requesting object.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ClusterId { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. If set, performs request validation, for example, permission checks and any other type
                    /// of validation, but does not actually execute the create request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/clusters";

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
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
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
                /// Creates a cluster of type SECONDARY in the given location using the primary cluster as the source.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The location of the new cluster. For the required format, see the comment on the
                /// Cluster.name field.
                /// </param>
                public virtual CreatesecondaryRequest Createsecondary(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster body, string parent)
                {
                    return new CreatesecondaryRequest(this.service, body, parent);
                }

                /// <summary>
                /// Creates a cluster of type SECONDARY in the given location using the primary cluster as the source.
                /// </summary>
                public class CreatesecondaryRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Createsecondary request.</summary>
                    public CreatesecondaryRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location of the new cluster. For the required format, see the comment on the
                    /// Cluster.name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. ID of the requesting object (the secondary cluster).</summary>
                    [Google.Apis.Util.RequestParameterAttribute("clusterId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string ClusterId { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. If set, performs request validation, for example, permission checks and any other type
                    /// of validation, but does not actually execute the create request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "createsecondary";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/clusters:createsecondary";

                    /// <summary>Initializes Createsecondary parameter list.</summary>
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
                        RequestParameters.Add("clusterId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "clusterId",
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

                /// <summary>Deletes a single Cluster.</summary>
                /// <param name="name">
                /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                /// field.
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Cluster.</summary>
                public class DeleteRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The current etag of the Cluster. If an etag is provided and does not match the current
                    /// etag of the Cluster, deletion will be blocked and an ABORTED error will be returned.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Etag { get; set; }

                    /// <summary>Optional. Whether to cascade delete child instances for given cluster.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. If set, performs request validation, for example, permission checks and any other type
                    /// of validation, but does not actually execute the create request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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

                /// <summary>Exports data from the cluster. Imperative only.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Required. The resource name of the cluster.</param>
                public virtual ExportRequest Export(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ExportClusterRequest body, string name)
                {
                    return new ExportRequest(this.service, body, name);
                }

                /// <summary>Exports data from the cluster. Imperative only.</summary>
                public class ExportRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Export request.</summary>
                    public ExportRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ExportClusterRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The resource name of the cluster.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ExportClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "export";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}:export";

                    /// <summary>Initializes Export parameter list.</summary>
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

                /// <summary>Gets details of a single Cluster.</summary>
                /// <param name="name">
                /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                /// field.
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets details of a single Cluster.</summary>
                public class GetRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The view of the cluster to return. Returns all default fields if not set.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("view", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<ViewEnum> View { get; set; }

                    /// <summary>
                    /// Optional. The view of the cluster to return. Returns all default fields if not set.
                    /// </summary>
                    public enum ViewEnum
                    {
                        /// <summary>CLUSTER_VIEW_UNSPECIFIED Not specified, equivalent to BASIC.</summary>
                        [Google.Apis.Util.StringValueAttribute("CLUSTER_VIEW_UNSPECIFIED")]
                        CLUSTERVIEWUNSPECIFIED = 0,

                        /// <summary>
                        /// BASIC server responses include all the relevant cluster details, excluding
                        /// Cluster.ContinuousBackupInfo.EarliestRestorableTime and other view-specific fields. The
                        /// default value.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("CLUSTER_VIEW_BASIC")]
                        CLUSTERVIEWBASIC = 1,

                        /// <summary>
                        /// CONTINUOUS_BACKUP response returns all the fields from BASIC plus the earliest restorable
                        /// time if continuous backups are enabled. May increase latency.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("CLUSTER_VIEW_CONTINUOUS_BACKUP")]
                        CLUSTERVIEWCONTINUOUSBACKUP = 2,
                    }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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

                /// <summary>Imports data to the cluster. Imperative only.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Required. The resource name of the cluster.</param>
                public virtual ImportRequest Import(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ImportClusterRequest body, string name)
                {
                    return new ImportRequest(this.service, body, name);
                }

                /// <summary>Imports data to the cluster. Imperative only.</summary>
                public class ImportRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Import request.</summary>
                    public ImportRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ImportClusterRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The resource name of the cluster.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ImportClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "import";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}:import";

                    /// <summary>Initializes Import parameter list.</summary>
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

                /// <summary>Lists Clusters in a given project and location.</summary>
                /// <param name="parent">
                /// Required. The name of the parent resource. For the required format, see the comment on the
                /// Cluster.name field. Additionally, you can perform an aggregated list operation by specifying a value
                /// with the following format: * projects/{project}/locations/-
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists Clusters in a given project and location.</summary>
                public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ListClustersResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the parent resource. For the required format, see the comment on the
                    /// Cluster.name field. Additionally, you can perform an aggregated list operation by specifying a
                    /// value with the following format: * projects/{project}/locations/-
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Filtering results</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Hint for how to order the results</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                    /// server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>A token identifying a page of results the server should return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/clusters";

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

                /// <summary>Updates the parameters of a single Cluster.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Output only. The name of the cluster resource with the format: *
                /// projects/{project}/locations/{region}/clusters/{cluster_id} where the cluster ID segment should
                /// satisfy the regex expression `[a-z0-9-]+`. For more details see https://google.aip.dev/122. The
                /// prefix of the cluster resource name is the name of the parent resource: *
                /// projects/{project}/locations/{region}
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates the parameters of a single Cluster.</summary>
                public class PatchRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Output only. The name of the cluster resource with the format: *
                    /// projects/{project}/locations/{region}/clusters/{cluster_id} where the cluster ID segment should
                    /// satisfy the regex expression `[a-z0-9-]+`. For more details see https://google.aip.dev/122. The
                    /// prefix of the cluster resource name is the name of the parent resource: *
                    /// projects/{project}/locations/{region}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, update succeeds even if cluster is not found. In that case, a new
                    /// cluster is created and `update_mask` is ignored.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> AllowMissing { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. Field mask is used to specify the fields to be overwritten in the Cluster resource by
                    /// the update. The fields specified in the update_mask are relative to the resource, not the full
                    /// request. A field will be overwritten if it is in the mask. If the user does not provide a mask
                    /// then all fields will be overwritten.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>
                    /// Optional. If set, performs request validation, for example, permission checks and any other type
                    /// of validation, but does not actually execute the create request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Cluster Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/clusters/[^/]+$",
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
                /// Promotes a SECONDARY cluster. This turns down replication from the PRIMARY cluster and promotes a
                /// secondary cluster into its own standalone cluster. Imperative only.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                /// field
                /// </param>
                public virtual PromoteRequest Promote(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.PromoteClusterRequest body, string name)
                {
                    return new PromoteRequest(this.service, body, name);
                }

                /// <summary>
                /// Promotes a SECONDARY cluster. This turns down replication from the PRIMARY cluster and promotes a
                /// secondary cluster into its own standalone cluster. Imperative only.
                /// </summary>
                public class PromoteRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Promote request.</summary>
                    public PromoteRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.PromoteClusterRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                    /// field
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.PromoteClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "promote";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}:promote";

                    /// <summary>Initializes Promote parameter list.</summary>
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
                /// Creates a new Cluster in a given project and location, with a volume restored from the provided
                /// source, either a backup ID or a point-in-time and a source cluster.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The name of the parent resource. For the required format, see the comment on the
                /// Cluster.name field.
                /// </param>
                public virtual RestoreRequest Restore(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestoreClusterRequest body, string parent)
                {
                    return new RestoreRequest(this.service, body, parent);
                }

                /// <summary>
                /// Creates a new Cluster in a given project and location, with a volume restored from the provided
                /// source, either a backup ID or a point-in-time and a source cluster.
                /// </summary>
                public class RestoreRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Restore request.</summary>
                    public RestoreRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestoreClusterRequest body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the parent resource. For the required format, see the comment on the
                    /// Cluster.name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestoreClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "restore";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/clusters:restore";

                    /// <summary>Initializes Restore parameter list.</summary>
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

                /// <summary>Restores an AlloyDB cluster from a CloudSQL resource.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The location of the new cluster. For the required format, see the comment on Cluster.name
                /// field.
                /// </param>
                public virtual RestoreFromCloudSQLRequest RestoreFromCloudSQL(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestoreFromCloudSQLRequest body, string parent)
                {
                    return new RestoreFromCloudSQLRequest(this.service, body, parent);
                }

                /// <summary>Restores an AlloyDB cluster from a CloudSQL resource.</summary>
                public class RestoreFromCloudSQLRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new RestoreFromCloudSQL request.</summary>
                    public RestoreFromCloudSQLRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestoreFromCloudSQLRequest body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location of the new cluster. For the required format, see the comment on
                    /// Cluster.name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.RestoreFromCloudSQLRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "restoreFromCloudSQL";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/clusters:restoreFromCloudSQL";

                    /// <summary>Initializes RestoreFromCloudSQL parameter list.</summary>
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
                /// Switches the roles of PRIMARY and SECONDARY clusters without any data loss. This promotes the
                /// SECONDARY cluster to PRIMARY and sets up the original PRIMARY cluster to replicate from this newly
                /// promoted cluster.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                /// field
                /// </param>
                public virtual SwitchoverRequest Switchover(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.SwitchoverClusterRequest body, string name)
                {
                    return new SwitchoverRequest(this.service, body, name);
                }

                /// <summary>
                /// Switches the roles of PRIMARY and SECONDARY clusters without any data loss. This promotes the
                /// SECONDARY cluster to PRIMARY and sets up the original PRIMARY cluster to replicate from this newly
                /// promoted cluster.
                /// </summary>
                public class SwitchoverRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Switchover request.</summary>
                    public SwitchoverRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.SwitchoverClusterRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the resource. For the required format, see the comment on the Cluster.name
                    /// field
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.SwitchoverClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "switchover";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}:switchover";

                    /// <summary>Initializes Switchover parameter list.</summary>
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

                /// <summary>Upgrades a single Cluster. Imperative only.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Required. The resource name of the cluster.</param>
                public virtual UpgradeRequest Upgrade(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.UpgradeClusterRequest body, string name)
                {
                    return new UpgradeRequest(this.service, body, name);
                }

                /// <summary>Upgrades a single Cluster. Imperative only.</summary>
                public class UpgradeRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Upgrade request.</summary>
                    public UpgradeRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.UpgradeClusterRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The resource name of the cluster.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.UpgradeClusterRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "upgrade";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}:upgrade";

                    /// <summary>Initializes Upgrade parameter list.</summary>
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

            /// <summary>Gets the Endpoints resource.</summary>
            public virtual EndpointsResource Endpoints { get; }

            /// <summary>The "endpoints" collection of methods.</summary>
            public class EndpointsResource
            {
                private const string Resource = "endpoints";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public EndpointsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Creates a new Endpoint in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The location of the new endpoint. For the required format, see the comment on the
                /// Endpoint.name field.
                /// </param>
                public virtual CreateRequest Create(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Endpoint body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new Endpoint in a given project and location.</summary>
                public class CreateRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Endpoint body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location of the new endpoint. For the required format, see the comment on the
                    /// Endpoint.name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Required. ID of the requesting object.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("endpointId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string EndpointId { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Endpoint Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/endpoints";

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
                        RequestParameters.Add("endpointId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "endpointId",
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

                /// <summary>Deletes a single Endpoint.</summary>
                /// <param name="name">
                /// Required. The name of the resource. For the required format, see the comment on the Endpoint.name
                /// field.
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Endpoint.</summary>
                public class DeleteRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the resource. For the required format, see the comment on the
                    /// Endpoint.name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The current etag of the Endpoint. If an etag is provided and does not match the
                    /// current etag of the Endpoint, deletion will be blocked and an ABORTED error will be returned.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("etag", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Etag { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes after the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "delete";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "DELETE";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/endpoints/[^/]+$",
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

                /// <summary>Gets details of a single Endpoint.</summary>
                /// <param name="name">
                /// Required. The name of the resource. For the required format, see the comment on the Endpoint.name
                /// field.
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets details of a single Endpoint.</summary>
                public class GetRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Endpoint>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the resource. For the required format, see the comment on the
                    /// Endpoint.name field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "get";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/endpoints/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists Endpoints in a given project and location.</summary>
                /// <param name="parent">
                /// Required. The name of the parent resource. For the required format, see the comment on the
                /// Endpoint.name field. Additionally, you can perform an aggregated list operation by specifying a
                /// value with the following format: * projects/{project}/locations/-
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists Endpoints in a given project and location.</summary>
                public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ListEndpointsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the parent resource. For the required format, see the comment on the
                    /// Endpoint.name field. Additionally, you can perform an aggregated list operation by specifying a
                    /// value with the following format: * projects/{project}/locations/-
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Filtering results. This field is currently not supported, its value will be ignored if
                    /// passed.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Hint for how to order the results</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Requested page size. Server may return fewer items than requested. If unspecified,
                    /// server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. A page token, received from a previous `ListEndpoints` call. This should be provided
                    /// to retrieve the subsequent page. This field is currently not supported, its value will be
                    /// ignored if passed.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/endpoints";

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

                /// <summary>Updates the parameters of a single Endpoint.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Output only. Identifier. The name of the endpoint resource with the format: *
                /// projects/{project}/locations/{region}/endpoints/{endpoint_id} where the endpoint ID segment should
                /// satisfy the regex expression `[a-z0-9-]+`. For more details see https://google.aip.dev/122. The
                /// prefix of the endpoint resource name is the name of the parent resource: *
                /// projects/{project}/locations/{region}
                /// </param>
                public virtual PatchRequest Patch(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Endpoint body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates the parameters of a single Endpoint.</summary>
                public class PatchRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Endpoint body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Output only. Identifier. The name of the endpoint resource with the format: *
                    /// projects/{project}/locations/{region}/endpoints/{endpoint_id} where the endpoint ID segment
                    /// should satisfy the regex expression `[a-z0-9-]+`. For more details see
                    /// https://google.aip.dev/122. The prefix of the endpoint resource name is the name of the parent
                    /// resource: * projects/{project}/locations/{region}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, update succeeds even if endpoint is not found. In that case, a new
                    /// endpoint is created and `update_mask` is ignored.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("allowMissing", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> AllowMissing { get; set; }

                    /// <summary>
                    /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if
                    /// you must retry your request, the server ignores the request if it has already been completed.
                    /// The server guarantees that for at least 60 minutes since the first request. For example,
                    /// consider a situation where you make an initial request and the request times out. If you make
                    /// the request again with the same request ID, the server can check if the original operation with
                    /// the same request ID was received, and if so, ignores the second request. This prevents clients
                    /// from accidentally creating duplicate commitments. The request ID must be a valid UUID with the
                    /// exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("requestId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RequestId { get; set; }

                    /// <summary>
                    /// Optional. Field mask is used to specify the fields to be overwritten in the Endpoint resource by
                    /// the update. The fields specified in the update_mask are relative to the resource, not the full
                    /// request. A field will be overwritten if it is in the mask. If the user does not provide a mask
                    /// then all fields will be overwritten.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>
                    /// Optional. If set, the backend validates the request, but doesn't actually execute it.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("validateOnly", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> ValidateOnly { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Endpoint Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/endpoints/[^/]+$",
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
                public virtual CancelRequest Cancel(Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.CancelOperationRequest body, string name)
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
                public class CancelRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Empty>
                {
                    /// <summary>Constructs a new Cancel request.</summary>
                    public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.CancelOperationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>The name of the operation resource to be cancelled.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.CancelOperationRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "cancel";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+name}:cancel";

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
                public class DeleteRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Empty>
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
                    public override string RestPath => "v1alpha/{+name}";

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
                public class GetRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.Operation>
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
                    public override string RestPath => "v1alpha/{+name}";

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
                public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ListOperationsResponse>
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
                    public override string RestPath => "v1alpha/{+name}/operations";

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

            /// <summary>Gets the SupportedDatabaseFlags resource.</summary>
            public virtual SupportedDatabaseFlagsResource SupportedDatabaseFlags { get; }

            /// <summary>The "supportedDatabaseFlags" collection of methods.</summary>
            public class SupportedDatabaseFlagsResource
            {
                private const string Resource = "supportedDatabaseFlags";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public SupportedDatabaseFlagsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Lists SupportedDatabaseFlags for a given project and location.</summary>
                /// <param name="parent">
                /// Required. The name of the parent resource. The required format is: *
                /// projects/{project}/locations/{location} Regardless of the parent specified here, as long it is
                /// contains a valid project and location, the service will return a static list of supported flags
                /// resources. Note that we do not yet support region-specific flags.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists SupportedDatabaseFlags for a given project and location.</summary>
                public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.ListSupportedDatabaseFlagsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the parent resource. The required format is: *
                    /// projects/{project}/locations/{location} Regardless of the parent specified here, as long it is
                    /// contains a valid project and location, the service will return a static list of supported flags
                    /// resources. Note that we do not yet support region-specific flags.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Requested page size. Server may return fewer items than requested. If unspecified, server will
                    /// pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>A token identifying a page of results the server should return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// Optional. The scope for which supported flags are requested. If not specified, default is
                    /// DATABASE.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("scope", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<ScopeEnum> Scope { get; set; }

                    /// <summary>
                    /// Optional. The scope for which supported flags are requested. If not specified, default is
                    /// DATABASE.
                    /// </summary>
                    public enum ScopeEnum
                    {
                        /// <summary>The scope of the flag is not specified. Default is DATABASE.</summary>
                        [Google.Apis.Util.StringValueAttribute("SCOPE_UNSPECIFIED")]
                        SCOPEUNSPECIFIED = 0,

                        /// <summary>The flag is a database flag.</summary>
                        [Google.Apis.Util.StringValueAttribute("DATABASE")]
                        DATABASE = 1,

                        /// <summary>The flag is a connection pool flag.</summary>
                        [Google.Apis.Util.StringValueAttribute("CONNECTION_POOL")]
                        CONNECTIONPOOL = 2,
                    }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1alpha/{+parent}/supportedDatabaseFlags";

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
                        RequestParameters.Add("scope", new Google.Apis.Discovery.Parameter
                        {
                            Name = "scope",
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
            public class GetRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.GoogleCloudLocationLocation>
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
                public override string RestPath => "v1alpha/{+name}";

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
            public class ListRequest : CloudAlloyDBAdminBaseServiceRequest<Google.Apis.CloudAlloyDBAdmin.v1alpha.Data.GoogleCloudLocationListLocationsResponse>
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
                public override string RestPath => "v1alpha/{+name}/locations";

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
namespace Google.Apis.CloudAlloyDBAdmin.v1alpha.Data
{
    /// <summary>AuthorizedNetwork contains metadata for an authorized network.</summary>
    public class AuthorizedNetwork : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>CIDR range for one authorzied network of the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cidrRange")]
        public virtual string CidrRange { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for autoscaling.</summary>
    public class AutoScalingConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Policy for the MIG autoscaler.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policy")]
        public virtual Policy Policy { get; set; }

        /// <summary>Optional list of schedules for the MIG autoscaler. If not set, no schedules are created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schedules")]
        public virtual System.Collections.Generic.IList<Schedule> Schedules { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message describing the user-specified automated backup policy. All fields in the automated backup policy are
    /// optional. Defaults for each field are provided if they are not set.
    /// </summary>
    public class AutomatedBackupPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The length of the time window during which a backup can be taken. If a backup does not succeed within this
        /// time window, it will be canceled and considered failed. The backup window must be at least 5 minutes long.
        /// There is no upper bound on the window. If not set, it defaults to 1 hour.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupWindow")]
        public virtual object BackupWindow { get; set; }

        /// <summary>
        /// Whether automated backups are enabled. Automated backups are disabled by default; if not set, defaults to
        /// false. Must be explicitly set to true to enable automated backups.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// Optional. The encryption config can be specified to encrypt the backups with a customer-managed encryption
        /// key (CMEK). When this field is not specified, the backup will use the cluster's encryption config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionConfig")]
        public virtual EncryptionConfig EncryptionConfig { get; set; }

        /// <summary>Labels to apply to backups created using this configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// The location where the backup will be stored. Currently, the only supported option is to store the backup in
        /// the same region as the cluster. If empty, defaults to the region of the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>Quantity-based Backup retention policy to retain recent backups.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quantityBasedRetention")]
        public virtual QuantityBasedRetention QuantityBasedRetention { get; set; }

        /// <summary>Time-based Backup retention policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeBasedRetention")]
        public virtual TimeBasedRetention TimeBasedRetention { get; set; }

        /// <summary>Weekly schedule for the Backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("weeklySchedule")]
        public virtual WeeklySchedule WeeklySchedule { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing Backup object</summary>
    public class Backup : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Annotations to allow client tools to store small amount of arbitrary data. This is distinct from labels.
        /// https://google.aip.dev/128
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>
        /// Output only. Set to true if the cluster corresponding to this backup is deleted. This field is only
        /// populated for when using the BACKUP_VIEW_CLUSTER_DELETED view.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterDeleted")]
        public virtual System.Nullable<bool> ClusterDeleted { get; set; }

        /// <summary>
        /// Required. The full resource name of the backup source cluster (e.g.,
        /// projects/{project}/locations/{region}/clusters/{cluster_id}).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterName")]
        public virtual string ClusterName { get; set; }

        /// <summary>
        /// Output only. The system-generated UID of the cluster which was used to create this resource.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterUid")]
        public virtual string ClusterUid { get; set; }

        private string _createCompletionTimeRaw;

        private object _createCompletionTime;

        /// <summary>Output only. Timestamp when the resource finished being created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createCompletionTime")]
        public virtual string CreateCompletionTimeRaw
        {
            get => _createCompletionTimeRaw;
            set
            {
                _createCompletionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _createCompletionTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreateCompletionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreateCompletionTimeDateTimeOffset instead.")]
        public virtual object CreateCompletionTime
        {
            get => _createCompletionTime;
            set
            {
                _createCompletionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _createCompletionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="CreateCompletionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreateCompletionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreateCompletionTimeRaw);
            set => CreateCompletionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Create time stamp</summary>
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
        /// Output only. The database engine major version of the cluster this backup was created from. Any restored
        /// cluster created from this backup will have the same database version.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseVersion")]
        public virtual string DatabaseVersion { get; set; }

        private string _deleteTimeRaw;

        private object _deleteTime;

        /// <summary>Output only. Delete time stamp</summary>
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

        /// <summary>User-provided description of the backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>User-settable and human-readable display name for the Backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. Deprecated: Use `express_config` instead. Output only. The edition of the cluster this backup
        /// was created from. Any restored cluster created from this backup will have the same edition.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edition")]
        public virtual string Edition { get; set; }

        /// <summary>
        /// Optional. The encryption config can be specified to encrypt the backup with a customer-managed encryption
        /// key (CMEK). When this field is not specified, the backup will then use default encryption scheme to protect
        /// the user data.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionConfig")]
        public virtual EncryptionConfig EncryptionConfig { get; set; }

        /// <summary>Output only. The encryption information for the backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionInfo")]
        public virtual EncryptionInfo EncryptionInfo { get; set; }

        /// <summary>For Resource freshness validation (https://google.aip.dev/154)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Output only. The QuantityBasedExpiry of the backup, specified by the backup's retention policy. Once the
        /// expiry quantity is over retention, the backup is eligible to be garbage collected.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expiryQuantity")]
        public virtual QuantityBasedExpiry ExpiryQuantity { get; set; }

        private string _expiryTimeRaw;

        private object _expiryTime;

        /// <summary>
        /// Output only. The time at which after the backup is eligible to be garbage collected. It is the duration
        /// specified by the backup's retention policy, added to the backup's create_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expiryTime")]
        public virtual string ExpiryTimeRaw
        {
            get => _expiryTimeRaw;
            set
            {
                _expiryTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _expiryTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExpiryTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExpiryTimeDateTimeOffset instead.")]
        public virtual object ExpiryTime
        {
            get => _expiryTime;
            set
            {
                _expiryTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _expiryTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ExpiryTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExpiryTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExpiryTimeRaw);
            set => ExpiryTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. The Express configuration of the cluster this backup was created from. Any restored cluster
        /// created from this backup will have the same Express configuration.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expressConfig")]
        public virtual ExpressConfig ExpressConfig { get; set; }

        /// <summary>Labels as key value pairs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Output only. The name of the backup resource with the format: *
        /// projects/{project}/locations/{region}/backups/{backup_id} where the cluster and backup ID segments should
        /// satisfy the regex expression `[a-z]([a-z0-9-]{0,61}[a-z0-9])?`, e.g. 1-63 characters of lowercase letters,
        /// numbers, and dashes, starting with a letter, and ending with a letter or number. For more details see
        /// https://google.aip.dev/122. The prefix of the backup resource name is the name of the parent resource: *
        /// projects/{project}/locations/{region}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Reconciling (https://google.aip.dev/128#reconciliation), if true, indicates that the service is
        /// actively updating the resource. This can happen due to user-triggered updates or system actions like
        /// failover or maintenance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzi")]
        public virtual System.Nullable<bool> SatisfiesPzi { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzs")]
        public virtual System.Nullable<bool> SatisfiesPzs { get; set; }

        /// <summary>Output only. The size of the backup in bytes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sizeBytes")]
        public virtual System.Nullable<long> SizeBytes { get; set; }

        /// <summary>Output only. The current state of the backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Optional. Input only. Immutable. Tag keys/values directly bound to this resource. For example:
        /// ```
        /// "123/environment": "production", "123/costCenter": "marketing"
        /// ```
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IDictionary<string, string> Tags { get; set; }

        /// <summary>The backup type, which suggests the trigger for the backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>
        /// Output only. The system-generated UID of the resource. The UID is assigned when the resource is created, and
        /// it is retained until it is deleted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>
        /// Output only. Update time stamp Users should not infer any meaning from this field. Its value is generally
        /// unrelated to the timing of the backup creation operation.
        /// </summary>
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

    /// <summary>Message describing a BackupDrBackupSource.</summary>
    public class BackupDrBackupSource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The name of the backup resource with the format: *
        /// projects/{project}/locations/{location}/backupVaults/{backupvault_id}/dataSources/{datasource_id}/backups/{backup_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backup")]
        public virtual string Backup { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information about a single window when BackupDR was enabled for this cluster.</summary>
    public class BackupDrEnabledWindow : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether automated backup was previously enabled prior to enabling BackupDR protection for this cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("automatedBackupPreviouslyEnabled")]
        public virtual System.Nullable<bool> AutomatedBackupPreviouslyEnabled { get; set; }

        /// <summary>
        /// The BackupPlanAssociation resource that was used to enable BackupDR protection for this cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupPlanAssociation")]
        public virtual string BackupPlanAssociation { get; set; }

        /// <summary>
        /// The retention set for the continuous backup that was previously enabled prior to enabling BackupDR
        /// protection for this cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("continuousBackupPreviousRecoveryWindowDays")]
        public virtual System.Nullable<int> ContinuousBackupPreviousRecoveryWindowDays { get; set; }

        /// <summary>
        /// Whether continuous backup was previously enabled prior to enabling BackupDR protection for this cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("continuousBackupPreviouslyEnabled")]
        public virtual System.Nullable<bool> ContinuousBackupPreviouslyEnabled { get; set; }

        private string _continuousBackupPreviouslyEnabledTimeRaw;

        private object _continuousBackupPreviouslyEnabledTime;

        /// <summary>
        /// The time when continuous backup was previously enabled prior to enabling BackupDR protection for this
        /// cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("continuousBackupPreviouslyEnabledTime")]
        public virtual string ContinuousBackupPreviouslyEnabledTimeRaw
        {
            get => _continuousBackupPreviouslyEnabledTimeRaw;
            set
            {
                _continuousBackupPreviouslyEnabledTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _continuousBackupPreviouslyEnabledTimeRaw = value;
            }
        }

        /// <summary>
        /// <seealso cref="object"/> representation of <see cref="ContinuousBackupPreviouslyEnabledTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ContinuousBackupPreviouslyEnabledTimeDateTimeOffset instead.")]
        public virtual object ContinuousBackupPreviouslyEnabledTime
        {
            get => _continuousBackupPreviouslyEnabledTime;
            set
            {
                _continuousBackupPreviouslyEnabledTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _continuousBackupPreviouslyEnabledTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of
        /// <see cref="ContinuousBackupPreviouslyEnabledTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ContinuousBackupPreviouslyEnabledTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ContinuousBackupPreviouslyEnabledTimeRaw);
            set => ContinuousBackupPreviouslyEnabledTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The DataSource resource that represents the cluster in BackupDR.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataSource")]
        public virtual string DataSource { get; set; }

        private string _disabledTimeRaw;

        private object _disabledTime;

        /// <summary>
        /// Time when the BackupDR protection for this cluster was disabled. This field will be empty if this BackupDR
        /// window is the `current_window`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabledTime")]
        public virtual string DisabledTimeRaw
        {
            get => _disabledTimeRaw;
            set
            {
                _disabledTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _disabledTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DisabledTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DisabledTimeDateTimeOffset instead.")]
        public virtual object DisabledTime
        {
            get => _disabledTime;
            set
            {
                _disabledTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _disabledTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="DisabledTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DisabledTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DisabledTimeRaw);
            set => DisabledTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _enabledTimeRaw;

        private object _enabledTime;

        /// <summary>Time when the BackupDR protection for this cluster was enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabledTime")]
        public virtual string EnabledTimeRaw
        {
            get => _enabledTimeRaw;
            set
            {
                _enabledTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _enabledTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="EnabledTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use EnabledTimeDateTimeOffset instead.")]
        public virtual object EnabledTime
        {
            get => _enabledTime;
            set
            {
                _enabledTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _enabledTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="EnabledTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? EnabledTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(EnabledTimeRaw);
            set => EnabledTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The retention period for logs generated by BackupDR for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("logRetentionPeriod")]
        public virtual object LogRetentionPeriod { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information about BackupDR protection for this cluster.</summary>
    public class BackupDrInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The current BackupDR configuration for this cluster. If BackupDR protection is not enabled for this cluster,
        /// this field will be empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentWindow")]
        public virtual BackupDrEnabledWindow CurrentWindow { get; set; }

        /// <summary>
        /// Windows during which BackupDR was enabled for this cluster, along with associated configuration for that
        /// window. These are used to determine points-in-time for which restores can be performed. The windows are
        /// ordered with the most recent window last. Windows are mutally exclusive. Windows which closed more than 1
        /// year ago will be removed from this list.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("previousWindows")]
        public virtual System.Collections.Generic.IList<BackupDrEnabledWindow> PreviousWindows { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing a BackupDrPitrSource.</summary>
    public class BackupDrPitrSource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The name of the backup resource with the format: *
        /// projects/{project}/locations/{location}/backupVaults/{backupvault_id}/dataSources/{datasource_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataSource")]
        public virtual string DataSource { get; set; }

        private string _pointInTimeRaw;

        private object _pointInTime;

        /// <summary>Required. The point in time to restore to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pointInTime")]
        public virtual string PointInTimeRaw
        {
            get => _pointInTimeRaw;
            set
            {
                _pointInTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _pointInTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="PointInTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use PointInTimeDateTimeOffset instead.")]
        public virtual object PointInTime
        {
            get => _pointInTime;
            set
            {
                _pointInTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _pointInTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="PointInTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? PointInTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(PointInTimeRaw);
            set => PointInTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing a BackupSource.</summary>
    public class BackupSource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The name of the backup resource with the format: *
        /// projects/{project}/locations/{region}/backups/{backup_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupName")]
        public virtual string BackupName { get; set; }

        /// <summary>
        /// Output only. The system-generated UID of the backup which was used to create this resource. The UID is
        /// generated when the backup is created, and it is retained until the backup is deleted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupUid")]
        public virtual string BackupUid { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The request message for Operations.CancelOperation.</summary>
    public class CancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Certificate Authority (CA) information for the cluster.</summary>
    public class CertificateAuthorityInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The PEM-encoded root CA certificate of the cluster. Save this to a file (conventionally
        /// `root.crt`) and point the PostgreSQL client at it to authenticate by connecting with `sslmode=verify-full`
        /// or `sslmode=verify-ca`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("rootCaCert")]
        public virtual string RootCaCert { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Client connection configuration</summary>
    public class ClientConnectionConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Configuration to enforce connectors only (ex: AuthProxy) connections to the database.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requireConnectors")]
        public virtual System.Nullable<bool> RequireConnectors { get; set; }

        /// <summary>Optional. SSL configuration option for this instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslConfig")]
        public virtual SslConfig SslConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Operation metadata returned by the CLH during resource state reconciliation.</summary>
    public class CloudControl2SharedOperationsReconciliationOperationMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>DEPRECATED. Use exclusive_action instead.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deleteResource")]
        public virtual System.Nullable<bool> DeleteResource { get; set; }

        /// <summary>Excluisive action returned by the CLH.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exclusiveAction")]
        public virtual string ExclusiveAction { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The source CloudSQL backup resource.</summary>
    public class CloudSQLBackupRunSource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The CloudSQL backup run ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupRunId")]
        public virtual System.Nullable<long> BackupRunId { get; set; }

        /// <summary>Required. The CloudSQL instance ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceId")]
        public virtual string InstanceId { get; set; }

        /// <summary>
        /// The project ID of the source CloudSQL instance. This should be the same as the AlloyDB cluster's project.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("project")]
        public virtual string Project { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A cluster is a collection of regional AlloyDB resources. It can include a primary instance and one or more read
    /// pool instances. All cluster resources share a storage layer, which scales as needed.
    /// </summary>
    public class Cluster : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Annotations to allow client tools to store small amount of arbitrary data. This is distinct from labels.
        /// https://google.aip.dev/128
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>
        /// The automated backup policy for this cluster. Automated backups are disabled by default and must be
        /// explicitly enabled by setting `enabled` to true. If no policy is provided then the default policy (with
        /// `enabled` set to false) will be used. When enabled with default settings on a supported cluster, the policy
        /// takes one backup a day, has a backup window of 1 hour, and retains backups for 14 days. For more information
        /// on the defaults, consult the documentation for the message type.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("automatedBackupPolicy")]
        public virtual AutomatedBackupPolicy AutomatedBackupPolicy { get; set; }

        /// <summary>Output only. Cluster created from backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupSource")]
        public virtual BackupSource BackupSource { get; set; }

        /// <summary>Output only. Cluster created from a BackupDR backup.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrBackupSource")]
        public virtual BackupDrBackupSource BackupdrBackupSource { get; set; }

        /// <summary>Output only. Output only information about BackupDR protection for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrInfo")]
        public virtual BackupDrInfo BackupdrInfo { get; set; }

        /// <summary>Output only. Certificate Authority (CA) information for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificateAuthorityInfo")]
        public virtual CertificateAuthorityInfo CertificateAuthorityInfo { get; set; }

        /// <summary>Output only. Cluster created from CloudSQL snapshot.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudsqlBackupRunSource")]
        public virtual CloudSQLBackupRunSource CloudsqlBackupRunSource { get; set; }

        /// <summary>
        /// Output only. The type of the cluster. This is an output-only field and it's populated at the Cluster
        /// creation time or the Cluster promotion time. The cluster type is determined by which RPC was used to create
        /// the cluster (i.e. `CreateCluster` vs. `CreateSecondaryCluster`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterType")]
        public virtual string ClusterType { get; set; }

        /// <summary>Optional. Continuous backup configuration for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("continuousBackupConfig")]
        public virtual ContinuousBackupConfig ContinuousBackupConfig { get; set; }

        /// <summary>Output only. Continuous backup properties for this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("continuousBackupInfo")]
        public virtual ContinuousBackupInfo ContinuousBackupInfo { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Create time stamp</summary>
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
        /// Optional. The database engine major version. This is an optional field and it is populated at the Cluster
        /// creation time. If a database version is not supplied at cluster creation time, then a default database
        /// version will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseVersion")]
        public virtual string DatabaseVersion { get; set; }

        /// <summary>Optional. Configuration for Dataplex integration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataplexConfig")]
        public virtual DataplexConfig DataplexConfig { get; set; }

        private string _deleteTimeRaw;

        private object _deleteTime;

        /// <summary>Output only. Delete time stamp</summary>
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

        /// <summary>User-settable and human-readable display name for the Cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Optional. Deprecated: Use `express_config` instead. Edition of the cluster. If left unspecified, the cluster
        /// behaves as `EDITION_ALLOYDB`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edition")]
        public virtual string Edition { get; set; }

        /// <summary>
        /// Optional. The encryption config can be specified to encrypt the data disks and other persistent data
        /// resources of a cluster with a customer-managed encryption key (CMEK). When this field is not specified, the
        /// cluster will then use default encryption scheme to protect the user data.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionConfig")]
        public virtual EncryptionConfig EncryptionConfig { get; set; }

        /// <summary>Output only. The encryption information for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionInfo")]
        public virtual EncryptionInfo EncryptionInfo { get; set; }

        /// <summary>For Resource freshness validation (https://google.aip.dev/154)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Optional. Configuration that allows the customer to create an AlloyDB Express cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expressConfig")]
        public virtual ExpressConfig ExpressConfig { get; set; }

        /// <summary>Optional. Deprecated and unused. This field will be removed in the near future.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("geminiConfig")]
        public virtual GeminiClusterConfig GeminiConfig { get; set; }

        /// <summary>
        /// Input only. Initial user to setup during cluster creation. Required. If used in `RestoreCluster` this is
        /// ignored.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialUser")]
        public virtual UserPassword InitialUser { get; set; }

        /// <summary>Labels as key value pairs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>
        /// Output only. The maintenance schedule for the cluster, generated for a specific rollout if a maintenance
        /// window is set.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceSchedule")]
        public virtual MaintenanceSchedule MaintenanceSchedule { get; set; }

        /// <summary>Optional. The maintenance update policy determines when to allow or deny updates.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceUpdatePolicy")]
        public virtual MaintenanceUpdatePolicy MaintenanceUpdatePolicy { get; set; }

        /// <summary>
        /// Input only. Policy to use to automatically select the maintenance version to which to update the cluster's
        /// instances.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceVersionSelectionPolicy")]
        public virtual string MaintenanceVersionSelectionPolicy { get; set; }

        /// <summary>Output only. Cluster created via DMS migration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("migrationSource")]
        public virtual MigrationSource MigrationSource { get; set; }

        /// <summary>
        /// Output only. The name of the cluster resource with the format: *
        /// projects/{project}/locations/{region}/clusters/{cluster_id} where the cluster ID segment should satisfy the
        /// regex expression `[a-z0-9-]+`. For more details see https://google.aip.dev/122. The prefix of the cluster
        /// resource name is the name of the parent resource: * projects/{project}/locations/{region}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Required. The resource link for the VPC network in which cluster resources are created and from which they
        /// are accessible via Private IP. The network must belong to the same project as the cluster. It is specified
        /// in the form: `projects/{project}/global/networks/{network_id}`. This is required to create a cluster.
        /// Deprecated, use network_config.network instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Optional.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkConfig")]
        public virtual NetworkConfig NetworkConfig { get; set; }

        /// <summary>Output only. Cross Region replication config specific to PRIMARY cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryConfig")]
        public virtual PrimaryConfig PrimaryConfig { get; set; }

        /// <summary>Optional. The configuration for Private Service Connect (PSC) for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscConfig")]
        public virtual PscConfig PscConfig { get; set; }

        /// <summary>
        /// Output only. Reconciling (https://google.aip.dev/128#reconciliation). Set to true if the current state of
        /// Cluster does not match the user's intended state, and the service is actively updating the resource to
        /// reconcile them. This can happen due to user-triggered updates or system actions like failover or
        /// maintenance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzi")]
        public virtual System.Nullable<bool> SatisfiesPzi { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzs")]
        public virtual System.Nullable<bool> SatisfiesPzs { get; set; }

        /// <summary>Cross Region replication config specific to SECONDARY cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secondaryConfig")]
        public virtual SecondaryConfig SecondaryConfig { get; set; }

        /// <summary>
        /// Output only. AlloyDB per-cluster service account. This service account is created per-cluster per-project,
        /// and is different from the per-project service account. The per-cluster service account naming format is
        /// subject to change.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccountEmail")]
        public virtual string ServiceAccountEmail { get; set; }

        /// <summary>SSL configuration for this AlloyDB cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslConfig")]
        public virtual SslConfig SslConfig { get; set; }

        /// <summary>Output only. The current serving state of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Optional. Subscription type of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subscriptionType")]
        public virtual string SubscriptionType { get; set; }

        /// <summary>
        /// Optional. Input only. Immutable. Tag keys/values directly bound to this resource. For example:
        /// ```
        /// "123/environment": "production", "123/costCenter": "marketing"
        /// ```
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IDictionary<string, string> Tags { get; set; }

        /// <summary>Output only. Metadata for free trial clusters</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trialMetadata")]
        public virtual TrialMetadata TrialMetadata { get; set; }

        /// <summary>
        /// Output only. The system-generated UID of the resource. The UID is assigned when the resource is created, and
        /// it is retained until it is deleted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Update time stamp</summary>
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

    /// <summary>Upgrade details of a cluster. This cluster can be primary or secondary.</summary>
    public class ClusterUpgradeDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Cluster type which can either be primary or secondary.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterType")]
        public virtual string ClusterType { get; set; }

        /// <summary>
        /// Database version of the cluster after the upgrade operation. This will be the target version if the upgrade
        /// was successful otherwise it remains the same as that before the upgrade operation.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseVersion")]
        public virtual string DatabaseVersion { get; set; }

        /// <summary>Upgrade details of the instances directly associated with this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceUpgradeDetails")]
        public virtual System.Collections.Generic.IList<InstanceUpgradeDetails> InstanceUpgradeDetails { get; set; }

        /// <summary>Normalized name of the cluster</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Array containing stage info associated with this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stageInfo")]
        public virtual System.Collections.Generic.IList<StageInfo> StageInfo { get; set; }

        /// <summary>Upgrade status of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeStatus")]
        public virtual string UpgradeStatus { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ConnectionInfo singleton resource. https://google.aip.dev/156</summary>
    public class ConnectionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The unique ID of the Instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceUid")]
        public virtual string InstanceUid { get; set; }

        /// <summary>
        /// Output only. The private network IP address for the Instance. This is the default IP for the instance and is
        /// always created (even if enable_public_ip is set). This is the connection endpoint for an end-user
        /// application.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// The name of the ConnectionInfo singleton resource, e.g.:
        /// projects/{project}/locations/{location}/clusters/*/instances/*/connectionInfo This field currently has no
        /// semantic meaning.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. The pem-encoded chain that may be used to verify the X.509 certificate. Expected to be in
        /// issuer-to-root order according to RFC 5246.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pemCertificateChain")]
        public virtual System.Collections.Generic.IList<string> PemCertificateChain { get; set; }

        /// <summary>Output only. Specifies the DNS name to use with PSC service automation for the Instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscAutoDnsName")]
        public virtual string PscAutoDnsName { get; set; }

        /// <summary>Output only. The DNS name to use with PSC for the Instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscDnsName")]
        public virtual string PscDnsName { get; set; }

        /// <summary>
        /// Output only. The public IP addresses for the Instance. This is available ONLY when enable_public_ip is set.
        /// This is the connection endpoint for an end-user application.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicIpAddress")]
        public virtual string PublicIpAddress { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for Managed Connection Pool (MCP).</summary>
    public class ConnectionPoolConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The number of running AuthProxy poolers per instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authproxyPoolerCount")]
        public virtual System.Nullable<int> AuthproxyPoolerCount { get; set; }

        /// <summary>Optional. The scaling type of the AuthProxy pooler.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authproxyPoolerScalingType")]
        public virtual string AuthproxyPoolerScalingType { get; set; }

        /// <summary>Optional. Whether to enable Managed Connection Pool (MCP).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Optional. Connection Pool flags, as a list of "key": "value" pairs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flags")]
        public virtual System.Collections.Generic.IDictionary<string, string> Flags { get; set; }

        /// <summary>Output only. The number of running poolers per instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("poolerCount")]
        public virtual System.Nullable<int> PoolerCount { get; set; }

        /// <summary>Optional. The scaling type of the regular pooler.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("poolerScalingType")]
        public virtual string PoolerScalingType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Connections count policy for the autoscaler.</summary>
    public class ConnectionsCount : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The target number of connections for the autoscaler to scale the instance to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetCount")]
        public virtual System.Nullable<long> TargetCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ContinuousBackupConfig describes the continuous backups recovery configurations of a cluster.</summary>
    public class ContinuousBackupConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether ContinuousBackup is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>
        /// The encryption config can be specified to encrypt the backups with a customer-managed encryption key (CMEK).
        /// When this field is not specified, the backup will use the cluster's encryption config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionConfig")]
        public virtual EncryptionConfig EncryptionConfig { get; set; }

        /// <summary>
        /// The number of days that are eligible to restore from using PITR. To support the entire recovery window,
        /// backups and logs are retained for one day more than the recovery window. If not set, defaults to 14 days.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recoveryWindowDays")]
        public virtual System.Nullable<int> RecoveryWindowDays { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>ContinuousBackupInfo describes the continuous backup properties of a cluster.</summary>
    public class ContinuousBackupInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _earliestRestorableTimeRaw;

        private object _earliestRestorableTime;

        /// <summary>
        /// Output only. The earliest restorable time that can be restored to. If continuous backups and recovery was
        /// recently enabled, the earliest restorable time is the creation time of the earliest eligible backup within
        /// this cluster's continuous backup recovery window. After a cluster has had continuous backups enabled for the
        /// duration of its recovery window, the earliest restorable time becomes "now minus the recovery window". For
        /// example, assuming a point in time recovery is attempted at 04/16/2025 3:23:00PM with a 14d recovery window,
        /// the earliest restorable time would be 04/02/2025 3:23:00PM. This field is only visible if the
        /// CLUSTER_VIEW_CONTINUOUS_BACKUP cluster view is provided.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("earliestRestorableTime")]
        public virtual string EarliestRestorableTimeRaw
        {
            get => _earliestRestorableTimeRaw;
            set
            {
                _earliestRestorableTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _earliestRestorableTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="EarliestRestorableTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use EarliestRestorableTimeDateTimeOffset instead.")]
        public virtual object EarliestRestorableTime
        {
            get => _earliestRestorableTime;
            set
            {
                _earliestRestorableTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _earliestRestorableTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="EarliestRestorableTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? EarliestRestorableTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(EarliestRestorableTimeRaw);
            set => EarliestRestorableTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _enabledTimeRaw;

        private object _enabledTime;

        /// <summary>
        /// Output only. When ContinuousBackup was most recently enabled. Set to null if ContinuousBackup is not
        /// enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabledTime")]
        public virtual string EnabledTimeRaw
        {
            get => _enabledTimeRaw;
            set
            {
                _enabledTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _enabledTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="EnabledTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use EnabledTimeDateTimeOffset instead.")]
        public virtual object EnabledTime
        {
            get => _enabledTime;
            set
            {
                _enabledTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _enabledTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="EnabledTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? EnabledTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(EnabledTimeRaw);
            set => EnabledTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. The encryption information for the WALs and backups required for ContinuousBackup.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionInfo")]
        public virtual EncryptionInfo EncryptionInfo { get; set; }

        /// <summary>Output only. Days of the week on which a continuous backup is taken.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schedule")]
        public virtual System.Collections.Generic.IList<string> Schedule { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing a ContinuousBackupSource.</summary>
    public class ContinuousBackupSource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The source cluster from which to restore. This cluster must have continuous backup enabled for
        /// this operation to succeed. For the required format, see the comment on the Cluster.name field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cluster")]
        public virtual string Cluster { get; set; }

        private string _pointInTimeRaw;

        private object _pointInTime;

        /// <summary>Required. The point in time to restore to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pointInTime")]
        public virtual string PointInTimeRaw
        {
            get => _pointInTimeRaw;
            set
            {
                _pointInTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _pointInTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="PointInTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use PointInTimeDateTimeOffset instead.")]
        public virtual object PointInTime
        {
            get => _pointInTime;
            set
            {
                _pointInTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _pointInTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="PointInTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? PointInTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(PointInTimeRaw);
            set => PointInTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CPU utilization policy for the autoscaler.</summary>
    public class CpuUtilization : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Target CPU utilization as a float between 0 and 1.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("utilizationTarget")]
        public virtual System.Nullable<float> UtilizationTarget { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Options for exporting data in CSV format.</summary>
    public class CsvExportOptions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Specifies the character that should appear before a data character that needs to be escaped. The
        /// default is the same as quote character. The value of this argument has to be a character in Hex ASCII Code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("escapeCharacter")]
        public virtual string EscapeCharacter { get; set; }

        /// <summary>
        /// Optional. Specifies the character that separates columns within each row (line) of the file. The default is
        /// comma. The value of this argument has to be a character in Hex ASCII Code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fieldDelimiter")]
        public virtual string FieldDelimiter { get; set; }

        /// <summary>
        /// Optional. Specifies the quoting character to be used when a data value is quoted. The default is
        /// double-quote. The value of this argument has to be a character in Hex ASCII Code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quoteCharacter")]
        public virtual string QuoteCharacter { get; set; }

        /// <summary>Required. The SELECT query used to extract the data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectQuery")]
        public virtual string SelectQuery { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Options for importing data in CSV format.</summary>
    public class CsvImportOptions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The columns to which CSV data is imported. If not specified, all columns of the database table are
        /// loaded with CSV data.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("columns")]
        public virtual System.Collections.Generic.IList<string> Columns { get; set; }

        /// <summary>
        /// Optional. Specifies the character that should appear before a data character that needs to be escaped. The
        /// default is same as quote character. The value of this argument has to be a character in Hex ASCII Code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("escapeCharacter")]
        public virtual string EscapeCharacter { get; set; }

        /// <summary>
        /// Optional. Specifies the character that separates columns within each row (line) of the file. The default is
        /// comma. The value of this argument has to be a character in Hex ASCII Code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fieldDelimiter")]
        public virtual string FieldDelimiter { get; set; }

        /// <summary>
        /// Optional. Specifies the quoting character to be used when a data value is quoted. The default is
        /// double-quote. The value of this argument has to be a character in Hex ASCII Code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quoteCharacter")]
        public virtual string QuoteCharacter { get; set; }

        /// <summary>Required. The database table to import CSV file into.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual string Table { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The DNS config for the endpoint, containing the DNS record name, type and targets.</summary>
    public class DNSConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The fully qualified domain name (FQDN) of the DNS record, e.g., ".location.alloydb-psa.goog".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsName")]
        public virtual string DnsName { get; set; }

        /// <summary>Output only. The type of the DNS record, e.g., "A", "AAAA", "CNAME".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsRecordType")]
        public virtual string DnsRecordType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for Dataplex integration.</summary>
    public class DataplexConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Dataplex is enabled by default for resources such as clusters and instances. This flag controls the
        /// integration of AlloyDB PG resources (like databases, schemas, and tables) with Dataplex."
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// DenyMaintenancePeriod definition. Excepting emergencies, maintenance will not be scheduled to start within this
    /// deny period. The start_date must be less than the end_date.
    /// </summary>
    public class DenyMaintenancePeriod : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Deny period end date. This can be: * A full date, with non-zero year, month and day values OR * A month and
        /// day value, with a zero year for recurring
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endDate")]
        public virtual GoogleTypeDate EndDate { get; set; }

        /// <summary>
        /// Deny period start date. This can be: * A full date, with non-zero year, month and day values OR * A month
        /// and day value, with a zero year for recurring
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startDate")]
        public virtual GoogleTypeDate StartDate { get; set; }

        /// <summary>
        /// Time in UTC when the deny period starts on start_date and ends on end_date. This can be: * Full time OR *
        /// All zeros for 00:00:00 UTC
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("time")]
        public virtual GoogleTypeTimeOfDay Time { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>DnsAutomationInfo contains information about the DNS automation for the instance.</summary>
    public class DnsAutomationInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The fully qualified domain name of the instance for DNS automation. Example:
        /// "...alloydb.goog.". Note: The AUDIT directive is intentionally omitted because this field contains sensitive
        /// network topology information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullyQualifiedDomainName")]
        public virtual string FullyQualifiedDomainName { get; set; }

        /// <summary>Output only. The state of the DNS automation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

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
    /// EncryptionConfig describes the encryption config of a cluster or a backup that is encrypted with a CMEK
    /// (customer-managed encryption key).
    /// </summary>
    public class EncryptionConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The fully-qualified resource name of the KMS key. Each Cloud KMS key is regionalized and has the following
        /// format: projects/[PROJECT]/locations/[REGION]/keyRings/[RING]/cryptoKeys/[KEY_NAME]
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kmsKeyName")]
        public virtual string KmsKeyName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>EncryptionInfo describes the encryption information of a cluster or a backup.</summary>
    public class EncryptionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Type of encryption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionType")]
        public virtual string EncryptionType { get; set; }

        /// <summary>
        /// Output only. Cloud KMS key versions that are being used to protect the database or the backup.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kmsKeyVersions")]
        public virtual System.Collections.Generic.IList<string> KmsKeyVersions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Endpoint resource.</summary>
    public class Endpoint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Annotations to allow client tools to store small amount of arbitrary data. This is distinct from
        /// labels. https://google.aip.dev/128
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Create time stamp</summary>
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

        /// <summary>Output only. Delete time stamp</summary>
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

        /// <summary>Optional. User-settable and human-readable display name for the Endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. The DNS config for the endpoint. Each endpoint is associated with a specific DNS name and the
        /// DNS type. The DNS targets are the IP addresses of the target instances. The dns_type is the type of the DNS
        /// record, eg. Type "A" or Type "CNAME". This field is not configurable by the user, and it is updated when
        /// user specifies the target instances.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsConfig")]
        public virtual DNSConfig DnsConfig { get; set; }

        /// <summary>
        /// Output only. The effective target instances that the endpoint is associated with. This is a list of target
        /// instance names, e.g.
        /// projects/{project_number}/locations/{location}/clusters/{cluster_id}/instances/{instance_id} For write
        /// endpoint, there is only one effective target instance which has to be a primary instance. Effective target
        /// instances are only different from target instances after a switchover or cross-region failover operation.
        /// Otherwise, effective_target_instances are the same as target_instances. Note that after a cross-region
        /// failover operation, the effective_target_instances can be stale until the operation to update the endpoint
        /// is complete.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveTargetInstances")]
        public virtual System.Collections.Generic.IList<string> EffectiveTargetInstances { get; set; }

        /// <summary>Required. Immutable. The type of the endpoint, either write or read.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpointType")]
        public virtual string EndpointType { get; set; }

        /// <summary>For Resource freshness validation (https://google.aip.dev/154)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Output only. Identifier. The name of the endpoint resource with the format: *
        /// projects/{project}/locations/{region}/endpoints/{endpoint_id} where the endpoint ID segment should satisfy
        /// the regex expression `[a-z0-9-]+`. For more details see https://google.aip.dev/122. The prefix of the
        /// endpoint resource name is the name of the parent resource: * projects/{project}/locations/{region}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Reconciling (https://google.aip.dev/128#reconciliation). Set to true if the current state of
        /// Endpoint does not match the user's intended state, and the service is actively updating the Endpoint to
        /// reconcile them. This can happen due to user-triggered updates or system actions like failover or
        /// maintenance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Output only. The state of the endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Required. The names of the target instances for the endpoint, should be of format
        /// projects/{project}/locations/{region}/clusters/{cluster}/instances/{instance}. For write endpoint, there is
        /// only one target instance which has to be a primary instance. For read endpoint, there can be multiple target
        /// instances which can be read or secondary instances. After a cross-region failover or switchover operation,
        /// the endpoint will be associated with a different target instance. This change will be reflected in the
        /// effective_target_instances field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetInstances")]
        public virtual System.Collections.Generic.IList<string> TargetInstances { get; set; }

        /// <summary>
        /// Output only. The system-generated UID of the resource. The UID is assigned when the resource is created, and
        /// it is retained until it is deleted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Update time stamp</summary>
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

    /// <summary>Export cluster request.</summary>
    public class ExportClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Options for exporting data in CSV format. Required field to be set for CSV file type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("csvExportOptions")]
        public virtual CsvExportOptions CsvExportOptions { get; set; }

        /// <summary>
        /// Required. Name of the database where the export command will be executed. Note - Value provided should be
        /// the same as expected from `SELECT current_database();` and NOT as a resource reference.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>Required. Option to export data to cloud storage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsDestination")]
        public virtual GcsDestination GcsDestination { get; set; }

        /// <summary>Options for exporting data in SQL format. Required field to be set for SQL file type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlExportOptions")]
        public virtual SqlExportOptions SqlExportOptions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration that allows the user to create an AlloyDB Express cluster.</summary>
    public class ExpressConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether Express configuration is enabled for the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for triggering failover on an Instance</summary>
    public class FailoverInstanceRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if you must retry
        /// your request, the server ignores the request if it has already been completed. The server guarantees that
        /// for at least 60 minutes since the first request. For example, consider a situation where you make an initial
        /// request and the request times out. If you make the request again with the same request ID, the server can
        /// check if the original operation with the same request ID was received, and if so, ignores the second
        /// request. This prevents clients from accidentally creating duplicate commitments. The request ID must be a
        /// valid UUID with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Optional. If set, performs request validation, for example, permission checks and any other type of
        /// validation, but does not actually execute the create request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Instance level configuration parameters related to the Gemini Cloud Assist product.</summary>
    public class GCAInstanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Represents the GCA entitlement state of the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcaEntitlement")]
        public virtual string GcaEntitlement { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Destination for Export. Export will be done to cloud storage.</summary>
    public class GcsDestination : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The path to the file in Google Cloud Storage where the export will be stored. The URI is in the
        /// form `gs://bucketName/fileName`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Deprecated and unused. This message will be removed in the near future.</summary>
    public class GeminiClusterConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Deprecated and unused. This field will be removed in the near future.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entitled")]
        public virtual System.Nullable<bool> Entitled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Deprecated and unused. This message will be removed in the near future.</summary>
    public class GeminiInstanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Deprecated and unused. This field will be removed in the near future.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entitled")]
        public virtual System.Nullable<bool> Entitled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The response message for Locations.ListLocations.</summary>
    public class GoogleCloudLocationListLocationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of locations that matches the specified filter in the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<GoogleCloudLocationLocation> Locations { get; set; }

        /// <summary>The standard List next-page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A resource that represents a Google Cloud location.</summary>
    public class GoogleCloudLocationLocation : Google.Apis.Requests.IDirectResponseSchema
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
    /// Represents a whole or partial calendar date, such as a birthday. The time of day and time zone are either
    /// specified elsewhere or are insignificant. The date is relative to the Gregorian Calendar. This can represent one
    /// of the following: * A full date, with non-zero year, month, and day values. * A month and day, with a zero year
    /// (for example, an anniversary). * A year on its own, with a zero month and a zero day. * A year and month, with a
    /// zero day (for example, a credit card expiration date). Related types: * google.type.TimeOfDay *
    /// google.type.DateTime * google.protobuf.Timestamp
    /// </summary>
    public class GoogleTypeDate : Google.Apis.Requests.IDirectResponseSchema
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

    /// <summary>
    /// Represents a time of day. The date and time zone are either not significant or are specified elsewhere. An API
    /// may choose to allow leap seconds. Related types are google.type.Date and `google.protobuf.Timestamp`.
    /// </summary>
    public class GoogleTypeTimeOfDay : Google.Apis.Requests.IDirectResponseSchema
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

    /// <summary>Import cluster request.</summary>
    public class ImportClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Options for importing data in CSV format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("csvImportOptions")]
        public virtual CsvImportOptions CsvImportOptions { get; set; }

        /// <summary>
        /// Optional. Name of the database to which the import will be done. For import from SQL file, this is required
        /// only if the file does not specify a database. Note - Value provided should be the same as expected from
        /// `SELECT current_database();` and NOT as a resource reference.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>
        /// Required. The path to the file in Google Cloud Storage where the source file for import will be stored. The
        /// URI is in the form `gs://bucketName/fileName`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsUri")]
        public virtual string GcsUri { get; set; }

        /// <summary>Options for importing data in SQL format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlImportOptions")]
        public virtual SqlImportOptions SqlImportOptions { get; set; }

        /// <summary>
        /// Optional. Database user to be used for importing the data. Note - Value provided should be the same as
        /// expected from `SELECT current_user;` and NOT as a resource reference.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("user")]
        public virtual string User { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for triggering fault injection on an instance</summary>
    public class InjectFaultRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The type of fault to be injected in an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("faultType")]
        public virtual string FaultType { get; set; }

        /// <summary>
        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if you must retry
        /// your request, the server ignores the request if it has already been completed. The server guarantees that
        /// for at least 60 minutes since the first request. For example, consider a situation where you make an initial
        /// request and the request times out. If you make the request again with the same request ID, the server can
        /// check if the original operation with the same request ID was received, and if so, ignores the second
        /// request. This prevents clients from accidentally creating duplicate commitments. The request ID must be a
        /// valid UUID with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Optional. If set, performs request validation, for example, permission checks and any other type of
        /// validation, but does not actually execute the create request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// An Instance is a computing unit that an end customer can connect to. It's the main unit of computing resources
    /// in AlloyDB.
    /// </summary>
    public class Instance : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Specifies whether an instance needs to spin up. Once the instance is active, the activation policy
        /// can be updated to the `NEVER` to stop the instance. Likewise, the activation policy can be updated to
        /// `ALWAYS` to start the instance. There are restrictions around when an instance can/cannot be activated (for
        /// example, a read pool instance should be stopped before stopping primary etc.). Please refer to the API
        /// documentation for more details.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("activationPolicy")]
        public virtual string ActivationPolicy { get; set; }

        /// <summary>
        /// Annotations to allow client tools to store small amount of arbitrary data. This is distinct from labels.
        /// https://google.aip.dev/128
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotations")]
        public virtual System.Collections.Generic.IDictionary<string, string> Annotations { get; set; }

        /// <summary>
        /// Availability type of an Instance. If empty, defaults to REGIONAL for primary instances. For read pools,
        /// availability_type is always UNSPECIFIED. Instances in the read pools are evenly distributed across available
        /// zones within the region (i.e. read pools with more than one node will have a node in at least two zones).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availabilityType")]
        public virtual string AvailabilityType { get; set; }

        /// <summary>Optional. Client connection specific configurations</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientConnectionConfig")]
        public virtual ClientConnectionConfig ClientConnectionConfig { get; set; }

        /// <summary>Optional. The configuration for Managed Connection Pool (MCP).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionPoolConfig")]
        public virtual ConnectionPoolConfig ConnectionPoolConfig { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Create time stamp</summary>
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
        /// Optional. Controls whether the Data API is enabled for this instance. When enabled, this allows authorized
        /// users to connect to the instance from the public internet using the `executeSql` API, even for private IP
        /// instances. If this is not specified, the data API is enabled by default for Google internal services like
        /// AlloyDB Studio. Disable it explicitly to disallow Google internal services as well.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataApiAccess")]
        public virtual string DataApiAccess { get; set; }

        /// <summary>
        /// Database flags. Set at the instance level. They are copied from the primary instance on secondary instance
        /// creation. Flags that have restrictions default to the value at primary instance on read instances during
        /// creation. Read instances can set new flags or override existing flags that are relevant for reads, for
        /// example, for enabling columnar cache on a read instance. Flags set on read instance might or might not be
        /// present on the primary instance. This is a list of "key": "value" pairs. "key": The name of the flag. These
        /// flags are passed at instance setup time, so include both server options and system variables for Postgres.
        /// Flags are specified with underscores, not hyphens. "value": The value of the flag. Booleans are set to
        /// **on** for true and **off** for false. This field must be omitted if the flag doesn't take a value.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseFlags")]
        public virtual System.Collections.Generic.IDictionary<string, string> DatabaseFlags { get; set; }

        private string _deleteTimeRaw;

        private object _deleteTime;

        /// <summary>Output only. Delete time stamp</summary>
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

        /// <summary>User-settable and human-readable display name for the Instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>For Resource freshness validation (https://google.aip.dev/154)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Output only. Configuration parameters related to Gemini Cloud Assist.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcaConfig")]
        public virtual GCAInstanceConfig GcaConfig { get; set; }

        /// <summary>
        /// The Compute Engine zone that the instance should serve from, per
        /// https://cloud.google.com/compute/docs/regions-zones This can ONLY be specified for ZONAL instances. If
        /// present for a REGIONAL instance, an error will be thrown. If this is absent for a ZONAL instance, instance
        /// is created in a random zone with available capacity.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gceZone")]
        public virtual string GceZone { get; set; }

        /// <summary>Optional. Deprecated and unused. This field will be removed in the near future.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("geminiConfig")]
        public virtual GeminiInstanceConfig GeminiConfig { get; set; }

        /// <summary>Required. The type of the instance. Specified at creation time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceType")]
        public virtual string InstanceType { get; set; }

        /// <summary>
        /// Output only. The IP address for the Instance. This is the connection endpoint for an end-user application.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>Labels as key value pairs</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Configurations for the machines that host the underlying database engine.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineConfig")]
        public virtual MachineConfig MachineConfig { get; set; }

        /// <summary>
        /// Output only. Maintenance version of the instance, for example: POSTGRES_15.2025_07_15.04_00. Output only.
        /// Update this field via the parent cluster's maintenance_version field(s).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceVersionName")]
        public virtual string MaintenanceVersionName { get; set; }

        /// <summary>
        /// Output only. The name of the instance resource with the format: *
        /// projects/{project}/locations/{region}/clusters/{cluster_id}/instances/{instance_id} where the cluster and
        /// instance ID segments should satisfy the regex expression `[a-z]([a-z0-9-]{0,61}[a-z0-9])?`, e.g. 1-63
        /// characters of lowercase letters, numbers, and dashes, starting with a letter, and ending with a letter or
        /// number. For more details see https://google.aip.dev/122. The prefix of the instance resource name is the
        /// name of the parent resource: * projects/{project}/locations/{region}/clusters/{cluster_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Optional. Instance-level network configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkConfig")]
        public virtual InstanceNetworkConfig NetworkConfig { get; set; }

        /// <summary>Output only. Instance-level network information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkInfo")]
        public virtual InstanceNetworkInfo NetworkInfo { get; set; }

        /// <summary>
        /// Output only. List of available read-only VMs in this instance, including the standby for a PRIMARY instance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodes")]
        public virtual System.Collections.Generic.IList<Node> Nodes { get; set; }

        /// <summary>Configuration for observability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("observabilityConfig")]
        public virtual ObservabilityInstanceConfig ObservabilityConfig { get; set; }

        /// <summary>
        /// Output only. Instance level observability information, contains the effective values of observability
        /// settings for this instance, by merging customer's provided `ObservabilityInstanceConfig` with the
        /// Observability defaults.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("observabilityInstanceInfo")]
        public virtual ObservabilityInstanceInfo ObservabilityInstanceInfo { get; set; }

        /// <summary>Output only. All outbound public IP addresses configured for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("outboundPublicIpAddresses")]
        public virtual System.Collections.Generic.IList<string> OutboundPublicIpAddresses { get; set; }

        /// <summary>Optional. The configuration for Private Service Connect (PSC) for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscInstanceConfig")]
        public virtual PscInstanceConfig PscInstanceConfig { get; set; }

        /// <summary>Output only. Information about the Private Service Connect (PSC) for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscInstanceInfo")]
        public virtual PscInstanceInfo PscInstanceInfo { get; set; }

        /// <summary>
        /// Output only. The public IP address for the Instance. This is available ONLY when `enable_public_ip` is set
        /// or when you have upgraded from an Express Instance that has public DNS enabled. This field is not available
        /// for Express Instances. This is the connection endpoint for an end-user application.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicIpAddress")]
        public virtual string PublicIpAddress { get; set; }

        /// <summary>Configuration for query insights.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryInsightsConfig")]
        public virtual QueryInsightsInstanceConfig QueryInsightsConfig { get; set; }

        /// <summary>
        /// Output only. Instance level Query Insights information, which is read-only and available in the output only.
        /// Contains the effective query insights settings for this instance, by merging customer's provided
        /// `QueryInsightsInstanceConfig` with the Query Insights defaults.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryInsightsInfo")]
        public virtual QueryInsightsInstanceInfo QueryInsightsInfo { get; set; }

        /// <summary>
        /// Read pool instance configuration. This is required if the value of instanceType is READ_POOL.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readPoolConfig")]
        public virtual ReadPoolConfig ReadPoolConfig { get; set; }

        /// <summary>
        /// Output only. Reconciling (https://google.aip.dev/128#reconciliation). Set to true if the current state of
        /// Instance does not match the user's intended state, and the service is actively updating the resource to
        /// reconcile them. This can happen due to user-triggered updates or system actions like failover or
        /// maintenance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reconciling")]
        public virtual System.Nullable<bool> Reconciling { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzi")]
        public virtual System.Nullable<bool> SatisfiesPzi { get; set; }

        /// <summary>Output only. Reserved for future use.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("satisfiesPzs")]
        public virtual System.Nullable<bool> SatisfiesPzs { get; set; }

        /// <summary>Output only. The current serving state of the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Output only. The system-generated UID of the resource. The UID is assigned when the resource is created, and
        /// it is retained until it is deleted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uid")]
        public virtual string Uid { get; set; }

        /// <summary>
        /// Update policy that will be applied during instance update. This field is not persisted when you update the
        /// instance. To use a non-default update policy, you must specify explicitly specify the value in each update
        /// request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updatePolicy")]
        public virtual UpdatePolicy UpdatePolicy { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Update time stamp</summary>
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

        /// <summary>Output only. This is set for the read-write VM of the PRIMARY instance only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("writableNode")]
        public virtual Node WritableNode { get; set; }
    }

    /// <summary>Metadata related to instance-level network configuration.</summary>
    public class InstanceNetworkConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Name of the allocated IP range for the private IP AlloyDB instance, for example:
        /// "google-managed-services-default". If set, the instance IPs will be created from this allocated range and
        /// will override the IP range used by the parent cluster. The range name must comply with [RFC
        /// 1035](https://datatracker.ietf.org/doc/html/rfc1035). Specifically, the name must be 1-63 characters long
        /// and match the regular expression [a-z]([-a-z0-9]*[a-z0-9])?.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allocatedIpRangeOverride")]
        public virtual string AllocatedIpRangeOverride { get; set; }

        /// <summary>Optional. A list of external network authorized to access this instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorizedExternalNetworks")]
        public virtual System.Collections.Generic.IList<AuthorizedNetwork> AuthorizedExternalNetworks { get; set; }

        /// <summary>
        /// Optional. Enabling an outbound public IP address to support a database server sending requests out into the
        /// internet.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableOutboundPublicIp")]
        public virtual System.Nullable<bool> EnableOutboundPublicIp { get; set; }

        /// <summary>Optional. Enabling public ip for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enablePublicIp")]
        public virtual System.Nullable<bool> EnablePublicIp { get; set; }

        /// <summary>
        /// Output only. The resource link for the VPC network in which instance resources are created and from which
        /// they are accessible via Private IP. This will be the same value as the parent cluster's network. It is
        /// specified in the form: // `projects/{project_number}/global/networks/{network_id}`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>Optional. Whether Public DNS is enabled for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicDnsEnabled")]
        public virtual System.Nullable<bool> PublicDnsEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Output-only metadata related to instance-level network information.</summary>
    public class InstanceNetworkInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The DNS name of the instance for public connectivity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicDnsName")]
        public virtual string PublicDnsName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details regarding the upgrade of instances associated with a cluster.</summary>
    public class InstanceUpgradeDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Instance type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceType")]
        public virtual string InstanceType { get; set; }

        /// <summary>Normalized name of the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Upgrade status of the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeStatus")]
        public virtual string UpgradeStatus { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Restrictions on INTEGER type values.</summary>
    public class IntegerRestrictions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The maximum value that can be specified, if applicable.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxValue")]
        public virtual System.Nullable<long> MaxValue { get; set; }

        /// <summary>The minimum value that can be specified, if applicable.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minValue")]
        public virtual System.Nullable<long> MinValue { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing Backups</summary>
    public class ListBackupsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of Backup</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backups")]
        public virtual System.Collections.Generic.IList<Backup> Backups { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing Clusters</summary>
    public class ListClustersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of Cluster</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusters")]
        public virtual System.Collections.Generic.IList<Cluster> Clusters { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing Endpoints</summary>
    public class ListEndpointsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of Endpoints</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endpoints")]
        public virtual System.Collections.Generic.IList<Endpoint> Endpoints { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for response to listing Instances</summary>
    public class ListInstancesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of Instance</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instances")]
        public virtual System.Collections.Generic.IList<Instance> Instances { get; set; }

        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations that could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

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

    /// <summary>Message for response to listing SupportedDatabaseFlags.</summary>
    public class ListSupportedDatabaseFlagsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A token identifying a page of results the server should return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of SupportedDatabaseFlags.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("supportedDatabaseFlags")]
        public virtual System.Collections.Generic.IList<SupportedDatabaseFlag> SupportedDatabaseFlags { get; set; }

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

        /// <summary>The list of User</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("users")]
        public virtual System.Collections.Generic.IList<User> Users { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MachineConfig describes the configuration of a machine.</summary>
    public class MachineConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The number of CPU's in the VM instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuCount")]
        public virtual System.Nullable<int> CpuCount { get; set; }

        /// <summary>
        /// Machine type of the VM instance. E.g. "n2-highmem-4", "n2-highmem-8", "c4a-highmem-4-lssd". cpu_count must
        /// match the number of vCPUs in the machine type.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineType")]
        public virtual string MachineType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// MaintenanceSchedule stores the maintenance schedule generated from the MaintenanceUpdatePolicy, once a
    /// maintenance rollout is triggered, if MaintenanceWindow is set, and if there is no conflicting DenyPeriod. The
    /// schedule is cleared once the update takes place. This field cannot be manually changed; modify the
    /// MaintenanceUpdatePolicy instead.
    /// </summary>
    public class MaintenanceSchedule : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _startTimeRaw;

        private object _startTime;

        /// <summary>Output only. The scheduled start time for the maintenance.</summary>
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

    /// <summary>MaintenanceUpdatePolicy defines the policy for system updates.</summary>
    public class MaintenanceUpdatePolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Periods to deny maintenance. Currently limited to 1.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("denyMaintenancePeriods")]
        public virtual System.Collections.Generic.IList<DenyMaintenancePeriod> DenyMaintenancePeriods { get; set; }

        /// <summary>Preferred windows to perform maintenance. Currently limited to 1.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceWindows")]
        public virtual System.Collections.Generic.IList<MaintenanceWindow> MaintenanceWindows { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MaintenanceWindow specifies a preferred day and time for maintenance.</summary>
    public class MaintenanceWindow : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Preferred day of the week for maintenance, e.g. MONDAY, TUESDAY, etc.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("day")]
        public virtual string Day { get; set; }

        /// <summary>
        /// Preferred time to start the maintenance operation on the specified day. Maintenance will start within 1 hour
        /// of this time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startTime")]
        public virtual GoogleTypeTimeOfDay StartTime { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Subset of the source instance configuration that is available when reading the cluster resource.
    /// </summary>
    public class MigrationSource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The host and port of the on-premises instance in host:port format</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostPort")]
        public virtual string HostPort { get; set; }

        /// <summary>
        /// Output only. Place holder for the external source identifier(e.g DMS job name) that created the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("referenceId")]
        public virtual string ReferenceId { get; set; }

        /// <summary>Output only. Type of migration source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceType")]
        public virtual string SourceType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Metadata related to network configuration.</summary>
    public class NetworkConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Name of the allocated IP range for the private IP AlloyDB cluster, for example:
        /// "google-managed-services-default". If set, the instance IPs for this cluster will be created in the
        /// allocated range. The range name must comply with RFC 1035. Specifically, the name must be 1-63 characters
        /// long and match the regular expression `[a-z]([-a-z0-9]*[a-z0-9])?`. Field name is intended to be consistent
        /// with Cloud SQL.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allocatedIpRange")]
        public virtual string AllocatedIpRange { get; set; }

        /// <summary>
        /// Optional. The resource link for the VPC network in which cluster resources are created and from which they
        /// are accessible via Private IP. The network must belong to the same project as the cluster. It is specified
        /// in the form: `projects/{project_number}/global/networks/{network_id}`. This is required to create a cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("network")]
        public virtual string Network { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Details of a single node in the instance. Nodes in an AlloyDB instance are ephemeral, they can change during
    /// update, failover, autohealing and resize operations.
    /// </summary>
    public class Node : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The identifier of the VM e.g. "test-read-0601-407e52be-ms3l".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>Output only. The private IP address of the VM e.g. "10.57.0.34".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ip")]
        public virtual string Ip { get; set; }

        /// <summary>Output only. Indicates whether the node set up to be configured as a hot standby.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isHotStandby")]
        public virtual System.Nullable<bool> IsHotStandby { get; set; }

        /// <summary>
        /// Output only. Determined by state of the compute VM and postgres-service health. Compute VM state can have
        /// values listed in https://cloud.google.com/compute/docs/instances/instance-life-cycle and postgres-service
        /// health can have values: HEALTHY and UNHEALTHY.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Output only. The Compute Engine zone of the VM e.g. "us-central1-b".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zoneId")]
        public virtual string ZoneId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Observability Instance specific configuration.</summary>
    public class ObservabilityInstanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether assistive experiences are enabled for this AlloyDB instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("assistiveExperiencesEnabled")]
        public virtual System.Nullable<bool> AssistiveExperiencesEnabled { get; set; }

        /// <summary>Observability feature status for an instance. This flag is turned "off" by default.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Query string length. The default value is 10k.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxQueryStringLength")]
        public virtual System.Nullable<int> MaxQueryStringLength { get; set; }

        /// <summary>Preserve comments in query string for an instance. This flag is turned "off" by default.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("preserveComments")]
        public virtual System.Nullable<bool> PreserveComments { get; set; }

        /// <summary>
        /// Number of query execution plans captured by Insights per minute for all queries combined. The default value
        /// is 20. Any integer between 0 to 200 is considered valid.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryPlansPerMinute")]
        public virtual System.Nullable<int> QueryPlansPerMinute { get; set; }

        /// <summary>Record application tags for an instance. This flag is turned "off" by default.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recordApplicationTags")]
        public virtual System.Nullable<bool> RecordApplicationTags { get; set; }

        /// <summary>
        /// Track actively running queries on the instance. If not set, this flag is "off" by default.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackActiveQueries")]
        public virtual System.Nullable<bool> TrackActiveQueries { get; set; }

        /// <summary>
        /// Indicates whether to track active query plans for an instance. If not set, the default value is "off". Can
        /// only be enabled if track_active_queries is enabled. Deprecated: Use track_active_queries instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackActiveQueryPlan")]
        public virtual System.Nullable<bool> TrackActiveQueryPlan { get; set; }

        /// <summary>Track client address for an instance. If not set, default value is "off".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackClientAddress")]
        public virtual System.Nullable<bool> TrackClientAddress { get; set; }

        /// <summary>
        /// Output only. Track wait event types during query execution for an instance. This flag is turned "on" by
        /// default but tracking is enabled only after observability enabled flag is also turned on. This is read-only
        /// flag and only modifiable by internal API.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackWaitEventTypes")]
        public virtual System.Nullable<bool> TrackWaitEventTypes { get; set; }

        /// <summary>
        /// Track wait events during query execution for an instance. This flag is turned "on" by default but tracking
        /// is enabled only after observability enabled flag is also turned on.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackWaitEvents")]
        public virtual System.Nullable<bool> TrackWaitEvents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    public class ObservabilityInstanceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Whether assistive experiences are enabled for this AlloyDB instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("assistiveExperiencesEnabled")]
        public virtual System.Nullable<bool> AssistiveExperiencesEnabled { get; set; }

        /// <summary>Output only. Observability feature status for an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Output only. Query string length. The default value is 10k.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxQueryStringLength")]
        public virtual System.Nullable<int> MaxQueryStringLength { get; set; }

        /// <summary>Output only. Preserve comments in query string for an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("preserveComments")]
        public virtual System.Nullable<bool> PreserveComments { get; set; }

        /// <summary>
        /// Output only. Number of query execution plans captured by Insights per minute for all queries combined.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryPlansPerMinute")]
        public virtual System.Nullable<int> QueryPlansPerMinute { get; set; }

        /// <summary>Output only. Record application tags for an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recordApplicationTags")]
        public virtual System.Nullable<bool> RecordApplicationTags { get; set; }

        /// <summary>Output only. Track actively running queries on the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackActiveQueries")]
        public virtual System.Nullable<bool> TrackActiveQueries { get; set; }

        /// <summary>
        /// Output only. Indicates whether to track active query plans for an instance. Deprecated: Use
        /// track_active_queries instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackActiveQueryPlan")]
        public virtual System.Nullable<bool> TrackActiveQueryPlan { get; set; }

        /// <summary>Output only. Track client address for an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackClientAddress")]
        public virtual System.Nullable<bool> TrackClientAddress { get; set; }

        /// <summary>Output only. Track wait event types during query execution for an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackWaitEventTypes")]
        public virtual System.Nullable<bool> TrackWaitEventTypes { get; set; }

        /// <summary>Output only. Track wait events during query execution for an instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trackWaitEvents")]
        public virtual System.Nullable<bool> TrackWaitEvents { get; set; }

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

        /// <summary>Output only. UpgradeClusterStatus related metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeClusterStatus")]
        public virtual UpgradeClusterStatus UpgradeClusterStatus { get; set; }

        /// <summary>Output only. Name of the verb executed by the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verb")]
        public virtual string Verb { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Policy for the autoscaler.</summary>
    public class Policy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Connections count policy for the autoscaler. If not set, the autoscaler will not use connection
        /// count for scaling.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionsCount")]
        public virtual ConnectionsCount ConnectionsCount { get; set; }

        /// <summary>
        /// The period of time in seconds after a new node is created before the autoscaler will incorporate its
        /// resource usage (e.g. CPU utilization) into the autoscaling recommendation algorithm.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("coolDownPeriodSec")]
        public virtual System.Nullable<long> CoolDownPeriodSec { get; set; }

        /// <summary>CPU utilization policy for the autoscaler.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuUtilization")]
        public virtual CpuUtilization CpuUtilization { get; set; }

        /// <summary>If true, autoscaling is enabled for the instance. If not set, the default value is false.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Maximum number of nodes for the autoscaler.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxNodeCount")]
        public virtual System.Nullable<long> MaxNodeCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration for the primary cluster. It has the list of clusters that are replicating from this cluster. This
    /// should be set if and only if the cluster is of type PRIMARY.
    /// </summary>
    public class PrimaryConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Names of the clusters that are replicating from this cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secondaryClusterNames")]
        public virtual System.Collections.Generic.IList<string> SecondaryClusterNames { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for promoting a Cluster</summary>
    public class PromoteClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The current etag of the Cluster. If an etag is provided and does not match the current etag of the
        /// Cluster, deletion will be blocked and an ABORTED error will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Optional. If set, the promote operation will attempt to recreate the original primary cluster as a secondary
        /// cluster when it comes back online. Otherwise, the promoted cluster will be a standalone cluster. Currently
        /// only supported when there is a single secondary cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("failover")]
        public virtual System.Nullable<bool> Failover { get; set; }

        /// <summary>
        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if you must retry
        /// your request, the server ignores the request if it has already been completed. The server guarantees that
        /// for at least 60 minutes since the first request. For example, consider a situation where you make an initial
        /// request and the request times out. If you make the request again with the same request ID, the server can
        /// check if original operation with the same request ID was received, and if so, will ignore the second
        /// request. This prevents clients from accidentally creating duplicate commitments. The request ID must be a
        /// valid UUID with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Optional. If set, performs request validation, for example, permission checks and any other type of
        /// validation, but does not actually execute the create request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }
    }

    /// <summary>
    /// Configuration for setting up PSC service automation. Consumer projects in the configs will be allowlisted
    /// automatically for the instance.
    /// </summary>
    public class PscAutoConnectionConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The consumer network for the PSC service automation, example:
        /// "projects/vpc-host-project/global/networks/default". The consumer network might be hosted a different
        /// project than the consumer project.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("consumerNetwork")]
        public virtual string ConsumerNetwork { get; set; }

        /// <summary>
        /// Output only. The status of the service connection policy. Possible values: "STATE_UNSPECIFIED" - Default
        /// state, when Connection Map is created initially. "VALID" - Set when policy and map configuration is valid,
        /// and their matching can lead to allowing creation of PSC Connections subject to other constraints like
        /// connections limit. "CONNECTION_POLICY_MISSING" - No Service Connection Policy found for this network and
        /// Service Class "POLICY_LIMIT_REACHED" - Service Connection Policy limit reached for this network and Service
        /// Class "CONSUMER_INSTANCE_PROJECT_NOT_ALLOWLISTED" - The consumer instance project is not in
        /// AllowedGoogleProducersResourceHierarchyLevels of the matching ServiceConnectionPolicy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("consumerNetworkStatus")]
        public virtual string ConsumerNetworkStatus { get; set; }

        /// <summary>The consumer project to which the PSC service automation endpoint will be created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("consumerProject")]
        public virtual string ConsumerProject { get; set; }

        /// <summary>Output only. List of DNS automation info for the PSC auto connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsAutomationInfos")]
        public virtual System.Collections.Generic.IList<DnsAutomationInfo> DnsAutomationInfos { get; set; }

        /// <summary>Output only. The IP address of the PSC service automation endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual string IpAddress { get; set; }

        /// <summary>
        /// Output only. The PSC service connection policy name. The format is
        /// "projects//regions//serviceConnectionPolicies/"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceConnectionPolicy")]
        public virtual string ServiceConnectionPolicy { get; set; }

        /// <summary>
        /// Output only. The creation state or result of the connection policy. Possible values include: - `ACTIVE`: The
        /// policy was created successfully. - `PERMISSION_DENIED`: Sufficient permissions were not provided. Note that
        /// this field is an unstructured output and customers should not rely on the specific string value or error
        /// message directly.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceConnectionPolicyCreationState")]
        public virtual string ServiceConnectionPolicyCreationState { get; set; }

        /// <summary>
        /// Output only. The status of the PSC service automation connection. Possible values: "STATE_UNSPECIFIED" - An
        /// invalid state as the default case. "ACTIVE" - The connection has been created successfully. "FAILED" - The
        /// connection is not functional since some resources on the connection fail to be created. "CREATING" - The
        /// connection is being created. "DELETING" - The connection is being deleted. "CREATE_REPAIRING" - The
        /// connection is being repaired to complete creation. "DELETE_REPAIRING" - The connection is being repaired to
        /// complete deletion.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PscConfig contains PSC related configuration at a cluster level.</summary>
    public class PscConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Create an instance that allows connections from Private Service Connect endpoints to the instance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscEnabled")]
        public virtual System.Nullable<bool> PscEnabled { get; set; }

        /// <summary>
        /// Output only. The project number that needs to be allowlisted on the network attachment to enable outbound
        /// connectivity.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceOwnedProjectNumber")]
        public virtual System.Nullable<long> ServiceOwnedProjectNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>PscInstanceConfig contains PSC related configuration at an instance level.</summary>
    public class PscInstanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. List of consumer projects that are allowed to create PSC endpoints to service-attachments to this
        /// instance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allowedConsumerProjects")]
        public virtual System.Collections.Generic.IList<string> AllowedConsumerProjects { get; set; }

        /// <summary>Optional. Configuration for setting up PSC auto connection for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscAutoConnectionPolicyState")]
        public virtual string PscAutoConnectionPolicyState { get; set; }

        /// <summary>Optional. Configurations for setting up PSC service automation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscAutoConnections")]
        public virtual System.Collections.Generic.IList<PscAutoConnectionConfig> PscAutoConnections { get; set; }

        /// <summary>Optional. Configuration for setting up PSC auto DNS for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscAutoDnsState")]
        public virtual string PscAutoDnsState { get; set; }

        /// <summary>
        /// Output only. The DNS name of the instance for PSC connectivity. Name convention: ...alloydb-psc.goog
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscDnsName")]
        public virtual string PscDnsName { get; set; }

        /// <summary>
        /// Optional. Configurations for setting up PSC interfaces attached to the instance which are used for outbound
        /// connectivity. Only primary instances can have PSC interface attached. Currently we only support 0 or 1 PSC
        /// interface.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscInterfaceConfigs")]
        public virtual System.Collections.Generic.IList<PscInterfaceConfig> PscInterfaceConfigs { get; set; }

        /// <summary>
        /// Output only. The service attachment created when Private Service Connect (PSC) is enabled for the instance.
        /// The name of the resource will be in the format of `projects//regions//serviceAttachments/`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAttachmentLink")]
        public virtual string ServiceAttachmentLink { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information about the Private Service Connect (PSC) for the instance.</summary>
    public class PscInstanceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Indicates if the PSC auto connection policy is enabled for the instance. For older instances,
        /// this will be off by default, but for newer instances, this will be auto-enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectivePscAutoConnectionPolicy")]
        public virtual System.Nullable<bool> EffectivePscAutoConnectionPolicy { get; set; }

        /// <summary>Output only. The effective state of the PSC auto DNS for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectivePscAutoDnsEnabled")]
        public virtual System.Nullable<bool> EffectivePscAutoDnsEnabled { get; set; }

        /// <summary>Output only. Specifies the auto DNS names for the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pscAutoDnsNames")]
        public virtual System.Collections.Generic.IList<string> PscAutoDnsNames { get; set; }

        /// <summary>
        /// Output only. The PSC service connection policy name. The format is
        /// "projects//regions//serviceConnectionPolicies/"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceConnectionPolicy")]
        public virtual string ServiceConnectionPolicy { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for setting up a PSC interface to enable outbound connectivity.</summary>
    public class PscInterfaceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The network attachment resource created in the consumer network to which the PSC interface will be linked.
        /// This is of the format:
        /// "projects/${CONSUMER_PROJECT}/regions/${REGION}/networkAttachments/${NETWORK_ATTACHMENT_NAME}". The network
        /// attachment must be in the same region as the instance.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkAttachmentResource")]
        public virtual string NetworkAttachmentResource { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A backup's position in a quantity-based retention queue, of backups with the same source cluster and type, with
    /// length, retention, specified by the backup's retention policy. Once the position is greater than the retention,
    /// the backup is eligible to be garbage collected. Example: 5 backups from the same source cluster and type with a
    /// quantity-based retention of 3 and denoted by backup_id (position, retention). Safe: backup_5 (1, 3), backup_4,
    /// (2, 3), backup_3 (3, 3). Awaiting garbage collection: backup_2 (4, 3), backup_1 (5, 3)
    /// </summary>
    public class QuantityBasedExpiry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The backup's position among its backups with the same source cluster and type, by descending
        /// chronological order create time(i.e. newest first).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retentionCount")]
        public virtual System.Nullable<int> RetentionCount { get; set; }

        /// <summary>
        /// Output only. The length of the quantity-based queue, specified by the backup's retention policy.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalRetentionCount")]
        public virtual System.Nullable<int> TotalRetentionCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A quantity based policy specifies that a certain number of the most recent successful backups should be
    /// retained.
    /// </summary>
    public class QuantityBasedRetention : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The number of backups to retain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<int> Count { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>QueryInsights Instance specific configuration.</summary>
    public class QueryInsightsInstanceConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Number of query execution plans captured by Insights per minute for all queries combined. The default value
        /// is 5. Any integer between 0 and 20 is considered valid.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryPlansPerMinute")]
        public virtual System.Nullable<long> QueryPlansPerMinute { get; set; }

        /// <summary>
        /// Query string length. The default value is 1024. Any integer between 256 and 4500 is considered valid.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryStringLength")]
        public virtual System.Nullable<long> QueryStringLength { get; set; }

        /// <summary>Record application tags for an instance. This flag is turned "on" by default.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recordApplicationTags")]
        public virtual System.Nullable<bool> RecordApplicationTags { get; set; }

        /// <summary>
        /// Record client address for an instance. Client address is PII information. This flag is turned "on" by
        /// default.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recordClientAddress")]
        public virtual System.Nullable<bool> RecordClientAddress { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Instance level Query Insights information, which is read-only and available in the output only.
    /// </summary>
    public class QueryInsightsInstanceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Whether Query Insights is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabled")]
        public virtual System.Nullable<bool> Enabled { get; set; }

        /// <summary>Output only. Number of query execution plans captured per minute.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryPlansPerMinute")]
        public virtual System.Nullable<long> QueryPlansPerMinute { get; set; }

        /// <summary>Output only. Maximum query string length.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryStringLength")]
        public virtual System.Nullable<long> QueryStringLength { get; set; }

        /// <summary>Output only. Whether to record application tags.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recordApplicationTags")]
        public virtual System.Nullable<bool> RecordApplicationTags { get; set; }

        /// <summary>Output only. Whether to record client address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recordClientAddress")]
        public virtual System.Nullable<bool> RecordClientAddress { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for a read pool instance.</summary>
    public class ReadPoolConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Autoscaling configuration for the read pool instance. If not set, the read pool instance will not
        /// be autoscaled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoScalingConfig")]
        public virtual AutoScalingConfig AutoScalingConfig { get; set; }

        /// <summary>Read capacity, i.e. number of nodes in a read pool instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeCount")]
        public virtual System.Nullable<int> NodeCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Read pool instances upgrade specific status.</summary>
    public class ReadPoolInstancesUpgradeStageStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Read pool instances upgrade statistics.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeStats")]
        public virtual Stats UpgradeStats { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    public class RestartInstanceRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Full name of the nodes as obtained from INSTANCE_VIEW_FULL to restart upon. Applicable only to
        /// read instances.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeIds")]
        public virtual System.Collections.Generic.IList<string> NodeIds { get; set; }

        /// <summary>
        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if you must retry
        /// your request, the server ignores the request if it has already been completed. The server guarantees that
        /// for at least 60 minutes since the first request. For example, consider a situation where you make an initial
        /// request and the request times out. If you make the request again with the same request ID, the server can
        /// check if the original operation with the same request ID was received, and if so, ignores the second
        /// request. This prevents clients from accidentally creating duplicate commitments. The request ID must be a
        /// valid UUID with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Optional. If set, performs request validation, for example, permission checks and any other type of
        /// validation, but does not actually execute the create request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Message for restoring a Cluster from a backup or another cluster at a given point in time. NEXT_ID: 11
    /// </summary>
    public class RestoreClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Backup source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupSource")]
        public virtual BackupSource BackupSource { get; set; }

        /// <summary>BackupDR backup source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrBackupSource")]
        public virtual BackupDrBackupSource BackupdrBackupSource { get; set; }

        /// <summary>BackupDR source used for point in time recovery.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrPitrSource")]
        public virtual BackupDrPitrSource BackupdrPitrSource { get; set; }

        /// <summary>Required. The resource being created</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cluster")]
        public virtual Cluster Cluster { get; set; }

        /// <summary>Required. ID of the requesting object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>
        /// ContinuousBackup source. Continuous backup needs to be enabled in the source cluster for this operation to
        /// succeed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("continuousBackupSource")]
        public virtual ContinuousBackupSource ContinuousBackupSource { get; set; }

        /// <summary>
        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if you must retry
        /// your request, the server ignores the request if it has already been completed. The server guarantees that
        /// for at least 60 minutes since the first request. For example, consider a situation where you make an initial
        /// request and the request times out. If you make the request again with the same request ID, the server can
        /// check if the original operation with the same request ID was received, and if so, ignores the second
        /// request. This prevents clients from accidentally creating duplicate commitments. The request ID must be a
        /// valid UUID with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Optional. If set, performs request validation, for example, permission checks and any other type of
        /// validation, but does not actually execute the create request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for registering Restoring from CloudSQL resource.</summary>
    public class RestoreFromCloudSQLRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Cluster created from CloudSQL backup run.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudsqlBackupRunSource")]
        public virtual CloudSQLBackupRunSource CloudsqlBackupRunSource { get; set; }

        /// <summary>Required. The resource being created</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cluster")]
        public virtual Cluster Cluster { get; set; }

        /// <summary>Required. ID of the requesting object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterId")]
        public virtual string ClusterId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A schedule for the autoscaler.</summary>
    public class Schedule : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Cron expression for the triggering the schedule. See
        /// https://cloud.google.com/compute/docs/autoscaler/scaling-schedules#cron_expressions for the syntax.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cronExpression")]
        public virtual string CronExpression { get; set; }

        /// <summary>Description of the schedule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>If true, the schedule is disabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Duration of the schedule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("durationSec")]
        public virtual System.Nullable<long> DurationSec { get; set; }

        /// <summary>Minimum number of nodes in while the schedule is active.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minNodeCount")]
        public virtual System.Nullable<long> MinNodeCount { get; set; }

        /// <summary>Name of the schedule.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// The location-based IANA time zone for interpreting the schedule's start time. If no time zone is provided,
        /// UTC is used by default.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual string TimeZone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configuration information for the secondary cluster. This should be set if and only if the cluster is of type
    /// SECONDARY.
    /// </summary>
    public class SecondaryConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The name of the primary cluster name with the format: *
        /// projects/{project}/locations/{region}/clusters/{cluster_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryClusterName")]
        public virtual string PrimaryClusterName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Options for exporting data in SQL format.</summary>
    public class SqlExportOptions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If true, output commands to DROP all the dumped database objects prior to outputting the commands
        /// for creating them.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cleanTargetObjects")]
        public virtual System.Nullable<bool> CleanTargetObjects { get; set; }

        /// <summary>
        /// Optional. If true, use DROP ... IF EXISTS commands to check for the object's existence before dropping it in
        /// clean_target_objects mode.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ifExistTargetObjects")]
        public virtual System.Nullable<bool> IfExistTargetObjects { get; set; }

        /// <summary>Optional. If true, only export the schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemaOnly")]
        public virtual System.Nullable<bool> SchemaOnly { get; set; }

        /// <summary>Optional. Tables to export from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tables")]
        public virtual System.Collections.Generic.IList<string> Tables { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Options for importing data in SQL format.</summary>
    public class SqlImportOptions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>SSL configuration.</summary>
    public class SslConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Certificate Authority (CA) source. Only CA_SOURCE_MANAGED is supported currently, and is the
        /// default value.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caSource")]
        public virtual string CaSource { get; set; }

        /// <summary>Optional. SSL mode. Specifies client-server SSL/TLS connection behavior.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sslMode")]
        public virtual string SslMode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Stage information for different stages in the upgrade process.</summary>
    public class StageInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// logs_url is the URL for the logs associated with a stage if that stage has logs. Right now, only three
        /// stages have logs: ALLOYDB_PRECHECK, PG_UPGRADE_CHECK, PRIMARY_INSTANCE_UPGRADE.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("logsUrl")]
        public virtual string LogsUrl { get; set; }

        /// <summary>The stage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stage")]
        public virtual string Stage { get; set; }

        /// <summary>Status of the stage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Status of an upgrade stage.</summary>
    public class StageStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Read pool instances upgrade metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readPoolInstancesUpgrade")]
        public virtual ReadPoolInstancesUpgradeStageStatus ReadPoolInstancesUpgrade { get; set; }

        /// <summary>Upgrade stage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stage")]
        public virtual string Stage { get; set; }

        /// <summary>State of this stage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Upgrade stats for read pool instances.</summary>
    public class Stats : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of read pool instances which failed to upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("failed")]
        public virtual System.Nullable<int> Failed { get; set; }

        /// <summary>Number of read pool instances for which upgrade has not started.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("notStarted")]
        public virtual System.Nullable<int> NotStarted { get; set; }

        /// <summary>Number of read pool instances undergoing upgrade.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ongoing")]
        public virtual System.Nullable<int> Ongoing { get; set; }

        /// <summary>Number of read pool instances successfully upgraded.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("success")]
        public virtual System.Nullable<int> Success { get; set; }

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

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainAvailabilityConfiguration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("automaticFailoverRoutingConfigured")]
        public virtual System.Nullable<bool> AutomaticFailoverRoutingConfigured { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availabilityType")]
        public virtual string AvailabilityType { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crossRegionReplicaConfigured")]
        public virtual System.Nullable<bool> CrossRegionReplicaConfigured { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalReplicaConfigured")]
        public virtual System.Nullable<bool> ExternalReplicaConfigured { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("promotableReplicaConfigured")]
        public virtual System.Nullable<bool> PromotableReplicaConfigured { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainBackupConfiguration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("automatedBackupEnabled")]
        public virtual System.Nullable<bool> AutomatedBackupEnabled { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupRetentionSettings")]
        public virtual StorageDatabasecenterPartnerapiV1mainRetentionSettings BackupRetentionSettings { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pointInTimeRecoveryEnabled")]
        public virtual System.Nullable<bool> PointInTimeRecoveryEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainBackupDRConfiguration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrManaged")]
        public virtual System.Nullable<bool> BackupdrManaged { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainBackupDRMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupConfiguration BackupConfiguration { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupRun")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupRun BackupRun { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupDRConfiguration BackupdrConfiguration { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullResourceName")]
        public virtual string FullResourceName { get; set; }

        private string _lastRefreshTimeRaw;

        private object _lastRefreshTime;

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastRefreshTime")]
        public virtual string LastRefreshTimeRaw
        {
            get => _lastRefreshTimeRaw;
            set
            {
                _lastRefreshTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastRefreshTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastRefreshTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastRefreshTimeDateTimeOffset instead.")]
        public virtual object LastRefreshTime
        {
            get => _lastRefreshTime;
            set
            {
                _lastRefreshTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastRefreshTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastRefreshTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastRefreshTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastRefreshTimeRaw);
            set => LastRefreshTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceId")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceId ResourceId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainBackupRun : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _endTimeRaw;

        private object _endTime;

        /// <summary>Disable validation warnings</summary>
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

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual StorageDatabasecenterPartnerapiV1mainOperationError Error { get; set; }

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>Disable validation warnings</summary>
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

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainCompliance : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("standard")]
        public virtual string Standard { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainConfigBasedSignalData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullResourceName")]
        public virtual string FullResourceName { get; set; }

        private string _lastRefreshTimeRaw;

        private object _lastRefreshTime;

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastRefreshTime")]
        public virtual string LastRefreshTimeRaw
        {
            get => _lastRefreshTimeRaw;
            set
            {
                _lastRefreshTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastRefreshTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastRefreshTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastRefreshTimeDateTimeOffset instead.")]
        public virtual object LastRefreshTime
        {
            get => _lastRefreshTime;
            set
            {
                _lastRefreshTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastRefreshTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastRefreshTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastRefreshTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastRefreshTimeRaw);
            set => LastRefreshTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceId")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceId ResourceId { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalBoolValue")]
        public virtual System.Nullable<bool> SignalBoolValue { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalType")]
        public virtual string SignalType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainCustomMetadataData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalResourceMetadata")]
        public virtual System.Collections.Generic.IList<StorageDatabasecenterPartnerapiV1mainInternalResourceMetadata> InternalResourceMetadata { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainDatabaseResourceFeed : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrMetadata")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupDRMetadata BackupdrMetadata { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("configBasedSignalData")]
        public virtual StorageDatabasecenterPartnerapiV1mainConfigBasedSignalData ConfigBasedSignalData { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseResourceSignalData")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceSignalData DatabaseResourceSignalData { get; set; }

        private string _feedTimestampRaw;

        private object _feedTimestamp;

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feedTimestamp")]
        public virtual string FeedTimestampRaw
        {
            get => _feedTimestampRaw;
            set
            {
                _feedTimestamp = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _feedTimestampRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FeedTimestampRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FeedTimestampDateTimeOffset instead.")]
        public virtual object FeedTimestamp
        {
            get => _feedTimestamp;
            set
            {
                _feedTimestampRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _feedTimestamp = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="FeedTimestampRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FeedTimestampDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FeedTimestampRaw);
            set => FeedTimestampRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feedType")]
        public virtual string FeedType { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("observabilityMetricData")]
        public virtual StorageDatabasecenterPartnerapiV1mainObservabilityMetricData ObservabilityMetricData { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommendationSignalData")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceRecommendationSignalData RecommendationSignalData { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceHealthSignalData")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceHealthSignalData ResourceHealthSignalData { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceId")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceId ResourceId { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceMetadata")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceMetadata ResourceMetadata { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("skipIngestion")]
        public virtual System.Nullable<bool> SkipIngestion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainDatabaseResourceHealthSignalData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalMetadata")]
        public virtual System.Collections.Generic.IDictionary<string, object> AdditionalMetadata { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compliance")]
        public virtual System.Collections.Generic.IList<StorageDatabasecenterPartnerapiV1mainCompliance> Compliance { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        private string _eventTimeRaw;

        private object _eventTime;

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventTime")]
        public virtual string EventTimeRaw
        {
            get => _eventTimeRaw;
            set
            {
                _eventTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _eventTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="EventTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use EventTimeDateTimeOffset instead.")]
        public virtual object EventTime
        {
            get => _eventTime;
            set
            {
                _eventTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _eventTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="EventTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? EventTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(EventTimeRaw);
            set => EventTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalUri")]
        public virtual string ExternalUri { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provider")]
        public virtual string Provider { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceContainer")]
        public virtual string ResourceContainer { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceName")]
        public virtual string ResourceName { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalClass")]
        public virtual string SignalClass { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalId")]
        public virtual string SignalId { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalSeverity")]
        public virtual string SignalSeverity { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalType")]
        public virtual string SignalType { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainDatabaseResourceId : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provider")]
        public virtual string Provider { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("providerDescription")]
        public virtual string ProviderDescription { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uniqueId")]
        public virtual string UniqueId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainDatabaseResourceMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalMetadata")]
        public virtual System.Collections.Generic.IDictionary<string, object> AdditionalMetadata { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availabilityConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainAvailabilityConfiguration AvailabilityConfiguration { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupConfiguration BackupConfiguration { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupRun")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupRun BackupRun { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupdrConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupDRConfiguration BackupdrConfiguration { get; set; }

        private string _creationTimeRaw;

        private object _creationTime;

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creationTime")]
        public virtual string CreationTimeRaw
        {
            get => _creationTimeRaw;
            set
            {
                _creationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _creationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreationTimeDateTimeOffset instead.")]
        public virtual object CreationTime
        {
            get => _creationTime;
            set
            {
                _creationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _creationTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreationTimeRaw);
            set => CreationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentState")]
        public virtual string CurrentState { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customMetadata")]
        public virtual StorageDatabasecenterPartnerapiV1mainCustomMetadataData CustomMetadata { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edition")]
        public virtual string Edition { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entitlements")]
        public virtual System.Collections.Generic.IList<StorageDatabasecenterPartnerapiV1mainEntitlement> Entitlements { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expectedState")]
        public virtual string ExpectedState { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcbdrConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainGCBDRConfiguration GcbdrConfiguration { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceId Id { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instanceType")]
        public virtual string InstanceType { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalAdditionalMetadata")]
        public virtual System.Collections.Generic.IDictionary<string, object> InternalAdditionalMetadata { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipAddress")]
        public virtual StorageDatabasecenterPartnerapiV1mainIpAddress IpAddress { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isDeletionProtectionEnabled")]
        public virtual System.Nullable<bool> IsDeletionProtectionEnabled { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainMachineConfiguration MachineConfiguration { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceInfo")]
        public virtual StorageDatabasecenterPartnerapiV1mainResourceMaintenanceInfo MaintenanceInfo { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("modes")]
        public virtual System.Collections.Generic.IList<string> Modes { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryResourceId")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceId PrimaryResourceId { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryResourceLocation")]
        public virtual string PrimaryResourceLocation { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("product")]
        public virtual StorageDatabasecenterProtoCommonProduct Product { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceContainer")]
        public virtual string ResourceContainer { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceFlags")]
        public virtual System.Collections.Generic.IList<StorageDatabasecenterPartnerapiV1mainResourceFlags> ResourceFlags { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceName")]
        public virtual string ResourceName { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("suspensionReason")]
        public virtual string SuspensionReason { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tagsSet")]
        public virtual StorageDatabasecenterPartnerapiV1mainTags TagsSet { get; set; }

        private string _updationTimeRaw;

        private object _updationTime;

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updationTime")]
        public virtual string UpdationTimeRaw
        {
            get => _updationTimeRaw;
            set
            {
                _updationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _updationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpdationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpdationTimeDateTimeOffset instead.")]
        public virtual object UpdationTime
        {
            get => _updationTime;
            set
            {
                _updationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _updationTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpdationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpdationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpdationTimeRaw);
            set => UpdationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userLabelSet")]
        public virtual StorageDatabasecenterPartnerapiV1mainUserLabels UserLabelSet { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("zone")]
        public virtual string Zone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainDatabaseResourceRecommendationSignalData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalMetadata")]
        public virtual System.Collections.Generic.IDictionary<string, object> AdditionalMetadata { get; set; }

        private string _lastRefreshTimeRaw;

        private object _lastRefreshTime;

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastRefreshTime")]
        public virtual string LastRefreshTimeRaw
        {
            get => _lastRefreshTimeRaw;
            set
            {
                _lastRefreshTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastRefreshTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastRefreshTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastRefreshTimeDateTimeOffset instead.")]
        public virtual object LastRefreshTime
        {
            get => _lastRefreshTime;
            set
            {
                _lastRefreshTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastRefreshTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastRefreshTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastRefreshTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastRefreshTimeRaw);
            set => LastRefreshTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommendationState")]
        public virtual string RecommendationState { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommender")]
        public virtual string Recommender { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommenderId")]
        public virtual string RecommenderId { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommenderSubtype")]
        public virtual string RecommenderSubtype { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceName")]
        public virtual string ResourceName { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalType")]
        public virtual string SignalType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainDatabaseResourceSignalData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupRun")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupRun BackupRun { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullResourceName")]
        public virtual string FullResourceName { get; set; }

        private string _lastRefreshTimeRaw;

        private object _lastRefreshTime;

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastRefreshTime")]
        public virtual string LastRefreshTimeRaw
        {
            get => _lastRefreshTimeRaw;
            set
            {
                _lastRefreshTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastRefreshTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastRefreshTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastRefreshTimeDateTimeOffset instead.")]
        public virtual object LastRefreshTime
        {
            get => _lastRefreshTime;
            set
            {
                _lastRefreshTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastRefreshTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastRefreshTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastRefreshTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastRefreshTimeRaw);
            set => LastRefreshTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("location")]
        public virtual string Location { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceId")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceId ResourceId { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalBoolValue")]
        public virtual System.Nullable<bool> SignalBoolValue { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalMetadataList")]
        public virtual System.Collections.Generic.IList<StorageDatabasecenterPartnerapiV1mainSignalMetadata> SignalMetadataList { get; set; }

        /// <summary>Required. Output only. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalState")]
        public virtual string SignalState { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalType")]
        public virtual string SignalType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainEntitlement : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entitlementState")]
        public virtual string EntitlementState { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainGCBDRConfiguration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcbdrManaged")]
        public virtual System.Nullable<bool> GcbdrManaged { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainInternalResourceMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupConfiguration")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupConfiguration BackupConfiguration { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupRun")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupRun BackupRun { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isDeletionProtectionEnabled")]
        public virtual System.Nullable<bool> IsDeletionProtectionEnabled { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("product")]
        public virtual StorageDatabasecenterProtoCommonProduct Product { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceId")]
        public virtual StorageDatabasecenterPartnerapiV1mainDatabaseResourceId ResourceId { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceName")]
        public virtual string ResourceName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainIpAddress : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateIp")]
        public virtual string PrivateIp { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicIp")]
        public virtual string PublicIp { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainMachineConfiguration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("baselineSlots")]
        public virtual System.Nullable<long> BaselineSlots { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuCount")]
        public virtual System.Nullable<int> CpuCount { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxReservationSlots")]
        public virtual System.Nullable<long> MaxReservationSlots { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memorySizeInBytes")]
        public virtual System.Nullable<long> MemorySizeInBytes { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shardCount")]
        public virtual System.Nullable<int> ShardCount { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vcpuCount")]
        public virtual System.Nullable<double> VcpuCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainObservabilityMetricData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aggregationType")]
        public virtual string AggregationType { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metricType")]
        public virtual string MetricType { get; set; }

        private string _observationTimeRaw;

        private object _observationTime;

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("observationTime")]
        public virtual string ObservationTimeRaw
        {
            get => _observationTimeRaw;
            set
            {
                _observationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _observationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ObservationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ObservationTimeDateTimeOffset instead.")]
        public virtual object ObservationTime
        {
            get => _observationTime;
            set
            {
                _observationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _observationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="ObservationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ObservationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ObservationTimeRaw);
            set => ObservationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceName")]
        public virtual string ResourceName { get; set; }

        /// <summary>Required. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual StorageDatabasecenterProtoCommonTypedValue Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainOperationError : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorType")]
        public virtual string ErrorType { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainResourceFlags : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("key")]
        public virtual string Key { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainResourceMaintenanceDenySchedule : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endDate")]
        public virtual GoogleTypeDate EndDate { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startDate")]
        public virtual GoogleTypeDate StartDate { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("time")]
        public virtual GoogleTypeTimeOfDay Time { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainResourceMaintenanceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentVersionReleaseDate")]
        public virtual GoogleTypeDate CurrentVersionReleaseDate { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("denyMaintenanceSchedules")]
        public virtual System.Collections.Generic.IList<StorageDatabasecenterPartnerapiV1mainResourceMaintenanceDenySchedule> DenyMaintenanceSchedules { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isInstanceStopped")]
        public virtual System.Nullable<bool> IsInstanceStopped { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceSchedule")]
        public virtual StorageDatabasecenterPartnerapiV1mainResourceMaintenanceSchedule MaintenanceSchedule { get; set; }

        /// <summary>Output only. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceState")]
        public virtual string MaintenanceState { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maintenanceVersion")]
        public virtual string MaintenanceVersion { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextAvailableMaintenanceVersions")]
        public virtual System.Collections.Generic.IList<string> NextAvailableMaintenanceVersions { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upcomingMaintenance")]
        public virtual StorageDatabasecenterPartnerapiV1mainUpcomingMaintenance UpcomingMaintenance { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainResourceMaintenanceSchedule : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("day")]
        public virtual string Day { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("phase")]
        public virtual string Phase { get; set; }

        /// <summary>Optional. Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("time")]
        public virtual GoogleTypeTimeOfDay Time { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainRetentionSettings : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("durationBasedRetention")]
        public virtual object DurationBasedRetention { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quantityBasedRetention")]
        public virtual System.Nullable<int> QuantityBasedRetention { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retentionUnit")]
        public virtual string RetentionUnit { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeBasedRetention")]
        public virtual object TimeBasedRetention { get; set; }

        private string _timestampBasedRetentionTimeRaw;

        private object _timestampBasedRetentionTime;

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timestampBasedRetentionTime")]
        public virtual string TimestampBasedRetentionTimeRaw
        {
            get => _timestampBasedRetentionTimeRaw;
            set
            {
                _timestampBasedRetentionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _timestampBasedRetentionTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="TimestampBasedRetentionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use TimestampBasedRetentionTimeDateTimeOffset instead.")]
        public virtual object TimestampBasedRetentionTime
        {
            get => _timestampBasedRetentionTime;
            set
            {
                _timestampBasedRetentionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _timestampBasedRetentionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="TimestampBasedRetentionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? TimestampBasedRetentionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(TimestampBasedRetentionTimeRaw);
            set => TimestampBasedRetentionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainSignalMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("backupRun")]
        public virtual StorageDatabasecenterPartnerapiV1mainBackupRun BackupRun { get; set; }

        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalBoolValue")]
        public virtual System.Nullable<bool> SignalBoolValue { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainTags : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IDictionary<string, string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainUpcomingMaintenance : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _endTimeRaw;

        private object _endTime;

        /// <summary>Optional. Disable validation warnings</summary>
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

        /// <summary>Optional. Disable validation warnings</summary>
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

    /// <summary>Disable validation warnings</summary>
    public class StorageDatabasecenterPartnerapiV1mainUserLabels : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Disable validation warnings</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Product specification for Condor resources.</summary>
    public class StorageDatabasecenterProtoCommonProduct : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The specific engine that the underlying database is running.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("engine")]
        public virtual string Engine { get; set; }

        /// <summary>
        /// Minor version of the underlying database engine. Example values: For MySQL, it could be "8.0.32", "5.7.32"
        /// etc.. For Postgres, it could be "14.3", "15.3" etc..
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minorVersion")]
        public virtual string MinorVersion { get; set; }

        /// <summary>Type of specific database product. It could be CloudSQL, AlloyDB etc..</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>
        /// Version of the underlying database engine. Example values: For MySQL, it could be "8.0", "5.7" etc.. For
        /// Postgres, it could be "14", "15" etc..
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// TypedValue represents the value of a metric type. It can either be a double, an int64, a string or a bool.
    /// </summary>
    public class StorageDatabasecenterProtoCommonTypedValue : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>For boolean value</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("boolValue")]
        public virtual System.Nullable<bool> BoolValue { get; set; }

        /// <summary>For double value</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("doubleValue")]
        public virtual System.Nullable<double> DoubleValue { get; set; }

        /// <summary>For integer value</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("int64Value")]
        public virtual System.Nullable<long> Int64Value { get; set; }

        /// <summary>For string value</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stringValue")]
        public virtual string StringValue { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Restrictions on STRING type values</summary>
    public class StringRestrictions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The list of allowed values, if bounded. This field will be empty if there is a unbounded number of allowed
        /// values.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allowedValues")]
        public virtual System.Collections.Generic.IList<string> AllowedValues { get; set; }

        /// <summary>Output only. Whether the allowed values are case agnostic.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caseAgnostic")]
        public virtual System.Nullable<bool> CaseAgnostic { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// SupportedDatabaseFlag gives general information about a database flag, like type and allowed values. This is a
    /// static value that is defined on the server side, and it cannot be modified by callers. To set the Database flags
    /// on a particular Instance, a caller should modify the Instance.database_flags field.
    /// </summary>
    public class SupportedDatabaseFlag : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Whether the database flag accepts multiple values. If true, a comma-separated list of stringified values may
        /// be specified.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("acceptsMultipleValues")]
        public virtual System.Nullable<bool> AcceptsMultipleValues { get; set; }

        /// <summary>
        /// The name of the database flag, e.g. "max_allowed_packets". The is a possibly key for the
        /// Instance.database_flags map field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flagName")]
        public virtual string FlagName { get; set; }

        /// <summary>Restriction on INTEGER type value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("integerRestrictions")]
        public virtual IntegerRestrictions IntegerRestrictions { get; set; }

        /// <summary>
        /// The name of the flag resource, following Google Cloud conventions, e.g.: *
        /// projects/{project}/locations/{location}/flags/{flag} This field currently has no semantic meaning.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The recommended value for an INTEGER flag.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommendedIntegerValue")]
        public virtual System.Nullable<long> RecommendedIntegerValue { get; set; }

        /// <summary>The recommended value for a STRING flag.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recommendedStringValue")]
        public virtual string RecommendedStringValue { get; set; }

        /// <summary>
        /// Whether setting or updating this flag on an Instance requires a database restart. If a flag that requires
        /// database restart is set, the backend will automatically restart the database (making sure to satisfy any
        /// availability SLO's).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requiresDbRestart")]
        public virtual System.Nullable<bool> RequiresDbRestart { get; set; }

        /// <summary>The scope of the flag.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scope")]
        public virtual string Scope { get; set; }

        /// <summary>Restriction on STRING type value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stringRestrictions")]
        public virtual StringRestrictions StringRestrictions { get; set; }

        /// <summary>Major database engine versions for which this flag is supported.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("supportedDbVersions")]
        public virtual System.Collections.Generic.IList<string> SupportedDbVersions { get; set; }

        [Newtonsoft.Json.JsonPropertyAttribute("valueType")]
        public virtual string ValueType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for switching over to a cluster</summary>
    public class SwitchoverClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if you must retry
        /// your request, the server ignores the request if it has already been completed. The server guarantees that
        /// for at least 60 minutes since the first request. For example, consider a situation where you make an initial
        /// request and the request times out. If you make the request again with the same request ID, the server can
        /// check if the original operation with the same request ID was received, and if so, ignores the second
        /// request. This prevents clients from accidentally creating duplicate commitments. The request ID must be a
        /// valid UUID with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Optional. If set, performs request validation, for example, permission checks and any other type of
        /// validation, but does not actually execute the create request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A time based retention policy specifies that all backups within a certain time period should be retained.
    /// </summary>
    public class TimeBasedRetention : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The retention period.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retentionPeriod")]
        public virtual object RetentionPeriod { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains information and all metadata related to TRIAL clusters.</summary>
    public class TrialMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _endTimeRaw;

        private object _endTime;

        /// <summary>End time of the trial cluster.</summary>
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

        private string _graceEndTimeRaw;

        private object _graceEndTime;

        /// <summary>grace end time of the cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("graceEndTime")]
        public virtual string GraceEndTimeRaw
        {
            get => _graceEndTimeRaw;
            set
            {
                _graceEndTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _graceEndTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="GraceEndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use GraceEndTimeDateTimeOffset instead.")]
        public virtual object GraceEndTime
        {
            get => _graceEndTime;
            set
            {
                _graceEndTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _graceEndTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="GraceEndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? GraceEndTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(GraceEndTimeRaw);
            set => GraceEndTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>start time of the trial cluster.</summary>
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

        private string _upgradeTimeRaw;

        private object _upgradeTime;

        /// <summary>Upgrade time of trial cluster to Standard cluster.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("upgradeTime")]
        public virtual string UpgradeTimeRaw
        {
            get => _upgradeTimeRaw;
            set
            {
                _upgradeTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _upgradeTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="UpgradeTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use UpgradeTimeDateTimeOffset instead.")]
        public virtual object UpgradeTime
        {
            get => _upgradeTime;
            set
            {
                _upgradeTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _upgradeTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="UpgradeTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? UpgradeTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(UpgradeTimeRaw);
            set => UpgradeTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Policy to be used while updating the instance.</summary>
    public class UpdatePolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Mode for updating the instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mode")]
        public virtual string Mode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Upgrades a cluster.</summary>
    public class UpgradeClusterRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The current etag of the Cluster. If an etag is provided and does not match the current etag of the
        /// Cluster, upgrade will be blocked and an ABORTED error will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Optional. An optional request ID to identify requests. Specify a unique request ID so that if you must retry
        /// your request, the server ignores the request if it has already been completed. The server guarantees that
        /// for at least 60 minutes since the first request. For example, consider a situation where you make an initial
        /// request and the request times out. If you make the request again with the same request ID, the server can
        /// check if the original operation with the same request ID was received, and if so, ignores the second
        /// request. This prevents clients from accidentally creating duplicate commitments. The request ID must be a
        /// valid UUID with the exception that zero UUID is not supported (00000000-0000-0000-0000-000000000000).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestId")]
        public virtual string RequestId { get; set; }

        /// <summary>
        /// Optional. If set, performs request validation, for example, permission checks and any other type of
        /// validation, but does not actually execute the create request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validateOnly")]
        public virtual System.Nullable<bool> ValidateOnly { get; set; }

        /// <summary>Required. The version the cluster is going to be upgraded to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }
    }

    /// <summary>UpgradeClusterResponse contains the response for upgrade cluster operation.</summary>
    public class UpgradeClusterResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Array of upgrade details for the current cluster and all the secondary clusters associated with this
        /// cluster.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterUpgradeDetails")]
        public virtual System.Collections.Generic.IList<ClusterUpgradeDetails> ClusterUpgradeDetails { get; set; }

        /// <summary>
        /// A user friendly message summarising the upgrade operation details and the next steps for the user if there
        /// is any.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>Status of upgrade operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message for current status of the Major Version Upgrade operation.</summary>
    public class UpgradeClusterStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Whether the operation is cancellable.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cancellable")]
        public virtual System.Nullable<bool> Cancellable { get; set; }

        /// <summary>Source database major version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceVersion")]
        public virtual string SourceVersion { get; set; }

        /// <summary>Status of all upgrade stages.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stages")]
        public virtual System.Collections.Generic.IList<StageStatus> Stages { get; set; }

        /// <summary>Cluster Major Version Upgrade state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Target database major version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetVersion")]
        public virtual string TargetVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Message describing User object.</summary>
    public class User : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. List of database roles this user has. The database role strings are subject to the PostgreSQL
        /// naming conventions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseRoles")]
        public virtual System.Collections.Generic.IList<string> DatabaseRoles { get; set; }

        /// <summary>Input only. If the user already exists and it has additional roles, keep them granted.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keepExtraRoles")]
        public virtual System.Nullable<bool> KeepExtraRoles { get; set; }

        /// <summary>
        /// Output only. Name of the resource in the form of
        /// projects/{project}/locations/{location}/cluster/{cluster}/users/{user}.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Input only. Password for the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>Optional. Type of this user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userType")]
        public virtual string UserType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The username/password for a database user. Used for specifying initial users at cluster creation time.
    /// </summary>
    public class UserPassword : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The initial password for the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>The database username.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("user")]
        public virtual string User { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A weekly schedule starts a backup at prescribed start times within a day, for the specified days of the week.
    /// The weekly schedule message is flexible and can be used to create many types of schedules. For example, to have
    /// a daily backup that starts at 22:00, configure the `start_times` field to have one element "22:00" and the
    /// `days_of_week` field to have all seven days of the week.
    /// </summary>
    public class WeeklySchedule : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The days of the week to perform a backup. At least one day of the week is required when automated backups
        /// are enabled and `weekly_schedule` is set. Every day of the week is used by default only when
        /// `weekly_schedule` is omitted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("daysOfWeek")]
        public virtual System.Collections.Generic.IList<string> DaysOfWeek { get; set; }

        /// <summary>
        /// The times during the day to start a backup. The start times are assumed to be in UTC and to be an exact hour
        /// (e.g., 04:00:00). At least one start time is required when automated backups are enabled and
        /// `weekly_schedule` is set. An arbitrary start time is chosen only when `weekly_schedule` is omitted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("startTimes")]
        public virtual System.Collections.Generic.IList<GoogleTypeTimeOfDay> StartTimes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
