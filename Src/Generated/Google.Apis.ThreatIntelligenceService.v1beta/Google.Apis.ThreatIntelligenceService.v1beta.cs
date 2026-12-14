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

namespace Google.Apis.ThreatIntelligenceService.v1beta
{
    /// <summary>The ThreatIntelligenceService Service.</summary>
    public class ThreatIntelligenceServiceService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1beta";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public ThreatIntelligenceServiceService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public ThreatIntelligenceServiceService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Projects = new ProjectsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://threatintelligence.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://threatintelligence.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "threatintelligence";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Threat Intelligence API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Threat Intelligence API.</summary>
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

    /// <summary>A base abstract class for ThreatIntelligenceService requests.</summary>
    public abstract class ThreatIntelligenceServiceBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new ThreatIntelligenceServiceBaseServiceRequest instance.</summary>
        protected ThreatIntelligenceServiceBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes ThreatIntelligenceService parameter list.</summary>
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
            Alerts = new AlertsResource(service);
            Configurations = new ConfigurationsResource(service);
            Findings = new FindingsResource(service);
        }

        /// <summary>Gets the Alerts resource.</summary>
        public virtual AlertsResource Alerts { get; }

        /// <summary>The "alerts" collection of methods.</summary>
        public class AlertsResource
        {
            private const string Resource = "alerts";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public AlertsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                Documents = new DocumentsResource(service);
            }

            /// <summary>Gets the Documents resource.</summary>
            public virtual DocumentsResource Documents { get; }

            /// <summary>The "documents" collection of methods.</summary>
            public class DocumentsResource
            {
                private const string Resource = "documents";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public DocumentsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Gets a specific document associated with an alert.</summary>
                /// <param name="name">
                /// Required. Name of the alert document to get. Format:
                /// projects/{project}/alerts/{alert}/documents/{document}
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets a specific document associated with an alert.</summary>
                public class GetRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.AlertDocument>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Name of the alert document to get. Format:
                    /// projects/{project}/alerts/{alert}/documents/{document}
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
                            Pattern = @"^projects/[^/]+/alerts/[^/]+/documents/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>Marks an alert as benign - BENIGN.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as a benign. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual BenignRequest Benign(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsBenignRequest body, string name)
            {
                return new BenignRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as benign - BENIGN.</summary>
            public class BenignRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new Benign request.</summary>
                public BenignRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsBenignRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as a benign. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsBenignRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "benign";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:benign";

                /// <summary>Initializes Benign parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Marks an alert as a duplicate of another alert. - DUPLICATE.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as a duplicate. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual DuplicateRequest Duplicate(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsDuplicateRequest body, string name)
            {
                return new DuplicateRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as a duplicate of another alert. - DUPLICATE.</summary>
            public class DuplicateRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new Duplicate request.</summary>
                public DuplicateRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsDuplicateRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as a duplicate. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsDuplicateRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "duplicate";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:duplicate";

                /// <summary>Initializes Duplicate parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>
            /// EnumerateAlertFacets returns the facets and the number of alerts that meet the filter criteria and have
            /// that value for each facet.
            /// </summary>
            /// <param name="parent">Required. Parent of the alerts.</param>
            public virtual EnumerateFacetsRequest EnumerateFacets(string parent)
            {
                return new EnumerateFacetsRequest(this.service, parent);
            }

            /// <summary>
            /// EnumerateAlertFacets returns the facets and the number of alerts that meet the filter criteria and have
            /// that value for each facet.
            /// </summary>
            public class EnumerateFacetsRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.EnumerateAlertFacetsResponse>
            {
                /// <summary>Constructs a new EnumerateFacets request.</summary>
                public EnumerateFacetsRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Parent of the alerts.</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>Optional. Filter on what alerts will be enumerated.</summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "enumerateFacets";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+parent}/alerts:enumerateFacets";

                /// <summary>Initializes EnumerateFacets parameter list.</summary>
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
                }
            }

            /// <summary>Marks an alert as escalated - ESCALATED.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as escalated. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual EscalateRequest Escalate(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsEscalatedRequest body, string name)
            {
                return new EscalateRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as escalated - ESCALATED.</summary>
            public class EscalateRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new Escalate request.</summary>
                public EscalateRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsEscalatedRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as escalated. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsEscalatedRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "escalate";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:escalate";

                /// <summary>Initializes Escalate parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Marks an alert as a false positive - FALSE_POSITIVE.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as a false positive. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual FalsePositiveRequest FalsePositive(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsFalsePositiveRequest body, string name)
            {
                return new FalsePositiveRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as a false positive - FALSE_POSITIVE.</summary>
            public class FalsePositiveRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new FalsePositive request.</summary>
                public FalsePositiveRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsFalsePositiveRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as a false positive. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsFalsePositiveRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "falsePositive";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:falsePositive";

                /// <summary>Initializes FalsePositive parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Get an alert by name.</summary>
            /// <param name="name">Required. Name of the alert to get. Format: projects/{project}/alerts/{alert}</param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Get an alert by name.</summary>
            public class GetRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Name of the alert to get. Format: projects/{project}/alerts/{alert}</summary>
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
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Get the decrypted password of an alert.</summary>
            /// <param name="name">
            /// Required. Name of the alert to get password for. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual GetPasswordRequest GetPassword(string name)
            {
                return new GetPasswordRequest(this.service, name);
            }

            /// <summary>Get the decrypted password of an alert.</summary>
            public class GetPasswordRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.GetPasswordResponse>
            {
                /// <summary>Constructs a new GetPassword request.</summary>
                public GetPasswordRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to get password for. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "getPassword";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:getPassword";

                /// <summary>Initializes GetPassword parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Get a list of alerts that meet the filter criteria.</summary>
            /// <param name="parent">Required. Parent of the alerts. Format: projects/{project}</param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>Get a list of alerts that meet the filter criteria.</summary>
            public class ListRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.ListAlertsResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Parent of the alerts. Format: projects/{project}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. Filter criteria. Supported fields for filtering include: * `audit.create_time` *
                /// `audit.creator` * `audit.update_time` * `audit.updater` * `detail.data_leak.discovery_document_ids`
                /// * `detail.data_leak.severity` * `detail.detail_type` *
                /// `detail.initial_access_broker.discovery_document_ids` * `detail.initial_access_broker.severity` *
                /// `detail.insider_threat.discovery_document_ids` * `detail.insider_threat.severity` * `finding_count`
                /// * `priority_analysis.priority_level` * `relevance_analysis.confidence` *
                /// `relevance_analysis.relevance_level` * `relevance_analysis.relevant` *
                /// `severity_analysis.severity_level` * `state` Examples: * `detail.detail_type =
                /// "initial_access_broker"` * `detail.detail_type != "data_leak"` * `detail.insider_threat.severity =
                /// "HIGH"` * `audit.create_time &amp;gt;= "2026-04-03T00:00:00Z" AND audit.create_time &amp;lt;
                /// "2026-04-06T00:00:00Z"` * `state = "NEW" OR state = "TRIAGED"` * `severity_analysis.severity_level =
                /// "SEVERITY_LEVEL_CRITICAL"`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. Order by criteria in the csv format: "field1, field2 desc" or "field1, field2" or "field1
                /// asc, field2". If a field is specified without `asc` or `desc`, ascending order is used by default.
                /// Supported fields for ordering are identical to those supported for filtering. Examples: *
                /// `audit.create_time desc` * `audit.update_time asc` * `audit.create_time desc,
                /// severity_analysis.severity_level desc`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// Optional. Page size. Default to 100 alerts per page. Maximum is 1000 alerts per page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Page token to retrieve the next page of results.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+parent}/alerts";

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

            /// <summary>Marks an alert as not actionable - NOT_ACTIONABLE.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as a not actionable. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual NotActionableRequest NotActionable(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsNotActionableRequest body, string name)
            {
                return new NotActionableRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as not actionable - NOT_ACTIONABLE.</summary>
            public class NotActionableRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new NotActionable request.</summary>
                public NotActionableRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsNotActionableRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as a not actionable. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsNotActionableRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "notActionable";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:notActionable";

                /// <summary>Initializes NotActionable parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Marks an alert as read - READ.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as read. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual ReadRequest Read(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsReadRequest body, string name)
            {
                return new ReadRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as read - READ.</summary>
            public class ReadRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new Read request.</summary>
                public ReadRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsReadRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as read. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsReadRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "read";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:read";

                /// <summary>Initializes Read parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Marks an alert to closed state - RESOLVED.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as resolved. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual ResolveRequest Resolve(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsResolvedRequest body, string name)
            {
                return new ResolveRequest(this.service, body, name);
            }

            /// <summary>Marks an alert to closed state - RESOLVED.</summary>
            public class ResolveRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new Resolve request.</summary>
                public ResolveRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsResolvedRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as resolved. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsResolvedRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "resolve";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:resolve";

                /// <summary>Initializes Resolve parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Marks an alert as tracked externally - TRACKED_EXTERNALLY.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as tracked externally. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual TrackExternallyRequest TrackExternally(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsTrackedExternallyRequest body, string name)
            {
                return new TrackExternallyRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as tracked externally - TRACKED_EXTERNALLY.</summary>
            public class TrackExternallyRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new TrackExternally request.</summary>
                public TrackExternallyRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsTrackedExternallyRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as tracked externally. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsTrackedExternallyRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "trackExternally";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:trackExternally";

                /// <summary>Initializes TrackExternally parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }

            /// <summary>Marks an alert as triaged - TRIAGED.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Name of the alert to mark as a triaged. Format: projects/{project}/alerts/{alert}
            /// </param>
            public virtual TriageRequest Triage(Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsTriagedRequest body, string name)
            {
                return new TriageRequest(this.service, body, name);
            }

            /// <summary>Marks an alert as triaged - TRIAGED.</summary>
            public class TriageRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Alert>
            {
                /// <summary>Constructs a new Triage request.</summary>
                public TriageRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsTriagedRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the alert to mark as a triaged. Format: projects/{project}/alerts/{alert}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.MarkAlertAsTriagedRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "triage";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+name}:triage";

                /// <summary>Initializes Triage parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^projects/[^/]+/alerts/[^/]+$",
                    });
                }
            }
        }

        /// <summary>Gets the Configurations resource.</summary>
        public virtual ConfigurationsResource Configurations { get; }

        /// <summary>The "configurations" collection of methods.</summary>
        public class ConfigurationsResource
        {
            private const string Resource = "configurations";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ConfigurationsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                Revisions = new RevisionsResource(service);
            }

            /// <summary>Gets the Revisions resource.</summary>
            public virtual RevisionsResource Revisions { get; }

            /// <summary>The "revisions" collection of methods.</summary>
            public class RevisionsResource
            {
                private const string Resource = "revisions";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public RevisionsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>List configuration revisions that meet the filter criteria.</summary>
                /// <param name="parent">Required. The name of the Configuration to retrieve Revisions for</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>List configuration revisions that meet the filter criteria.</summary>
                public class ListRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.ListConfigurationRevisionsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. The name of the Configuration to retrieve Revisions for</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Optional. An AIP-160 filter string</summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Optional. Specify ordering of response</summary>
                    [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string OrderBy { get; set; }

                    /// <summary>Optional. Page Size</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. A page token provided by the API</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1beta/{+parent}/revisions";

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
                            Pattern = @"^projects/[^/]+/configurations/[^/]+$",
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

            /// <summary>Get a configuration by name.</summary>
            /// <param name="name">
            /// Required. Name of the configuration to get. Format: vaults/{vault}/configurations/{configuration}
            /// </param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Get a configuration by name.</summary>
            public class GetRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Configuration>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// Required. Name of the configuration to get. Format: vaults/{vault}/configurations/{configuration}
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
                        Pattern = @"^projects/[^/]+/configurations/[^/]+$",
                    });
                }
            }

            /// <summary>Get a list of configurations that meet the filter criteria.</summary>
            /// <param name="parent">Required. Parent of the configuration. Format: vaults/{vault}</param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>Get a list of configurations that meet the filter criteria.</summary>
            public class ListRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.ListConfigurationsResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Parent of the configuration. Format: vaults/{vault}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>Optional. Filter criteria.</summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. Order by criteria in the csv format: "field1,field2 desc" or "field1,field2" or "field1
                /// asc, field2".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>Optional. Page size.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Page token.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+parent}/configurations";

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

            /// <summary>Creates or updates a configuration.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="parent">Required. Parent of the configuration.</param>
            public virtual UpsertRequest Upsert(Google.Apis.ThreatIntelligenceService.v1beta.Data.Configuration body, string parent)
            {
                return new UpsertRequest(this.service, body, parent);
            }

            /// <summary>Creates or updates a configuration.</summary>
            public class UpsertRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.UpsertConfigurationResponse>
            {
                /// <summary>Constructs a new Upsert request.</summary>
                public UpsertRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.Configuration body, string parent) : base(service)
                {
                    Parent = parent;
                    Body = body;
                    InitParameters();
                }

                /// <summary>Required. Parent of the configuration.</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                private object _publishTime;

                /// <summary>
                /// String representation of <see cref="PublishTimeDateTimeOffset"/>, formatted for inclusion in the
                /// HTTP request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("publishTime", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PublishTimeRaw { get; private set; }

                /// <summary><seealso cref="object"/> representation of <see cref="PublishTimeRaw"/>.</summary>
                [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use PublishTimeDateTimeOffset instead.")]
                public virtual object PublishTime
                {
                    get => _publishTime;
                    set
                    {
                        PublishTimeRaw = Google.Apis.Util.Utilities.ConvertToString(value);
                        _publishTime = value;
                    }
                }

                public virtual System.DateTimeOffset? PublishTimeDateTimeOffset
                {
                    get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(PublishTimeRaw);
                    set
                    {
                        PublishTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
                        _publishTime = value;
                    }
                }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ThreatIntelligenceService.v1beta.Data.Configuration Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "upsert";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+parent}/configurations:upsert";

                /// <summary>Initializes Upsert parameter list.</summary>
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
                    RequestParameters.Add("publishTime", new Google.Apis.Discovery.Parameter
                    {
                        Name = "publishTime",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }

        /// <summary>Gets the Findings resource.</summary>
        public virtual FindingsResource Findings { get; }

        /// <summary>The "findings" collection of methods.</summary>
        public class FindingsResource
        {
            private const string Resource = "findings";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public FindingsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Get a finding by name. The `name` field should have the format: `projects/{project}/findings/{finding}`
            /// </summary>
            /// <param name="name">Required. Name of the finding to get.</param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>
            /// Get a finding by name. The `name` field should have the format: `projects/{project}/findings/{finding}`
            /// </summary>
            public class GetRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Finding>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Name of the finding to get.</summary>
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
                        Pattern = @"^projects/[^/]+/findings/[^/]+$",
                    });
                }
            }

            /// <summary>
            /// Get a list of findings that meet the filter criteria. The `parent` field in ListFindingsRequest should
            /// have the format: projects/{project}
            /// </summary>
            /// <param name="parent">Required. Parent of the findings.</param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>
            /// Get a list of findings that meet the filter criteria. The `parent` field in ListFindingsRequest should
            /// have the format: projects/{project}
            /// </summary>
            public class ListRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.ListFindingsResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Parent of the findings.</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>Optional. Filter criteria.</summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. Order by criteria in the csv format: "field1,field2 desc" or "field1,field2" or "field1
                /// asc, field2".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>Optional. Page size.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Page token.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+parent}/findings";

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
            /// SearchFindings is a more powerful version of ListFindings that supports complex queries like "findings
            /// for alerts" using functions such as `has_alert` in the query string. The `parent` field in
            /// SearchFindingsRequest should have the format: projects/{project} Example to search for findings for a
            /// specific issue: `has_alert("name=\"projects/gti-12345/alerts/alert-12345\"")`
            /// </summary>
            /// <param name="parent">Required. Parent of the findings. Format: vaults/{vault}</param>
            public virtual SearchRequest Search(string parent)
            {
                return new SearchRequest(this.service, parent);
            }

            /// <summary>
            /// SearchFindings is a more powerful version of ListFindings that supports complex queries like "findings
            /// for alerts" using functions such as `has_alert` in the query string. The `parent` field in
            /// SearchFindingsRequest should have the format: projects/{project} Example to search for findings for a
            /// specific issue: `has_alert("name=\"projects/gti-12345/alerts/alert-12345\"")`
            /// </summary>
            public class SearchRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.SearchFindingsResponse>
            {
                /// <summary>Constructs a new Search request.</summary>
                public SearchRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Parent of the findings. Format: vaults/{vault}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. Order by criteria in the csv format: "field1,field2 desc" or "field1,field2" or "field1
                /// asc, field2".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>Optional. Page size.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Page token.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// Optional. Query on what findings will be returned. This supports the same filter criteria as
                /// FindingService.ListFindings as well as the following relationship query `has_alert`. Example: -
                /// `has_alert("name=\"projects/gti-12345/alerts/alert-12345\"")`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("query", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Query { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "search";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1beta/{+parent}/findings:search";

                /// <summary>Initializes Search parameter list.</summary>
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
                    RequestParameters.Add("query", new Google.Apis.Discovery.Parameter
                    {
                        Name = "query",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }

        /// <summary>Triggers the generation of a Customer Profile for a project.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="name">
        /// Required. The name of the project to generate the profile for. Format: projects/{project}
        /// </param>
        public virtual GenerateOrgProfileRequest GenerateOrgProfile(Google.Apis.ThreatIntelligenceService.v1beta.Data.GenerateOrgProfileConfigurationRequest body, string name)
        {
            return new GenerateOrgProfileRequest(this.service, body, name);
        }

        /// <summary>Triggers the generation of a Customer Profile for a project.</summary>
        public class GenerateOrgProfileRequest : ThreatIntelligenceServiceBaseServiceRequest<Google.Apis.ThreatIntelligenceService.v1beta.Data.Operation>
        {
            /// <summary>Constructs a new GenerateOrgProfile request.</summary>
            public GenerateOrgProfileRequest(Google.Apis.Services.IClientService service, Google.Apis.ThreatIntelligenceService.v1beta.Data.GenerateOrgProfileConfigurationRequest body, string name) : base(service)
            {
                Name = name;
                Body = body;
                InitParameters();
            }

            /// <summary>
            /// Required. The name of the project to generate the profile for. Format: projects/{project}
            /// </summary>
            [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
            public virtual string Name { get; private set; }

            /// <summary>Gets or sets the body of this request.</summary>
            Google.Apis.ThreatIntelligenceService.v1beta.Data.GenerateOrgProfileConfigurationRequest Body { get; set; }

            /// <summary>Returns the body of the request.</summary>
            protected override object GetBody() => Body;

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "generateOrgProfile";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "v1beta/{+name}:generateOrgProfile";

            /// <summary>Initializes GenerateOrgProfile parameter list.</summary>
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
            }
        }
    }
}
namespace Google.Apis.ThreatIntelligenceService.v1beta.Data
{
    /// <summary>Details about the detection vendors.</summary>
    public class AVDetections : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Number of vendors that detected the threat.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detectedVendorCount")]
        public virtual System.Nullable<int> DetectedVendorCount { get; set; }

