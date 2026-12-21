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

namespace Google.Apis.Dataform.v1beta1
{
    /// <summary>The Dataform Service.</summary>
    public class DataformService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1beta1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public DataformService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public DataformService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://dataform.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://dataform.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "dataform";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Dataform API.</summary>
        public class Scope
        {
            /// <summary>
            /// View and manage your data in Google BigQuery and see the email address for your Google Account
            /// </summary>
            public static string Bigquery = "https://www.googleapis.com/auth/bigquery";

            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Dataform API.</summary>
        public static class ScopeConstants
        {
            /// <summary>
            /// View and manage your data in Google BigQuery and see the email address for your Google Account
            /// </summary>
            public const string Bigquery = "https://www.googleapis.com/auth/bigquery";

            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public const string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Gets the Projects resource.</summary>
        public virtual ProjectsResource Projects { get; }
    }

    /// <summary>A base abstract class for Dataform requests.</summary>
    public abstract class DataformBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new DataformBaseServiceRequest instance.</summary>
        protected DataformBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes Dataform parameter list.</summary>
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
                Folders = new FoldersResource(service);
                Operations = new OperationsResource(service);
                Repositories = new RepositoriesResource(service);
                TeamFolders = new TeamFoldersResource(service);
            }

            /// <summary>Gets the Folders resource.</summary>
            public virtual FoldersResource Folders { get; }