        /// <summary>Optional. Total number of vendors.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalVendorCount")]
        public virtual System.Nullable<int> TotalVendorCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Stateful object representing a group of Findings. Key feature to an Alert is that it expresses the user's intent
    /// towards the findings of that group, even those that haven't occurred yet.
    /// </summary>
    public class Alert : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. AI summary of the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aiSummary")]
        public virtual string AiSummary { get; set; }

        /// <summary>Output only. Audit information for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("audit")]
        public virtual Audit Audit { get; set; }

        /// <summary>
        /// Output only. The resource names of the Configurations bound to this alert. Format:
        /// projects/{project}/configurations/{configuration}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("configurations")]
        public virtual System.Collections.Generic.IList<string> Configurations { get; set; }

        /// <summary>Output only. Details object for the alert, not all alerts will have a details object.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detail")]
        public virtual AlertDetail Detail { get; set; }

        /// <summary>Output only. A short title for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. alert name of the alert this alert is a duplicate of. Format: projects/{project}/alerts/{alert}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("duplicateOf")]
        public virtual string DuplicateOf { get; set; }

        /// <summary>
        /// Output only. alert names of the alerts that are duplicates of this alert. Format:
        /// projects/{project}/alerts/{alert}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("duplicatedBy")]
        public virtual System.Collections.Generic.IList<string> DuplicatedBy { get; set; }

        /// <summary>
        /// Optional. If included when updating an alert, this should be set to the current etag of the alert. If the
        /// etags do not match, the update will be rejected and an ABORTED error will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Output only. External ID for the alert. This is used internally to provide protection against out of order
        /// updates.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalId")]
        public virtual string ExternalId { get; set; }

        /// <summary>Output only. The number of findings associated with this alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("findingCount")]
        public virtual System.Nullable<long> FindingCount { get; set; }

        /// <summary>Output only. Findings that are covered by this alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("findings")]
        public virtual System.Collections.Generic.IList<string> Findings { get; set; }

        /// <summary>
        /// Identifier. Server generated name for the alert. format is projects/{project}/alerts/{alert}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. High-Precision Priority Analysis for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priorityAnalysis")]
        public virtual PriorityAnalysis PriorityAnalysis { get; set; }

        /// <summary>Output only. High-Precision Relevance Analysis verdict for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relevanceAnalysis")]
        public virtual RelevanceAnalysis RelevanceAnalysis { get; set; }

        /// <summary>Output only. High-Precision Severity Analysis for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severityAnalysis")]
        public virtual SeverityAnalysis SeverityAnalysis { get; set; }

        /// <summary>Output only. State of the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Output only. System taxonomy tags associated with this alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tags")]
        public virtual System.Collections.Generic.IList<string> Tags { get; set; }
    }

    /// <summary>Container for different types of alert details.</summary>
    public class AlertDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Data Leak alert detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataLeak")]
        public virtual DataLeakAlertDetail DataLeak { get; set; }

        /// <summary>
        /// Output only. Name of the detail type. Will be set by the server during creation to the name of the field
        /// that is set in the detail union.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detailType")]
        public virtual string DetailType { get; set; }

        /// <summary>Domain Monitoring alert detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainMonitoring")]
        public virtual DomainMonitoringAlertDetail DomainMonitoring { get; set; }

        /// <summary>Initial Access Broker alert detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialAccessBroker")]
        public virtual InitialAccessBrokerAlertDetail InitialAccessBroker { get; set; }

        /// <summary>Insider Threat alert detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insiderThreat")]
        public virtual InsiderThreatAlertDetail InsiderThreat { get; set; }

        /// <summary>Technology Watchlist alert detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetTechnology")]
        public virtual TargetTechnologyAlertDetail TargetTechnology { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A document that is associated with an alert.</summary>
    public class AlertDocument : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. AI summary of the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aiSummary")]
        public virtual string AiSummary { get; set; }

        /// <summary>Output only. The author of the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("author")]
        public virtual string Author { get; set; }

        private string _collectionTimeRaw;

        private object _collectionTime;

        /// <summary>Output only. Time when the origin source collected the intel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("collectionTime")]
        public virtual string CollectionTimeRaw
        {
            get => _collectionTimeRaw;
            set
            {
                _collectionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _collectionTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CollectionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CollectionTimeDateTimeOffset instead.")]
        public virtual object CollectionTime
        {
            get => _collectionTime;
            set
            {
                _collectionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _collectionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="CollectionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CollectionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CollectionTimeRaw);
            set => CollectionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Platform identifiers of the message, thread and channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("communicationContext")]
        public virtual CommunicationContext CommunicationContext { get; set; }

        /// <summary>Output only. The content of the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("content")]
        public virtual string Content { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The timestamp of the original external publication of the document.</summary>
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

        private string _ingestTimeRaw;

        private object _ingestTime;

        /// <summary>Output only. Time when GTI received the intel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ingestTime")]
        public virtual string IngestTimeRaw
        {
            get => _ingestTimeRaw;
            set
            {
                _ingestTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _ingestTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="IngestTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use IngestTimeDateTimeOffset instead.")]
        public virtual object IngestTime
        {
            get => _ingestTime;
            set
            {
                _ingestTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _ingestTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="IngestTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? IngestTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(IngestTimeRaw);
            set => IngestTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The language code of the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("languageCode")]
        public virtual string LanguageCode { get; set; }

        /// <summary>
        /// Identifier. Server generated name for the alert document. format is
        /// projects/{project}/alerts/{alert}/documents/{document}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. Source of the intel item, e.g. DarkMarket.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual string Source { get; set; }

        private string _sourceUpdateTimeRaw;

        private object _sourceUpdateTime;

        /// <summary>Output only. Time when the intel was last updated by the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceUpdateTime")]
        public virtual string SourceUpdateTimeRaw
        {
            get => _sourceUpdateTimeRaw;
            set
            {
                _sourceUpdateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _sourceUpdateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="SourceUpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use SourceUpdateTimeDateTimeOffset instead.")]
        public virtual object SourceUpdateTime
        {
            get => _sourceUpdateTime;
            set
            {
                _sourceUpdateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _sourceUpdateTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="SourceUpdateTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? SourceUpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(SourceUpdateTimeRaw);
            set => SourceUpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. URI of the intel item from the source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceUri")]
        public virtual string SourceUri { get; set; }

        /// <summary>Output only. The title of the document, if available.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual string Title { get; set; }

        /// <summary>Output only. The translation of the document, if available.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("translation")]
        public virtual AlertDocumentTranslation Translation { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The translation of an alert document.</summary>
    public class AlertDocumentTranslation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The translated content of the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("translatedContent")]
        public virtual string TranslatedContent { get; set; }

        /// <summary>Output only. The translated title of the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("translatedTitle")]
        public virtual string TranslatedTitle { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an association with a vulnerability.</summary>
    public class Association : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The ID of the association.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>Required. The type of the association.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Tracks basic CRUD facts.</summary>
    public class Audit : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. Time of creation.</summary>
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

        /// <summary>Output only. Agent that created or updated the record, could be a UserId or a JobId.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creator")]
        public virtual string Creator { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>Output only. Time of creation or last update.</summary>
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

        /// <summary>Output only. Agent that last updated the record, could be a UserId or a JobId.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updater")]
        public virtual string Updater { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details regarding the SSL certificate configuration.</summary>
    public class CertificateDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The SSL certificate issuer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("issuer")]
        public virtual string Issuer { get; set; }

        /// <summary>Optional. The SSL subject alternative names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subjectAlternativeNames")]
        public virtual System.Collections.Generic.IList<string> SubjectAlternativeNames { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Detailed communication context metadata for documents originating from deep and dark web communication channels.
    /// </summary>
    public class CommunicationContext : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Description of the communication channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channelDescription")]
        public virtual string ChannelDescription { get; set; }

        /// <summary>Optional. Name of the communication channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channelName")]
        public virtual string ChannelName { get; set; }

        /// <summary>Optional. Channel path (e.g. forum path or sub-channel).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channelPath")]
        public virtual string ChannelPath { get; set; }

        /// <summary>Optional. URL of the communication channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channelUrl")]
        public virtual string ChannelUrl { get; set; }

        /// <summary>Optional. Message or post identifier on the originating platform.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("messageId")]
        public virtual string MessageId { get; set; }

        /// <summary>Optional. Service from the collection event origin (e.g. forum or chat service name).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceName")]
        public virtual string ServiceName { get; set; }

        /// <summary>Optional. Conversation thread identifier.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("threadId")]
        public virtual string ThreadId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A configuration represents a behavior an engine should follow when producing new findings.</summary>
    public class Configuration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Audit information for the configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("audit")]
        public virtual Audit Audit { get; set; }

        /// <summary>Optional. A description of the configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Required. Domain specific details for the configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detail")]
        public virtual ConfigurationDetail Detail { get; set; }

        /// <summary>Output only. Human readable name for the configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// If included when updating a configuration, this should be set to the current etag of the configuration. If
        /// the etags do not match, the update will be rejected and an ABORTED error will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>
        /// Identifier. Server generated name for the configuration. format is
        /// projects/{project}/configurations/{configuration}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Required. Name of the service that provides the configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provider")]
        public virtual string Provider { get; set; }

        /// <summary>Optional. State of the configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Optional. A user-manipulatable version. Does not adhere to a specific format</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }
    }

    /// <summary>
    /// Wrapper class that contains the union struct for all the various configuration detail specific classes.
    /// </summary>
    public class ConfigurationDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Custom Threat Scenario detail config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customThreatScenario")]
        public virtual CustomThreatScenarioConfig CustomThreatScenario { get; set; }

        /// <summary>Customer Profile detail config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customerProfile")]
        public virtual CustomerProfileConfig CustomerProfile { get; set; }

        /// <summary>
        /// Output only. Name of the detail type. Will be set by the server during creation to the name of the field
        /// that is set in the detail union.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detailType")]
        public virtual string DetailType { get; set; }

        /// <summary>Domain Configuration detail config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainConfiguration")]
        public virtual DomainConfiguration DomainConfiguration { get; set; }

        /// <summary>Domain Monitoring detail config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainMonitoring")]
        public virtual DomainMonitoringConfig DomainMonitoring { get; set; }

        /// <summary>Technology Watchlist detail config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("technologyWatchlist")]
        public virtual TechnologyWatchListConfig TechnologyWatchlist { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A ConfigurationRevision is a snapshot of a Configuration at a point in time. It is immutable.</summary>
    public class ConfigurationRevision : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The time the Revision was created</summary>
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
        /// Identifier. The name of the ConfigurationRevision Format: projects//configurations//revisions/
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The snapshot of the configuration</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("snapshot")]
        public virtual Configuration Snapshot { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CustomThreatScenarioConfig represents a user-defined threat scenario configuration.</summary>
    public class CustomThreatScenarioConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The compiled Lucene query string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("compiledLuceneQuery")]
        public virtual string CompiledLuceneQuery { get; set; }

        /// <summary>
        /// Required. The condition driving the scenario, stored as a stringified JSON. This is used to query/filter
        /// documents.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentCondition")]
        public virtual string DocumentCondition { get; set; }

        /// <summary>Optional. The query used to match documents.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentQuery")]
        public virtual DocumentQuery DocumentQuery { get; set; }

        /// <summary>Output only. Legacy metadata associated with this scenario/monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("legacyMonitorMetadata")]
        public virtual LegacyMetadata LegacyMonitorMetadata { get; set; }

        /// <summary>Optional. The custom threat scenario type used to create this configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scenarioType")]
        public virtual string ScenarioType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Brand information for the customer profile.</summary>
    public class CustomerProfileBrand : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The name of the brand.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("brand")]
        public virtual string Brand { get; set; }

        /// <summary>Optional. The citation ids for the brand.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Optional. The unique identifier for the brand.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Citation information for the customer profile.</summary>
    public class CustomerProfileCitation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The citation id for the citation. Should be unique within the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationId")]
        public virtual string CitationId { get; set; }

        /// <summary>Required. The name of the document the citation is from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("document")]
        public virtual string Document { get; set; }

        private string _retrievalTimeRaw;

        private object _retrievalTime;

        /// <summary>The time the citation was retrieved.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retrievalTime")]
        public virtual string RetrievalTimeRaw
        {
            get => _retrievalTimeRaw;
            set
            {
                _retrievalTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _retrievalTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="RetrievalTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use RetrievalTimeDateTimeOffset instead.")]
        public virtual object RetrievalTime
        {
            get => _retrievalTime;
            set
            {
                _retrievalTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _retrievalTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="RetrievalTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? RetrievalTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(RetrievalTimeRaw);
            set => RetrievalTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Required. The source of the citation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual string Source { get; set; }

        /// <summary>Optional. The url of the citation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A string with citation ids.</summary>
    public class CustomerProfileCitedString : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The citation ids for the string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Required. The value of the string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Company information for the customer profile.</summary>
    public class CustomerProfileCompany : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The citation ids for the company.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Required. The name of the company.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("company")]
        public virtual string Company { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CustomerProfileConfig is the configuration for the customer profile.</summary>
    public class CustomerProfileConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Brands associated with the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("brands")]
        public virtual System.Collections.Generic.IList<CustomerProfileBrand> Brands { get; set; }

        /// <summary>Optional. Citations for the organization profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citations")]
        public virtual System.Collections.Generic.IList<CustomerProfileCitation> Citations { get; set; }

        /// <summary>Optional. Contact information for the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contactInfo")]
        public virtual System.Collections.Generic.IList<CustomerProfileContactInfo> ContactInfo { get; set; }

        /// <summary>Optional. Executives of the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("executives")]
        public virtual System.Collections.Generic.IList<CustomerProfilePerson> Executives { get; set; }

        /// <summary>Optional. The industries the organization is involved in.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("industries")]
        public virtual System.Collections.Generic.IList<CustomerProfileIndustry> Industries { get; set; }

        /// <summary>Optional. Locations the organization is present or conducts business in.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locations")]
        public virtual System.Collections.Generic.IList<CustomerProfileLocation> Locations { get; set; }

        /// <summary>Required. The name of the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("org")]
        public virtual string Org { get; set; }

        /// <summary>Optional. A summary of the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgSummary")]
        public virtual string OrgSummary { get; set; }

        /// <summary>Optional. The parent companies of the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("parentCompanies")]
        public virtual System.Collections.Generic.IList<CustomerProfileCompany> ParentCompanies { get; set; }

        /// <summary>Optional. Product information for the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("products")]
        public virtual System.Collections.Generic.IList<CustomerProfileProduct> Products { get; set; }

        /// <summary>Optional. Security considerations for the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("securityConsiderations")]
        public virtual CustomerProfileSecurityConsiderations SecurityConsiderations { get; set; }

        /// <summary>Optional. A summarized version of the customer profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("summary")]
        public virtual CustomerProfileSummary Summary { get; set; }

        /// <summary>Optional. Technologies associated with the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("technologies")]
        public virtual System.Collections.Generic.IList<CustomerProfileTechnology> Technologies { get; set; }

        /// <summary>Optional. Technology presence of the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("technologyPresence")]
        public virtual string TechnologyPresence { get; set; }

        /// <summary>Optional. Web presence of the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("webPresences")]
        public virtual System.Collections.Generic.IList<CustomerProfileWebPresence> WebPresences { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contact information for the customer profile.</summary>
    public class CustomerProfileContactInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The address of the contact.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("address")]
        public virtual string Address { get; set; }

        /// <summary>Optional. The citation ids for the contact information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>The email address of the contact.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("email")]
        public virtual string Email { get; set; }

        /// <summary>Optional. The name of the contact.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("label")]
        public virtual string Label { get; set; }

        /// <summary>The other contact information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("other")]
        public virtual string Other { get; set; }

        /// <summary>The phone number of the contact.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("phone")]
        public virtual string Phone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Industry information for the customer profile.</summary>
    public class CustomerProfileIndustry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The citation ids for the industry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Required. The name of the industry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("industry")]
        public virtual string Industry { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Location information for the customer profile.</summary>
    public class CustomerProfileLocation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The address of the location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("address")]
        public virtual string Address { get; set; }

        /// <summary>Required. The brand of the location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("brand")]
        public virtual string Brand { get; set; }

        /// <summary>Optional. The citation ids for the location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Optional. The type of location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("facilityType")]
        public virtual string FacilityType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Person information for the customer profile.</summary>
    public class CustomerProfilePerson : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The citation ids for the person.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Required. The name of the person.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Optional. The title of the person.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual string Title { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Product information for the customer profile.</summary>
    public class CustomerProfileProduct : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The brand of the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("brand")]
        public virtual string Brand { get; set; }

        /// <summary>Optional. The citation ids for the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Required. The name of the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("product")]
        public virtual string Product { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Security considerations for the customer profile.</summary>
    public class CustomerProfileSecurityConsiderations : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. A series of considerations for the security of the organization, such as "high risk of compromise"
        /// or "vulnerable to cyberbullying".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("considerations")]
        public virtual System.Collections.Generic.IList<string> Considerations { get; set; }

        /// <summary>Optional. A note about the security considerations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("note")]
        public virtual string Note { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A summarized version of the customer profile. Generated by the backend.</summary>
    public class CustomerProfileSummary : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The area the customer serves.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("areaServed")]
        public virtual CustomerProfileCitedString AreaServed { get; set; }

        /// <summary>Optional. A narrative summary of brands.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("brands")]
        public virtual CustomerProfileCitedString Brands { get; set; }

        /// <summary>Optional. The entity type of the customer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entityType")]
        public virtual CustomerProfileCitedString EntityType { get; set; }

        /// <summary>Optional. The date the customer was founded.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("founded")]
        public virtual CustomerProfileCitedString Founded { get; set; }

        /// <summary>Optional. The headquarters of the customer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("headquarters")]
        public virtual CustomerProfileCitedString Headquarters { get; set; }

        /// <summary>Optional. The industry the customer is in.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("industry")]
        public virtual CustomerProfileCitedString Industry { get; set; }

        /// <summary>Optional. A narrative summary of key people.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyPeopleSummary")]
        public virtual CustomerProfileCitedString KeyPeopleSummary { get; set; }

        /// <summary>Optional. The parent company of the customer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("parentCompany")]
        public virtual CustomerProfileCitedString ParentCompany { get; set; }

        /// <summary>Optional. The primary website of the customer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryWebsite")]
        public virtual CustomerProfileCitedString PrimaryWebsite { get; set; }

        /// <summary>Optional. A narrative summary of products.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productsSummary")]
        public virtual CustomerProfileCitedString ProductsSummary { get; set; }

        /// <summary>Optional. A narrative summary of services.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("servicesSummary")]
        public virtual CustomerProfileCitedString ServicesSummary { get; set; }

        /// <summary>Optional. The official name of the customer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual CustomerProfileCitedString Title { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Technology information for the customer profile.</summary>
    public class CustomerProfileTechnology : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The citation ids for the technology.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Required. The name of the technology.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("technology")]
        public virtual string Technology { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Web presence information for the customer profile.</summary>
    public class CustomerProfileWebPresence : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The citation ids for the web presence.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("citationIds")]
        public virtual System.Collections.Generic.IList<string> CitationIds { get; set; }

        /// <summary>Required. The domain name of the web presence.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domain")]
        public virtual string Domain { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Captures the specific details of Data Leak alert.</summary>
    public class DataLeakAlertDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Deprecated: Use `discovery_documents` instead. Array of ids to accommodate multiple discovery
        /// documents.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocumentIds")]
        public virtual System.Collections.Generic.IList<string> DiscoveryDocumentIds { get; set; }

        /// <summary>Output only. New structured metadata payload.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocuments")]
        public virtual System.Collections.Generic.IList<DiscoveryDocument> DiscoveryDocuments { get; set; }

        /// <summary>
        /// Required. The severity of the Data Leak alert. Allowed values are: * `LOW` * `MEDIUM` * `HIGH` * `CRITICAL`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A detail object for a Data Leak finding.</summary>
    public class DataLeakFindingDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The discovery document associated with the Data Leak finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocument")]
        public virtual DiscoveryDocument DiscoveryDocument { get; set; }

        /// <summary>
        /// Optional. Deprecated: Use `discovery_document` instead. The unique identifier of the document that triggered
        /// the Data Leak finding. This ID can be used to retrieve the content of the document for further analysis.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentId")]
        public virtual string DocumentId { get; set; }

        /// <summary>
        /// Required. Reference to the match score of the Data Leak finding. This is a float value greater than 0 and
        /// less than or equal to 1 calculated by the matching engine based on the similarity of the document and the
        /// user provided configurations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchScore")]
        public virtual System.Nullable<float> MatchScore { get; set; }

        /// <summary>
        /// Required. The severity of the Data Leak finding. This indicates the potential impact of the threat.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Replaces the raw string ID to hold associated metadata.</summary>
    public class DiscoveryDocument : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Detailed communication context metadata for documents originating from deep and dark web
        /// communication channels.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("communicationContext")]
        public virtual CommunicationContext CommunicationContext { get; set; }

        /// <summary>Output only. The identifier of the discovery document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentId")]
        public virtual string DocumentId { get; set; }

        /// <summary>
        /// Output only. The classification/type of the document (e.g. `COMMUNICATION`, `DDW_COMMUNICATION`, `message`).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentType")]
        public virtual string DocumentType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Extracted WHOIS and DNS registration details of the domain.</summary>
    public class DnsRegistrationDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _expireTimeRaw;

        private object _expireTime;

        /// <summary>Optional. The specific timestamp when the current domain registration expires.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expireTime")]
        public virtual string ExpireTimeRaw
        {
            get => _expireTimeRaw;
            set
            {
                _expireTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _expireTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExpireTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExpireTimeDateTimeOffset instead.")]
        public virtual object ExpireTime
        {
            get => _expireTime;
            set
            {
                _expireTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _expireTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ExpireTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExpireTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExpireTimeRaw);
            set => ExpireTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Optional. Indicates whether private registration is enabled on the WHOIS record.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privateRegistration")]
        public virtual System.Nullable<bool> PrivateRegistration { get; set; }

        /// <summary>Optional. The country code of the registrant (e.g., US). Use ISO 3166-1 alpha-2 codes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("registrantCountry")]
        public virtual string RegistrantCountry { get; set; }

        /// <summary>Optional. The registrar where the domain was registered (e.g., NameCheap).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("registrar")]
        public virtual string Registrar { get; set; }

        private string _registrationTimeRaw;

        private object _registrationTime;

        /// <summary>Optional. The specific timestamp when the domain registration was created.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("registrationTime")]
        public virtual string RegistrationTimeRaw
        {
            get => _registrationTimeRaw;
            set
            {
                _registrationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _registrationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="RegistrationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use RegistrationTimeDateTimeOffset instead.")]
        public virtual object RegistrationTime
        {
            get => _registrationTime;
            set
            {
                _registrationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _registrationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="RegistrationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? RegistrationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(RegistrationTimeRaw);
            set => RegistrationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a query to match documents.</summary>
    public class DocumentQuery : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The query string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("query")]
        public virtual string Query { get; set; }

        /// <summary>Required. The type of query.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("queryType")]
        public virtual string QueryType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration holding settings for one or more monitored domains.</summary>
    public class DomainConfiguration : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. A list of settings for individual domains.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainSettings")]
        public virtual System.Collections.Generic.IList<DomainSetting> DomainSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A detailed object for a Domain or URL alert.</summary>
    public class DomainMonitoringAlertDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The DNS details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsDetails")]
        public virtual DomainMonitoringDnsDetails DnsDetails { get; set; }

        /// <summary>Details specific to a monitored domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainDetails")]
        public virtual DomainMonitoringDomainDetails DomainDetails { get; set; }

        /// <summary>Optional. The GTI details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gtiDetails")]
        public virtual DomainMonitoringGtiDetails GtiDetails { get; set; }

        /// <summary>Optional. The infrastructure of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("infrastructure")]
        public virtual Infrastructure Infrastructure { get; set; }

        /// <summary>Optional. The matched domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchedDomain")]
        public virtual string MatchedDomain { get; set; }

        /// <summary>The protected brand name that triggered the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protectedBrand")]
        public virtual string ProtectedBrand { get; set; }

        /// <summary>The protected domain that triggered the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protectedDomain")]
        public virtual DomainMonitoringDomainDetails ProtectedDomain { get; set; }

        /// <summary>Optional. Extracted WHOIS and DNS registration details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("registrationDetails")]
        public virtual DnsRegistrationDetails RegistrationDetails { get; set; }

        /// <summary>Optional. The relationships of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationships")]
        public virtual Relationships Relationships { get; set; }

        /// <summary>Optional. The threat attribution details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("threatAttributionDetails")]
        public virtual ThreatAttributionDetails ThreatAttributionDetails { get; set; }

        /// <summary>Details specific to a monitored URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("urlDetails")]
        public virtual DomainMonitoringUrlDetails UrlDetails { get; set; }

        /// <summary>Optional. The whois details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("whoisDetails")]
        public virtual DomainMonitoringWhoIsDetails WhoisDetails { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Any account-level configuration options will go here.</summary>
    public class DomainMonitoringConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The domains to use as "seeds" for Suspicious Domain Monitoring.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domains")]
        public virtual System.Collections.Generic.IList<DomainMonitoringDomain> Domains { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The DNS details of the domain.</summary>
    public class DomainMonitoringDnsDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The DNS records of the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsRecords")]
        public virtual System.Collections.Generic.IList<DomainMonitoringDnsRecord> DnsRecords { get; set; }

        private string _retrievalTimeRaw;

        private object _retrievalTime;

        /// <summary>Optional. The time the DNS details were retrieved.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retrievalTime")]
        public virtual string RetrievalTimeRaw
        {
            get => _retrievalTimeRaw;
            set
            {
                _retrievalTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _retrievalTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="RetrievalTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use RetrievalTimeDateTimeOffset instead.")]
        public virtual object RetrievalTime
        {
            get => _retrievalTime;
            set
            {
                _retrievalTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _retrievalTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="RetrievalTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? RetrievalTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(RetrievalTimeRaw);
            set => RetrievalTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The DNS record of the domain.</summary>
    public class DomainMonitoringDnsRecord : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The ASN hosting the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("asnHosting")]
        public virtual string AsnHosting { get; set; }

        /// <summary>Optional. The region code of the ASN. Use ISO 3166-1 alpha-2 codes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("asnRegionCode")]
        public virtual string AsnRegionCode { get; set; }

        /// <summary>Optional. The region code associated with the resolved IP. Use ISO 3166-1 alpha-2 codes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipRegionCode")]
        public virtual string IpRegionCode { get; set; }

        /// <summary>Optional. The value of the DNS record.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recordData")]
        public virtual string RecordData { get; set; }

        /// <summary>Optional. The resolved IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolvedIp")]
        public virtual string ResolvedIp { get; set; }

        /// <summary>Optional. The TTL of the DNS record.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ttl")]
        public virtual System.Nullable<int> Ttl { get; set; }

        /// <summary>Optional. The type of the DNS record.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A Domain Monitoring "domain"</summary>
    public class DomainMonitoringDomain : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The domain name to match against.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domain")]
        public virtual string Domain { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details specific to a monitored domain.</summary>
    public class DomainMonitoringDomainDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The domain name to match against.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domain")]
        public virtual string Domain { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Specific configuration for the Domain Monitoring feature.</summary>
    public class DomainMonitoringFeatureConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Whether the Domain Monitoring feature is disabled for the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A detailed object for a Domain or URL finding.</summary>
    public class DomainMonitoringFindingDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The DNS details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dnsDetails")]
        public virtual DomainMonitoringDnsDetails DnsDetails { get; set; }

        /// <summary>Details specific to a monitored domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainDetails")]
        public virtual DomainMonitoringDomainDetails DomainDetails { get; set; }

        /// <summary>Optional. The GTI details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gtiDetails")]
        public virtual DomainMonitoringGtiDetails GtiDetails { get; set; }

        /// <summary>Optional. The infrastructure of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("infrastructure")]
        public virtual Infrastructure Infrastructure { get; set; }

        /// <summary>Optional. The matched domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchedDomain")]
        public virtual string MatchedDomain { get; set; }

        /// <summary>The protected brand name that triggered the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protectedBrand")]
        public virtual string ProtectedBrand { get; set; }

        /// <summary>The protected domain that triggered the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("protectedDomain")]
        public virtual DomainMonitoringDomainDetails ProtectedDomain { get; set; }

        /// <summary>Optional. Extracted WHOIS and DNS registration details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("registrationDetails")]
        public virtual DnsRegistrationDetails RegistrationDetails { get; set; }

        /// <summary>Optional. The relationships of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationships")]
        public virtual Relationships Relationships { get; set; }

        /// <summary>Optional. The threat attribution details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("threatAttributionDetails")]
        public virtual ThreatAttributionDetails ThreatAttributionDetails { get; set; }

        /// <summary>Details specific to a monitored URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("urlDetails")]
        public virtual DomainMonitoringUrlDetails UrlDetails { get; set; }

        /// <summary>Optional. The whois details of the domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("whoisDetails")]
        public virtual DomainMonitoringWhoIsDetails WhoisDetails { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The GTI details of the domain.</summary>
    public class DomainMonitoringGtiDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Detection counts across vendor feeds.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("avDetections")]
        public virtual AVDetections AvDetections { get; set; }

        /// <summary>Optional. The permutation technique used for the domain (e.g., dictionary, homoglyph).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainPermutation")]
        public virtual string DomainPermutation { get; set; }

        /// <summary>Optional. The GTI link for the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gtiDomainUri")]
        public virtual string GtiDomainUri { get; set; }

        /// <summary>Optional. The GTI score of the domain. The threat score is a number between 0 and 100.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gtiScore")]
        public virtual System.Nullable<int> GtiScore { get; set; }

        /// <summary>
        /// Optional. The threat classification of the domain, obtained from the domain report (e.g. DomainMonitoring).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("threatClassification")]
        public virtual string ThreatClassification { get; set; }

        /// <summary>Output only. The verdict of the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verdict")]
        public virtual string Verdict { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details specific to a monitored URL.</summary>
    public class DomainMonitoringUrlDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The URL to match against.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("url")]
        public virtual string Url { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The whois details of the domain.</summary>
    public class DomainMonitoringWhoIsDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _retrievalTimeRaw;

        private object _retrievalTime;

        /// <summary>Optional. The time the whois details were retrieved.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retrievalTime")]
        public virtual string RetrievalTimeRaw
        {
            get => _retrievalTimeRaw;
            set
            {
                _retrievalTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _retrievalTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="RetrievalTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use RetrievalTimeDateTimeOffset instead.")]
        public virtual object RetrievalTime
        {
            get => _retrievalTime;
            set
            {
                _retrievalTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _retrievalTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="RetrievalTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? RetrievalTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(RetrievalTimeRaw);
            set => RetrievalTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Optional. The whois details of the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("whois")]
        public virtual string Whois { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Feature settings and toggles for a single specific domain.</summary>
    public class DomainSetting : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The domain name to match against.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domain")]
        public virtual string Domain { get; set; }

        /// <summary>Optional. If not present, Domain Monitoring is enabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainMonitoringConfig")]
        public virtual DomainMonitoringFeatureConfig DomainMonitoringConfig { get; set; }

        /// <summary>Output only. The verification state of the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for EnumerateAlertFacets.</summary>
    public class EnumerateAlertFacetsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of facets and the counts.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("facets")]
        public virtual System.Collections.Generic.IList<Facet> Facets { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details the evidence used to determine the relevance verdict.</summary>
    public class Evidence : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A list of semantic themes or concepts found to be common, related, or aligned between the sources,
        /// supporting the verdict.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commonThemes")]
        public virtual System.Collections.Generic.IList<string> CommonThemes { get; set; }

        /// <summary>A list of semantic themes or descriptions unique to one source or semantically distant.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("distinctThemes")]
        public virtual System.Collections.Generic.IList<string> DistinctThemes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Facet represents a sub element of a resource for filtering. The results from this method are used to populate
    /// the filterable facets in the UI.
    /// </summary>
    public class Facet : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Name of the facet. This is also the string that needs to be used in the filtering expression.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("facet")]
        public virtual string FacetValue { get; set; }

        /// <summary>List of counts for the facet (if categorical).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("facetCounts")]
        public virtual System.Collections.Generic.IList<FacetCount> FacetCounts { get; set; }

        /// <summary>
        /// The type of the facet. Options include "string", "int", "float", "bool", "enum", "timestamp", "user" and are
        /// useful to show the right sort of UI controls when building a AIP-160 style filtering string.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("facetType")]
        public virtual string FacetType { get; set; }

        /// <summary>
        /// Max value of the facet stringified based on type. Will be populated and formatted the same as min_value.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxValue")]
        public virtual string MaxValue { get; set; }

        /// <summary>
        /// Min value of the facet stringified based on type. This is only populated for facets that have a clear
        /// ordering, for types like enum it will be left empty. Timestamps will be formatted using RFC3339.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minValue")]
        public virtual string MinValue { get; set; }

        /// <summary>Total number of records that contain this facet with ANY value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalCount")]
        public virtual System.Nullable<long> TotalCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>FacetCount represents a count of records with each facet value.</summary>
    public class FacetCount : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Count of records with the value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<int> Count { get; set; }

        /// <summary>Value of the facet stringified. Timestamps will be formatted using RFC3339.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A ‘stateless’ and a point in time event that a check produced a result of interest.</summary>
    public class Finding : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. AI summary of the finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aiSummary")]
        public virtual string AiSummary { get; set; }

        /// <summary>Optional. Name of the alert that this finding is bound to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alert")]
        public virtual string Alert { get; set; }

        /// <summary>Output only. Audit data about the finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("audit")]
        public virtual Audit Audit { get; set; }

        /// <summary>Optional. Configuration names that are bound to this finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("configurations")]
        public virtual System.Collections.Generic.IList<string> Configurations { get; set; }

        /// <summary>Required. Holder of the domain specific details of the finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detail")]
        public virtual FindingDetail Detail { get; set; }

        /// <summary>
        /// Required. A short descriptive title for the finding &amp;lt;= 250 chars. EX: "Actor 'baddy' offering $1000
        /// for credentials of 'goodguy'".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Identifier. Server generated name for the finding (leave clear during creation). Format:
        /// projects/{project}/findings/{finding}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Required. Logical source of this finding (name of the sub-engine).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provider")]
        public virtual string Provider { get; set; }

        /// <summary>Output only. High-Precision Relevance Analysis verdict for the finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relevanceAnalysis")]
        public virtual RelevanceAnalysis RelevanceAnalysis { get; set; }

        /// <summary>Output only. When identical finding (same labels and same details) has re-occurred.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reoccurrenceTimes")]
        public virtual System.Collections.Generic.IList<object> ReoccurrenceTimes { get; set; }

        /// <summary>
        /// Optional. Deprecated: Use the `severity_analysis` field instead. Base severity score from the finding
        /// source.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual System.Nullable<float> Severity { get; set; }

        /// <summary>Output only. High-Precision Severity Analysis verdict for the finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severityAnalysis")]
        public virtual SeverityAnalysis SeverityAnalysis { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Wrapper class that contains the union struct for all the various findings detail specific classes.
    /// </summary>
    public class FindingDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Data Leak finding detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataLeak")]
        public virtual DataLeakFindingDetail DataLeak { get; set; }

        /// <summary>
        /// Output only. Name of the detail type. Will be set by the server during creation to the name of the field
        /// that is set in the detail union.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detailType")]
        public virtual string DetailType { get; set; }

        /// <summary>Domain Monitoring finding detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domainMonitoring")]
        public virtual DomainMonitoringFindingDetail DomainMonitoring { get; set; }

        /// <summary>Initial Access Broker finding detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("initialAccessBroker")]
        public virtual InitialAccessBrokerFindingDetail InitialAccessBroker { get; set; }

        /// <summary>Insider Threat finding detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insiderThreat")]
        public virtual InsiderThreatFindingDetail InsiderThreat { get; set; }

        /// <summary>Technology Watchlist finding detail type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetTechnology")]
        public virtual TargetTechnologyFindingDetail TargetTechnology { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for GenerateOrgProfileConfiguration.</summary>
    public class GenerateOrgProfileConfigurationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The display name of the organization to generate the profile for.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Required. The domain of the organization to generate the profile for.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domain")]
        public virtual string Domain { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for GetPassword.</summary>
    public class GetPasswordResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The decrypted cleartext password for the compromised credential.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("password")]
        public virtual string Password { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Core infrastructure observations associated with the URL or Domain.</summary>
    public class Infrastructure : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. SSL certificate details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificateDetails")]
        public virtual CertificateDetails CertificateDetails { get; set; }

        /// <summary>Optional. The raw URL response string.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("urlResponse")]
        public virtual string UrlResponse { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Captures the specific details of InitialAccessBroker (IAB) alert.</summary>
    public class InitialAccessBrokerAlertDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Deprecated: Use `discovery_documents` instead. Array of ids to accommodate multiple discovery
        /// documents.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocumentIds")]
        public virtual System.Collections.Generic.IList<string> DiscoveryDocumentIds { get; set; }

        /// <summary>Output only. New structured metadata payload.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocuments")]
        public virtual System.Collections.Generic.IList<DiscoveryDocument> DiscoveryDocuments { get; set; }

        /// <summary>
        /// Required. The severity of the Initial Access Broker (IAB) alert. Allowed values are: * `LOW` * `MEDIUM` *
        /// `HIGH` * `CRITICAL`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A detail object for an Initial Access Broker (IAB) finding.</summary>
    public class InitialAccessBrokerFindingDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The discovery document associated with the IAB finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocument")]
        public virtual DiscoveryDocument DiscoveryDocument { get; set; }

        /// <summary>
        /// Optional. Deprecated: Use `discovery_document` instead. The unique identifier of the document that triggered
        /// the IAB finding. This ID can be used to retrieve the content of the document for further analysis.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentId")]
        public virtual string DocumentId { get; set; }

        /// <summary>
        /// Required. Reference to the match score of the IAB finding. This is a float value between 0 and 1 calculated
        /// by the matching engine based on the similarity of the document and the user provided configurations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchScore")]
        public virtual System.Nullable<float> MatchScore { get; set; }

        /// <summary>
        /// Required. The severity of the IAB finding. This indicates the potential impact of the threat.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Captures the specific details of InsiderThreat alert.</summary>
    public class InsiderThreatAlertDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Deprecated: Use `discovery_documents` instead. Array of ids to accommodate multiple discovery
        /// documents.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocumentIds")]
        public virtual System.Collections.Generic.IList<string> DiscoveryDocumentIds { get; set; }

        /// <summary>Output only. New structured metadata payload.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocuments")]
        public virtual System.Collections.Generic.IList<DiscoveryDocument> DiscoveryDocuments { get; set; }

        /// <summary>
        /// Required. The severity of the Insider Threat alert. Allowed values are: * `LOW` * `MEDIUM` * `HIGH` *
        /// `CRITICAL`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A detail object for a InsiderThreat finding.</summary>
    public class InsiderThreatFindingDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The discovery document associated with the Insider Threat finding.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discoveryDocument")]
        public virtual DiscoveryDocument DiscoveryDocument { get; set; }

        /// <summary>
        /// Optional. Deprecated: Use `discovery_document` instead. The unique identifier of the document that triggered
        /// the InsiderThreat finding. This ID can be used to retrieve the content of the document for further analysis.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentId")]
        public virtual string DocumentId { get; set; }

        /// <summary>
        /// Required. Reference to the match score of the InsiderThreat finding. This is a float value greater than 0
        /// and less than or equal to 1 calculated by the matching engine based on the similarity of the document and
        /// the user provided configurations.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchScore")]
        public virtual System.Nullable<float> MatchScore { get; set; }

        /// <summary>
        /// Required. The severity of the InsiderThreat finding. This indicates the potential impact of the threat.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Legacy metadata associated with this scenario/monitor.</summary>
    public class LegacyMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Whether aggregation is enabled for alerts from this monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aggregationEnabled")]
        public virtual System.Nullable<bool> AggregationEnabled { get; set; }

        /// <summary>Output only. Similarity threshold for aggregation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aggregationSimilarity")]
        public virtual System.Nullable<double> AggregationSimilarity { get; set; }

        /// <summary>Output only. Version of the condition schema.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("conditionVersion")]
        public virtual System.Nullable<int> ConditionVersion { get; set; }

        /// <summary>Output only. User ID who created the monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creatorUserId")]
        public virtual string CreatorUserId { get; set; }

        /// <summary>Output only. Description of the legacy monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Output only. Code indicating why the monitor is disabled (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabledCode")]
        public virtual string DisabledCode { get; set; }

        /// <summary>Output only. Reason why the monitor is disabled (if applicable).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabledReason")]
        public virtual string DisabledReason { get; set; }

        /// <summary>Output only. Name of the legacy monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. Deprecated: Whether email notifications are enabled. This field will not be used as email
        /// notifications are handled through the GTI Mail Hub.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("emailNotificationEnabled")]
        public virtual System.Nullable<bool> EmailNotificationEnabled { get; set; }

        /// <summary>
        /// Output only. Deprecated: Whether email notifications are intermediate/immediate. This field will not be used
        /// as email notifications are handled through the GTI Mail Hub.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("emailNotificationImmediate")]
        public virtual System.Nullable<bool> EmailNotificationImmediate { get; set; }

        /// <summary>Output only. Unique identifier of the legacy monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("legacyMonitorId")]
        public virtual string LegacyMonitorId { get; set; }

        private string _staleTimeRaw;

        private object _staleTime;

        /// <summary>Output only. Time the legacy monitor was considered stale.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("staleTime")]
        public virtual string StaleTimeRaw
        {
            get => _staleTimeRaw;
            set
            {
                _staleTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _staleTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="StaleTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use StaleTimeDateTimeOffset instead.")]
        public virtual object StaleTime
        {
            get => _staleTime;
            set
            {
                _staleTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _staleTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="StaleTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? StaleTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(StaleTimeRaw);
            set => StaleTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. ID of the template this monitor was created from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("templateId")]
        public virtual string TemplateId { get; set; }

        /// <summary>Output only. ID of the tenant owning the monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tenantId")]
        public virtual string TenantId { get; set; }

        /// <summary>Output only. User ID who last updated the monitor.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updaterUserId")]
        public virtual string UpdaterUserId { get; set; }

        /// <summary>Output only. Version of the monitor configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual System.Nullable<int> Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for ListAlerts.</summary>
    public class ListAlertsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of alerts.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alerts")]
        public virtual System.Collections.Generic.IList<Alert> Alerts { get; set; }

        /// <summary>Page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for ListConfigurationRevisions.</summary>
    public class ListConfigurationRevisionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The Configuration Revisions associated with the specified Configuration</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("revisions")]
        public virtual System.Collections.Generic.IList<ConfigurationRevision> Revisions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for ListConfigurations.</summary>
    public class ListConfigurationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of configurations.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("configurations")]
        public virtual System.Collections.Generic.IList<Configuration> Configurations { get; set; }

        /// <summary>Page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for ListFindings.</summary>
    public class ListFindingsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of findings.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("findings")]
        public virtual System.Collections.Generic.IList<Finding> Findings { get; set; }

        /// <summary>Page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsBenign.</summary>
    public class MarkAlertAsBenignRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsDuplicate.</summary>
    public class MarkAlertAsDuplicateRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Name of the alert to mark as a duplicate of. Format: projects/{project}/alerts/{alert}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("duplicateOf")]
        public virtual string DuplicateOf { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsEscalated.</summary>
    public class MarkAlertAsEscalatedRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsFalsePositive.</summary>
    public class MarkAlertAsFalsePositiveRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsNotActionable.</summary>
    public class MarkAlertAsNotActionableRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsRead.</summary>
    public class MarkAlertAsReadRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsResolved.</summary>
    public class MarkAlertAsResolvedRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsTrackedExternally.</summary>
    public class MarkAlertAsTrackedExternallyRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for MarkAlertAsTriaged.</summary>
    public class MarkAlertAsTriagedRequest : Google.Apis.Requests.IDirectResponseSchema
    {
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

    /// <summary>Structured priority analysis for a threat.</summary>
    public class PriorityAnalysis : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The level of confidence in the given verdict.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("confidence")]
        public virtual string Confidence { get; set; }

        /// <summary>The level of Priority.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priorityLevel")]
        public virtual string PriorityLevel { get; set; }

        /// <summary>
        /// Human-readable explanation from the model, detailing why a particular result is considered to have a certain
        /// priority.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reasoning")]
        public virtual string Reasoning { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains details about a product fix.</summary>
    public class ProductFix : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The name of the fix. Ex: "Magento".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        private string _publishTimeRaw;

        private object _publishTime;

        /// <summary>Optional. The published time of the fix.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publishTime")]
        public virtual string PublishTimeRaw
        {
            get => _publishTimeRaw;
            set
            {
                _publishTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _publishTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="PublishTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use PublishTimeDateTimeOffset instead.")]
        public virtual object PublishTime
        {
            get => _publishTime;
            set
            {
                _publishTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _publishTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="PublishTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? PublishTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(PublishTimeRaw);
            set => PublishTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Required. The source ID of the fix. Ex: "APPSEC-1420".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sourceId")]
        public virtual string SourceId { get; set; }

        /// <summary>Optional. The URI of the fix.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Verified match against the organization profile.</summary>
    public class ProfileMatch : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Verbatim threat text that matched profile_entry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postIndicator")]
        public virtual string PostIndicator { get; set; }

        /// <summary>Matched organization profile entry.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileEntry")]
        public virtual string ProfileEntry { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains details about a public exploit.</summary>
    public class PublicExploit : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The grade of the exploit. Ex: "non-weaponized".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exploitGrade")]
        public virtual string ExploitGrade { get; set; }

        /// <summary>Required. The name of the exploit. Ex: "Magentounauth.php.txt".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exploitName")]
        public virtual string ExploitName { get; set; }

        /// <summary>Optional. The reliability of the exploit. Ex: "Unreviewed".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exploitReliability")]
        public virtual string ExploitReliability { get; set; }

        private string _releaseTimeRaw;

        private object _releaseTime;

        /// <summary>Optional. The release time of the exploit.</summary>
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

        /// <summary>Optional. The size of the exploit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sizeBytes")]
        public virtual System.Nullable<long> SizeBytes { get; set; }

        /// <summary>Optional. The URI of the exploit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Related entities and domains observed for the target.</summary>
    public class Relationships : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Related URLs associated with the domain.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relatedUrls")]
        public virtual System.Collections.Generic.IList<string> RelatedUrls { get; set; }

        /// <summary>Optional. Sibling domains sharing the same IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("siblingDomains")]
        public virtual System.Collections.Generic.IList<string> SiblingDomains { get; set; }

        /// <summary>Optional. Subdomains associated with the target domain or URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subdomains")]
        public virtual System.Collections.Generic.IList<string> Subdomains { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Structured relevance analysis for a threat.</summary>
    public class RelevanceAnalysis : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The level of confidence in the given verdict.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("confidence")]
        public virtual string Confidence { get; set; }

        /// <summary>Evidence supporting the verdict, including matched and unmatched items.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("evidence")]
        public virtual Evidence Evidence { get; set; }

        /// <summary>Verified organization profile match.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileMatch")]
        public virtual ProfileMatch ProfileMatch { get; set; }

        /// <summary>
        /// Human-readable explanation from the matcher, detailing why a particular result is considered relevant or not
        /// relevant.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reasoning")]
        public virtual string Reasoning { get; set; }

        /// <summary>The level of relevance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relevanceLevel")]
        public virtual string RelevanceLevel { get; set; }

        /// <summary>Indicates whether the threat is considered relevant.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relevant")]
        public virtual System.Nullable<bool> Relevant { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for SearchFindings.</summary>
    public class SearchFindingsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of findings.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("findings")]
        public virtual System.Collections.Generic.IList<Finding> Findings { get; set; }

        /// <summary>Page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Structured severity analysis for a threat.</summary>
    public class SeverityAnalysis : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The level of confidence in the given verdict.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("confidence")]
        public virtual string Confidence { get; set; }

        /// <summary>
        /// Human-readable explanation from the model, detailing why a particular result is considered to have a certain
        /// severity.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reasoning")]
        public virtual string Reasoning { get; set; }

        /// <summary>The level of severity.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severityLevel")]
        public virtual string SeverityLevel { get; set; }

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

    /// <summary>Contains details for a technology watchlist alert.</summary>
    public class TargetTechnologyAlertDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The vulnerability match details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vulnerabilityMatch")]
        public virtual VulnerabilityMatch VulnerabilityMatch { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains details for a technology watchlist finding.</summary>
    public class TargetTechnologyFindingDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The vulnerability match details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vulnerabilityMatch")]
        public virtual VulnerabilityMatch VulnerabilityMatch { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>TechnologyWatchListAlertThreshold contains the thresholds for alerting.</summary>
    public class TechnologyWatchListAlertThreshold : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The minimum CVSS score for the alert. Evaluates to CVSS v3 when available with a fallback to v2
        /// and v4. Ex: 7.0. Valid range is [0.0, 10.0].
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cvssScoreMinimum")]
        public virtual System.Nullable<float> CvssScoreMinimum { get; set; }

        /// <summary>Optional. The minimum epss score for the alert. Ex: 0.8. Valid range is [0.0, 1.0].</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("epssScoreMinimum")]
        public virtual System.Nullable<float> EpssScoreMinimum { get; set; }

        /// <summary>Optional. The exploitation states of the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exploitationStates")]
        public virtual System.Collections.Generic.IList<string> ExploitationStates { get; set; }

        /// <summary>Optional. The minimum priority for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priorityMinimum")]
        public virtual string PriorityMinimum { get; set; }

        /// <summary>Optional. The minimum risk rating for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("riskRatingMinimum")]
        public virtual string RiskRatingMinimum { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>TechnologyWatchListConfig is the configuration for the technology watchlist.</summary>
    public class TechnologyWatchListConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. Alert thresholds to effectively reduce noise.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alertThreshold")]
        public virtual TechnologyWatchListAlertThreshold AlertThreshold { get; set; }

        /// <summary>
        /// Optional. List of technologies to watch, one per entry, in the form ` [version]`, using the vendor and
        /// product names from the Google Threat Intelligence products and fixes section. example: `microsoft outlook`
        /// `apache http_server 2.4.54` CPE strings such as `cpe:2.3:a:microsoft:outlook:*:*:*:*:*:*:*:*` are only
        /// parsed through the Google Threat Intelligence interface and are not available through the API. Send the
        /// vendor and product pair instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("technologies")]
        public virtual System.Collections.Generic.IList<string> Technologies { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Threat attribution information (actor, campaign, etc.).</summary>
    public class ThreatAttributionDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The threat actors associated with the target.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("actors")]
        public virtual System.Collections.Generic.IList<string> Actors { get; set; }

        /// <summary>Optional. The threat collections detected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("collections")]
        public virtual System.Collections.Generic.IList<string> Collections { get; set; }

        /// <summary>Optional. The malware associated with the threat.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("malware")]
        public virtual System.Collections.Generic.IList<string> Malware { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for UpsertConfiguration.</summary>
    public class UpsertConfigurationResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Created configuration ID with server assigned id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("configuration")]
        public virtual string Configuration { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Contains details about a vulnerability match.</summary>
    public class VulnerabilityMatch : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Associated threat actors, malware, etc. This is embedded as a snapshot because the details of the
        /// association at the time of the vulnerability match are important for context and reporting.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("associations")]
        public virtual System.Collections.Generic.IList<Association> Associations { get; set; }

        /// <summary>Required. The collection ID of the vulnerability. Ex: "vulnerability--cve-2025-9876".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("collectionId")]
        public virtual string CollectionId { get; set; }

        /// <summary>
        /// Required. The CVE ID of the vulnerability. Ex: "CVE-2025-9876". See https://www.cve.org/ for more
        /// information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cveId")]
        public virtual string CveId { get; set; }

        /// <summary>
        /// Required. The CVSS score of the vulnerability. Evaluates to CVSS v3 when available with a fallback to v2 and
        /// v4. Example: 6.4.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cvss3Score")]
        public virtual System.Nullable<float> Cvss3Score { get; set; }

        /// <summary>Required. A description of the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        private string _disclosureTimeRaw;

        private object _disclosureTime;

        /// <summary>Optional. The disclosure time of the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disclosureTime")]
        public virtual string DisclosureTimeRaw
        {
            get => _disclosureTimeRaw;
            set
            {
                _disclosureTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _disclosureTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DisclosureTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DisclosureTimeDateTimeOffset instead.")]
        public virtual object DisclosureTime
        {
            get => _disclosureTime;
            set
            {
                _disclosureTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _disclosureTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="DisclosureTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DisclosureTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DisclosureTimeRaw);
            set => DisclosureTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Optional. The EPSS score, representing the probability of exploitation. Example: 0.87.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("epssScore")]
        public virtual System.Nullable<float> EpssScore { get; set; }

        /// <summary>Optional. List of exploitation consequences for the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exploitationConsequences")]
        public virtual System.Collections.Generic.IList<string> ExploitationConsequences { get; set; }

        /// <summary>Required. The exploitation state of the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exploitationState")]
        public virtual string ExploitationState { get; set; }

        /// <summary>Optional. List of exploitation vectors for the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("exploitationVectors")]
        public virtual System.Collections.Generic.IList<string> ExploitationVectors { get; set; }

        /// <summary>
        /// Optional. The entries from the configured watchlist that triggered the match, exactly as written in
        /// `TechnologyWatchListConfig.technologies`. Ex: `apache http_server 2.4.54`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("matchedTechnologies")]
        public virtual System.Collections.Generic.IList<string> MatchedTechnologies { get; set; }

        /// <summary>Optional. The priority level of the vulnerability data. Ex: "P1".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priority")]
        public virtual string Priority { get; set; }

        /// <summary>Optional. List of product fixes for the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productFixes")]
        public virtual System.Collections.Generic.IList<ProductFix> ProductFixes { get; set; }

        /// <summary>Optional. List of public exploits.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicExploits")]
        public virtual System.Collections.Generic.IList<PublicExploit> PublicExploits { get; set; }

        /// <summary>Output only. Whether a publicly available exploit exists.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publiclyAvailableExploit")]
        public virtual System.Nullable<bool> PubliclyAvailableExploit { get; set; }

        /// <summary>Required. The risk rating of the vulnerability.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("riskRating")]
        public virtual string RiskRating { get; set; }

        /// <summary>
        /// Required. All technologies affected by the vulnerability, using the vendor and product names of its affected
        /// products, optionally followed by a version. Ex: `Apache Struts 2.2.3`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("technologies")]
        public virtual System.Collections.Generic.IList<string> Technologies { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