            /// <summary>The "folders" collection of methods.</summary>
            public class FoldersResource
            {
                private const string Resource = "folders";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public FoldersResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Creates a new Folder in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The location in which to create the Folder. Must be in the format
                /// `projects/*/locations/*`.
                /// </param>
                public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.Folder body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new Folder in a given project and location.</summary>
                public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Folder>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.Folder body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location in which to create the Folder. Must be in the format
                    /// `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Deprecated: This field is not used. The resource name is generated automatically. The ID to use
                    /// for the Folder, which will become the final component of the Folder's resource name.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("folderId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string FolderId { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.Folder Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/folders";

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
                        RequestParameters.Add("folderId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "folderId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a single Folder.</summary>
                /// <param name="name">Required. The Folder's name.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Folder.</summary>
                public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The Folder's name.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Deletes a Folder with its contents (Folders, Repositories, Workspaces, ReleaseConfigs, and
                /// WorkflowConfigs).
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The Folder's name. Format: projects/{project}/locations/{location}/folders/{folder}
                /// </param>
                public virtual DeleteTreeRequest DeleteTree(Google.Apis.Dataform.v1beta1.Data.DeleteFolderTreeRequest body, string name)
                {
                    return new DeleteTreeRequest(this.service, body, name);
                }

                /// <summary>
                /// Deletes a Folder with its contents (Folders, Repositories, Workspaces, ReleaseConfigs, and
                /// WorkflowConfigs).
                /// </summary>
                public class DeleteTreeRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new DeleteTree request.</summary>
                    public DeleteTreeRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.DeleteFolderTreeRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The Folder's name. Format: projects/{project}/locations/{location}/folders/{folder}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.DeleteFolderTreeRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "deleteTree";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:deleteTree";

                    /// <summary>Initializes DeleteTree parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
                        });
                    }
                }

                /// <summary>Fetches a single Folder.</summary>
                /// <param name="name">Required. The Folder's name.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Fetches a single Folder.</summary>
                public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Folder>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The Folder's name.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Gets the access control policy for a resource. Returns an empty policy if the resource exists and
                /// does not have a policy set.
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
                /// Gets the access control policy for a resource. Returns an empty policy if the resource exists and
                /// does not have a policy set.
                /// </summary>
                public class GetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
                {
                    /// <summary>Constructs a new GetIamPolicy request.</summary>
                    public GetIamPolicyRequest(Google.Apis.Services.IClientService service, string resource) : base(service)
                    {
                        Resource = resource;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>
                    /// Optional. The maximum policy version that will be used to format the policy. Valid values are 0,
                    /// 1, and 3. Requests specifying an invalid value will be rejected. Requests for policies with any
                    /// conditional role bindings must specify version 3. Policies with no conditional role bindings may
                    /// specify any valid value or leave the field unset. The policy in the response might use the
                    /// policy version that you specified, or it might use a lower policy version. For example, if you
                    /// specify version 3, but the policy has no conditional role bindings, the response uses version 1.
                    /// To learn which resources support conditions in their IAM policies, see the [IAM
                    /// documentation](https://cloud.google.com/iam/help/conditions/resource-policies).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("options.requestedPolicyVersion", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> OptionsRequestedPolicyVersion { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "getIamPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:getIamPolicy";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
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

                /// <summary>Moves a Folder to a new Folder, TeamFolder, or the root location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Required. The full resource name of the Folder to move.</param>
                public virtual MoveRequest Move(Google.Apis.Dataform.v1beta1.Data.MoveFolderRequest body, string name)
                {
                    return new MoveRequest(this.service, body, name);
                }

                /// <summary>Moves a Folder to a new Folder, TeamFolder, or the root location.</summary>
                public class MoveRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Move request.</summary>
                    public MoveRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.MoveFolderRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The full resource name of the Folder to move.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.MoveFolderRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "move";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:move";

                    /// <summary>Initializes Move parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
                        });
                    }
                }

                /// <summary>Updates a single Folder.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Identifier. The Folder's name.</param>
                public virtual PatchRequest Patch(Google.Apis.Dataform.v1beta1.Data.Folder body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates a single Folder.</summary>
                public class PatchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Folder>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.Folder body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Identifier. The Folder's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. Specifies the fields to be updated in the Folder. If left unset, all fields that can
                    /// be updated, will be updated. A few fields cannot be updated and will be ignored if specified in
                    /// the update_mask (e.g. parent_name, team_folder_name).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.Folder Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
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

                /// <summary>Returns the contents of a given Folder.</summary>
                /// <param name="folder">
                /// Required. Resource name of the Folder to list contents for. Format: projects/*/locations/*/folders/*
                /// </param>
                public virtual QueryFolderContentsRequest QueryFolderContents(string folder)
                {
                    return new QueryFolderContentsRequest(this.service, folder);
                }

                /// <summary>Returns the contents of a given Folder.</summary>
                public class QueryFolderContentsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.QueryFolderContentsResponse>
                {
                    /// <summary>Constructs a new QueryFolderContents request.</summary>
                    public QueryFolderContentsRequest(Google.Apis.Services.IClientService service, string folder) : base(service)
                    {
                        Folder = folder;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Resource name of the Folder to list contents for. Format:
                    /// projects/*/locations/*/folders/*
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("folder", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Folder { get; private set; }

                    /// <summary>
                    /// Optional. Optional filtering for the returned list. Filtering is currently only supported on the
                    /// `display_name` field. Example: * `filter="display_name="MyFolder""`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Optional. Field to additionally sort results by. Will order Folders before Repositories, and
                    /// then by `order_by` in ascending order. Supported keywords: display_name (default), create_time,
                    /// last_modified_time. Examples: * `orderBy="display_name"` * `orderBy="display_name desc"`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of paths to return. The server may return fewer items than requested.
                    /// If unspecified, the server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `QueryFolderContents` call. Provide this to
                    /// retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `QueryFolderContents`, with the exception of `page_size`, must match the call that provided the
                    /// page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryFolderContents";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+folder}:queryFolderContents";

                    /// <summary>Initializes QueryFolderContents parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("folder", new Google.Apis.Discovery.Parameter
                        {
                            Name = "folder",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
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
                /// Sets the access control policy on the specified resource. Replaces any existing policy. Can return
                /// `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="resource">
                /// REQUIRED: The resource for which the policy is being specified. See [Resource
                /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                /// field.
                /// </param>
                public virtual SetIamPolicyRequest SetIamPolicy(Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource)
                {
                    return new SetIamPolicyRequest(this.service, body, resource);
                }

                /// <summary>
                /// Sets the access control policy on the specified resource. Replaces any existing policy. Can return
                /// `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                /// </summary>
                public class SetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
                {
                    /// <summary>Constructs a new SetIamPolicy request.</summary>
                    public SetIamPolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource) : base(service)
                    {
                        Resource = resource;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy is being specified. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setIamPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:setIamPolicy";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                /// designed to be used for building permission-aware UIs and command-line tools, not for authorization
                /// checking. This operation may "fail open" without warning.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="resource">
                /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                /// field.
                /// </param>
                public virtual TestIamPermissionsRequest TestIamPermissions(Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource)
                {
                    return new TestIamPermissionsRequest(this.service, body, resource);
                }

                /// <summary>
                /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                /// designed to be used for building permission-aware UIs and command-line tools, not for authorization
                /// checking. This operation may "fail open" without warning.
                /// </summary>
                public class TestIamPermissionsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsResponse>
                {
                    /// <summary>Constructs a new TestIamPermissions request.</summary>
                    public TestIamPermissionsRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource) : base(service)
                    {
                        Resource = resource;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "testIamPermissions";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:testIamPermissions";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/folders/[^/]+$",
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
                public virtual CancelRequest Cancel(Google.Apis.Dataform.v1beta1.Data.CancelOperationRequest body, string name)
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
                public class CancelRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                {
                    /// <summary>Constructs a new Cancel request.</summary>
                    public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.CancelOperationRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>The name of the operation resource to be cancelled.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.CancelOperationRequest Body { get; set; }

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
                public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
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
                public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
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
                public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListOperationsResponse>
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
                    public override string RestPath => "v1beta1/{+name}/operations";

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

            /// <summary>Gets the Repositories resource.</summary>
            public virtual RepositoriesResource Repositories { get; }

            /// <summary>The "repositories" collection of methods.</summary>
            public class RepositoriesResource
            {
                private const string Resource = "repositories";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public RepositoriesResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                    CompilationResults = new CompilationResultsResource(service);
                    ReleaseConfigs = new ReleaseConfigsResource(service);
                    WorkflowConfigs = new WorkflowConfigsResource(service);
                    WorkflowInvocations = new WorkflowInvocationsResource(service);
                    Workspaces = new WorkspacesResource(service);
                }

                /// <summary>Gets the CompilationResults resource.</summary>
                public virtual CompilationResultsResource CompilationResults { get; }

                /// <summary>The "compilationResults" collection of methods.</summary>
                public class CompilationResultsResource
                {
                    private const string Resource = "compilationResults";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public CompilationResultsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Creates a new CompilationResult in a given project and location.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The repository in which to create the compilation result. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.CompilationResult body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new CompilationResult in a given project and location.</summary>
                    public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.CompilationResult>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.CompilationResult body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to create the compilation result. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.CompilationResult Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/compilationResults";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Creates a new CompilationResult in a given project and location asynchronously.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The repository in which to create the compilation result. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual CreateLongRunningRequest CreateLongRunning(Google.Apis.Dataform.v1beta1.Data.CompilationResult body, string parent)
                    {
                        return new CreateLongRunningRequest(this.service, body, parent);
                    }

                    /// <summary>
                    /// Creates a new CompilationResult in a given project and location asynchronously.
                    /// </summary>
                    public class CreateLongRunningRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new CreateLongRunning request.</summary>
                        public CreateLongRunningRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.CompilationResult body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to create the compilation result. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.CompilationResult Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "createLongRunning";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/compilationResults:createLongRunning";

                        /// <summary>Initializes CreateLongRunning parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches a single CompilationResult.</summary>
                    /// <param name="name">Required. The compilation result's name.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Fetches a single CompilationResult.</summary>
                    public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.CompilationResult>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The compilation result's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/compilationResults/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists CompilationResults in a given Repository.</summary>
                    /// <param name="parent">
                    /// Required. The repository in which to list compilation results. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists CompilationResults in a given Repository.</summary>
                    public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListCompilationResultsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to list compilation results. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Filter for the returned list.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>
                        /// Optional. This field only supports ordering by `name` and `create_time`. If unspecified, the
                        /// server will choose the ordering. If specified, the default order is ascending for the `name`
                        /// field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. Maximum number of compilation results to return. The server may return fewer items
                        /// than requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `ListCompilationResults` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListCompilationResults`, with the exception of `page_size`, must match the call that
                        /// provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/compilationResults";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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

                    /// <summary>Returns CompilationResultActions in a given CompilationResult.</summary>
                    /// <param name="name">Required. The compilation result's name.</param>
                    public virtual QueryRequest Query(string name)
                    {
                        return new QueryRequest(this.service, name);
                    }

                    /// <summary>Returns CompilationResultActions in a given CompilationResult.</summary>
                    public class QueryRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.QueryCompilationResultActionsResponse>
                    {
                        /// <summary>Constructs a new Query request.</summary>
                        public QueryRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The compilation result's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. Optional filter for the returned list. Filtering is only currently supported on
                        /// the `file_path` field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>
                        /// Optional. Maximum number of compilation results to return. The server may return fewer items
                        /// than requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `QueryCompilationResultActions` call. Provide
                        /// this to retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `QueryCompilationResultActions`, with the exception of `page_size`, must match the call that
                        /// provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "query";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:query";

                        /// <summary>Initializes Query parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/compilationResults/[^/]+$",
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

                /// <summary>Gets the ReleaseConfigs resource.</summary>
                public virtual ReleaseConfigsResource ReleaseConfigs { get; }

                /// <summary>The "releaseConfigs" collection of methods.</summary>
                public class ReleaseConfigsResource
                {
                    private const string Resource = "releaseConfigs";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public ReleaseConfigsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Creates a new ReleaseConfig in a given Repository.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The repository in which to create the release config. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.ReleaseConfig body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new ReleaseConfig in a given Repository.</summary>
                    public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ReleaseConfig>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.ReleaseConfig body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to create the release config. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Required. The ID to use for the release config, which will become the final component of the
                        /// release config's resource name.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("releaseConfigId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string ReleaseConfigId { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.ReleaseConfig Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/releaseConfigs";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                            });
                            RequestParameters.Add("releaseConfigId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "releaseConfigId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Deletes a single ReleaseConfig.</summary>
                    /// <param name="name">Required. The release config's name.</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single ReleaseConfig.</summary>
                    public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The release config's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/releaseConfigs/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches a single ReleaseConfig.</summary>
                    /// <param name="name">Required. The release config's name.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Fetches a single ReleaseConfig.</summary>
                    public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ReleaseConfig>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The release config's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/releaseConfigs/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists ReleaseConfigs in a given Repository.</summary>
                    /// <param name="parent">
                    /// Required. The repository in which to list release configs. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists ReleaseConfigs in a given Repository.</summary>
                    public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListReleaseConfigsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to list release configs. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. Maximum number of release configs to return. The server may return fewer items
                        /// than requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `ListReleaseConfigs` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListReleaseConfigs`, with the exception of `page_size`, must match the call that provided
                        /// the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/releaseConfigs";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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
                    /// Updates a single ReleaseConfig. **Note:** *This method does not fully implement
                    /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and
                    /// when the `field_mask` is omitted, the request is treated as a full update on all modifiable
                    /// fields.*
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">Identifier. The release config's name.</param>
                    public virtual PatchRequest Patch(Google.Apis.Dataform.v1beta1.Data.ReleaseConfig body, string name)
                    {
                        return new PatchRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Updates a single ReleaseConfig. **Note:** *This method does not fully implement
                    /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and
                    /// when the `field_mask` is omitted, the request is treated as a full update on all modifiable
                    /// fields.*
                    /// </summary>
                    public class PatchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ReleaseConfig>
                    {
                        /// <summary>Constructs a new Patch request.</summary>
                        public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.ReleaseConfig body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Identifier. The release config's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. Specifies the fields to be updated in the release config. If left unset, all
                        /// fields will be updated.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual object UpdateMask { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.ReleaseConfig Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "patch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PATCH";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/releaseConfigs/[^/]+$",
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

                /// <summary>Gets the WorkflowConfigs resource.</summary>
                public virtual WorkflowConfigsResource WorkflowConfigs { get; }

                /// <summary>The "workflowConfigs" collection of methods.</summary>
                public class WorkflowConfigsResource
                {
                    private const string Resource = "workflowConfigs";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public WorkflowConfigsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Creates a new WorkflowConfig in a given Repository.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The repository in which to create the workflow config. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.WorkflowConfig body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new WorkflowConfig in a given Repository.</summary>
                    public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.WorkflowConfig>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.WorkflowConfig body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to create the workflow config. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Required. The ID to use for the workflow config, which will become the final component of
                        /// the workflow config's resource name.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("workflowConfigId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string WorkflowConfigId { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.WorkflowConfig Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/workflowConfigs";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                            });
                            RequestParameters.Add("workflowConfigId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workflowConfigId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Deletes a single WorkflowConfig.</summary>
                    /// <param name="name">Required. The workflow config's name.</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single WorkflowConfig.</summary>
                    public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workflow config's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workflowConfigs/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches a single WorkflowConfig.</summary>
                    /// <param name="name">Required. The workflow config's name.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Fetches a single WorkflowConfig.</summary>
                    public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.WorkflowConfig>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workflow config's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workflowConfigs/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists WorkflowConfigs in a given Repository.</summary>
                    /// <param name="parent">
                    /// Required. The repository in which to list workflow configs. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists WorkflowConfigs in a given Repository.</summary>
                    public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListWorkflowConfigsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to list workflow configs. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Optional. Maximum number of workflow configs to return. The server may return fewer items
                        /// than requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `ListWorkflowConfigs` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListWorkflowConfigs`, with the exception of `page_size`, must match the call that provided
                        /// the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/workflowConfigs";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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
                    /// Updates a single WorkflowConfig. **Note:** *This method does not fully implement
                    /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and
                    /// when the `field_mask` is omitted, the request is treated as a full update on all modifiable
                    /// fields.*
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">Identifier. The workflow config's name.</param>
                    public virtual PatchRequest Patch(Google.Apis.Dataform.v1beta1.Data.WorkflowConfig body, string name)
                    {
                        return new PatchRequest(this.service, body, name);
                    }

                    /// <summary>
                    /// Updates a single WorkflowConfig. **Note:** *This method does not fully implement
                    /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and
                    /// when the `field_mask` is omitted, the request is treated as a full update on all modifiable
                    /// fields.*
                    /// </summary>
                    public class PatchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.WorkflowConfig>
                    {
                        /// <summary>Constructs a new Patch request.</summary>
                        public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.WorkflowConfig body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Identifier. The workflow config's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. Specifies the fields to be updated in the workflow config. If left unset, all
                        /// fields will be updated.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual object UpdateMask { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.WorkflowConfig Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "patch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "PATCH";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workflowConfigs/[^/]+$",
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

                /// <summary>Gets the WorkflowInvocations resource.</summary>
                public virtual WorkflowInvocationsResource WorkflowInvocations { get; }

                /// <summary>The "workflowInvocations" collection of methods.</summary>
                public class WorkflowInvocationsResource
                {
                    private const string Resource = "workflowInvocations";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public WorkflowInvocationsResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Requests cancellation of a running WorkflowInvocation.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">Required. The workflow invocation resource's name.</param>
                    public virtual CancelRequest Cancel(Google.Apis.Dataform.v1beta1.Data.CancelWorkflowInvocationRequest body, string name)
                    {
                        return new CancelRequest(this.service, body, name);
                    }

                    /// <summary>Requests cancellation of a running WorkflowInvocation.</summary>
                    public class CancelRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.CancelWorkflowInvocationResponse>
                    {
                        /// <summary>Constructs a new Cancel request.</summary>
                        public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.CancelWorkflowInvocationRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workflow invocation resource's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.CancelWorkflowInvocationRequest Body { get; set; }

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workflowInvocations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Creates a new WorkflowInvocation in a given Repository.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The repository in which to create the workflow invocation. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.WorkflowInvocation body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new WorkflowInvocation in a given Repository.</summary>
                    public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.WorkflowInvocation>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.WorkflowInvocation body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to create the workflow invocation. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.WorkflowInvocation Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/workflowInvocations";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Deletes a single WorkflowInvocation.</summary>
                    /// <param name="name">Required. The workflow invocation resource's name.</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single WorkflowInvocation.</summary>
                    public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workflow invocation resource's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workflowInvocations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches a single WorkflowInvocation.</summary>
                    /// <param name="name">Required. The workflow invocation resource's name.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Fetches a single WorkflowInvocation.</summary>
                    public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.WorkflowInvocation>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workflow invocation resource's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workflowInvocations/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists WorkflowInvocations in a given Repository.</summary>
                    /// <param name="parent">
                    /// Required. The parent resource of the WorkflowInvocation type. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists WorkflowInvocations in a given Repository.</summary>
                    public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListWorkflowInvocationsResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The parent resource of the WorkflowInvocation type. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Filter for the returned list.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>
                        /// Optional. This field only supports ordering by `name`. If unspecified, the server will
                        /// choose the ordering. If specified, the default order is ascending for the `name` field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. Maximum number of workflow invocations to return. The server may return fewer
                        /// items than requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `ListWorkflowInvocations` call. Provide this
                        /// to retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListWorkflowInvocations`, with the exception of `page_size`, must match the call that
                        /// provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/workflowInvocations";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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

                    /// <summary>Returns WorkflowInvocationActions in a given WorkflowInvocation.</summary>
                    /// <param name="name">Required. The workflow invocation's name.</param>
                    public virtual QueryRequest Query(string name)
                    {
                        return new QueryRequest(this.service, name);
                    }

                    /// <summary>Returns WorkflowInvocationActions in a given WorkflowInvocation.</summary>
                    public class QueryRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.QueryWorkflowInvocationActionsResponse>
                    {
                        /// <summary>Constructs a new Query request.</summary>
                        public QueryRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workflow invocation's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. Maximum number of workflow invocations to return. The server may return fewer
                        /// items than requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `QueryWorkflowInvocationActions` call. Provide
                        /// this to retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `QueryWorkflowInvocationActions`, with the exception of `page_size`, must match the call
                        /// that provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "query";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:query";

                        /// <summary>Initializes Query parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workflowInvocations/[^/]+$",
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

                /// <summary>Gets the Workspaces resource.</summary>
                public virtual WorkspacesResource Workspaces { get; }

                /// <summary>The "workspaces" collection of methods.</summary>
                public class WorkspacesResource
                {
                    private const string Resource = "workspaces";

                    /// <summary>The service which this resource belongs to.</summary>
                    private readonly Google.Apis.Services.IClientService service;

                    /// <summary>Constructs a new resource.</summary>
                    public WorkspacesResource(Google.Apis.Services.IClientService service)
                    {
                        this.service = service;
                    }

                    /// <summary>Checkout a branch in a Workspace.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The workspace resource name. Format:
                    /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                    /// </param>
                    public virtual CheckoutRequest Checkout(Google.Apis.Dataform.v1beta1.Data.CheckoutWorkspaceBranchRequest body, string name)
                    {
                        return new CheckoutRequest(this.service, body, name);
                    }

                    /// <summary>Checkout a branch in a Workspace.</summary>
                    public class CheckoutRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                    {
                        /// <summary>Constructs a new Checkout request.</summary>
                        public CheckoutRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.CheckoutWorkspaceBranchRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The workspace resource name. Format:
                        /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.CheckoutWorkspaceBranchRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "checkout";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:checkout";

                        /// <summary>Initializes Checkout parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Applies a Git commit for uncommitted files in a Workspace.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual CommitRequest Commit(Google.Apis.Dataform.v1beta1.Data.CommitWorkspaceChangesRequest body, string name)
                    {
                        return new CommitRequest(this.service, body, name);
                    }

                    /// <summary>Applies a Git commit for uncommitted files in a Workspace.</summary>
                    public class CommitRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.CommitWorkspaceChangesResponse>
                    {
                        /// <summary>Constructs a new Commit request.</summary>
                        public CommitRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.CommitWorkspaceChangesRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.CommitWorkspaceChangesRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "commit";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:commit";

                        /// <summary>Initializes Commit parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Creates a new Workspace in a given Repository.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The repository in which to create the workspace. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.Workspace body, string parent)
                    {
                        return new CreateRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new Workspace in a given Repository.</summary>
                    public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Workspace>
                    {
                        /// <summary>Constructs a new Create request.</summary>
                        public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.Workspace body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to create the workspace. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Required. The ID to use for the workspace, which will become the final component of the
                        /// workspace's resource name.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspaceId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string WorkspaceId { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.Workspace Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "create";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/workspaces";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                            });
                            RequestParameters.Add("workspaceId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspaceId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Creates a new Workspace in a given Repository asynchronously.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="parent">
                    /// Required. The repository in which to create the workspace. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual CreateLongRunningRequest CreateLongRunning(Google.Apis.Dataform.v1beta1.Data.Workspace body, string parent)
                    {
                        return new CreateLongRunningRequest(this.service, body, parent);
                    }

                    /// <summary>Creates a new Workspace in a given Repository asynchronously.</summary>
                    public class CreateLongRunningRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
                    {
                        /// <summary>Constructs a new CreateLongRunning request.</summary>
                        public CreateLongRunningRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.Workspace body, string parent) : base(service)
                        {
                            Parent = parent;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to create the workspace. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>
                        /// Required. The ID to use for the workspace, which will become the final component of the
                        /// workspace's resource name.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspaceId", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string WorkspaceId { get; set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.Workspace Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "createLongRunning";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/workspaces:createLongRunning";

                        /// <summary>Initializes CreateLongRunning parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                            {
                                Name = "parent",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                            });
                            RequestParameters.Add("workspaceId", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspaceId",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Deletes a single Workspace.</summary>
                    /// <param name="name">Required. The workspace resource's name.</param>
                    public virtual DeleteRequest Delete(string name)
                    {
                        return new DeleteRequest(this.service, name);
                    }

                    /// <summary>Deletes a single Workspace.</summary>
                    public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                    {
                        /// <summary>Constructs a new Delete request.</summary>
                        public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace resource's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Deletes a branch in a Workspace.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The workspace resource name. Format:
                    /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                    /// </param>
                    public virtual DeleteBranchRequest DeleteBranch(Google.Apis.Dataform.v1beta1.Data.DeleteBranchRequest body, string name)
                    {
                        return new DeleteBranchRequest(this.service, body, name);
                    }

                    /// <summary>Deletes a branch in a Workspace.</summary>
                    public class DeleteBranchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.DeleteBranchResponse>
                    {
                        /// <summary>Constructs a new DeleteBranch request.</summary>
                        public DeleteBranchRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.DeleteBranchRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The workspace resource name. Format:
                        /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.DeleteBranchRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "deleteBranch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:deleteBranch";

                        /// <summary>Initializes DeleteBranch parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches branches in a Workspace.</summary>
                    /// <param name="name">
                    /// Required. The workspace resource name. Format:
                    /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                    /// </param>
                    public virtual FetchBranchesRequest FetchBranches(string name)
                    {
                        return new FetchBranchesRequest(this.service, name);
                    }

                    /// <summary>Fetches branches in a Workspace.</summary>
                    public class FetchBranchesRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchWorkspaceBranchesResponse>
                    {
                        /// <summary>Constructs a new FetchBranches request.</summary>
                        public FetchBranchesRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The workspace resource name. Format:
                        /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Optional. Filter for the returned list.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<FilterEnum> Filter { get; set; }

                        /// <summary>Optional. Filter for the returned list.</summary>
                        public enum FilterEnum
                        {
                            /// <summary>Default value. This value is unused.</summary>
                            [Google.Apis.Util.StringValueAttribute("BRANCH_FILTER_UNSPECIFIED")]
                            BRANCHFILTERUNSPECIFIED = 0,

                            /// <summary>Returns local branches.</summary>
                            [Google.Apis.Util.StringValueAttribute("LOCAL_ONLY")]
                            LOCALONLY = 1,

                            /// <summary>Returns remote branches.</summary>
                            [Google.Apis.Util.StringValueAttribute("REMOTE_ONLY")]
                            REMOTEONLY = 2,

                            /// <summary>Returns all branches.</summary>
                            [Google.Apis.Util.StringValueAttribute("ALL")]
                            ALL = 3,
                        }

                        /// <summary>
                        /// Optional. Maximum number of branches to return. The server may return fewer items than
                        /// requested. If unspecified, the server will pick an appropriate default. The maximum value is
                        /// 1000; values above 1000 will be coerced to 1000.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `FetchWorkspaceBranches` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `FetchWorkspaceBranches`, with the exception of `page_size`, must match the call that
                        /// provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchBranches";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:fetchBranches";

                        /// <summary>Initializes FetchBranches parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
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

                    /// <summary>Fetches the current branch of a Workspace.</summary>
                    /// <param name="name">
                    /// Required. The workspace resource name. Format:
                    /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                    /// </param>
                    public virtual FetchCurrentBranchRequest FetchCurrentBranch(string name)
                    {
                        return new FetchCurrentBranchRequest(this.service, name);
                    }

                    /// <summary>Fetches the current branch of a Workspace.</summary>
                    public class FetchCurrentBranchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchCurrentWorkspaceBranchResponse>
                    {
                        /// <summary>Constructs a new FetchCurrentBranch request.</summary>
                        public FetchCurrentBranchRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The workspace resource name. Format:
                        /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchCurrentBranch";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:fetchCurrentBranch";

                        /// <summary>Initializes FetchCurrentBranch parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches Git diff for an uncommitted file in a Workspace.</summary>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual FetchFileDiffRequest FetchFileDiff(string workspace)
                    {
                        return new FetchFileDiffRequest(this.service, workspace);
                    }

                    /// <summary>Fetches Git diff for an uncommitted file in a Workspace.</summary>
                    public class FetchFileDiffRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchFileDiffResponse>
                    {
                        /// <summary>Constructs a new FetchFileDiff request.</summary>
                        public FetchFileDiffRequest(Google.Apis.Services.IClientService service, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>
                        /// Required. The file's full path including filename, relative to the workspace root.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("path", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Path { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchFileDiff";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:fetchFileDiff";

                        /// <summary>Initializes FetchFileDiff parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                            RequestParameters.Add("path", new Google.Apis.Discovery.Parameter
                            {
                                Name = "path",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetches Git statuses for the files in a Workspace.</summary>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual FetchFileGitStatusesRequest FetchFileGitStatuses(string name)
                    {
                        return new FetchFileGitStatusesRequest(this.service, name);
                    }

                    /// <summary>Fetches Git statuses for the files in a Workspace.</summary>
                    public class FetchFileGitStatusesRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchFileGitStatusesResponse>
                    {
                        /// <summary>Constructs a new FetchFileGitStatuses request.</summary>
                        public FetchFileGitStatusesRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchFileGitStatuses";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:fetchFileGitStatuses";

                        /// <summary>Initializes FetchFileGitStatuses parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Fetches Git ahead/behind against a remote branch.</summary>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual FetchGitAheadBehindRequest FetchGitAheadBehind(string name)
                    {
                        return new FetchGitAheadBehindRequest(this.service, name);
                    }

                    /// <summary>Fetches Git ahead/behind against a remote branch.</summary>
                    public class FetchGitAheadBehindRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchGitAheadBehindResponse>
                    {
                        /// <summary>Constructs a new FetchGitAheadBehind request.</summary>
                        public FetchGitAheadBehindRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. The name of the branch in the Git remote against which this workspace should be
                        /// compared. If left unset, the repository's default branch name will be used.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("remoteBranch", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string RemoteBranch { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchGitAheadBehind";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:fetchGitAheadBehind";

                        /// <summary>Initializes FetchGitAheadBehind parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                            RequestParameters.Add("remoteBranch", new Google.Apis.Discovery.Parameter
                            {
                                Name = "remoteBranch",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Fetches a Workspace's history of commits.</summary>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual FetchHistoryRequest FetchHistory(string name)
                    {
                        return new FetchHistoryRequest(this.service, name);
                    }

                    /// <summary>Fetches a Workspace's history of commits.</summary>
                    public class FetchHistoryRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchWorkspaceHistoryResponse>
                    {
                        /// <summary>Constructs a new FetchHistory request.</summary>
                        public FetchHistoryRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>
                        /// Optional. Maximum number of commits to return. The server may return fewer items than
                        /// requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `FetchWorkspaceHistory` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `FetchWorkspaceHistory`, with the exception of `page_size`, must match the call that
                        /// provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "fetchHistory";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:fetchHistory";

                        /// <summary>Initializes FetchHistory parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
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

                    /// <summary>Fetches a single Workspace.</summary>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual GetRequest Get(string name)
                    {
                        return new GetRequest(this.service, name);
                    }

                    /// <summary>Fetches a single Workspace.</summary>
                    public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Workspace>
                    {
                        /// <summary>Constructs a new Get request.</summary>
                        public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                        {
                            Name = name;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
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
                    public class GetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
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
                        public override string RestPath => "v1beta1/{+resource}:getIamPolicy";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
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

                    /// <summary>Installs dependency NPM packages (inside a Workspace).</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual InstallNpmPackagesRequest InstallNpmPackages(Google.Apis.Dataform.v1beta1.Data.InstallNpmPackagesRequest body, string workspace)
                    {
                        return new InstallNpmPackagesRequest(this.service, body, workspace);
                    }

                    /// <summary>Installs dependency NPM packages (inside a Workspace).</summary>
                    public class InstallNpmPackagesRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.InstallNpmPackagesResponse>
                    {
                        /// <summary>Constructs a new InstallNpmPackages request.</summary>
                        public InstallNpmPackagesRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.InstallNpmPackagesRequest body, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.InstallNpmPackagesRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "installNpmPackages";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:installNpmPackages";

                        /// <summary>Initializes InstallNpmPackages parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Lists Workspaces in a given Repository.</summary>
                    /// <param name="parent">
                    /// Required. The repository in which to list workspaces. Must be in the format
                    /// `projects/*/locations/*/repositories/*`.
                    /// </param>
                    public virtual ListRequest List(string parent)
                    {
                        return new ListRequest(this.service, parent);
                    }

                    /// <summary>Lists Workspaces in a given Repository.</summary>
                    public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListWorkspacesResponse>
                    {
                        /// <summary>Constructs a new List request.</summary>
                        public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                        {
                            Parent = parent;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The repository in which to list workspaces. Must be in the format
                        /// `projects/*/locations/*/repositories/*`.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Parent { get; private set; }

                        /// <summary>Optional. Filter for the returned list.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>
                        /// Optional. This field only supports ordering by `name`. If unspecified, the server will
                        /// choose the ordering. If specified, the default order is ascending for the `name` field.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string OrderBy { get; set; }

                        /// <summary>
                        /// Optional. Maximum number of workspaces to return. The server may return fewer items than
                        /// requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `ListWorkspaces` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `ListWorkspaces`, with the exception of `page_size`, must match the call that provided the
                        /// page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "list";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+parent}/workspaces";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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

                    /// <summary>Creates a directory inside a Workspace.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual MakeDirectoryRequest MakeDirectory(Google.Apis.Dataform.v1beta1.Data.MakeDirectoryRequest body, string workspace)
                    {
                        return new MakeDirectoryRequest(this.service, body, workspace);
                    }

                    /// <summary>Creates a directory inside a Workspace.</summary>
                    public class MakeDirectoryRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.MakeDirectoryResponse>
                    {
                        /// <summary>Constructs a new MakeDirectory request.</summary>
                        public MakeDirectoryRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.MakeDirectoryRequest body, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.MakeDirectoryRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "makeDirectory";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:makeDirectory";

                        /// <summary>Initializes MakeDirectory parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>
                    /// Moves a directory (inside a Workspace), and all of its contents, to a new location.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual MoveDirectoryRequest MoveDirectory(Google.Apis.Dataform.v1beta1.Data.MoveDirectoryRequest body, string workspace)
                    {
                        return new MoveDirectoryRequest(this.service, body, workspace);
                    }

                    /// <summary>
                    /// Moves a directory (inside a Workspace), and all of its contents, to a new location.
                    /// </summary>
                    public class MoveDirectoryRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.MoveDirectoryResponse>
                    {
                        /// <summary>Constructs a new MoveDirectory request.</summary>
                        public MoveDirectoryRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.MoveDirectoryRequest body, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.MoveDirectoryRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "moveDirectory";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:moveDirectory";

                        /// <summary>Initializes MoveDirectory parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Moves a file (inside a Workspace) to a new location.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual MoveFileRequest MoveFile(Google.Apis.Dataform.v1beta1.Data.MoveFileRequest body, string workspace)
                    {
                        return new MoveFileRequest(this.service, body, workspace);
                    }

                    /// <summary>Moves a file (inside a Workspace) to a new location.</summary>
                    public class MoveFileRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.MoveFileResponse>
                    {
                        /// <summary>Constructs a new MoveFile request.</summary>
                        public MoveFileRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.MoveFileRequest body, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.MoveFileRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "moveFile";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:moveFile";

                        /// <summary>Initializes MoveFile parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Pulls Git commits from the Repository's remote into a Workspace.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual PullRequest Pull(Google.Apis.Dataform.v1beta1.Data.PullGitCommitsRequest body, string name)
                    {
                        return new PullRequest(this.service, body, name);
                    }

                    /// <summary>Pulls Git commits from the Repository's remote into a Workspace.</summary>
                    public class PullRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.PullGitCommitsResponse>
                    {
                        /// <summary>Constructs a new Pull request.</summary>
                        public PullRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.PullGitCommitsRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.PullGitCommitsRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "pull";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:pull";

                        /// <summary>Initializes Pull parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Pushes Git commits from a Workspace to the Repository's remote.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual PushRequest Push(Google.Apis.Dataform.v1beta1.Data.PushGitCommitsRequest body, string name)
                    {
                        return new PushRequest(this.service, body, name);
                    }

                    /// <summary>Pushes Git commits from a Workspace to the Repository's remote.</summary>
                    public class PushRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.PushGitCommitsResponse>
                    {
                        /// <summary>Constructs a new Push request.</summary>
                        public PushRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.PushGitCommitsRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.PushGitCommitsRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "push";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:push";

                        /// <summary>Initializes Push parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Returns the contents of a given Workspace directory.</summary>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual QueryDirectoryContentsRequest QueryDirectoryContents(string workspace)
                    {
                        return new QueryDirectoryContentsRequest(this.service, workspace);
                    }

                    /// <summary>Returns the contents of a given Workspace directory.</summary>
                    public class QueryDirectoryContentsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.QueryDirectoryContentsResponse>
                    {
                        /// <summary>Constructs a new QueryDirectoryContents request.</summary>
                        public QueryDirectoryContentsRequest(Google.Apis.Services.IClientService service, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>
                        /// Optional. Maximum number of paths to return. The server may return fewer items than
                        /// requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `QueryDirectoryContents` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `QueryDirectoryContents`, with the exception of `page_size`, must match the call that
                        /// provided the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>
                        /// Optional. The directory's full path including directory name, relative to the workspace
                        /// root. If left unset, the workspace root is used.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("path", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Path { get; set; }

                        /// <summary>
                        /// Optional. Specifies the metadata to return for each directory entry. If unspecified, the
                        /// default is `DIRECTORY_CONTENTS_VIEW_BASIC`. Currently the `DIRECTORY_CONTENTS_VIEW_METADATA`
                        /// view is not supported by CMEK-protected workspaces.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("view", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<ViewEnum> View { get; set; }

                        /// <summary>
                        /// Optional. Specifies the metadata to return for each directory entry. If unspecified, the
                        /// default is `DIRECTORY_CONTENTS_VIEW_BASIC`. Currently the `DIRECTORY_CONTENTS_VIEW_METADATA`
                        /// view is not supported by CMEK-protected workspaces.
                        /// </summary>
                        public enum ViewEnum
                        {
                            /// <summary>The default unset value. Defaults to DIRECTORY_CONTENTS_VIEW_BASIC.</summary>
                            [Google.Apis.Util.StringValueAttribute("DIRECTORY_CONTENTS_VIEW_UNSPECIFIED")]
                            DIRECTORYCONTENTSVIEWUNSPECIFIED = 0,

                            /// <summary>
                            /// Includes only the file or directory name. This is the default behavior.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("DIRECTORY_CONTENTS_VIEW_BASIC")]
                            DIRECTORYCONTENTSVIEWBASIC = 1,

                            /// <summary>
                            /// Includes all metadata for each file or directory. Currently not supported by
                            /// CMEK-protected workspaces.
                            /// </summary>
                            [Google.Apis.Util.StringValueAttribute("DIRECTORY_CONTENTS_VIEW_METADATA")]
                            DIRECTORYCONTENTSVIEWMETADATA = 2,
                        }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "queryDirectoryContents";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:queryDirectoryContents";

                        /// <summary>Initializes QueryDirectoryContents parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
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
                            RequestParameters.Add("path", new Google.Apis.Discovery.Parameter
                            {
                                Name = "path",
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

                    /// <summary>Returns the contents of a file (inside a Workspace).</summary>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual ReadFileRequest ReadFile(string workspace)
                    {
                        return new ReadFileRequest(this.service, workspace);
                    }

                    /// <summary>Returns the contents of a file (inside a Workspace).</summary>
                    public class ReadFileRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ReadFileResponse>
                    {
                        /// <summary>Constructs a new ReadFile request.</summary>
                        public ReadFileRequest(Google.Apis.Services.IClientService service, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>
                        /// Required. The file's full path including filename, relative to the workspace root.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("path", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Path { get; set; }

                        /// <summary>
                        /// Optional. The Git revision of the file to return. If left empty, the current contents of
                        /// `path` will be returned.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("revision", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Revision { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "readFile";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:readFile";

                        /// <summary>Initializes ReadFile parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                            RequestParameters.Add("path", new Google.Apis.Discovery.Parameter
                            {
                                Name = "path",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                            RequestParameters.Add("revision", new Google.Apis.Discovery.Parameter
                            {
                                Name = "revision",
                                IsRequired = false,
                                ParameterType = "query",
                                DefaultValue = null,
                                Pattern = null,
                            });
                        }
                    }

                    /// <summary>Deletes a directory (inside a Workspace) and all of its contents.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual RemoveDirectoryRequest RemoveDirectory(Google.Apis.Dataform.v1beta1.Data.RemoveDirectoryRequest body, string workspace)
                    {
                        return new RemoveDirectoryRequest(this.service, body, workspace);
                    }

                    /// <summary>Deletes a directory (inside a Workspace) and all of its contents.</summary>
                    public class RemoveDirectoryRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.RemoveDirectoryResponse>
                    {
                        /// <summary>Constructs a new RemoveDirectory request.</summary>
                        public RemoveDirectoryRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.RemoveDirectoryRequest body, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.RemoveDirectoryRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "removeDirectory";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:removeDirectory";

                        /// <summary>Initializes RemoveDirectory parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Deletes a file (inside a Workspace).</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual RemoveFileRequest RemoveFile(Google.Apis.Dataform.v1beta1.Data.RemoveFileRequest body, string workspace)
                    {
                        return new RemoveFileRequest(this.service, body, workspace);
                    }

                    /// <summary>Deletes a file (inside a Workspace).</summary>
                    public class RemoveFileRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.RemoveFileResponse>
                    {
                        /// <summary>Constructs a new RemoveFile request.</summary>
                        public RemoveFileRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.RemoveFileRequest body, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.RemoveFileRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "removeFile";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:removeFile";

                        /// <summary>Initializes RemoveFile parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Performs a Git reset for uncommitted files in a Workspace.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">Required. The workspace's name.</param>
                    public virtual ResetRequest Reset(Google.Apis.Dataform.v1beta1.Data.ResetWorkspaceChangesRequest body, string name)
                    {
                        return new ResetRequest(this.service, body, name);
                    }

                    /// <summary>Performs a Git reset for uncommitted files in a Workspace.</summary>
                    public class ResetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ResetWorkspaceChangesResponse>
                    {
                        /// <summary>Constructs a new Reset request.</summary>
                        public ResetRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.ResetWorkspaceChangesRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.ResetWorkspaceChangesRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "reset";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:reset";

                        /// <summary>Initializes Reset parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Finds the contents of a given Workspace directory by filter.</summary>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual SearchFilesRequest SearchFiles(string workspace)
                    {
                        return new SearchFilesRequest(this.service, workspace);
                    }

                    /// <summary>Finds the contents of a given Workspace directory by filter.</summary>
                    public class SearchFilesRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.SearchFilesResponse>
                    {
                        /// <summary>Constructs a new SearchFiles request.</summary>
                        public SearchFilesRequest(Google.Apis.Services.IClientService service, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>
                        /// Optional. Optional filter for the returned list in filtering format. Filtering is only
                        /// currently supported on the `path` field. See https://google.aip.dev/160 for details.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string Filter { get; set; }

                        /// <summary>
                        /// Optional. Maximum number of search results to return. The server may return fewer items than
                        /// requested. If unspecified, the server will pick an appropriate default.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual System.Nullable<int> PageSize { get; set; }

                        /// <summary>
                        /// Optional. Page token received from a previous `SearchFilesRequest` call. Provide this to
                        /// retrieve the subsequent page. When paginating, all other parameters provided to
                        /// `SearchFilesRequest`, with the exception of `page_size`, must match the call that provided
                        /// the page token.
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                        public virtual string PageToken { get; set; }

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "searchFiles";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "GET";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:searchFiles";

                        /// <summary>Initializes SearchFiles parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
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
                    /// Sets the access control policy on the specified resource. Replaces any existing policy. Can
                    /// return `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                    /// </summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="resource">
                    /// REQUIRED: The resource for which the policy is being specified. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </param>
                    public virtual SetIamPolicyRequest SetIamPolicy(Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource)
                    {
                        return new SetIamPolicyRequest(this.service, body, resource);
                    }

                    /// <summary>
                    /// Sets the access control policy on the specified resource. Replaces any existing policy. Can
                    /// return `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                    /// </summary>
                    public class SetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
                    {
                        /// <summary>Constructs a new SetIamPolicy request.</summary>
                        public SetIamPolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource) : base(service)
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
                        Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "setIamPolicy";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+resource}:setIamPolicy";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Syncs the refs of a Workspace.</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="name">
                    /// Required. The workspace resource name. Format:
                    /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                    /// </param>
                    public virtual SyncWorkspaceRefsRequest SyncWorkspaceRefs(Google.Apis.Dataform.v1beta1.Data.SyncWorkspaceRefsRequest body, string name)
                    {
                        return new SyncWorkspaceRefsRequest(this.service, body, name);
                    }

                    /// <summary>Syncs the refs of a Workspace.</summary>
                    public class SyncWorkspaceRefsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.SyncWorkspaceRefsResponse>
                    {
                        /// <summary>Constructs a new SyncWorkspaceRefs request.</summary>
                        public SyncWorkspaceRefsRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.SyncWorkspaceRefsRequest body, string name) : base(service)
                        {
                            Name = name;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>
                        /// Required. The workspace resource name. Format:
                        /// projects/{project}/locations/{location}/repositories/{repository}/workspaces/{workspace}
                        /// </summary>
                        [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Name { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.SyncWorkspaceRefsRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "syncWorkspaceRefs";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+name}:syncWorkspaceRefs";

                        /// <summary>Initializes SyncWorkspaceRefs parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                            {
                                Name = "name",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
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
                    public virtual TestIamPermissionsRequest TestIamPermissions(Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource)
                    {
                        return new TestIamPermissionsRequest(this.service, body, resource);
                    }

                    /// <summary>
                    /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                    /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                    /// designed to be used for building permission-aware UIs and command-line tools, not for
                    /// authorization checking. This operation may "fail open" without warning.
                    /// </summary>
                    public class TestIamPermissionsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsResponse>
                    {
                        /// <summary>Constructs a new TestIamPermissions request.</summary>
                        public TestIamPermissionsRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource) : base(service)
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
                        Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "testIamPermissions";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+resource}:testIamPermissions";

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
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }

                    /// <summary>Writes to a file (inside a Workspace).</summary>
                    /// <param name="body">The body of the request.</param>
                    /// <param name="workspace">Required. The workspace's name.</param>
                    public virtual WriteFileRequest WriteFile(Google.Apis.Dataform.v1beta1.Data.WriteFileRequest body, string workspace)
                    {
                        return new WriteFileRequest(this.service, body, workspace);
                    }

                    /// <summary>Writes to a file (inside a Workspace).</summary>
                    public class WriteFileRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.WriteFileResponse>
                    {
                        /// <summary>Constructs a new WriteFile request.</summary>
                        public WriteFileRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.WriteFileRequest body, string workspace) : base(service)
                        {
                            Workspace = workspace;
                            Body = body;
                            InitParameters();
                        }

                        /// <summary>Required. The workspace's name.</summary>
                        [Google.Apis.Util.RequestParameterAttribute("workspace", Google.Apis.Util.RequestParameterType.Path)]
                        public virtual string Workspace { get; private set; }

                        /// <summary>Gets or sets the body of this request.</summary>
                        Google.Apis.Dataform.v1beta1.Data.WriteFileRequest Body { get; set; }

                        /// <summary>Returns the body of the request.</summary>
                        protected override object GetBody() => Body;

                        /// <summary>Gets the method name.</summary>
                        public override string MethodName => "writeFile";

                        /// <summary>Gets the HTTP method.</summary>
                        public override string HttpMethod => "POST";

                        /// <summary>Gets the REST path.</summary>
                        public override string RestPath => "v1beta1/{+workspace}:writeFile";

                        /// <summary>Initializes WriteFile parameter list.</summary>
                        protected override void InitParameters()
                        {
                            base.InitParameters();
                            RequestParameters.Add("workspace", new Google.Apis.Discovery.Parameter
                            {
                                Name = "workspace",
                                IsRequired = true,
                                ParameterType = "path",
                                DefaultValue = null,
                                Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+/workspaces/[^/]+$",
                            });
                        }
                    }
                }

                /// <summary>
                /// Applies a Git commit to a Repository. The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Required. The repository's name.</param>
                public virtual CommitRequest Commit(Google.Apis.Dataform.v1beta1.Data.CommitRepositoryChangesRequest body, string name)
                {
                    return new CommitRequest(this.service, body, name);
                }

                /// <summary>
                /// Applies a Git commit to a Repository. The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                public class CommitRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.CommitRepositoryChangesResponse>
                {
                    /// <summary>Constructs a new Commit request.</summary>
                    public CommitRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.CommitRepositoryChangesRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.CommitRepositoryChangesRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "commit";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:commit";

                    /// <summary>Initializes Commit parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }

                /// <summary>Computes a Repository's Git access token status.</summary>
                /// <param name="name">Required. The repository's name.</param>
                public virtual ComputeAccessTokenStatusRequest ComputeAccessTokenStatus(string name)
                {
                    return new ComputeAccessTokenStatusRequest(this.service, name);
                }

                /// <summary>Computes a Repository's Git access token status.</summary>
                public class ComputeAccessTokenStatusRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ComputeRepositoryAccessTokenStatusResponse>
                {
                    /// <summary>Constructs a new ComputeAccessTokenStatus request.</summary>
                    public ComputeAccessTokenStatusRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "computeAccessTokenStatus";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:computeAccessTokenStatus";

                    /// <summary>Initializes ComputeAccessTokenStatus parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }

                /// <summary>Creates a new Repository in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The location in which to create the repository. Must be in the format
                /// `projects/*/locations/*`.
                /// </param>
                public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.Repository body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new Repository in a given project and location.</summary>
                public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Repository>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.Repository body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location in which to create the repository. Must be in the format
                    /// `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Required. The ID to use for the repository, which will become the final component of the
                    /// repository's resource name.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("repositoryId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string RepositoryId { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.Repository Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/repositories";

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
                        RequestParameters.Add("repositoryId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "repositoryId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a single Repository.</summary>
                /// <param name="name">Required. The repository's name.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single Repository.</summary>
                public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. If set to true, child resources of this repository (compilation results and workflow
                    /// invocations) will also be deleted. Otherwise, the request will only succeed if the repository
                    /// has no child resources. **Note:** *This flag doesn't support deletion of workspaces, release
                    /// configs or workflow configs. If any of such resources exists in the repository, the request will
                    /// fail.*.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("force", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<bool> Force { get; set; }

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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

                /// <summary>Deletes a single repository asynchronously.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Required. The repository's name.</param>
                public virtual DeleteLongRunningRequest DeleteLongRunning(Google.Apis.Dataform.v1beta1.Data.DeleteRepositoryLongRunningRequest body, string name)
                {
                    return new DeleteLongRunningRequest(this.service, body, name);
                }

                /// <summary>Deletes a single repository asynchronously.</summary>
                public class DeleteLongRunningRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new DeleteLongRunning request.</summary>
                    public DeleteLongRunningRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.DeleteRepositoryLongRunningRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.DeleteRepositoryLongRunningRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "deleteLongRunning";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:deleteLongRunning";

                    /// <summary>Initializes DeleteLongRunning parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Fetches a Repository's history of commits. The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                /// <param name="name">Required. The repository's name.</param>
                public virtual FetchHistoryRequest FetchHistory(string name)
                {
                    return new FetchHistoryRequest(this.service, name);
                }

                /// <summary>
                /// Fetches a Repository's history of commits. The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                public class FetchHistoryRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchRepositoryHistoryResponse>
                {
                    /// <summary>Constructs a new FetchHistory request.</summary>
                    public FetchHistoryRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. Maximum number of commits to return. The server may return fewer items than requested.
                    /// If unspecified, the server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `FetchRepositoryHistory` call. Provide this to
                    /// retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `FetchRepositoryHistory`, with the exception of `page_size`, must match the call that provided
                    /// the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "fetchHistory";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:fetchHistory";

                    /// <summary>Initializes FetchHistory parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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

                /// <summary>Fetches a Repository's remote branches.</summary>
                /// <param name="name">Required. The repository's name.</param>
                public virtual FetchRemoteBranchesRequest FetchRemoteBranches(string name)
                {
                    return new FetchRemoteBranchesRequest(this.service, name);
                }

                /// <summary>Fetches a Repository's remote branches.</summary>
                public class FetchRemoteBranchesRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.FetchRemoteBranchesResponse>
                {
                    /// <summary>Constructs a new FetchRemoteBranches request.</summary>
                    public FetchRemoteBranchesRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "fetchRemoteBranches";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:fetchRemoteBranches";

                    /// <summary>Initializes FetchRemoteBranches parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }

                /// <summary>Fetches a single Repository.</summary>
                /// <param name="name">Required. The repository's name.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Fetches a single Repository.</summary>
                public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Repository>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Gets the access control policy for a resource. Returns an empty policy if the resource exists and
                /// does not have a policy set.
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
                /// Gets the access control policy for a resource. Returns an empty policy if the resource exists and
                /// does not have a policy set.
                /// </summary>
                public class GetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
                {
                    /// <summary>Constructs a new GetIamPolicy request.</summary>
                    public GetIamPolicyRequest(Google.Apis.Services.IClientService service, string resource) : base(service)
                    {
                        Resource = resource;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>
                    /// Optional. The maximum policy version that will be used to format the policy. Valid values are 0,
                    /// 1, and 3. Requests specifying an invalid value will be rejected. Requests for policies with any
                    /// conditional role bindings must specify version 3. Policies with no conditional role bindings may
                    /// specify any valid value or leave the field unset. The policy in the response might use the
                    /// policy version that you specified, or it might use a lower policy version. For example, if you
                    /// specify version 3, but the policy has no conditional role bindings, the response uses version 1.
                    /// To learn which resources support conditions in their IAM policies, see the [IAM
                    /// documentation](https://cloud.google.com/iam/help/conditions/resource-policies).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("options.requestedPolicyVersion", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> OptionsRequestedPolicyVersion { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "getIamPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:getIamPolicy";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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

                /// <summary>
                /// Lists Repositories in a given project and location. **Note:** *This method can return repositories
                /// not shown in the [Dataform UI](https://console.cloud.google.com/bigquery/dataform)*.
                /// </summary>
                /// <param name="parent">
                /// Required. The location in which to list repositories. Must be in the format
                /// `projects/*/locations/*`.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>
                /// Lists Repositories in a given project and location. **Note:** *This method can return repositories
                /// not shown in the [Dataform UI](https://console.cloud.google.com/bigquery/dataform)*.
                /// </summary>
                public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListRepositoriesResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location in which to list repositories. Must be in the format
                    /// `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. Filter for the returned list.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Optional. This field only supports ordering by `name`. If unspecified, the server will choose
                    /// the ordering. If specified, the default order is ascending for the `name` field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of repositories to return. The server may return fewer items than
                    /// requested. If unspecified, the server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `ListRepositories` call. Provide this to retrieve
                    /// the subsequent page. When paginating, all other parameters provided to `ListRepositories`, with
                    /// the exception of `page_size`, must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/repositories";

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

                /// <summary>Moves a Repository to a new location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Required. The full resource name of the repository to move.</param>
                public virtual MoveRequest Move(Google.Apis.Dataform.v1beta1.Data.MoveRepositoryRequest body, string name)
                {
                    return new MoveRequest(this.service, body, name);
                }

                /// <summary>Moves a Repository to a new location.</summary>
                public class MoveRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new Move request.</summary>
                    public MoveRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.MoveRepositoryRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The full resource name of the repository to move.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.MoveRepositoryRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "move";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:move";

                    /// <summary>Initializes Move parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Updates a single Repository. **Note:** *This method does not fully implement
                /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and when
                /// the `field_mask` is omitted, the request is treated as a full update on all modifiable fields.*
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Identifier. The repository's name.</param>
                public virtual PatchRequest Patch(Google.Apis.Dataform.v1beta1.Data.Repository body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>
                /// Updates a single Repository. **Note:** *This method does not fully implement
                /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and when
                /// the `field_mask` is omitted, the request is treated as a full update on all modifiable fields.*
                /// </summary>
                public class PatchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Repository>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.Repository body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Identifier. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. Specifies the fields to be updated in the repository. If left unset, all fields will
                    /// be updated.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.Repository Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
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
                /// Returns the contents of a given Repository directory. The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                /// <param name="name">Required. The repository's name.</param>
                public virtual QueryDirectoryContentsRequest QueryDirectoryContents(string name)
                {
                    return new QueryDirectoryContentsRequest(this.service, name);
                }

                /// <summary>
                /// Returns the contents of a given Repository directory. The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                public class QueryDirectoryContentsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.QueryRepositoryDirectoryContentsResponse>
                {
                    /// <summary>Constructs a new QueryDirectoryContents request.</summary>
                    public QueryDirectoryContentsRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The Commit SHA for the commit to query from. If unset, the directory will be queried
                    /// from HEAD.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("commitSha", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string CommitSha { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of paths to return. The server may return fewer items than requested.
                    /// If unspecified, the server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `QueryRepositoryDirectoryContents` call. Provide
                    /// this to retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `QueryRepositoryDirectoryContents`, with the exception of `page_size`, must match the call that
                    /// provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// Optional. The directory's full path including directory name, relative to root. If left unset,
                    /// the root is used.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("path", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Path { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryDirectoryContents";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:queryDirectoryContents";

                    /// <summary>Initializes QueryDirectoryContents parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                        RequestParameters.Add("commitSha", new Google.Apis.Discovery.Parameter
                        {
                            Name = "commitSha",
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
                        RequestParameters.Add("path", new Google.Apis.Discovery.Parameter
                        {
                            Name = "path",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>
                /// Returns the contents of a file (inside a Repository). The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                /// <param name="name">Required. The repository's name.</param>
                public virtual ReadFileRequest ReadFile(string name)
                {
                    return new ReadFileRequest(this.service, name);
                }

                /// <summary>
                /// Returns the contents of a file (inside a Repository). The Repository must not have a value for
                /// `git_remote_settings.url`.
                /// </summary>
                public class ReadFileRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ReadRepositoryFileResponse>
                {
                    /// <summary>Constructs a new ReadFile request.</summary>
                    public ReadFileRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The repository's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. The commit SHA for the commit to read from. If unset, the file will be read from HEAD.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("commitSha", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string CommitSha { get; set; }

                    /// <summary>Required. Full file path to read including filename, from repository root.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("path", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Path { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "readFile";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:readFile";

                    /// <summary>Initializes ReadFile parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                        RequestParameters.Add("commitSha", new Google.Apis.Discovery.Parameter
                        {
                            Name = "commitSha",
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
                    }
                }

                /// <summary>
                /// Sets the access control policy on the specified resource. Replaces any existing policy. Can return
                /// `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="resource">
                /// REQUIRED: The resource for which the policy is being specified. See [Resource
                /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                /// field.
                /// </param>
                public virtual SetIamPolicyRequest SetIamPolicy(Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource)
                {
                    return new SetIamPolicyRequest(this.service, body, resource);
                }

                /// <summary>
                /// Sets the access control policy on the specified resource. Replaces any existing policy. Can return
                /// `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                /// </summary>
                public class SetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
                {
                    /// <summary>Constructs a new SetIamPolicy request.</summary>
                    public SetIamPolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource) : base(service)
                    {
                        Resource = resource;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy is being specified. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setIamPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:setIamPolicy";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                /// designed to be used for building permission-aware UIs and command-line tools, not for authorization
                /// checking. This operation may "fail open" without warning.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="resource">
                /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                /// field.
                /// </param>
                public virtual TestIamPermissionsRequest TestIamPermissions(Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource)
                {
                    return new TestIamPermissionsRequest(this.service, body, resource);
                }

                /// <summary>
                /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                /// designed to be used for building permission-aware UIs and command-line tools, not for authorization
                /// checking. This operation may "fail open" without warning.
                /// </summary>
                public class TestIamPermissionsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsResponse>
                {
                    /// <summary>Constructs a new TestIamPermissions request.</summary>
                    public TestIamPermissionsRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource) : base(service)
                    {
                        Resource = resource;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "testIamPermissions";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:testIamPermissions";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/repositories/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>Gets the TeamFolders resource.</summary>
            public virtual TeamFoldersResource TeamFolders { get; }

            /// <summary>The "teamFolders" collection of methods.</summary>
            public class TeamFoldersResource
            {
                private const string Resource = "teamFolders";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public TeamFoldersResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Creates a new TeamFolder in a given project and location.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The location in which to create the TeamFolder. Must be in the format
                /// `projects/*/locations/*`.
                /// </param>
                public virtual CreateRequest Create(Google.Apis.Dataform.v1beta1.Data.TeamFolder body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a new TeamFolder in a given project and location.</summary>
                public class CreateRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.TeamFolder>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.TeamFolder body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The location in which to create the TeamFolder. Must be in the format
                    /// `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Deprecated: This field is not used. The resource name is generated automatically. The ID to use
                    /// for the TeamFolder, which will become the final component of the TeamFolder's resource name.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("teamFolderId", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string TeamFolderId { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.TeamFolder Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+parent}/teamFolders";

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
                        RequestParameters.Add("teamFolderId", new Google.Apis.Discovery.Parameter
                        {
                            Name = "teamFolderId",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>Deletes a single TeamFolder.</summary>
                /// <param name="name">Required. The TeamFolder's name.</param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Deletes a single TeamFolder.</summary>
                public class DeleteRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Empty>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The TeamFolder's name.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Deletes a TeamFolder with its contents (Folders, Repositories, Workspaces, ReleaseConfigs, and
                /// WorkflowConfigs).
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">
                /// Required. The TeamFolder's name. Format:
                /// projects/{project}/locations/{location}/teamFolders/{team_folder}
                /// </param>
                public virtual DeleteTreeRequest DeleteTree(Google.Apis.Dataform.v1beta1.Data.DeleteTeamFolderTreeRequest body, string name)
                {
                    return new DeleteTreeRequest(this.service, body, name);
                }

                /// <summary>
                /// Deletes a TeamFolder with its contents (Folders, Repositories, Workspaces, ReleaseConfigs, and
                /// WorkflowConfigs).
                /// </summary>
                public class DeleteTreeRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Operation>
                {
                    /// <summary>Constructs a new DeleteTree request.</summary>
                    public DeleteTreeRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.DeleteTeamFolderTreeRequest body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The TeamFolder's name. Format:
                    /// projects/{project}/locations/{location}/teamFolders/{team_folder}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.DeleteTeamFolderTreeRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "deleteTree";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}:deleteTree";

                    /// <summary>Initializes DeleteTree parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                        {
                            Name = "name",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
                        });
                    }
                }

                /// <summary>Fetches a single TeamFolder.</summary>
                /// <param name="name">Required. The TeamFolder's name.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Fetches a single TeamFolder.</summary>
                public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.TeamFolder>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. The TeamFolder's name.</summary>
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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Gets the access control policy for a resource. Returns an empty policy if the resource exists and
                /// does not have a policy set.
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
                /// Gets the access control policy for a resource. Returns an empty policy if the resource exists and
                /// does not have a policy set.
                /// </summary>
                public class GetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
                {
                    /// <summary>Constructs a new GetIamPolicy request.</summary>
                    public GetIamPolicyRequest(Google.Apis.Services.IClientService service, string resource) : base(service)
                    {
                        Resource = resource;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>
                    /// Optional. The maximum policy version that will be used to format the policy. Valid values are 0,
                    /// 1, and 3. Requests specifying an invalid value will be rejected. Requests for policies with any
                    /// conditional role bindings must specify version 3. Policies with no conditional role bindings may
                    /// specify any valid value or leave the field unset. The policy in the response might use the
                    /// policy version that you specified, or it might use a lower policy version. For example, if you
                    /// specify version 3, but the policy has no conditional role bindings, the response uses version 1.
                    /// To learn which resources support conditions in their IAM policies, see the [IAM
                    /// documentation](https://cloud.google.com/iam/help/conditions/resource-policies).
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("options.requestedPolicyVersion", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> OptionsRequestedPolicyVersion { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "getIamPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:getIamPolicy";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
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

                /// <summary>Updates a single TeamFolder.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="name">Identifier. The TeamFolder's name.</param>
                public virtual PatchRequest Patch(Google.Apis.Dataform.v1beta1.Data.TeamFolder body, string name)
                {
                    return new PatchRequest(this.service, body, name);
                }

                /// <summary>Updates a single TeamFolder.</summary>
                public class PatchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.TeamFolder>
                {
                    /// <summary>Constructs a new Patch request.</summary>
                    public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.TeamFolder body, string name) : base(service)
                    {
                        Name = name;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Identifier. The TeamFolder's name.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Optional. Specifies the fields to be updated in the Folder. If left unset, all fields will be
                    /// updated.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object UpdateMask { get; set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.TeamFolder Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "patch";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "PATCH";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+name}";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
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

                /// <summary>Returns the contents of a given TeamFolder.</summary>
                /// <param name="teamFolder">
                /// Required. Resource name of the TeamFolder to list contents for. Format:
                /// `projects/*/locations/*/teamFolders/*`.
                /// </param>
                public virtual QueryContentsRequest QueryContents(string teamFolder)
                {
                    return new QueryContentsRequest(this.service, teamFolder);
                }

                /// <summary>Returns the contents of a given TeamFolder.</summary>
                public class QueryContentsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.QueryTeamFolderContentsResponse>
                {
                    /// <summary>Constructs a new QueryContents request.</summary>
                    public QueryContentsRequest(Google.Apis.Services.IClientService service, string teamFolder) : base(service)
                    {
                        TeamFolder = teamFolder;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Resource name of the TeamFolder to list contents for. Format:
                    /// `projects/*/locations/*/teamFolders/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("teamFolder", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string TeamFolder { get; private set; }

                    /// <summary>
                    /// Optional. Optional filtering for the returned list. Filtering is currently only supported on the
                    /// `display_name` field. Example: * `filter="display_name="MyFolder""`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Optional. Field to additionally sort results by. Will order Folders before Repositories, and
                    /// then by `order_by` in ascending order. Supported keywords: `display_name` (default),
                    /// `create_time`, last_modified_time. Examples: * `orderBy="display_name"` * `orderBy="display_name
                    /// desc"`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of paths to return. The server may return fewer items than requested.
                    /// If unspecified, the server will pick an appropriate default.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `QueryTeamFolderContents` call. Provide this to
                    /// retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `QueryTeamFolderContents`, with the exception of `page_size`, must match the call that provided
                    /// the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryContents";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+teamFolder}:queryContents";

                    /// <summary>Initializes QueryContents parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("teamFolder", new Google.Apis.Discovery.Parameter
                        {
                            Name = "teamFolder",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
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
                /// Returns all TeamFolders in a given location that the caller has access to and match the provided
                /// filter.
                /// </summary>
                /// <param name="location">
                /// Required. Location in which to query TeamFolders. Format: `projects/*/locations/*`.
                /// </param>
                public virtual SearchRequest Search(string location)
                {
                    return new SearchRequest(this.service, location);
                }

                /// <summary>
                /// Returns all TeamFolders in a given location that the caller has access to and match the provided
                /// filter.
                /// </summary>
                public class SearchRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.SearchTeamFoldersResponse>
                {
                    /// <summary>Constructs a new Search request.</summary>
                    public SearchRequest(Google.Apis.Services.IClientService service, string location) : base(service)
                    {
                        Location = location;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Location in which to query TeamFolders. Format: `projects/*/locations/*`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("location", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Location { get; private set; }

                    /// <summary>
                    /// Optional. Optional filtering for the returned list. Filtering is currently only supported on the
                    /// `display_name` field. Example: * `filter="display_name="MyFolder""`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Optional. Field to additionally sort results by. Supported keywords: `display_name` (default),
                    /// `create_time`, `last_modified_time`. Examples: * `orderBy="display_name"` *
                    /// `orderBy="display_name desc"`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of `TeamFolders` to return. The server may return fewer items than
                    /// requested. If unspecified, the server will pick a default of `page_size` = 50.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. Page token received from a previous `SearchTeamFolders` call. Provide this to retrieve
                    /// the subsequent page. When paginating, all other parameters provided to `SearchTeamFolders`, with
                    /// the exception of `page_size`, must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "search";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+location}/teamFolders:search";

                    /// <summary>Initializes Search parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("location", new Google.Apis.Discovery.Parameter
                        {
                            Name = "location",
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
                /// Sets the access control policy on the specified resource. Replaces any existing policy. Can return
                /// `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="resource">
                /// REQUIRED: The resource for which the policy is being specified. See [Resource
                /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                /// field.
                /// </param>
                public virtual SetIamPolicyRequest SetIamPolicy(Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource)
                {
                    return new SetIamPolicyRequest(this.service, body, resource);
                }

                /// <summary>
                /// Sets the access control policy on the specified resource. Replaces any existing policy. Can return
                /// `NOT_FOUND`, `INVALID_ARGUMENT`, and `PERMISSION_DENIED` errors.
                /// </summary>
                public class SetIamPolicyRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Policy>
                {
                    /// <summary>Constructs a new SetIamPolicy request.</summary>
                    public SetIamPolicyRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest body, string resource) : base(service)
                    {
                        Resource = resource;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy is being specified. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.SetIamPolicyRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "setIamPolicy";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:setIamPolicy";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
                        });
                    }
                }

                /// <summary>
                /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                /// designed to be used for building permission-aware UIs and command-line tools, not for authorization
                /// checking. This operation may "fail open" without warning.
                /// </summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="resource">
                /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                /// field.
                /// </param>
                public virtual TestIamPermissionsRequest TestIamPermissions(Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource)
                {
                    return new TestIamPermissionsRequest(this.service, body, resource);
                }

                /// <summary>
                /// Returns permissions that a caller has on the specified resource. If the resource does not exist,
                /// this will return an empty set of permissions, not a `NOT_FOUND` error. Note: This operation is
                /// designed to be used for building permission-aware UIs and command-line tools, not for authorization
                /// checking. This operation may "fail open" without warning.
                /// </summary>
                public class TestIamPermissionsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsResponse>
                {
                    /// <summary>Constructs a new TestIamPermissions request.</summary>
                    public TestIamPermissionsRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest body, string resource) : base(service)
                    {
                        Resource = resource;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// REQUIRED: The resource for which the policy detail is being requested. See [Resource
                    /// names](https://cloud.google.com/apis/design/resource_names) for the appropriate value for this
                    /// field.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("resource", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Resource { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.Dataform.v1beta1.Data.TestIamPermissionsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "testIamPermissions";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta1/{+resource}:testIamPermissions";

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
                            Pattern = @"^projects/[^/]+/locations/[^/]+/teamFolders/[^/]+$",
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
            public class GetRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Location>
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
                        Pattern = @"^projects/[^/]+/locations/[^/]+$",
                    });
                }
            }

            /// <summary>Get default config for a given project and location.</summary>
            /// <param name="name">Required. The config name.</param>
            public virtual GetConfigRequest GetConfig(string name)
            {
                return new GetConfigRequest(this.service, name);
            }

            /// <summary>Get default config for a given project and location.</summary>
            public class GetConfigRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Config>
            {
                /// <summary>Constructs a new GetConfig request.</summary>
                public GetConfigRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. The config name.</summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "getConfig";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta1/{+name}";

                /// <summary>Initializes GetConfig parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/locations/[^/]+/config$",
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
            public class ListRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.ListLocationsResponse>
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
                public override string RestPath => "v1beta1/{+name}/locations";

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

            /// <summary>
            /// Returns the contents of a caller's root folder in a given location. The root folder contains all
            /// resources that are created by the user and not contained in any other folder.
            /// </summary>
            /// <param name="location">
            /// Required. Location of the user root folder to list contents for. Format: projects/*/locations/*
            /// </param>
            public virtual QueryUserRootContentsRequest QueryUserRootContents(string location)
            {
                return new QueryUserRootContentsRequest(this.service, location);
            }

            /// <summary>
            /// Returns the contents of a caller's root folder in a given location. The root folder contains all
            /// resources that are created by the user and not contained in any other folder.
            /// </summary>
            public class QueryUserRootContentsRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.QueryUserRootContentsResponse>
            {
                /// <summary>Constructs a new QueryUserRootContents request.</summary>
                public QueryUserRootContentsRequest(Google.Apis.Services.IClientService service, string location) : base(service)
                {
                    Location = location;
                    InitParameters();
                }

                /// <summary>
                /// Required. Location of the user root folder to list contents for. Format: projects/*/locations/*
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("location", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Location { get; private set; }

                /// <summary>
                /// Optional. Optional filtering for the returned list. Filtering is currently only supported on the
                /// `display_name` field. Example: * `filter="display_name="MyFolder""`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. Field to additionally sort results by. Will order Folders before Repositories, and then by
                /// `order_by` in ascending order. Supported keywords: display_name (default), created_at,
                /// last_modified_at. Examples: * `orderBy="display_name"` * `orderBy="display_name desc"`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// Optional. Maximum number of paths to return. The server may return fewer items than requested. If
                /// unspecified, the server will pick an appropriate default.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. Page token received from a previous `QueryUserRootContents` call. Provide this to retrieve
                /// the subsequent page. When paginating, all other parameters provided to
                /// `QueryUserRootFolderContents`, with the exception of `page_size`, must match the call that provided
                /// the page token.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "queryUserRootContents";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta1/{+location}:queryUserRootContents";

                /// <summary>Initializes QueryUserRootContents parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("location", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location",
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
            /// Update default config for a given project and location. **Note:** *This method does not fully implement
            /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and when the
            /// `field_mask` is omitted, the request is treated as a full update on all modifiable fields.*
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">Identifier. The config name.</param>
            public virtual UpdateConfigRequest UpdateConfig(Google.Apis.Dataform.v1beta1.Data.Config body, string name)
            {
                return new UpdateConfigRequest(this.service, body, name);
            }

            /// <summary>
            /// Update default config for a given project and location. **Note:** *This method does not fully implement
            /// [AIP/134](https://google.aip.dev/134). The wildcard entry (\*) is treated as a bad request, and when the
            /// `field_mask` is omitted, the request is treated as a full update on all modifiable fields.*
            /// </summary>
            public class UpdateConfigRequest : DataformBaseServiceRequest<Google.Apis.Dataform.v1beta1.Data.Config>
            {
                /// <summary>Constructs a new UpdateConfig request.</summary>
                public UpdateConfigRequest(Google.Apis.Services.IClientService service, Google.Apis.Dataform.v1beta1.Data.Config body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>Identifier. The config name.</summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Optional. Specifies the fields to be updated in the config.</summary>
                [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                public virtual object UpdateMask { get; set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.Dataform.v1beta1.Data.Config Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "updateConfig";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "PATCH";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta1/{+name}";

                /// <summary>Initializes UpdateConfig parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/locations/[^/]+/config$",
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
    }
}
namespace Google.Apis.Dataform.v1beta1.Data
{
    /// <summary>Error table information, used to write error data into a BigQuery table.</summary>
    public class ActionErrorTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Error table partition expiration in days. Only positive values are allowed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retentionDays")]
        public virtual System.Nullable<int> RetentionDays { get; set; }

        /// <summary>Error Table target.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual Target Target { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Load definition for incremental load modes</summary>
    public class ActionIncrementalLoadMode : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Column name for incremental load modes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Simplified load configuration for actions</summary>
    public class ActionLoadConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Append into destination table</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("append")]
        public virtual ActionSimpleLoadMode Append { get; set; }

        /// <summary>
        /// Insert records where the value exceeds the previous maximum value for a column in the destination table
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maximum")]
        public virtual ActionIncrementalLoadMode Maximum { get; set; }

        /// <summary>Replace destination table</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("replace")]
        public virtual ActionSimpleLoadMode Replace { get; set; }

        /// <summary>
        /// Insert records where the value of a column is not already present in the destination table
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unique")]
        public virtual ActionIncrementalLoadMode Unique { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Simple load definition</summary>
    public class ActionSimpleLoadMode : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Definition of a SQL Data Preparation</summary>
    public class ActionSqlDefinition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Error table configuration,</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorTable")]
        public virtual ActionErrorTable ErrorTable { get; set; }

        /// <summary>Load configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loadConfig")]
        public virtual ActionLoadConfig LoadConfig { get; set; }

        /// <summary>
        /// The SQL query representing the data preparation steps. Formatted as a Pipe SQL query statement.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("query")]
        public virtual string Query { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an assertion upon a SQL query which is required return zero rows.</summary>
    public class Assertion : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of actions that this action depends on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dependencyTargets")]
        public virtual System.Collections.Generic.IList<Target> DependencyTargets { get; set; }

        /// <summary>Whether this action is disabled (i.e. should not be run).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>
        /// The parent action of this assertion. Only set if this assertion was automatically generated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("parentAction")]
        public virtual Target ParentAction { get; set; }

        /// <summary>Descriptor for the assertion's automatically-generated view and its columns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationDescriptor")]
        public virtual RelationDescriptor RelationDescriptor { get; set; }

        /// <summary>The SELECT query which must return zero rows in order for this assertion to succeed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectQuery")]
        public virtual string SelectQuery { get; set; }

        /// <summary>Arbitrary, user-defined tags on this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a workflow action that will run against BigQuery.</summary>
    public class BigQueryAction : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The ID of the BigQuery job that executed the SQL in sql_script. Only set once the job has
        /// started to run.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jobId")]
        public virtual string JobId { get; set; }

        /// <summary>Output only. The generated BigQuery SQL script that will be executed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sqlScript")]
        public virtual string SqlScript { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a BigQuery unit test.</summary>
    public class BigQueryUnitTest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of actions that this action depends on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dependencyTargets")]
        public virtual System.Collections.Generic.IList<Target> DependencyTargets { get; set; }

        /// <summary>Whether this action is disabled (i.e. should not be run).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The name of the unit test.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Expected output query to compare against the test query.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expectedOutputQuery")]
        public virtual string ExpectedOutputQuery { get; set; }

        /// <summary>Arbitrary, user-defined tags on this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>Test query to execute.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("testQuery")]
        public virtual string TestQuery { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a workflow action that will run a BigQuery unit test.</summary>
    public class BigQueryUnitTestAction : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Job ID for the actual results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("actualResultsJobId")]
        public virtual string ActualResultsJobId { get; set; }

        /// <summary>Output only. SQL script for the actual results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("actualResultsSqlScript")]
        public virtual string ActualResultsSqlScript { get; set; }

        /// <summary>Output only. Job ID for the expected results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expectedResultsJobId")]
        public virtual string ExpectedResultsJobId { get; set; }

        /// <summary>Output only. SQL script for the expected results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expectedResultsSqlScript")]
        public virtual string ExpectedResultsSqlScript { get; set; }

        /// <summary>
        /// Output only. Total bytes billed for this action. Combined total for actual and expected jobs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalBilledBytes")]
        public virtual System.Nullable<long> TotalBilledBytes { get; set; }

        /// <summary>
        /// Output only. Total bytes processed for this action. Combined total for actual and expected jobs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalProcessedBytes")]
        public virtual System.Nullable<long> TotalProcessedBytes { get; set; }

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

    /// <summary>Contains metadata about a branch.</summary>
    public class BranchMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The branch name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("branchName")]
        public virtual string BranchName { get; set; }

        /// <summary>The last commit on the branch.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastCommit")]
        public virtual CommitLogEntry LastCommit { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The request message for Operations.CancelOperation.</summary>
    public class CancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`CancelWorkflowInvocation` request message.</summary>
    public class CancelWorkflowInvocationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`CancelWorkflowInvocation` response message.</summary>
    public class CancelWorkflowInvocationResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`CheckoutWorkspaceBranch` request message.</summary>
    public class CheckoutWorkspaceBranchRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The name of the branch in the Git repository to which the workspace should be checked out.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("branch")]
        public virtual string Branch { get; set; }

        /// <summary>
        /// Optional. If set to true and the branch does not exist, it will be created. Otherwise, an error will be
        /// thrown.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("createIfNotExists")]
        public virtual System.Nullable<bool> CreateIfNotExists { get; set; }

        /// <summary>
        /// Optional. The name of the branch in the Git repository from which the new branch should be created. If left
        /// unset, the workspace's current branch name will be used. Accepts only branch names from
        /// FetchWorkspaceBranches response, and can only be set if `create_if_not_exists` is true. Oherwise, an error
        /// will be thrown.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceBranch")]
        public virtual string SourceBranch { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configures various aspects of Dataform code compilation.</summary>
    public class CodeCompilationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The default schema (BigQuery dataset ID) for assertions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("assertionSchema")]
        public virtual string AssertionSchema { get; set; }

        /// <summary>Optional. The prefix to prepend to built-in assertion names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("builtinAssertionNamePrefix")]
        public virtual string BuiltinAssertionNamePrefix { get; set; }

        /// <summary>
        /// Optional. The suffix that should be appended to all database (Google Cloud project ID) names.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("databaseSuffix")]
        public virtual string DatabaseSuffix { get; set; }

        /// <summary>Optional. The default database (Google Cloud project ID).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultDatabase")]
        public virtual string DefaultDatabase { get; set; }

        /// <summary>
        /// Optional. The default BigQuery location to use. Defaults to "US". See the BigQuery docs for a full list of
        /// locations: https://cloud.google.com/bigquery/docs/locations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultLocation")]
        public virtual string DefaultLocation { get; set; }

        /// <summary>Optional. The default notebook runtime options.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultNotebookRuntimeOptions")]
        public virtual NotebookRuntimeOptions DefaultNotebookRuntimeOptions { get; set; }

        /// <summary>Optional. The default schema (BigQuery dataset ID).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultSchema")]
        public virtual string DefaultSchema { get; set; }

        /// <summary>
        /// Output only. Whether OpenLineage events are emitted for actions in this workflow. Reflects the
        /// `lineage.enabled` setting from `workflow_settings.yaml`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lineageEnabled")]
        public virtual System.Nullable<bool> LineageEnabled { get; set; }

        /// <summary>
        /// Optional. The pipeline options which defines the pipeline type and path within the Git repository.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pipelineConfig")]
        public virtual PipelineConfig PipelineConfig { get; set; }

        /// <summary>Optional. The suffix that should be appended to all schema (BigQuery dataset ID) names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemaSuffix")]
        public virtual string SchemaSuffix { get; set; }

        /// <summary>Optional. The prefix that should be prepended to all table names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tablePrefix")]
        public virtual string TablePrefix { get; set; }

        /// <summary>
        /// Optional. User-defined variables that are made available to project code during compilation.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vars")]
        public virtual System.Collections.Generic.IDictionary<string, string> Vars { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a column.</summary>
    public class ColumnDescriptor : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of BigQuery policy tags that will be applied to the column.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryPolicyTags")]
        public virtual System.Collections.Generic.IList<string> BigqueryPolicyTags { get; set; }

        /// <summary>A textual description of the column.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>The identifier for the column. Each entry in `path` represents one level of nesting.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual System.Collections.Generic.IList<string> Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the author of a Git commit.</summary>
    public class CommitAuthor : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The commit author's email address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("emailAddress")]
        public virtual string EmailAddress { get; set; }

        /// <summary>Required. The commit author's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single commit log.</summary>
    public class CommitLogEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The commit author for this commit log entry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual CommitAuthor Author { get; set; }

        /// <summary>The commit message for this commit log entry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitMessage")]
        public virtual string CommitMessage { get; set; }

        /// <summary>The commit SHA for this commit log entry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitSha")]
        public virtual string CommitSha { get; set; }

        private string _commitTimeRaw;

        private object _commitTime;

        /// <summary>Commit timestamp.</summary>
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

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a Dataform Git commit.</summary>
    public class CommitMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The commit's author.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual CommitAuthor Author { get; set; }

        /// <summary>Optional. The commit's message.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitMessage")]
        public virtual string CommitMessage { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`CommitRepositoryChanges` request message.</summary>
    public class CommitRepositoryChangesRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The changes to commit to the repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitMetadata")]
        public virtual CommitMetadata CommitMetadata { get; set; }

        /// <summary>
        /// Optional. A map to the path of the file to the operation. The path is the full file path including filename,
        /// from repository root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fileOperations")]
        public virtual System.Collections.Generic.IDictionary<string, FileOperation> FileOperations { get; set; }

        /// <summary>
        /// Optional. The commit SHA which must be the repository's current HEAD before applying this commit; otherwise
        /// this request will fail. If unset, no validation on the current HEAD commit SHA is performed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requiredHeadCommitSha")]
        public virtual string RequiredHeadCommitSha { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`CommitRepositoryChanges` response message.</summary>
    public class CommitRepositoryChangesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The commit SHA of the current commit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitSha")]
        public virtual string CommitSha { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`CommitWorkspaceChanges` request message.</summary>
    public class CommitWorkspaceChangesRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The commit's author.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual CommitAuthor Author { get; set; }

        /// <summary>Optional. The commit's message.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitMessage")]
        public virtual string CommitMessage { get; set; }

        /// <summary>
        /// Optional. Full file paths to commit including filename, rooted at workspace root. If left empty, all files
        /// will be committed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("paths")]
        public virtual System.Collections.Generic.IList<string> Paths { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`CommitWorkspaceChanges` response message.</summary>
    public class CommitWorkspaceChangesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>An error encountered when attempting to compile a Dataform project.</summary>
    public class CompilationError : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The identifier of the action where this error occurred, if available.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("actionTarget")]
        public virtual Target ActionTarget { get; set; }

        /// <summary>Output only. The error's top level message.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("message")]
        public virtual string Message { get; set; }

        /// <summary>
        /// Output only. The path of the file where this error occurred, if available, relative to the project root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>Output only. The error's full stack trace.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stack")]
        public virtual string Stack { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the result of compiling a Dataform project.</summary>
    public class CompilationResult : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Immutable. If set, fields of `code_compilation_config` override the default compilation settings that are
        /// specified in dataform.json.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("codeCompilationConfig")]
        public virtual CodeCompilationConfig CodeCompilationConfig { get; set; }

        /// <summary>Output only. Errors encountered during project compilation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compilationErrors")]
        public virtual System.Collections.Generic.IList<CompilationError> CompilationErrors { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp of when the compilation result was created.</summary>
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

        /// <summary>Output only. Only set if the repository has a KMS Key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataEncryptionState")]
        public virtual DataEncryptionState DataEncryptionState { get; set; }

        /// <summary>Output only. The version of `@dataform/core` that was used for compilation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataformCoreVersion")]
        public virtual string DataformCoreVersion { get; set; }

        /// <summary>Output only. Metadata about the repository snapshot used by scheduled notebooks.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsRepositorySnapshotMetadata")]
        public virtual GcsRepositorySnapshotMetadata GcsRepositorySnapshotMetadata { get; set; }

        /// <summary>
        /// Immutable. Git commit/tag/branch name at which the repository should be compiled. Must exist in the remote
        /// repository. Examples: - a commit SHA: `12ade345` - a tag: `tag1` - a branch name: `branch1`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitCommitish")]
        public virtual string GitCommitish { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Output only. The compilation result's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Metadata indicating whether this resource is user-scoped. `CompilationResult` resource is
        /// `user_scoped` only if it is sourced from a workspace.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateResourceMetadata")]
        public virtual PrivateResourceMetadata PrivateResourceMetadata { get; set; }

        /// <summary>
        /// Immutable. The name of the release config to compile. Must be in the format
        /// `projects/*/locations/*/repositories/*/releaseConfigs/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("releaseConfig")]
        public virtual string ReleaseConfig { get; set; }

        /// <summary>
        /// Output only. The fully resolved Git commit SHA of the code that was compiled. Not set for compilation
        /// results whose source is a workspace.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolvedGitCommitSha")]
        public virtual string ResolvedGitCommitSha { get; set; }

        /// <summary>
        /// Immutable. The name of the workspace to compile. Must be in the format
        /// `projects/*/locations/*/repositories/*/workspaces/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workspace")]
        public virtual string Workspace { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single Dataform action in a compilation result.</summary>
    public class CompilationResultAction : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The assertion executed by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("assertion")]
        public virtual Assertion Assertion { get; set; }

        /// <summary>The unit test executed by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryUnitTest")]
        public virtual BigQueryUnitTest BigqueryUnitTest { get; set; }

        /// <summary>
        /// The action's identifier if the project had been compiled without any overrides configured. Unique within the
        /// compilation result.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("canonicalTarget")]
        public virtual Target CanonicalTarget { get; set; }

        /// <summary>The data preparation executed by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataPreparation")]
        public virtual DataPreparation DataPreparation { get; set; }

        /// <summary>The declaration declared by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("declaration")]
        public virtual Declaration Declaration { get; set; }

        /// <summary>
        /// The full path including filename in which this action is located, relative to the workspace root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("filePath")]
        public virtual string FilePath { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>The notebook executed by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("notebook")]
        public virtual Notebook Notebook { get; set; }

        /// <summary>The database operations executed by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operations")]
        public virtual Operations Operations { get; set; }

        /// <summary>The property graph created by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("propertyGraph")]
        public virtual PropertyGraph PropertyGraph { get; set; }

        /// <summary>The database relation created/updated by this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relation")]
        public virtual Relation Relation { get; set; }

        /// <summary>This action's identifier. Unique within the compilation result.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual Target Target { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ComputeRepositoryAccessTokenStatus` response message.</summary>
    public class ComputeRepositoryAccessTokenStatusResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Indicates the status of the Git access token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tokenStatus")]
        public virtual string TokenStatus { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Config for all repositories in a given project and location.</summary>
    public class Config : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The default KMS key that is used if no encryption key is provided when a repository is created.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultKmsKeyName")]
        public virtual string DefaultKmsKeyName { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Identifier. The config name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes encryption state of a resource.</summary>
    public class DataEncryptionState : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The KMS key version name with which data of a resource is encrypted.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kmsKeyVersionName")]
        public virtual string KmsKeyVersionName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Defines a compiled Data Preparation entity</summary>
    public class DataPreparation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// SQL definition for a Data Preparation. Contains a SQL query and additional context information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentsSql")]
        public virtual SqlDefinition ContentsSql { get; set; }

        /// <summary>The data preparation definition, stored as a YAML string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentsYaml")]
        public virtual string ContentsYaml { get; set; }

        /// <summary>A list of actions that this action depends on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dependencyTargets")]
        public virtual System.Collections.Generic.IList<Target> DependencyTargets { get; set; }

        /// <summary>Whether this action is disabled (i.e. should not be run).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Arbitrary, user-defined tags on this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a workflow action that will run a Data Preparation.</summary>
    public class DataPreparationAction : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// SQL definition for a Data Preparation. Contains a SQL query and additional context information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentsSql")]
        public virtual ActionSqlDefinition ContentsSql { get; set; }

        /// <summary>
        /// Output only. YAML representing the contents of the data preparation. Can be used to show the customer what
        /// the input was to their workflow.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentsYaml")]
        public virtual string ContentsYaml { get; set; }

        /// <summary>Output only. The generated BigQuery SQL script that will be executed. For reference only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("generatedSql")]
        public virtual string GeneratedSql { get; set; }

        /// <summary>
        /// Output only. The ID of the BigQuery job that executed the SQL in sql_script. Only set once the job has
        /// started to run.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jobId")]
        public virtual string JobId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a relation which is not managed by Dataform but which may be referenced by Dataform actions.
    /// </summary>
    public class Declaration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Descriptor for the relation and its columns. Used as documentation only, i.e. values here will result in no
        /// changes to the relation's metadata.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationDescriptor")]
        public virtual RelationDescriptor RelationDescriptor { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`DeleteBranch` request message.</summary>
    public class DeleteBranchRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The name of the branch in the Git repository to delete.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("branch")]
        public virtual string Branch { get; set; }

        /// <summary>
        /// Optional. If set to true, any non-pushed commits on the branch will be deleted. Upstream branch name will be
        /// the same as the branch to delete.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("force")]
        public virtual System.Nullable<bool> Force { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`DeleteBranch` response message.</summary>
    public class DeleteBranchResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the delete file operation.</summary>
    public class DeleteFile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`DeleteFolderTree` request message.</summary>
    public class DeleteFolderTreeRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If `false` (default): The operation will fail if any Repository within the folder hierarchy has
        /// associated Release Configs or Workflow Configs. If `true`: The operation will attempt to delete everything,
        /// including any Release Configs and Workflow Configs linked to Repositories within the folder hierarchy. This
        /// permanently removes schedules and resources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("force")]
        public virtual System.Nullable<bool> Force { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`DeleteRepositoryLongRunning` request message.</summary>
    public class DeleteRepositoryLongRunningRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If set to true, child resources of this repository (compilation results and workflow invocations)
        /// will also be deleted. Otherwise, the request will only succeed if the repository has no child resources.
        /// **Note:** *This flag doesn't support deletion of workspaces, release configs or workflow configs. If any of
        /// such resources exists in the repository, the request will fail.*
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("force")]
        public virtual System.Nullable<bool> Force { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`DeleteTeamFolderTree` request message.</summary>
    public class DeleteTeamFolderTreeRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If `false` (default): The operation will fail if any Repository within the folder hierarchy has
        /// associated Release Configs or Workflow Configs. If `true`: The operation will attempt to delete everything,
        /// including any Release Configs and Workflow Configs linked to Repositories within the folder hierarchy. This
        /// permanently removes schedules and resources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("force")]
        public virtual System.Nullable<bool> Force { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single entry in a directory.</summary>
    public class DirectoryEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A child directory in the directory. The path is returned including the full folder structure from the root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directory")]
        public virtual string Directory { get; set; }

        /// <summary>
        /// A file in the directory. The path is returned including the full folder structure from the root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("file")]
        public virtual string File { get; set; }

        /// <summary>Entry with metadata.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metadata")]
        public virtual FilesystemEntryMetadata Metadata { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Client-facing representation of a directory entry in search results.</summary>
    public class DirectorySearchResult : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>File system path relative to the workspace root.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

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

    /// <summary>Includes configuration options for repository end user authentication.</summary>
    public class EndUserAuthConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. OAuth configuration for repository end user authentication.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthConfig")]
        public virtual OAuthConfig OauthConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Includes configuration options for end user authentication.</summary>
    public class EndUserAuthenticationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. OAuth configuration for end user authentication.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oauthConfig")]
        public virtual OAuthConfig OauthConfig { get; set; }

        /// <summary>Output only. Email address of the user to run workflow invocations under.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userEmail")]
        public virtual string UserEmail { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Error table information, used to write error data into a BigQuery table.</summary>
    public class ErrorTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Error table partition expiration in days. Only positive values are allowed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retentionDays")]
        public virtual System.Nullable<int> RetentionDays { get; set; }

        /// <summary>Error Table target.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual Target Target { get; set; }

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

    /// <summary>Response message for `FetchCurrentWorkspaceBranch` method.</summary>
    public class FetchCurrentWorkspaceBranchResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The name of the current branch for the workspace.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("branchName")]
        public virtual string BranchName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`FetchFileDiff` response message.</summary>
    public class FetchFileDiffResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The raw formatted Git diff for the file.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("formattedDiff")]
        public virtual string FormattedDiff { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`FetchFileGitStatuses` response message.</summary>
    public class FetchFileGitStatusesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A list of all files which have uncommitted Git changes. There will only be a single entry for any given
        /// file.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uncommittedFileChanges")]
        public virtual System.Collections.Generic.IList<UncommittedFileChange> UncommittedFileChanges { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`FetchGitAheadBehind` response message.</summary>
    public class FetchGitAheadBehindResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The number of commits in the remote branch that are not in the workspace.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitsAhead")]
        public virtual System.Nullable<int> CommitsAhead { get; set; }

        /// <summary>The number of commits in the workspace that are not in the remote branch.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commitsBehind")]
        public virtual System.Nullable<int> CommitsBehind { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`FetchRemoteBranches` response message.</summary>
    public class FetchRemoteBranchesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The remote repository's branch names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("branches")]
        public virtual System.Collections.Generic.IList<string> Branches { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`FetchRepositoryHistory` response message.</summary>
    public class FetchRepositoryHistoryResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of commit logs, ordered by 'git log' default order.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commits")]
        public virtual System.Collections.Generic.IList<CommitLogEntry> Commits { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for `FetchWorkspaceBranches` method.</summary>
    public class FetchWorkspaceBranchesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The branches in the workspace.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("branches")]
        public virtual System.Collections.Generic.IList<BranchMetadata> Branches { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`FetchWorkspaceHistory` response message.</summary>
    public class FetchWorkspaceHistoryResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of commit logs, ordered by 'git log' default order.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commits")]
        public virtual System.Collections.Generic.IList<CommitLogEntry> Commits { get; set; }

        /// <summary>
        /// Optional. A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted,
        /// there are no subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Whether this response reaches the shallow boundary of the repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reachesShallowBoundary")]
        public virtual System.Nullable<bool> ReachesShallowBoundary { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single file operation to the repository.</summary>
    public class FileOperation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Represents the delete operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deleteFile")]
        public virtual DeleteFile DeleteFile { get; set; }

        /// <summary>Represents the write operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("writeFile")]
        public virtual WriteFile WriteFile { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Client-facing representation of a file entry in search results.</summary>
    public class FileSearchResult : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>File system path relative to the file tree root.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents metadata for a single entry in a filesystem.</summary>
    public class FilesystemEntryMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Provides the size of the entry in bytes. For directories, this will be 0.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sizeBytes")]
        public virtual System.Nullable<long> SizeBytes { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Represents the time of the last modification of the entry.</summary>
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
    /// Represents a Dataform Folder. This is a resource that is used to organize Files and other Folders and provide
    /// hierarchical access controls.
    /// </summary>
    public class Folder : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The containing Folder resource name. This should take the format:
        /// projects/{project}/locations/{location}/folders/{folder},
        /// projects/{project}/locations/{location}/teamFolders/{teamFolder}, or just "" if this is a root Folder. This
        /// field can only be updated through MoveFolder.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containingFolder")]
        public virtual string ContainingFolder { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp of when the Folder was created.</summary>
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

        /// <summary>Output only. The IAM principal identifier of the creator of the Folder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creatorIamPrincipal")]
        public virtual string CreatorIamPrincipal { get; set; }

        /// <summary>Required. The Folder's user-friendly name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Identifier. The Folder's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. The resource name of the TeamFolder that this Folder is associated with. This should take the
        /// format: projects/{project}/locations/{location}/teamFolders/{teamFolder}. If this is not set, the Folder is
        /// not associated with a TeamFolder and is a UserFolder.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("teamFolderName")]
        public virtual string TeamFolderName { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The timestamp of when the Folder was last updated.</summary>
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

    /// <summary>Represents a single content entry.</summary>
    public class FolderContentsEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A subfolder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("folder")]
        public virtual Folder Folder { get; set; }

        /// <summary>A repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("repository")]
        public virtual Repository Repository { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configures the destination for a repository snapshot.</summary>
    public class GcsRepositorySnapshotDestination : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The Google Cloud Storage destination to upload the repository snapshot to. Format:
        /// `gs://bucket-name/path/`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("repositorySnapshotUri")]
        public virtual string RepositorySnapshotUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Metadata about a repository snapshot stored in Google Cloud Storage.</summary>
    public class GcsRepositorySnapshotMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The crc32c checksum of the repository snapshot, big-endian base64 encoded.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crc32cChecksum")]
        public virtual string Crc32cChecksum { get; set; }

        /// <summary>
        /// Output only. The generation number of the Cloud Storage object. See
        /// https://cloud.google.com/storage/docs/metadata#generation-number.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("generation")]
        public virtual System.Nullable<long> Generation { get; set; }

        /// <summary>Output only. The Google Cloud Storage URI of the repository snapshot.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("repositorySnapshotUri")]
        public virtual string RepositorySnapshotUri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Controls Git remote configuration for a repository.</summary>
    public class GitRemoteSettings : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Resource name for the Account Connector used for personal authentication. Must be in the format
        /// `projects/*/locations/*/accountConnectors/*`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("accountConnector")]
        public virtual string AccountConnector { get; set; }

        /// <summary>
        /// Optional. The name of the Secret Manager secret version to use as an authentication token for Git
        /// operations. Must be in the format `projects/*/secrets/*/versions/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authenticationTokenSecretVersion")]
        public virtual string AuthenticationTokenSecretVersion { get; set; }

        /// <summary>Optional. The Git remote's default branch name. If not set, `main` will be used.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultBranch")]
        public virtual string DefaultBranch { get; set; }

        /// <summary>
        /// Output only. The Git remote's effective default branch name. This is the default branch name of the Git
        /// remote if it is set, otherwise it is `main`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveDefaultBranch")]
        public virtual string EffectiveDefaultBranch { get; set; }

        /// <summary>
        /// Optional. Resource name for the `GitRepositoryLink` used for machine credentials. Must be in the format
        /// `projects/*/locations/*/connections/*/gitRepositoryLinks/*`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitRepositoryLink")]
        public virtual string GitRepositoryLink { get; set; }

        /// <summary>Optional. Authentication fields for remote uris using SSH protocol.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sshAuthenticationConfig")]
        public virtual SshAuthenticationConfig SshAuthenticationConfig { get; set; }

        /// <summary>
        /// Output only. Deprecated: The field does not contain any token status information. Instead use
        /// https://cloud.google.com/dataform/reference/rest/v1beta1/projects.locations.repositories/computeAccessTokenStatus
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tokenStatus")]
        public virtual string TokenStatus { get; set; }

        /// <summary>Required. The Git remote's URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("url")]
        public virtual string Url { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>An edge table entry in the property graph schema.</summary>
    public class GraphEdgeTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Backing table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataSource")]
        public virtual Target DataSource { get; set; }

        /// <summary>Destination endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destination")]
        public virtual GraphEndpoint Destination { get; set; }

        /// <summary>Edge table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edgeName")]
        public virtual string EdgeName { get; set; }

        /// <summary>Key columns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keys")]
        public virtual System.Collections.Generic.IList<string> Keys { get; set; }

        /// <summary>Attached labels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IList<GraphLabel> Labels { get; set; }

        /// <summary>Source endpoint.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual GraphEndpoint Source { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Join specification linking an edge table to a node table.</summary>
    public class GraphEndpoint : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Join columns on the edge table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edgeColumns")]
        public virtual System.Collections.Generic.IList<string> EdgeColumns { get; set; }

        /// <summary>Referenced node table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("node")]
        public virtual string Node { get; set; }

        /// <summary>Join columns on the node table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeColumns")]
        public virtual System.Collections.Generic.IList<string> NodeColumns { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A field exposed by a label.</summary>
    public class GraphField : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Human-readable description of the field.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Optional SQL expression. If empty, maps to a source column.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expression")]
        public virtual string Expression { get; set; }

        /// <summary>Field name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fieldName")]
        public virtual string FieldName { get; set; }

        /// <summary>Alternative names for the field.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("synonyms")]
        public virtual System.Collections.Generic.IList<string> Synonyms { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A label attached to a node table or edge table.</summary>
    public class GraphLabel : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>If true, expose all source columns as fields.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("allColumns")]
        public virtual System.Nullable<bool> AllColumns { get; set; }

        /// <summary>Human-readable description of the label.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Columns to exclude when all_columns is true.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludedColumns")]
        public virtual System.Collections.Generic.IList<string> ExcludedColumns { get; set; }

        /// <summary>Fields exposed by this label.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fields")]
        public virtual System.Collections.Generic.IList<GraphField> Fields { get; set; }

        /// <summary>Whether this is the default label for its container.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isDefault")]
        public virtual System.Nullable<bool> IsDefault { get; set; }

        /// <summary>Label name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labelName")]
        public virtual string LabelName { get; set; }

        /// <summary>Alternative names for the label.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("synonyms")]
        public virtual System.Collections.Generic.IList<string> Synonyms { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A node table entry in the property graph schema.</summary>
    public class GraphNodeTable : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Backing table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataSource")]
        public virtual Target DataSource { get; set; }

        /// <summary>Key columns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keys")]
        public virtual System.Collections.Generic.IList<string> Keys { get; set; }

        /// <summary>Attached labels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IList<GraphLabel> Labels { get; set; }

        /// <summary>Node table name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodeName")]
        public virtual string NodeName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Contains metadata about the IAM policy override for a given Dataform resource. If is_active is true, this the
    /// policy encoded in iam_policy_name is the source of truth for this resource. Will be provided in internal ESV2
    /// views for: Workspaces, Repositories, Folders, TeamFolders.
    /// </summary>
    public class IamPolicyOverrideView : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The IAM policy name for the resource.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iamPolicyName")]
        public virtual PolicyName IamPolicyName { get; set; }

        /// <summary>Whether the IAM policy encoded in this view is active.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isActive")]
        public virtual System.Nullable<bool> IsActive { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Load definition for incremental load modes</summary>
    public class IncrementalLoadMode : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Column name for incremental load modes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("column")]
        public virtual string Column { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains settings for relations of type `INCREMENTAL_TABLE`.</summary>
    public class IncrementalTableConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>SQL statements to be executed after inserting new rows into the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("incrementalPostOperations")]
        public virtual System.Collections.Generic.IList<string> IncrementalPostOperations { get; set; }

        /// <summary>SQL statements to be executed before inserting new rows into the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("incrementalPreOperations")]
        public virtual System.Collections.Generic.IList<string> IncrementalPreOperations { get; set; }

        /// <summary>
        /// The SELECT query which returns rows which should be inserted into the relation if it already exists and is
        /// not being refreshed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("incrementalSelectQuery")]
        public virtual string IncrementalSelectQuery { get; set; }

        /// <summary>Whether this table should be protected from being refreshed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("refreshDisabled")]
        public virtual System.Nullable<bool> RefreshDisabled { get; set; }

        /// <summary>
        /// A set of columns or SQL expressions used to define row uniqueness. If any duplicates are discovered (as
        /// defined by `unique_key_parts`), only the newly selected rows (as defined by `incremental_select_query`) will
        /// be included in the relation.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uniqueKeyParts")]
        public virtual System.Collections.Generic.IList<string> UniqueKeyParts { get; set; }

        /// <summary>
        /// A SQL expression conditional used to limit the set of existing rows considered for a merge operation (see
        /// `unique_key_parts` for more information).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updatePartitionFilter")]
        public virtual string UpdatePartitionFilter { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`InstallNpmPackages` request message.</summary>
    public class InstallNpmPackagesRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The pipeline options which defines the pipeline type and path within the Git repository.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pipelineConfig")]
        public virtual PipelineConfig PipelineConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`InstallNpmPackages` response message.</summary>
    public class InstallNpmPackagesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a time interval, encoded as a Timestamp start (inclusive) and a Timestamp end (exclusive). The start
    /// must be less than or equal to the end. When the start equals the end, the interval is empty (matches no time).
    /// When both start and end are unspecified, the interval matches any time.
    /// </summary>
    public class Interval : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _endTimeRaw;

        private object _endTime;

        /// <summary>
        /// Optional. Exclusive end of the interval. If specified, a Timestamp matching this interval will have to be
        /// before the end.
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
        /// Optional. Inclusive start of the interval. If specified, a Timestamp matching this interval will have to be
        /// the same or after the start.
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

    /// <summary>
    /// Includes various configuration options for a workflow invocation. If both `included_targets` and `included_tags`
    /// are unset, all actions will be included.
    /// </summary>
    public class InvocationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Maximum number of actions that can be executed concurrently.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("concurrentActionsLimit")]
        public virtual System.Nullable<int> ConcurrentActionsLimit { get; set; }

        /// <summary>
        /// Output only. Indicates whether OpenLineage events are emitted for actions in this workflow invocation.
        /// Reflects the resolved emission state (from `workflow_settings.yaml` and `lineage_emission_mode`).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("effectiveLineageEmissionMode")]
        public virtual string EffectiveLineageEmissionMode { get; set; }

        /// <summary>
        /// Optional. Configuration for end user authentication. Do not set if `service_account` is used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endUserAuthConfig")]
        public virtual EndUserAuthenticationConfig EndUserAuthConfig { get; set; }

        /// <summary>Optional. Specifies the execution mode for the workflow invocation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("executionMode")]
        public virtual string ExecutionMode { get; set; }

        /// <summary>Optional. When set to true, any incremental tables will be fully refreshed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullyRefreshIncrementalTablesEnabled")]
        public virtual System.Nullable<bool> FullyRefreshIncrementalTablesEnabled { get; set; }

        /// <summary>Optional. The set of tags to include.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includedTags")]
        public virtual System.Collections.Generic.IList<string> IncludedTags { get; set; }

        /// <summary>Optional. The set of action identifiers to include.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includedTargets")]
        public virtual System.Collections.Generic.IList<Target> IncludedTargets { get; set; }

        /// <summary>Optional. Override for OpenLineage emission (set on an invocation or a WorkflowConfig).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lineageEmissionMode")]
        public virtual string LineageEmissionMode { get; set; }

        /// <summary>
        /// Optional. Specifies the priority for query execution in BigQuery. More information can be found at
        /// https://cloud.google.com/bigquery/docs/running-queries#queries.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryPriority")]
        public virtual string QueryPriority { get; set; }

        /// <summary>Optional. The service account to run workflow invocations under.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccount")]
        public virtual string ServiceAccount { get; set; }

        /// <summary>Optional. When set to true, transitive dependencies of included actions will be executed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transitiveDependenciesIncluded")]
        public virtual System.Nullable<bool> TransitiveDependenciesIncluded { get; set; }

        /// <summary>Optional. When set to true, transitive dependents of included actions will be executed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transitiveDependentsIncluded")]
        public virtual System.Nullable<bool> TransitiveDependentsIncluded { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ListCompilationResults` response message.</summary>
    public class ListCompilationResultsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of compilation results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compilationResults")]
        public virtual System.Collections.Generic.IList<CompilationResult> CompilationResults { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations which could not be reached.</summary>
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

    /// <summary>`ListReleaseConfigs` response message.</summary>
    public class ListReleaseConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of release configs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("releaseConfigs")]
        public virtual System.Collections.Generic.IList<ReleaseConfig> ReleaseConfigs { get; set; }

        /// <summary>Locations which could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ListRepositories` response message.</summary>
    public class ListRepositoriesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of repositories.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("repositories")]
        public virtual System.Collections.Generic.IList<Repository> Repositories { get; set; }

        /// <summary>Locations which could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ListWorkflowConfigs` response message.</summary>
    public class ListWorkflowConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations which could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>List of workflow configs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowConfigs")]
        public virtual System.Collections.Generic.IList<WorkflowConfig> WorkflowConfigs { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ListWorkflowInvocations` response message.</summary>
    public class ListWorkflowInvocationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations which could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>List of workflow invocations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowInvocations")]
        public virtual System.Collections.Generic.IList<WorkflowInvocation> WorkflowInvocations { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ListWorkspaces` response message.</summary>
    public class ListWorkspacesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Locations which could not be reached.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreachable")]
        public virtual System.Collections.Generic.IList<string> Unreachable { get; set; }

        /// <summary>List of workspaces.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workspaces")]
        public virtual System.Collections.Generic.IList<Workspace> Workspaces { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Simplified load configuration for actions</summary>
    public class LoadConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Append into destination table</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("append")]
        public virtual SimpleLoadMode Append { get; set; }

        /// <summary>
        /// Insert records where the value exceeds the previous maximum value for a column in the destination table
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maximum")]
        public virtual IncrementalLoadMode Maximum { get; set; }

        /// <summary>Replace destination table</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("replace")]
        public virtual SimpleLoadMode Replace { get; set; }

        /// <summary>
        /// Insert records where the value of a column is not already present in the destination table
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unique")]
        public virtual IncrementalLoadMode Unique { get; set; }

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

    /// <summary>`MakeDirectory` request message.</summary>
    public class MakeDirectoryRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The directory's full path including directory name, relative to the workspace root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`MakeDirectory` response message.</summary>
    public class MakeDirectoryResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`MoveDirectory` request message.</summary>
    public class MoveDirectoryRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The new path for the directory including directory name, rooted at workspace root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newPath")]
        public virtual string NewPath { get; set; }

        /// <summary>
        /// Required. The directory's full path including directory name, relative to the workspace root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`MoveDirectory` response message.</summary>
    public class MoveDirectoryResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`MoveFile` request message.</summary>
    public class MoveFileRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The file's new path including filename, relative to the workspace root.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newPath")]
        public virtual string NewPath { get; set; }

        /// <summary>Required. The file's full path including filename, relative to the workspace root.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`MoveFile` response message.</summary>
    public class MoveFileResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`MoveFolder` request message.</summary>
    public class MoveFolderRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The name of the Folder, TeamFolder, or root location to move the Folder to. Can be in the format
        /// of: "" to move into the root User folder, `projects/*/locations/*/folders/*`,
        /// `projects/*/locations/*/teamFolders/*`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationContainingFolder")]
        public virtual string DestinationContainingFolder { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`MoveRepository` request message.</summary>
    public class MoveRepositoryRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The name of the Folder, TeamFolder, or root location to move the repository to. Can be in the
        /// format of: "" to move into the root User folder, `projects/*/locations/*/folders/*`,
        /// `projects/*/locations/*/teamFolders/*`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationContainingFolder")]
        public virtual string DestinationContainingFolder { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a notebook.</summary>
    public class Notebook : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The contents of the notebook.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contents")]
        public virtual string Contents { get; set; }

        /// <summary>A list of actions that this action depends on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dependencyTargets")]
        public virtual System.Collections.Generic.IList<Target> DependencyTargets { get; set; }

        /// <summary>Whether this action is disabled (i.e. should not be run).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Arbitrary, user-defined tags on this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a workflow action that will run against a Notebook runtime.</summary>
    public class NotebookAction : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The code contents of a Notebook to be run.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contents")]
        public virtual string Contents { get; set; }

        /// <summary>Output only. The path to the notebook file in the repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("filePath")]
        public virtual string FilePath { get; set; }

        /// <summary>
        /// Output only. The ID of the Gemini Enterprise Agent Platform job that executed the notebook in contents and
        /// also the ID used for the outputs created in Google Cloud Storage buckets. Only set once the job has started
        /// to run.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jobId")]
        public virtual string JobId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configures various aspects of Dataform notebook runtime.</summary>
    public class NotebookRuntimeOptions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The resource name of the [Colab runtime template] (https://cloud.google.com/colab/docs/runtimes),
        /// from which a runtime is created for notebook executions. If not specified, a runtime is created with Colab's
        /// default specifications.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aiPlatformNotebookRuntimeTemplate")]
        public virtual string AiPlatformNotebookRuntimeTemplate { get; set; }

        /// <summary>
        /// Optional. The Google Cloud Storage location to upload the result to. Format: `gs://bucket-name`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsOutputBucket")]
        public virtual string GcsOutputBucket { get; set; }

        /// <summary>
        /// Optional. The Google Cloud Storage destination to upload the snapshot to. For empty URI it defaults to the
        /// provided gcs_output_bucket. Format: `gs://bucket-name/path/`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gcsRepositorySnapshotDestination")]
        public virtual GcsRepositorySnapshotDestination GcsRepositorySnapshotDestination { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>OAuth configuration for end user authentication.</summary>
    public class OAuthConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Additional OAuth scopes to use for BigQuery executions. Scopes always in use:
        /// `https://www.googleapis.com/auth/bigquery`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalOauthScopes")]
        public virtual System.Collections.Generic.IList<string> AdditionalOauthScopes { get; set; }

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

        /// <summary>
        /// Output only. Identifies whether the user has requested cancellation of the operation. Operations that have
        /// been cancelled successfully have google.longrunning.Operation.error value with a google.rpc.Status.code of
        /// `1`, corresponding to `Code.CANCELLED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cancelRequested")]
        public virtual System.Nullable<bool> CancelRequested { get; set; }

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

        /// <summary>Output only. Human-readable status of the operation, if any.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("statusDetail")]
        public virtual string StatusDetail { get; set; }

        /// <summary>Output only. Server-defined resource path for the target of the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual string Target { get; set; }

        /// <summary>Output only. Name of the verb executed by the operation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verb")]
        public virtual string Verb { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a list of arbitrary database operations.</summary>
    public class Operations : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of actions that this action depends on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dependencyTargets")]
        public virtual System.Collections.Generic.IList<Target> DependencyTargets { get; set; }

        /// <summary>Whether this action is disabled (i.e. should not be run).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Whether these operations produce an output relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hasOutput")]
        public virtual System.Nullable<bool> HasOutput { get; set; }

        /// <summary>A list of arbitrary SQL statements that will be executed without alteration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queries")]
        public virtual System.Collections.Generic.IList<string> Queries { get; set; }

        /// <summary>Descriptor for any output relation and its columns. Only set if `has_output` is true.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationDescriptor")]
        public virtual RelationDescriptor RelationDescriptor { get; set; }

        /// <summary>Arbitrary, user-defined tags on this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Defines the pipeline type and path within the Git repository.</summary>
    public class PipelineConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The relative path within the Git repository where the pipeline is defined. For example, for a
        /// Dataform pipeline, it is a path to the folder where `workflow_settings.yaml` or `dataform.json` is located.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>Required. The type of the pipeline.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pipelineType")]
        public virtual string PipelineType { get; set; }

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

    /// <summary>
    /// An internal name for an IAM policy, based on the resource to which the policy applies. Not to be confused with a
    /// resource's external full resource name. For more information on this distinction, see
    /// go/iam-full-resource-names.
    /// </summary>
    public class PolicyName : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Identifies an instance of the type. ID format varies by type. The ID format is defined in the IAM .service
        /// file that defines the type, either in path_mapping or in a comment.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>
        /// For Cloud IAM: The location of the Policy. Must be empty or "global" for Policies owned by global IAM. Must
        /// name a region from prodspec/cloud-iam-cloudspec for Regional IAM Policies, see
        /// go/iam-faq#where-is-iam-currently-deployed. For Local IAM: This field should be set to "local".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>
        /// Resource type. Types are defined in IAM's .service files. Valid values for type might be 'storage_buckets',
        /// 'compute_instances', 'resourcemanager_customers', 'billing_accounts', etc.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Metadata used to identify if a resource is user scoped.</summary>
    public class PrivateResourceMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. If true, this resource is user-scoped, meaning it is either a workspace or sourced from a
        /// workspace.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userScoped")]
        public virtual System.Nullable<bool> UserScoped { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a BigQuery property graph action. Defines a graph schema over one or more source tables (node tables)
    /// joined by relationship tables (edge tables), rendered as a CREATE PROPERTY GRAPH DDL statement.
    /// </summary>
    public class PropertyGraph : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A list of actions that this action depends on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dependencyTargets")]
        public virtual System.Collections.Generic.IList<Target> DependencyTargets { get; set; }

        /// <summary>Human-readable description of the property graph.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Whether this action is disabled (i.e. should not be run).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Edge tables in the property graph.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edges")]
        public virtual System.Collections.Generic.IList<GraphEdgeTable> Edges { get; set; }

        /// <summary>Rendered CREATE PROPERTY GRAPH DDL body.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("graphBody")]
        public virtual string GraphBody { get; set; }

        /// <summary>Node tables in the property graph.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nodes")]
        public virtual System.Collections.Generic.IList<GraphNodeTable> Nodes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`PullGitCommits` request message.</summary>
    public class PullGitCommitsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The author of any merge commit which may be created as a result of merging fetched Git commits
        /// into this workspace.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual CommitAuthor Author { get; set; }

        /// <summary>
        /// Optional. The name of the branch in the Git remote from which to pull commits. If left unset, the
        /// repository's default branch name will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("remoteBranch")]
        public virtual string RemoteBranch { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`PullGitCommits` response message.</summary>
    public class PullGitCommitsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`PushGitCommits` request message.</summary>
    public class PushGitCommitsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The name of the branch in the Git remote to which commits should be pushed. If left unset, the
        /// repository's default branch name will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("remoteBranch")]
        public virtual string RemoteBranch { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`PushGitCommits` response message.</summary>
    public class PushGitCommitsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`QueryCompilationResultActions` response message.</summary>
    public class QueryCompilationResultActionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of compilation result actions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compilationResultActions")]
        public virtual System.Collections.Generic.IList<CompilationResultAction> CompilationResultActions { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`QueryDirectoryContents` response message.</summary>
    public class QueryDirectoryContentsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of entries in the directory.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directoryEntries")]
        public virtual System.Collections.Generic.IList<DirectoryEntry> DirectoryEntries { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`QueryFolderContents` response message.</summary>
    public class QueryFolderContentsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of entries in the folder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entries")]
        public virtual System.Collections.Generic.IList<FolderContentsEntry> Entries { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`QueryRepositoryDirectoryContents` response message.</summary>
    public class QueryRepositoryDirectoryContentsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of entries in the directory.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directoryEntries")]
        public virtual System.Collections.Generic.IList<DirectoryEntry> DirectoryEntries { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`QueryTeamFolderContents` response message.</summary>
    public class QueryTeamFolderContentsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of entries in the TeamFolder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entries")]
        public virtual System.Collections.Generic.IList<TeamFolderContentsEntry> Entries { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`QueryUserRootContents` response message.</summary>
    public class QueryUserRootContentsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of entries in the folder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entries")]
        public virtual System.Collections.Generic.IList<RootContentsEntry> Entries { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`QueryWorkflowInvocationActions` response message.</summary>
    public class QueryWorkflowInvocationActionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of workflow invocation actions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowInvocationActions")]
        public virtual System.Collections.Generic.IList<WorkflowInvocationAction> WorkflowInvocationActions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ReadFile` response message.</summary>
    public class ReadFileResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The file's contents.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fileContents")]
        public virtual string FileContents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ReadRepositoryFile` response message.</summary>
    public class ReadRepositoryFileResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The file's contents.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contents")]
        public virtual string Contents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a database relation.</summary>
    public class Relation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Additional options that will be provided as key/value pairs into the options clause of a create table/view
        /// statement. See https://cloud.google.com/bigquery/docs/reference/standard-sql/data-definition-language for
        /// more information on which options are supported.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalOptions")]
        public virtual System.Collections.Generic.IDictionary<string, string> AdditionalOptions { get; set; }

        /// <summary>A list of columns or SQL expressions used to cluster the table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clusterExpressions")]
        public virtual System.Collections.Generic.IList<string> ClusterExpressions { get; set; }

        /// <summary>
        /// Optional. The connection specifying the credentials to be used to read and write to external storage, such
        /// as Cloud Storage. The connection can have the form `{project}.{location}.{connection_id}` or
        /// `projects/{project}/locations/{location}/connections/{connection_id}`, or be set to DEFAULT.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connection")]
        public virtual string Connection { get; set; }

        /// <summary>A list of actions that this action depends on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dependencyTargets")]
        public virtual System.Collections.Generic.IList<Target> DependencyTargets { get; set; }

        /// <summary>Whether this action is disabled (i.e. should not be run).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Optional. The file format for the BigQuery table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fileFormat")]
        public virtual string FileFormat { get; set; }

        /// <summary>
        /// Configures `INCREMENTAL_TABLE` settings for this relation. Only set if `relation_type` is
        /// `INCREMENTAL_TABLE`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("incrementalTableConfig")]
        public virtual IncrementalTableConfig IncrementalTableConfig { get; set; }

        /// <summary>Sets the partition expiration in days.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("partitionExpirationDays")]
        public virtual System.Nullable<int> PartitionExpirationDays { get; set; }

        /// <summary>The SQL expression used to partition the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("partitionExpression")]
        public virtual string PartitionExpression { get; set; }

        /// <summary>SQL statements to be executed after creating the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postOperations")]
        public virtual System.Collections.Generic.IList<string> PostOperations { get; set; }

        /// <summary>SQL statements to be executed before creating the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("preOperations")]
        public virtual System.Collections.Generic.IList<string> PreOperations { get; set; }

        /// <summary>Descriptor for the relation and its columns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationDescriptor")]
        public virtual RelationDescriptor RelationDescriptor { get; set; }

        /// <summary>The type of this relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationType")]
        public virtual string RelationType { get; set; }

        /// <summary>
        /// Specifies whether queries on this table must include a predicate filter that filters on the partitioning
        /// column.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requirePartitionFilter")]
        public virtual System.Nullable<bool> RequirePartitionFilter { get; set; }

        /// <summary>The SELECT query which returns rows which this relation should contain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("selectQuery")]
        public virtual string SelectQuery { get; set; }

        /// <summary>
        /// Optional. The fully qualified location prefix of the external folder where table data is stored. The URI
        /// should be in the format `gs://bucket/path_to_table/`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageUri")]
        public virtual string StorageUri { get; set; }

        /// <summary>Optional. The table format for the BigQuery table.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tableFormat")]
        public virtual string TableFormat { get; set; }

        /// <summary>Arbitrary, user-defined tags on this action.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a relation and its columns.</summary>
    public class RelationDescriptor : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A set of BigQuery labels that should be applied to the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryLabels")]
        public virtual System.Collections.Generic.IDictionary<string, string> BigqueryLabels { get; set; }

        /// <summary>A list of descriptions of columns within the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("columns")]
        public virtual System.Collections.Generic.IList<ColumnDescriptor> Columns { get; set; }

        /// <summary>A text description of the relation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a Dataform release configuration.</summary>
    public class ReleaseConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. If set, fields of `code_compilation_config` override the default compilation settings that are
        /// specified in dataform.json.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("codeCompilationConfig")]
        public virtual CodeCompilationConfig CodeCompilationConfig { get; set; }

        /// <summary>
        /// Optional. Optional schedule (in cron format) for automatic creation of compilation results.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cronSchedule")]
        public virtual string CronSchedule { get; set; }

        /// <summary>Optional. Disables automatic creation of compilation results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>
        /// Required. Git commit/tag/branch name at which the repository should be compiled. Must exist in the remote
        /// repository. Examples: - a commit SHA: `12ade345` - a tag: `tag1` - a branch name: `branch1`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitCommitish")]
        public virtual string GitCommitish { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Identifier. The release config's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Records of the 10 most recent scheduled release attempts, ordered in descending order of
        /// `release_time`. Updated whenever automatic creation of a compilation result is triggered by cron_schedule.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recentScheduledReleaseRecords")]
        public virtual System.Collections.Generic.IList<ScheduledReleaseRecord> RecentScheduledReleaseRecords { get; set; }

        /// <summary>
        /// Optional. The name of the currently released compilation result for this release config. This value is
        /// updated when a compilation result is automatically created from this release config (using cron_schedule),
        /// or when this resource is updated by API call (perhaps to roll back to an earlier release). The compilation
        /// result must have been created using this release config. Must be in the format
        /// `projects/*/locations/*/repositories/*/compilationResults/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("releaseCompilationResult")]
        public virtual string ReleaseCompilationResult { get; set; }

        /// <summary>
        /// Optional. Specifies the time zone to be used when interpreting cron_schedule. Must be a time zone name from
        /// the [time zone database](https://en.wikipedia.org/wiki/List_of_tz_database_time_zones). If left unspecified,
        /// the default is `UTC`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual string TimeZone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`RemoveDirectory` request message.</summary>
    public class RemoveDirectoryRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The directory's full path including directory name, relative to the workspace root.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`RemoveDirectory` response message.</summary>
    public class RemoveDirectoryResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`RemoveFile` request message.</summary>
    public class RemoveFileRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The file's full path including filename, relative to the workspace root.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`RemoveFile` response message.</summary>
    public class RemoveFileResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a Dataform Git repository.</summary>
    public class Repository : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The name of the containing folder of the repository. The field is immutable and it can be modified
        /// via a MoveRepository operation. Format: `projects/*/locations/*/folders/*`. or
        /// `projects/*/locations/*/teamFolders/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("containingFolder")]
        public virtual string ContainingFolder { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp of when the repository was created.</summary>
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
        /// Output only. A data encryption state of a Git repository if this Repository is protected by a KMS key.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataEncryptionState")]
        public virtual DataEncryptionState DataEncryptionState { get; set; }

        /// <summary>Optional. The repository's user-friendly name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Optional. Includes configuration options for end user authentication.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("endUserAuthConfig")]
        public virtual EndUserAuthConfig EndUserAuthConfig { get; set; }

        /// <summary>Optional. If set, configures this repository to be linked to a Git remote.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gitRemoteSettings")]
        public virtual GitRemoteSettings GitRemoteSettings { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>
        /// Optional. The reference to a KMS encryption key. If provided, it will be used to encrypt user data in the
        /// repository and all child resources. It is not possible to add or update the encryption key after the
        /// repository is created. Example:
        /// `projects/{kms_project}/locations/{location}/keyRings/{key_location}/cryptoKeys/{key}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kmsKeyName")]
        public virtual string KmsKeyName { get; set; }

        /// <summary>Optional. Repository user labels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("labels")]
        public virtual System.Collections.Generic.IDictionary<string, string> Labels { get; set; }

        /// <summary>Identifier. The repository's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Optional. The name of the Secret Manager secret version to be used to interpolate variables into the .npmrc
        /// file for package installation operations. Must be in the format `projects/*/secrets/*/versions/*`. The file
        /// itself must be in a JSON format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("npmrcEnvironmentVariablesSecretVersion")]
        public virtual string NpmrcEnvironmentVariablesSecretVersion { get; set; }

        /// <summary>Optional. The service account to run workflow invocations under.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccount")]
        public virtual string ServiceAccount { get; set; }

        /// <summary>
        /// Optional. Input only. If set to true, the authenticated user will be granted the roles/dataform.admin role
        /// on the created repository. To modify access to the created repository later apply setIamPolicy from
        /// https://cloud.google.com/dataform/reference/rest#rest-resource:-v1beta1.projects.locations.repositories
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("setAuthenticatedUserAdmin")]
        public virtual System.Nullable<bool> SetAuthenticatedUserAdmin { get; set; }

        /// <summary>
        /// Output only. The resource name of the TeamFolder that this Repository is associated with. This should take
        /// the format: projects/{project}/locations/{location}/teamFolders/{teamFolder}. If this is not set, the
        /// Repository is not associated with a TeamFolder.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("teamFolderName")]
        public virtual string TeamFolderName { get; set; }

        /// <summary>
        /// Optional. If set, fields of `workspace_compilation_overrides` override the default compilation settings that
        /// are specified in dataform.json when creating workspace-scoped compilation results. See documentation for
        /// `WorkspaceCompilationOverrides` for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workspaceCompilationOverrides")]
        public virtual WorkspaceCompilationOverrides WorkspaceCompilationOverrides { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ResetWorkspaceChanges` request message.</summary>
    public class ResetWorkspaceChangesRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. If set to true, untracked files will be deleted.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clean")]
        public virtual System.Nullable<bool> Clean { get; set; }

        /// <summary>
        /// Optional. Full file paths to reset back to their committed state including filename, rooted at workspace
        /// root. If left empty, all files will be reset.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("paths")]
        public virtual System.Collections.Generic.IList<string> Paths { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`ResetWorkspaceChanges` response message.</summary>
    public class ResetWorkspaceChangesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single content entry.</summary>
    public class RootContentsEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A subfolder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("folder")]
        public virtual Folder Folder { get; set; }

        /// <summary>A repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("repository")]
        public virtual Repository Repository { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A record of an attempt to create a workflow invocation for this workflow config.</summary>
    public class ScheduledExecutionRecord : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The error status encountered upon this attempt to create the workflow invocation, if the attempt was
        /// unsuccessful.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorStatus")]
        public virtual Status ErrorStatus { get; set; }

        private string _executionTimeRaw;

        private object _executionTime;

        /// <summary>Output only. The timestamp of this execution attempt.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("executionTime")]
        public virtual string ExecutionTimeRaw
        {
            get => _executionTimeRaw;
            set
            {
                _executionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _executionTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExecutionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExecutionTimeDateTimeOffset instead.")]
        public virtual object ExecutionTime
        {
            get => _executionTime;
            set
            {
                _executionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _executionTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ExecutionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExecutionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExecutionTimeRaw);
            set => ExecutionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// The name of the created workflow invocation, if one was successfully created. Must be in the format
        /// `projects/*/locations/*/repositories/*/workflowInvocations/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowInvocation")]
        public virtual string WorkflowInvocation { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A record of an attempt to create a compilation result for this release config.</summary>
    public class ScheduledReleaseRecord : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The name of the created compilation result, if one was successfully created. Must be in the format
        /// `projects/*/locations/*/repositories/*/compilationResults/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compilationResult")]
        public virtual string CompilationResult { get; set; }

        /// <summary>
        /// The error status encountered upon this attempt to create the compilation result, if the attempt was
        /// unsuccessful.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorStatus")]
        public virtual Status ErrorStatus { get; set; }

        private string _releaseTimeRaw;

        private object _releaseTime;

        /// <summary>Output only. The timestamp of this release attempt.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("releaseTime")]
        public virtual string ReleaseTimeRaw
        {
            get => _releaseTimeRaw;
            set
            {
                _releaseTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _releaseTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReleaseTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReleaseTimeDateTimeOffset instead.")]
        public virtual object ReleaseTime
        {
            get => _releaseTime;
            set
            {
                _releaseTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _releaseTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReleaseTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReleaseTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReleaseTimeRaw);
            set => ReleaseTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Client-facing representation of a file search response.</summary>
    public class SearchFilesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted,
        /// there are no subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of matched results.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("searchResults")]
        public virtual System.Collections.Generic.IList<SearchResult> SearchResults { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Client-facing representation of a search result entry.</summary>
    public class SearchResult : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Details when search result is a directory.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directory")]
        public virtual DirectorySearchResult Directory { get; set; }

        /// <summary>Details when search result is a file.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("file")]
        public virtual FileSearchResult File { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`SearchTeamFolders` response message.</summary>
    public class SearchTeamFoldersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of TeamFolders that match the search query.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("results")]
        public virtual System.Collections.Generic.IList<TeamFolderSearchResult> Results { get; set; }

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

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Simple load definition</summary>
    public class SimpleLoadMode : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Definition of a SQL Data Preparation</summary>
    public class SqlDefinition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Error table configuration,</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorTable")]
        public virtual ErrorTable ErrorTable { get; set; }

        /// <summary>Load configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("load")]
        public virtual LoadConfig Load { get; set; }

        /// <summary>
        /// The SQL query representing the data preparation steps. Formatted as a Pipe SQL query statement.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("query")]
        public virtual string Query { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configures fields for performing SSH authentication.</summary>
    public class SshAuthenticationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Content of a public SSH key to verify an identity of a remote Git host.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostPublicKey")]
        public virtual string HostPublicKey { get; set; }

        /// <summary>
        /// Required. The name of the Secret Manager secret version to use as a ssh private key for Git operations. Must
        /// be in the format `projects/*/secrets/*/versions/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userPrivateKeySecretVersion")]
        public virtual string UserPrivateKeySecretVersion { get; set; }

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

    /// <summary>`SyncWorkspaceRefs` request message.</summary>
    public class SyncWorkspaceRefsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Can be used to deepen the commit history of shallow clones. Git documentation:
        /// https://git-scm.com/docs/git-fetch#Documentation/git-fetch.txt---deependepth
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deepen")]
        public virtual System.Nullable<int> Deepen { get; set; }

        /// <summary>
        /// Optional. The name of the branch in the Git remote to which the refs should be fetched for. If left unset,
        /// all remote branches will be fetched.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("remoteBranchName")]
        public virtual string RemoteBranchName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`SyncWorkspaceRefs` response message.</summary>
    public class SyncWorkspaceRefsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a table update trigger configuration.</summary>
    public class TableUpdateTrigger : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The target table to trigger the workflow.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("table")]
        public virtual Target Table { get; set; }

        private string _triggerUpdateTimeRaw;

        private object _triggerUpdateTime;

        /// <summary>
        /// Output only. The modification time of this table that resulted in an invocation of the workflow. This would
        /// be updated by the triggering service after a successful workflow invocation.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("triggerUpdateTime")]
        public virtual string TriggerUpdateTimeRaw
        {
            get => _triggerUpdateTimeRaw;
            set
            {
                _triggerUpdateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _triggerUpdateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="TriggerUpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use TriggerUpdateTimeDateTimeOffset instead.")]
        public virtual object TriggerUpdateTime
        {
            get => _triggerUpdateTime;
            set
            {
                _triggerUpdateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _triggerUpdateTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="TriggerUpdateTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? TriggerUpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(TriggerUpdateTimeRaw);
            set => TriggerUpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents an action identifier. If the action writes output, the output will be written to the referenced
    /// database object.
    /// </summary>
    public class Target : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The action's database (Google Cloud project ID) .</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("database")]
        public virtual string Database { get; set; }

        /// <summary>Optional. The action's name, within `database` and `schema`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Optional. The action's schema (BigQuery dataset ID), within `database`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schema")]
        public virtual string Schema { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a Dataform TeamFolder. This is a resource that sits at the project level and is used to organize
    /// Repositories and Folders with hierarchical access controls. They provide a team context and stricter access
    /// controls.
    /// </summary>
    public class TeamFolder : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp of when the TeamFolder was created.</summary>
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

        /// <summary>Output only. The IAM principal identifier of the creator of the TeamFolder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creatorIamPrincipal")]
        public virtual string CreatorIamPrincipal { get; set; }

        /// <summary>Required. The TeamFolder's user-friendly name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Identifier. The TeamFolder's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The timestamp of when the TeamFolder was last updated.</summary>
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

    /// <summary>Represents a single content entry.</summary>
    public class TeamFolderContentsEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A subfolder.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("folder")]
        public virtual Folder Folder { get; set; }

        /// <summary>A repository.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("repository")]
        public virtual Repository Repository { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single content entry.</summary>
    public class TeamFolderSearchResult : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A TeamFolder resource that is in the project / location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("teamFolder")]
        public virtual TeamFolder TeamFolder { get; set; }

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

    /// <summary>A record of an attempt to evaluate trigger conditions.</summary>
    public class TriggerEvaluationRecord : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _evaluationTimeRaw;

        private object _evaluationTime;

        /// <summary>Output only. The timestamp of this trigger evaluation attempt.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("evaluationTime")]
        public virtual string EvaluationTimeRaw
        {
            get => _evaluationTimeRaw;
            set
            {
                _evaluationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _evaluationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="EvaluationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use EvaluationTimeDateTimeOffset instead.")]
        public virtual object EvaluationTime
        {
            get => _evaluationTime;
            set
            {
                _evaluationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _evaluationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="EvaluationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? EvaluationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(EvaluationTimeRaw);
            set => EvaluationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. The status of the trigger evaluation. Success is indicated by a code of 0 (OK). Message will
        /// only be present if the status code is non-zero.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual Status Status { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the Git state of a file with uncommitted changes.</summary>
    public class UncommittedFileChange : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The file's full path including filename, relative to the workspace root.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>Output only. Indicates the status of the file.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a Dataform workflow configuration.</summary>
    public class WorkflowConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp of when the WorkflowConfig was created.</summary>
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
        /// Optional. Optional schedule (in cron format) for automatic execution of this workflow config.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cronSchedule")]
        public virtual string CronSchedule { get; set; }

        /// <summary>Optional. Disables automatic creation of workflow invocations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Optional. If left unset, a default InvocationConfig will be used.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("invocationConfig")]
        public virtual InvocationConfig InvocationConfig { get; set; }

        /// <summary>Identifier. The workflow config's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Records of the 10 most recent scheduled execution attempts, ordered in descending order of
        /// `execution_time`. Updated whenever automatic creation of a workflow invocation is triggered by
        /// cron_schedule.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recentScheduledExecutionRecords")]
        public virtual System.Collections.Generic.IList<ScheduledExecutionRecord> RecentScheduledExecutionRecords { get; set; }

        /// <summary>
        /// Required. The name of the release config whose release_compilation_result should be executed. Must be in the
        /// format `projects/*/locations/*/repositories/*/releaseConfigs/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("releaseConfig")]
        public virtual string ReleaseConfig { get; set; }

        /// <summary>
        /// Optional. Specifies the time zone to be used when interpreting cron_schedule. Must be a time zone name from
        /// the [time zone database](https://en.wikipedia.org/wiki/List_of_tz_database_time_zones). If left unspecified,
        /// the default is `UTC`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual string TimeZone { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. The timestamp of when the WorkflowConfig was last updated.</summary>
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
        /// Optional. Trigger configuration for this workflow. If present, the workflow will be triggered based on the
        /// specified triggers.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowTriggerConfig")]
        public virtual WorkflowTriggerConfig WorkflowTriggerConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single invocation of a compilation result.</summary>
    public class WorkflowInvocation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Immutable. The name of the compilation result to use for this invocation. Must be in the format
        /// `projects/*/locations/*/repositories/*/compilationResults/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compilationResult")]
        public virtual string CompilationResult { get; set; }

        /// <summary>Output only. Only set if the repository has a KMS Key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataEncryptionState")]
        public virtual DataEncryptionState DataEncryptionState { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Immutable. If left unset, a default InvocationConfig will be used.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("invocationConfig")]
        public virtual InvocationConfig InvocationConfig { get; set; }

        /// <summary>Output only. This workflow invocation's timing details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("invocationTiming")]
        public virtual Interval InvocationTiming { get; set; }

        /// <summary>Output only. The workflow invocation's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. The pipeline options which defines the pipeline type and path within the Git repository.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pipelineConfig")]
        public virtual PipelineConfig PipelineConfig { get; set; }

        /// <summary>
        /// Output only. Metadata indicating whether this resource is user-scoped. `WorkflowInvocation` resource is
        /// `user_scoped` only if it is sourced from a compilation result and the compilation result is user-scoped.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateResourceMetadata")]
        public virtual PrivateResourceMetadata PrivateResourceMetadata { get; set; }

        /// <summary>
        /// Output only. The resolved compilation result that was used to create this invocation. Will be in the format
        /// `projects/*/locations/*/repositories/*/compilationResults/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolvedCompilationResult")]
        public virtual string ResolvedCompilationResult { get; set; }

        /// <summary>Output only. This workflow invocation's current state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Immutable. The name of the workflow config to invoke. Must be in the format
        /// `projects/*/locations/*/repositories/*/workflowConfigs/*`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowConfig")]
        public virtual string WorkflowConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single action in a workflow invocation.</summary>
    public class WorkflowInvocationAction : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The workflow action's bigquery action details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryAction")]
        public virtual BigQueryAction BigqueryAction { get; set; }

        /// <summary>Output only. The workflow action's unit test details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bigqueryUnitTestAction")]
        public virtual BigQueryUnitTestAction BigqueryUnitTestAction { get; set; }

        /// <summary>
        /// Output only. The action's identifier if the project had been compiled without any overrides configured.
        /// Unique within the compilation result.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("canonicalTarget")]
        public virtual Target CanonicalTarget { get; set; }

        /// <summary>Output only. The workflow action's data preparation action details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataPreparationAction")]
        public virtual DataPreparationAction DataPreparationAction { get; set; }

        /// <summary>Output only. If and only if action's state is FAILED a failure reason is set.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("failureReason")]
        public virtual string FailureReason { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>
        /// Output only. This action's timing details. `start_time` will be set if the action is in [RUNNING, SUCCEEDED,
        /// CANCELLED, FAILED] state. `end_time` will be set if the action is in [SUCCEEDED, CANCELLED, FAILED] state.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("invocationTiming")]
        public virtual Interval InvocationTiming { get; set; }

        /// <summary>Output only. The workflow action's notebook action details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("notebookAction")]
        public virtual NotebookAction NotebookAction { get; set; }

        /// <summary>Output only. This action's current state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Output only. This action's identifier. Unique within the workflow invocation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("target")]
        public virtual Target Target { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The trigger definition to invoke a workflow.</summary>
    public class WorkflowTrigger : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The table update trigger configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tableUpdateTrigger")]
        public virtual TableUpdateTrigger TableUpdateTrigger { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a trigger configuration for a workflow.</summary>
    public class WorkflowTriggerConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The condition to use when triggering the workflow.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("condition")]
        public virtual string Condition { get; set; }

        private string _lastSuccessfulEvaluationTimeRaw;

        private object _lastSuccessfulEvaluationTime;

        /// <summary>Output only. The timestamp of the last successful trigger evaluation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastSuccessfulEvaluationTime")]
        public virtual string LastSuccessfulEvaluationTimeRaw
        {
            get => _lastSuccessfulEvaluationTimeRaw;
            set
            {
                _lastSuccessfulEvaluationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastSuccessfulEvaluationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastSuccessfulEvaluationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastSuccessfulEvaluationTimeDateTimeOffset instead.")]
        public virtual object LastSuccessfulEvaluationTime
        {
            get => _lastSuccessfulEvaluationTime;
            set
            {
                _lastSuccessfulEvaluationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastSuccessfulEvaluationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastSuccessfulEvaluationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastSuccessfulEvaluationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastSuccessfulEvaluationTimeRaw);
            set => LastSuccessfulEvaluationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Optional. The effective maximum wait time duration for the trigger condition to be met. If not specified,
        /// the workflow won't be triggered until conditions are met.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxWaitDuration")]
        public virtual object MaxWaitDuration { get; set; }

        /// <summary>
        /// Optional. Minimum duration between two consecutive executions. If not specified, the workflow will be
        /// executed every time trigger conditions are met and there is no ongoing workflow execution.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minExecutionDuration")]
        public virtual object MinExecutionDuration { get; set; }

        /// <summary>
        /// Output only. Records of the 10 most recent trigger evaluations, ordered in descending order of
        /// `evaluation_time`. Updated whenever the service evaluates the trigger conditions (via polling or upon
        /// receiving a push event).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recentTriggerEvaluationRecords")]
        public virtual System.Collections.Generic.IList<TriggerEvaluationRecord> RecentTriggerEvaluationRecords { get; set; }

        /// <summary>Required. The trigger definitions to invoke a workflow.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("workflowTriggers")]
        public virtual System.Collections.Generic.IList<WorkflowTrigger> WorkflowTriggers { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a Dataform Git workspace.</summary>
    public class Workspace : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp of when the workspace was created.</summary>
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
        /// Output only. A data encryption state of a Git repository if this Workspace is protected by a KMS key.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataEncryptionState")]
        public virtual DataEncryptionState DataEncryptionState { get; set; }

        /// <summary>
        /// Optional. Input only. Immutable. The maximum depth of the Git repository to checkout for this workspace. If
        /// defined and greater than 0, the Git repository will be created as a shallow clone with the given depth,
        /// otherwise a full clone will be performed. This field is available only for GitHub, GitLab and 1p
        /// repositories with enabled branch management.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("depth")]
        public virtual System.Nullable<int> Depth { get; set; }

        /// <summary>
        /// Optional. If set to true, workspaces will not be moved if its linked Repository is moved. Instead, it will
        /// be deleted.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disableMoves")]
        public virtual System.Nullable<bool> DisableMoves { get; set; }

        /// <summary>
        /// Immutable. Controls the enablement of branch checkout for the workspace. When set to True, the workspace
        /// will be allowed to checkout branches.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableBranchManagement")]
        public virtual System.Nullable<bool> EnableBranchManagement { get; set; }

        /// <summary>
        /// Output only. All the metadata information that is used internally to serve the resource. For example:
        /// timestamps, flags, status fields, etc. The format of this field is a JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internalMetadata")]
        public virtual string InternalMetadata { get; set; }

        /// <summary>Identifier. The workspace's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Optional. Input only. Immutable. The name of the default upstream branch for all pull/push operations in the
        /// remote repository for this workspace. If empty, the HEAD branch from repository will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("originalBranch")]
        public virtual string OriginalBranch { get; set; }

        /// <summary>
        /// Output only. Metadata indicating whether this resource is user-scoped. For `Workspace` resources, the
        /// `user_scoped` field is always `true`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateResourceMetadata")]
        public virtual PrivateResourceMetadata PrivateResourceMetadata { get; set; }

        /// <summary>
        /// Output only. If set to true, the workspace was created as a shallow clone. Will be set to true if the depth
        /// field is set to a value greater than 0, otherwise it will be set to false.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shallow")]
        public virtual System.Nullable<bool> Shallow { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Configures workspace compilation overrides for a repository. Primarily used by the UI
    /// (`console.cloud.google.com`). `schema_suffix` and `table_prefix` can have a special expression -
    /// `${workspaceName}`, which refers to the workspace name from which the compilation results will be created. API
    /// callers are expected to resolve the expression in these overrides and provide them explicitly in
    /// `code_compilation_config`
    /// (https://cloud.google.com/dataform/reference/rest/v1beta1/projects.locations.repositories.compilationResults#codecompilationconfig)
    /// when creating workspace-scoped compilation results.
    /// </summary>
    public class WorkspaceCompilationOverrides : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The default database (Google Cloud project ID).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("defaultDatabase")]
        public virtual string DefaultDatabase { get; set; }

        /// <summary>Optional. The suffix that should be appended to all schema (BigQuery dataset ID) names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("schemaSuffix")]
        public virtual string SchemaSuffix { get; set; }

        /// <summary>Optional. The prefix that should be prepended to all table names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tablePrefix")]
        public virtual string TablePrefix { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the write file operation (for files added or modified).</summary>
    public class WriteFile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The file's contents.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contents")]
        public virtual string Contents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`WriteFile` request message.</summary>
    public class WriteFileRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The file's contents.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contents")]
        public virtual string Contents { get; set; }

        /// <summary>Required. The file.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("path")]
        public virtual string Path { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>`WriteFile` response message.</summary>
    public class WriteFileResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
