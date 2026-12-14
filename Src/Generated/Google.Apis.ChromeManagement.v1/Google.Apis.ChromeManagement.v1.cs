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

namespace Google.Apis.ChromeManagement.v1
{
    /// <summary>The ChromeManagement Service.</summary>
    public class ChromeManagementService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public ChromeManagementService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public ChromeManagementService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Customers = new CustomersResource(this);
            Operations = new OperationsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://chromemanagement.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://chromemanagement.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "chromemanagement";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Chrome Management API.</summary>
        public class Scope
        {
            /// <summary>
            /// See detailed information about apps installed on Chrome browsers and devices managed by your
            /// organization
            /// </summary>
            public static string ChromeManagementAppdetailsReadonly = "https://www.googleapis.com/auth/chrome.management.appdetails.readonly";

            /// <summary>
            /// See, edit, delete, and take other necessary actions on Chrome browsers managed by your organization
            /// </summary>
            public static string ChromeManagementBrowsers = "https://www.googleapis.com/auth/chrome.management.browsers";

            /// <summary>See Chrome browsers managed by your organization</summary>
            public static string ChromeManagementBrowsersReadonly = "https://www.googleapis.com/auth/chrome.management.browsers.readonly";

            /// <summary>
            /// See, edit, revoke, and take other necessary actions on Chrome enrollment tokens managed by your
            /// organization
            /// </summary>
            public static string ChromeManagementEnrollmenttokens = "https://www.googleapis.com/auth/chrome.management.enrollmenttokens";

            /// <summary>See Chrome enrollment tokens managed by your organization</summary>
            public static string ChromeManagementEnrollmenttokensReadonly = "https://www.googleapis.com/auth/chrome.management.enrollmenttokens.readonly";

            /// <summary>
            /// See, edit, delete, and take other necessary actions on Chrome browser profiles managed by your
            /// organization
            /// </summary>
            public static string ChromeManagementProfiles = "https://www.googleapis.com/auth/chrome.management.profiles";

            /// <summary>See Chrome browser profiles managed by your organization</summary>
            public static string ChromeManagementProfilesReadonly = "https://www.googleapis.com/auth/chrome.management.profiles.readonly";

            /// <summary>See reports about devices and Chrome browsers managed within your organization</summary>
            public static string ChromeManagementReportsReadonly = "https://www.googleapis.com/auth/chrome.management.reports.readonly";

            /// <summary>Turn Chrome Security Insights on and off and view the data it generates</summary>
            public static string ChromeManagementSecurityinsights = "https://www.googleapis.com/auth/chrome.management.securityinsights";

            /// <summary>See Chrome Security Insights reports</summary>
            public static string ChromeManagementSecurityinsightsReadonly = "https://www.googleapis.com/auth/chrome.management.securityinsights.readonly";

            /// <summary>
            /// See basic device and telemetry information collected from ChromeOS devices or users managed within your
            /// organization
            /// </summary>
            public static string ChromeManagementTelemetryReadonly = "https://www.googleapis.com/auth/chrome.management.telemetry.readonly";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Chrome Management API.</summary>
        public static class ScopeConstants
        {
            /// <summary>
            /// See detailed information about apps installed on Chrome browsers and devices managed by your
            /// organization
            /// </summary>
            public const string ChromeManagementAppdetailsReadonly = "https://www.googleapis.com/auth/chrome.management.appdetails.readonly";

            /// <summary>
            /// See, edit, delete, and take other necessary actions on Chrome browsers managed by your organization
            /// </summary>
            public const string ChromeManagementBrowsers = "https://www.googleapis.com/auth/chrome.management.browsers";

            /// <summary>See Chrome browsers managed by your organization</summary>
            public const string ChromeManagementBrowsersReadonly = "https://www.googleapis.com/auth/chrome.management.browsers.readonly";

            /// <summary>
            /// See, edit, revoke, and take other necessary actions on Chrome enrollment tokens managed by your
            /// organization
            /// </summary>
            public const string ChromeManagementEnrollmenttokens = "https://www.googleapis.com/auth/chrome.management.enrollmenttokens";

            /// <summary>See Chrome enrollment tokens managed by your organization</summary>
            public const string ChromeManagementEnrollmenttokensReadonly = "https://www.googleapis.com/auth/chrome.management.enrollmenttokens.readonly";

            /// <summary>
            /// See, edit, delete, and take other necessary actions on Chrome browser profiles managed by your
            /// organization
            /// </summary>
            public const string ChromeManagementProfiles = "https://www.googleapis.com/auth/chrome.management.profiles";

            /// <summary>See Chrome browser profiles managed by your organization</summary>
            public const string ChromeManagementProfilesReadonly = "https://www.googleapis.com/auth/chrome.management.profiles.readonly";

            /// <summary>See reports about devices and Chrome browsers managed within your organization</summary>
            public const string ChromeManagementReportsReadonly = "https://www.googleapis.com/auth/chrome.management.reports.readonly";

            /// <summary>Turn Chrome Security Insights on and off and view the data it generates</summary>
            public const string ChromeManagementSecurityinsights = "https://www.googleapis.com/auth/chrome.management.securityinsights";

            /// <summary>See Chrome Security Insights reports</summary>
            public const string ChromeManagementSecurityinsightsReadonly = "https://www.googleapis.com/auth/chrome.management.securityinsights.readonly";

            /// <summary>
            /// See basic device and telemetry information collected from ChromeOS devices or users managed within your
            /// organization
            /// </summary>
            public const string ChromeManagementTelemetryReadonly = "https://www.googleapis.com/auth/chrome.management.telemetry.readonly";
        }

        /// <summary>Gets the Customers resource.</summary>
        public virtual CustomersResource Customers { get; }

        /// <summary>Gets the Operations resource.</summary>
        public virtual OperationsResource Operations { get; }
    }

    /// <summary>A base abstract class for ChromeManagement requests.</summary>
    public abstract class ChromeManagementBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new ChromeManagementBaseServiceRequest instance.</summary>
        protected ChromeManagementBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes ChromeManagement parameter list.</summary>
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

    /// <summary>The "customers" collection of methods.</summary>
    public class CustomersResource
    {
        private const string Resource = "customers";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public CustomersResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
            Apps = new AppsResource(service);
            CertificateProvisioningProcesses = new CertificateProvisioningProcessesResource(service);
            ChromeBrowsers = new ChromeBrowsersResource(service);
            ConnectorConfigs = new ConnectorConfigsResource(service);
            EnrollmentTokens = new EnrollmentTokensResource(service);
            Enterprise = new EnterpriseResource(service);
            Profiles = new ProfilesResource(service);
            Reports = new ReportsResource(service);
            Telemetry = new TelemetryResource(service);
            ThirdPartyProfileUsers = new ThirdPartyProfileUsersResource(service);
        }

        /// <summary>Gets the Apps resource.</summary>
        public virtual AppsResource Apps { get; }

        /// <summary>The "apps" collection of methods.</summary>
        public class AppsResource
        {
            private const string Resource = "apps";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public AppsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                Android = new AndroidResource(service);
                Chrome = new ChromeResource(service);
                Web = new WebResource(service);
            }

            /// <summary>Gets the Android resource.</summary>
            public virtual AndroidResource Android { get; }

            /// <summary>The "android" collection of methods.</summary>
            public class AndroidResource
            {
                private const string Resource = "android";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public AndroidResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Get a specific app for a customer by its resource name.</summary>
                /// <param name="name">
                /// Required. The app for which details are being queried. Examples:
                /// "customers/my_customer/apps/chrome/gmbmikajjgmnabiglmofipeabaddhgne@2.1.2" for the Save to Google
                /// Drive Chrome extension version 2.1.2,
                /// "customers/my_customer/apps/android/com.google.android.apps.docs" for the Google Drive Android app's
                /// latest version.
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Get a specific app for a customer by its resource name.</summary>
                public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1AppDetails>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The app for which details are being queried. Examples:
                    /// "customers/my_customer/apps/chrome/gmbmikajjgmnabiglmofipeabaddhgne@2.1.2" for the Save to
                    /// Google Drive Chrome extension version 2.1.2,
                    /// "customers/my_customer/apps/android/com.google.android.apps.docs" for the Google Drive Android
                    /// app's latest version.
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
                            Pattern = @"^customers/[^/]+/apps/android/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>Gets the Chrome resource.</summary>
            public virtual ChromeResource Chrome { get; }

            /// <summary>The "chrome" collection of methods.</summary>
            public class ChromeResource
            {
                private const string Resource = "chrome";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public ChromeResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Get a specific app for a customer by its resource name.</summary>
                /// <param name="name">
                /// Required. The app for which details are being queried. Examples:
                /// "customers/my_customer/apps/chrome/gmbmikajjgmnabiglmofipeabaddhgne@2.1.2" for the Save to Google
                /// Drive Chrome extension version 2.1.2,
                /// "customers/my_customer/apps/android/com.google.android.apps.docs" for the Google Drive Android app's
                /// latest version.
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Get a specific app for a customer by its resource name.</summary>
                public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1AppDetails>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The app for which details are being queried. Examples:
                    /// "customers/my_customer/apps/chrome/gmbmikajjgmnabiglmofipeabaddhgne@2.1.2" for the Save to
                    /// Google Drive Chrome extension version 2.1.2,
                    /// "customers/my_customer/apps/android/com.google.android.apps.docs" for the Google Drive Android
                    /// app's latest version.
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
                            Pattern = @"^customers/[^/]+/apps/chrome/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>Gets the Web resource.</summary>
            public virtual WebResource Web { get; }

            /// <summary>The "web" collection of methods.</summary>
            public class WebResource
            {
                private const string Resource = "web";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public WebResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Get a specific app for a customer by its resource name.</summary>
                /// <param name="name">
                /// Required. The app for which details are being queried. Examples:
                /// "customers/my_customer/apps/chrome/gmbmikajjgmnabiglmofipeabaddhgne@2.1.2" for the Save to Google
                /// Drive Chrome extension version 2.1.2,
                /// "customers/my_customer/apps/android/com.google.android.apps.docs" for the Google Drive Android app's
                /// latest version.
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Get a specific app for a customer by its resource name.</summary>
                public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1AppDetails>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The app for which details are being queried. Examples:
                    /// "customers/my_customer/apps/chrome/gmbmikajjgmnabiglmofipeabaddhgne@2.1.2" for the Save to
                    /// Google Drive Chrome extension version 2.1.2,
                    /// "customers/my_customer/apps/android/com.google.android.apps.docs" for the Google Drive Android
                    /// app's latest version.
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
                            Pattern = @"^customers/[^/]+/apps/web/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>Generate summary of app installation requests.</summary>
            /// <param name="customer">
            /// Required. Customer id or "my_customer" to use the customer associated to the account making the request.
            /// </param>
            public virtual CountChromeAppRequestsRequest CountChromeAppRequests(string customer)
            {
                return new CountChromeAppRequestsRequest(this.service, customer);
            }

            /// <summary>Generate summary of app installation requests.</summary>
            public class CountChromeAppRequestsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeAppRequestsResponse>
            {
                /// <summary>Constructs a new CountChromeAppRequests request.</summary>
                public CountChromeAppRequestsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Field used to order results. Supported fields: * request_count * latest_request_time
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>The ID of the organizational unit.</summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>
                /// Maximum number of results to return. Maximum and default are 50, anything above will be coerced to
                /// 50.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Token to specify the page of the request to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeAppRequests";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/apps:countChromeAppRequests";

                /// <summary>Initializes CountChromeAppRequests parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orderBy",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

            /// <summary>Get a list of devices that have requested to install an extension.</summary>
            /// <param name="customer">Required. The customer ID or "my_customer" prefixed with "customers/".</param>
            public virtual FetchDevicesRequestingExtensionRequest FetchDevicesRequestingExtension(string customer)
            {
                return new FetchDevicesRequestingExtensionRequest(this.service, customer);
            }

            /// <summary>Get a list of devices that have requested to install an extension.</summary>
            public class FetchDevicesRequestingExtensionRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1FetchDevicesRequestingExtensionResponse>
            {
                /// <summary>Constructs a new FetchDevicesRequestingExtension request.</summary>
                public FetchDevicesRequestingExtensionRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>Required. The customer ID or "my_customer" prefixed with "customers/".</summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>Required. The extension for which we want to find requesting devices.</summary>
                [Google.Apis.Util.RequestParameterAttribute("extensionId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string ExtensionId { get; set; }

                /// <summary>
                /// The ID of the organizational unit. Only consider devices that directly belong to this org unit, i.e.
                /// sub-orgunits are not counted. If omitted, all data will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>
                /// Optional. Maximum number of results to return. Maximum and default are 50. Any page size larger than
                /// 50 will be coerced to 50.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. Token to specify the page of the request to be returned. Token expires after 1 day.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "fetchDevicesRequestingExtension";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/apps:fetchDevicesRequestingExtension";

                /// <summary>Initializes FetchDevicesRequestingExtension parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("extensionId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "extensionId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

            /// <summary>Get a list of users that have requested to install an extension.</summary>
            /// <param name="customer">Required. The customer ID or "my_customer" prefixed with "customers/".</param>
            public virtual FetchUsersRequestingExtensionRequest FetchUsersRequestingExtension(string customer)
            {
                return new FetchUsersRequestingExtensionRequest(this.service, customer);
            }

            /// <summary>Get a list of users that have requested to install an extension.</summary>
            public class FetchUsersRequestingExtensionRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1FetchUsersRequestingExtensionResponse>
            {
                /// <summary>Constructs a new FetchUsersRequestingExtension request.</summary>
                public FetchUsersRequestingExtensionRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>Required. The customer ID or "my_customer" prefixed with "customers/".</summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>Required. The extension for which we want to find the requesting users.</summary>
                [Google.Apis.Util.RequestParameterAttribute("extensionId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string ExtensionId { get; set; }

                /// <summary>
                /// The ID of the organizational unit. Only consider devices that directly belong to this org unit, i.e.
                /// sub-orgunits are not counted. If omitted, all data will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>
                /// Optional. Maximum number of results to return. Maximum and default are 50. Any page size larger than
                /// 50 will be coerced to 50.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. Token to specify the page of the request to be returned. Token expires after 1 day.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "fetchUsersRequestingExtension";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/apps:fetchUsersRequestingExtension";

                /// <summary>Initializes FetchUsersRequestingExtension parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("extensionId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "extensionId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

        /// <summary>Gets the CertificateProvisioningProcesses resource.</summary>
        public virtual CertificateProvisioningProcessesResource CertificateProvisioningProcesses { get; }

        /// <summary>The "certificateProvisioningProcesses" collection of methods.</summary>
        public class CertificateProvisioningProcessesResource
        {
            private const string Resource = "certificateProvisioningProcesses";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public CertificateProvisioningProcessesResource(Google.Apis.Services.IClientService service)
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
                public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleLongrunningOperation>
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
                            Pattern = @"^customers/[^/]+/certificateProvisioningProcesses/[^/]+/operations/[^/]+$",
                        });
                    }
                }
            }

            /// <summary>
            /// Claims a certificate provisioning process. For each certificate provisioning process, this operation can
            /// succeed only for one `caller_instance_id`.
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Resource name of the `CertificateProvisioningProcess` to claim. The name pattern is given as
            /// `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
            /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
            /// certificate provisioning process id.
            /// </param>
            public virtual ClaimRequest Claim(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ClaimCertificateProvisioningProcessRequest body, string name)
            {
                return new ClaimRequest(this.service, body, name);
            }

            /// <summary>
            /// Claims a certificate provisioning process. For each certificate provisioning process, this operation can
            /// succeed only for one `caller_instance_id`.
            /// </summary>
            public class ClaimRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ClaimCertificateProvisioningProcessResponse>
            {
                /// <summary>Constructs a new Claim request.</summary>
                public ClaimRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ClaimCertificateProvisioningProcessRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Resource name of the `CertificateProvisioningProcess` to claim. The name pattern is given
                /// as `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
                /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
                /// certificate provisioning process id.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ClaimCertificateProvisioningProcessRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "claim";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}:claim";

                /// <summary>Initializes Claim parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+/certificateProvisioningProcesses/[^/]+$",
                    });
                }
            }

            /// <summary>Retrieves a certificate provisioning process.</summary>
            /// <param name="name">
            /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given as
            /// `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
            /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
            /// certificate provisioning process id.
            /// </param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Retrieves a certificate provisioning process.</summary>
            public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1CertificateProvisioningProcess>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given
                /// as `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
                /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
                /// certificate provisioning process id.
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
                        Pattern = @"^customers/[^/]+/certificateProvisioningProcesses/[^/]+$",
                    });
                }
            }

            /// <summary>Marks a certificate provisioning process as failed.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given as
            /// `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
            /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
            /// certificate provisioning process id.
            /// </param>
            public virtual SetFailureRequest SetFailure(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SetFailureRequest body, string name)
            {
                return new SetFailureRequest(this.service, body, name);
            }

            /// <summary>Marks a certificate provisioning process as failed.</summary>
            public class SetFailureRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SetFailureResponse>
            {
                /// <summary>Constructs a new SetFailure request.</summary>
                public SetFailureRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SetFailureRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given
                /// as `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
                /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
                /// certificate provisioning process id.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SetFailureRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "setFailure";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}:setFailure";

                /// <summary>Initializes SetFailure parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+/certificateProvisioningProcesses/[^/]+$",
                    });
                }
            }

            /// <summary>
            /// Requests the client that initiated a certificate provisioning process to sign data. This should only be
            /// called after `ClaimCertificateProvisioningProcess` has been successfully executed.
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given as
            /// `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
            /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
            /// certificate provisioning process id.
            /// </param>
            public virtual SignDataRequest SignData(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SignDataRequest body, string name)
            {
                return new SignDataRequest(this.service, body, name);
            }

            /// <summary>
            /// Requests the client that initiated a certificate provisioning process to sign data. This should only be
            /// called after `ClaimCertificateProvisioningProcess` has been successfully executed.
            /// </summary>
            public class SignDataRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleLongrunningOperation>
            {
                /// <summary>Constructs a new SignData request.</summary>
                public SignDataRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SignDataRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given
                /// as `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
                /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
                /// certificate provisioning process id.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SignDataRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "signData";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}:signData";

                /// <summary>Initializes SignData parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+/certificateProvisioningProcesses/[^/]+$",
                    });
                }
            }

            /// <summary>Uploads a successfully issued certificate for a certificate provisioning process.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given as
            /// `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
            /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
            /// certificate provisioning process id.
            /// </param>
            public virtual UploadCertificateRequest UploadCertificate(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1UploadCertificateRequest body, string name)
            {
                return new UploadCertificateRequest(this.service, body, name);
            }

            /// <summary>Uploads a successfully issued certificate for a certificate provisioning process.</summary>
            public class UploadCertificateRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1UploadCertificateResponse>
            {
                /// <summary>Constructs a new UploadCertificate request.</summary>
                public UploadCertificateRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1UploadCertificateRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Resource name of the `CertificateProvisioningProcess` to return. The name pattern is given
                /// as `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with
                /// `{customer}` being the obfuscated customer id and `{certificate_provisioning_process}` being the
                /// certificate provisioning process id.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1UploadCertificateRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "uploadCertificate";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}:uploadCertificate";

                /// <summary>Initializes UploadCertificate parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+/certificateProvisioningProcesses/[^/]+$",
                    });
                }
            }
        }

        /// <summary>Gets the ChromeBrowsers resource.</summary>
        public virtual ChromeBrowsersResource ChromeBrowsers { get; }

        /// <summary>The "chromeBrowsers" collection of methods.</summary>
        public class ChromeBrowsersResource
        {
            private const string Resource = "chromeBrowsers";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ChromeBrowsersResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>Deletes the data collected from a Chrome browser profile.</summary>
            /// <param name="name">
            /// Required. Format: customers/{customer_id}/chromeBrowsers/{browser_permanent_id}
            /// </param>
            public virtual DeleteRequest Delete(string name)
            {
                return new DeleteRequest(this.service, name);
            }

            /// <summary>Deletes the data collected from a Chrome browser profile.</summary>
            public class DeleteRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleProtobufEmpty>
            {
                /// <summary>Constructs a new Delete request.</summary>
                public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer_id}/chromeBrowsers/{browser_permanent_id}</summary>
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
                        Pattern = @"^customers/[^/]+/chromeBrowsers/[^/]+$",
                    });
                }
            }

            /// <summary>Retrieves a single Chrome Browser identified by its customer ID and resource ID.</summary>
            /// <param name="name">
            /// Required. Format: customers/{customer_id}/chromeBrowsers/{browser_permanent_id}
            /// </param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Retrieves a single Chrome Browser identified by its customer ID and resource ID.</summary>
            public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowser>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer_id}/chromeBrowsers/{browser_permanent_id}</summary>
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
                        Pattern = @"^customers/[^/]+/chromeBrowsers/[^/]+$",
                    });
                }
            }

            /// <summary>Retrieves all Chrome Browsers of a customer (paginated).</summary>
            /// <param name="parent">Required. Format: customers/{customer_id}</param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>Retrieves all Chrome Browsers of a customer (paginated).</summary>
            public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ListChromeBrowsersResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer_id}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. The filter used to filter browsers. The following fields can be used in the filter: *
                /// `browser_permanent_id` * `virtual_device_id` * `last_policy_fetch_time` * `os_platform` *
                /// `os_architecture` * `os_version` * `machine_name` * `annotated_location` * `annotated_user` *
                /// `annotated_asset_id` * `annotated_note` * `org_unit_path` * `org_unit_id` * `last_registration_time`
                /// * `os_platform_version` * `browser_version` * `last_status_report_time` * `extension_count` *
                /// `policy_count` * `last_device_user` * `last_activity_time` * `device_id_collision` The following
                /// functions can be used in the filter: * `in_group(string)`: Filters browsers that belong to the
                /// specified Cloud Identity group resource name (e.g. `in_group("groups/{group_id}")`). Any of the
                /// above fields or functions can be used to specify a filter, and filtering by multiple fields or
                /// functions is supported with AND operator. String type, Integer type fields and enum type fields
                /// support `=` and `:` operators. The timestamp type fields support `=`, `&amp;lt;=` and `&amp;gt;=`
                /// operators. Timestamps expect an RFC-3339 formatted string (e.g., `"2012-04-21T11:30:00-04:00"`).
                /// Values can be enclosed in double quotes or single quotes, or be left unquoted; quote values that
                /// contain whitespace or special characters. Empty or blank values (such as `""` or `''`) and values
                /// containing double quote characters are not supported. Wildcard `*` is only supported for
                /// `machine_name`, `annotated_asset_id`, and `browser_version`. In addition, global string literal
                /// filtering without a field name is supported: a single term (e.g., `ABC`) matches if any indexed
                /// string field contains `ABC`, and multiple terms joined by `AND` or whitespace (e.g., `machine AND
                /// 73` or `machine 73`) match browsers where every term appears in at least one indexed string field
                /// (whereas a single quoted phrase like `"machine 73"` matches the contiguous phrase within a single
                /// field).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. The fields used to specify the ordering of the results. The supported fields are: *
                /// `browser_permanent_id` * `virtual_device_id` * `last_policy_fetch_time` * `annotated_user` *
                /// `annotated_location` * `annotated_asset_id` * `annotated_notes` * `org_unit_path` * `os_version` *
                /// `last_registration_time` * `extension_count` * `policy_count` * `last_device_user` * `machine_name`
                /// * `browser_version_channel` * `os_platform_version` * `last_activity_time` * `browser_version` By
                /// default, sorting is in ascending order, to specify descending order for a field, a suffix ` desc`
                /// should be added to the field name. The default ordering is the ascending order of
                /// `browser_permanent_id`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>Optional. Maximum number of results to return. Maximum and default are 50.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Token to specify next page in the list.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+parent}/chromeBrowsers";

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
                        Pattern = @"^customers/[^/]+$",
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
            /// Moves managed Chrome Browsers to a new Organizational Unit (OU). If there is an error while moving any
            /// of the browsers, none of the browsers will be moved.
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="parent">Required. Format: customers/{customer_id}</param>
            public virtual MoveRequest Move(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveChromeBrowsersRequest body, string parent)
            {
                return new MoveRequest(this.service, body, parent);
            }

            /// <summary>
            /// Moves managed Chrome Browsers to a new Organizational Unit (OU). If there is an error while moving any
            /// of the browsers, none of the browsers will be moved.
            /// </summary>
            public class MoveRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveChromeBrowsersResponse>
            {
                /// <summary>Constructs a new Move request.</summary>
                public MoveRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveChromeBrowsersRequest body, string parent) : base(service)
                {
                    Parent = parent;
                    Body = body;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer_id}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveChromeBrowsersRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "move";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+parent}/chromeBrowsers:move";

                /// <summary>Initializes Move parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                    {
                        Name = "parent",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                }
            }

            /// <summary>Updates annotation information for a Chrome Browser.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Identifier. Format: customers/{customer_id}/chromeBrowsers/{browser_permanent_id}
            /// </param>
            public virtual PatchRequest Patch(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowser body, string name)
            {
                return new PatchRequest(this.service, body, name);
            }

            /// <summary>Updates annotation information for a Chrome Browser.</summary>
            public class PatchRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowser>
            {
                /// <summary>Constructs a new Patch request.</summary>
                public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowser body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>Identifier. Format: customers/{customer_id}/chromeBrowsers/{browser_permanent_id}</summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Optional. The update mask that can be used to specify which fields to update.</summary>
                [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                public virtual object UpdateMask { get; set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowser Body { get; set; }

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
                        Pattern = @"^customers/[^/]+/chromeBrowsers/[^/]+$",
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

        /// <summary>Gets the ConnectorConfigs resource.</summary>
        public virtual ConnectorConfigsResource ConnectorConfigs { get; }

        /// <summary>The "connectorConfigs" collection of methods.</summary>
        public class ConnectorConfigsResource
        {
            private const string Resource = "connectorConfigs";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ConnectorConfigsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>Creates a connector config.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="parent">Required. Format: customers/{customer}</param>
            public virtual CreateRequest Create(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig body, string parent)
            {
                return new CreateRequest(this.service, body, parent);
            }

            /// <summary>Creates a connector config.</summary>
            public class CreateRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig>
            {
                /// <summary>Constructs a new Create request.</summary>
                public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig body, string parent) : base(service)
                {
                    Parent = parent;
                    Body = body;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. ID to use for the connector config, which becomes the final component of the connector
                /// config's resource name. If provided, the ID must be 1-36 characters long, and contain only lowercase
                /// letters, digits, and hyphens. It must start with a letter, and end with a letter or number. If not
                /// provided, the connector config will be assigned a random UUID.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("connectorConfigId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string ConnectorConfigId { get; set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "create";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+parent}/connectorConfigs";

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
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("connectorConfigId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "connectorConfigId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Deletes a connector config.</summary>
            /// <param name="name">Required. Format: customers/{customer}/connectorConfigs/{connector_config}</param>
            public virtual DeleteRequest Delete(string name)
            {
                return new DeleteRequest(this.service, name);
            }

            /// <summary>Deletes a connector config.</summary>
            public class DeleteRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleProtobufEmpty>
            {
                /// <summary>Constructs a new Delete request.</summary>
                public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer}/connectorConfigs/{connector_config}</summary>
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
                        Pattern = @"^customers/[^/]+/connectorConfigs/[^/]+$",
                    });
                }
            }

            /// <summary>Gets a connector config with customer ID and config ID.</summary>
            /// <param name="name">Required. Format: customers/{customer}/connectorConfigs/{connector_config}</param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Gets a connector config with customer ID and config ID.</summary>
            public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer}/connectorConfigs/{connector_config}</summary>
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
                        Pattern = @"^customers/[^/]+/connectorConfigs/[^/]+$",
                    });
                }
            }

            /// <summary>Lists connector configs of a customer.</summary>
            /// <param name="parent">Required. Format: customers/{customer}</param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>Lists connector configs of a customer.</summary>
            public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ListConnectorConfigsResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. The maximum number of connector configs to return. The default page size is 50 if
                /// page_size is unspecified, and the maximum page size allowed is 100. Values above 100 will be capped
                /// at 100.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token, received from a previous `ListConnectorConfigs` call. Provide this to
                /// retrieve the subsequent page. When paginating, all other parameters provided to
                /// `ListConnectorConfigs` must match the call that provided the page token.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+parent}/connectorConfigs";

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
                        Pattern = @"^customers/[^/]+$",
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

            /// <summary>Updates a connector config.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">Identifier. Format: customers/{customer}/connectorConfigs/{connector_config}</param>
            public virtual PatchRequest Patch(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig body, string name)
            {
                return new PatchRequest(this.service, body, name);
            }

            /// <summary>Updates a connector config.</summary>
            public class PatchRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig>
            {
                /// <summary>Constructs a new Patch request.</summary>
                public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>Identifier. Format: customers/{customer}/connectorConfigs/{connector_config}</summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Optional. The update mask that can be used to specify which fields to update.</summary>
                [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                public virtual object UpdateMask { get; set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ConnectorConfig Body { get; set; }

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
                        Pattern = @"^customers/[^/]+/connectorConfigs/[^/]+$",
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

        /// <summary>Gets the EnrollmentTokens resource.</summary>
        public virtual EnrollmentTokensResource EnrollmentTokens { get; }

        /// <summary>The "enrollmentTokens" collection of methods.</summary>
        public class EnrollmentTokensResource
        {
            private const string Resource = "enrollmentTokens";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public EnrollmentTokensResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Creates a new enrollment token for a browser device. Creation fails if there is already an active token
            /// for this customer under the same org unit.
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="parent">
            /// Required. The parent resource where this enrollment token will be created. Format: customers/{customer}
            /// </param>
            public virtual CreateRequest Create(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnrollmentToken body, string parent)
            {
                return new CreateRequest(this.service, body, parent);
            }

            /// <summary>
            /// Creates a new enrollment token for a browser device. Creation fails if there is already an active token
            /// for this customer under the same org unit.
            /// </summary>
            public class CreateRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnrollmentToken>
            {
                /// <summary>Constructs a new Create request.</summary>
                public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnrollmentToken body, string parent) : base(service)
                {
                    Parent = parent;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. The parent resource where this enrollment token will be created. Format:
                /// customers/{customer}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. The ID to use for the enrollment token, which will become the final component of the
                /// enrollment token's resource name. This value must be local-unique under the customer and is
                /// optional. If not provided, it will be auto-generated. If provided, it must be 1-63 characters long
                /// and match the regular expression `[a-zA-Z0-9._-]+`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("enrollmentTokenId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string EnrollmentTokenId { get; set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnrollmentToken Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "create";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+parent}/enrollmentTokens";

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
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("enrollmentTokenId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "enrollmentTokenId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Gets a browser device enrollment token.</summary>
            /// <param name="name">
            /// Required. The name of the enrollment token to retrieve. Format:
            /// customers/{customer}/enrollmentTokens/{token_permanent_id}
            /// </param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Gets a browser device enrollment token.</summary>
            public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnrollmentToken>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// Required. The name of the enrollment token to retrieve. Format:
                /// customers/{customer}/enrollmentTokens/{token_permanent_id}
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
                        Pattern = @"^customers/[^/]+/enrollmentTokens/[^/]+$",
                    });
                }
            }

            /// <summary>Lists all browser device enrollment tokens.</summary>
            /// <param name="parent">
            /// Required. The parent resource where this enrollment token will be created. Format: customers/{customer}
            /// </param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>Lists all browser device enrollment tokens.</summary>
            public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ListEnrollmentTokensResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>
                /// Required. The parent resource where this enrollment token will be created. Format:
                /// customers/{customer}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. Filter to apply to list results. The following fields can be used in the filter: *
                /// `device_type` (currently only `"CHROME_BROWSER"` is supported) * `token_state` (supported values:
                /// `"ACTIVE"`, `"EXPIRED"`, `"REVOKED"`) * `org_unit_path` The full path of the org unit, such as
                /// `/Montreal/Sales`. * `org_unit_id` The obfuscated id of the org unit, not the full path.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>Optional. Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Token to specify next page in the list.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+parent}/enrollmentTokens";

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
                        Pattern = @"^customers/[^/]+$",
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

            /// <summary>Revokes a browser device enrollment token.</summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. The name of the enrollment token to revoke. Format:
            /// customers/{customer}/enrollmentTokens/{token_permanent_id}
            /// </param>
            public virtual RevokeRequest Revoke(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1RevokeEnrollmentTokenRequest body, string name)
            {
                return new RevokeRequest(this.service, body, name);
            }

            /// <summary>Revokes a browser device enrollment token.</summary>
            public class RevokeRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnrollmentToken>
            {
                /// <summary>Constructs a new Revoke request.</summary>
                public RevokeRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1RevokeEnrollmentTokenRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. The name of the enrollment token to revoke. Format:
                /// customers/{customer}/enrollmentTokens/{token_permanent_id}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1RevokeEnrollmentTokenRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "revoke";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}:revoke";

                /// <summary>Initializes Revoke parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                    {
                        Name = "name",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+/enrollmentTokens/[^/]+$",
                    });
                }
            }
        }

        /// <summary>Gets the Enterprise resource.</summary>
        public virtual EnterpriseResource Enterprise { get; }

        /// <summary>The "enterprise" collection of methods.</summary>
        public class EnterpriseResource
        {
            private const string Resource = "enterprise";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public EnterpriseResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                SecurityInsights = new SecurityInsightsResource(service);
            }

            /// <summary>Gets the SecurityInsights resource.</summary>
            public virtual SecurityInsightsResource SecurityInsights { get; }

            /// <summary>The "securityInsights" collection of methods.</summary>
            public class SecurityInsightsResource
            {
                private const string Resource = "securityInsights";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public SecurityInsightsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Gets the setting state of the insights feature for the customer.</summary>
                /// <param name="customer">
                /// Required. The customer to check the enablement status for. Format: customers/{customer_id}
                /// </param>
                public virtual CheckEnablementStatusRequest CheckEnablementStatus(string customer)
                {
                    return new CheckEnablementStatusRequest(this.service, customer);
                }

                /// <summary>Gets the setting state of the insights feature for the customer.</summary>
                public class CheckEnablementStatusRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1CheckEnablementStatusResponse>
                {
                    /// <summary>Constructs a new CheckEnablementStatus request.</summary>
                    public CheckEnablementStatusRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                    {
                        Customer = customer;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The customer to check the enablement status for. Format: customers/{customer_id}
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Customer { get; private set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "checkEnablementStatus";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+customer}/enterprise/securityInsights:checkEnablementStatus";

                    /// <summary>Initializes CheckEnablementStatus parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                        {
                            Name = "customer",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^customers/[^/]+$",
                        });
                    }
                }

                /// <summary>Disables insights for the customer.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="customer">
                /// Required. The customer to disable insights for. Format: customers/{customer}
                /// </param>
                public virtual DisableRequest Disable(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1DisableInsightsRequest body, string customer)
                {
                    return new DisableRequest(this.service, body, customer);
                }

                /// <summary>Disables insights for the customer.</summary>
                public class DisableRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1DisableInsightsResponse>
                {
                    /// <summary>Constructs a new Disable request.</summary>
                    public DisableRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1DisableInsightsRequest body, string customer) : base(service)
                    {
                        Customer = customer;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The customer to disable insights for. Format: customers/{customer}</summary>
                    [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Customer { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1DisableInsightsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "disable";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+customer}/enterprise/securityInsights:disable";

                    /// <summary>Initializes Disable parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                        {
                            Name = "customer",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^customers/[^/]+$",
                        });
                    }
                }

                /// <summary>Enables insights for the customer and sets up required chrome connectors.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="customer">
                /// Required. The customer to enable insights for. Format: customers/{customer}
                /// </param>
                public virtual EnableRequest Enable(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnableInsightsRequest body, string customer)
                {
                    return new EnableRequest(this.service, body, customer);
                }

                /// <summary>Enables insights for the customer and sets up required chrome connectors.</summary>
                public class EnableRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnableInsightsResponse>
                {
                    /// <summary>Constructs a new Enable request.</summary>
                    public EnableRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnableInsightsRequest body, string customer) : base(service)
                    {
                        Customer = customer;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. The customer to enable insights for. Format: customers/{customer}</summary>
                    [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Customer { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1EnableInsightsRequest Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "enable";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+customer}/enterprise/securityInsights:enable";

                    /// <summary>Initializes Enable parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                        {
                            Name = "customer",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^customers/[^/]+$",
                        });
                    }
                }

                /// <summary>Returns a high-level summary of content transfers for a given customer.</summary>
                /// <param name="customer">Required. The customer ID in the format "customers/{customer_id}".</param>
                public virtual QueryContentTransfersRequest QueryContentTransfers(string customer)
                {
                    return new QueryContentTransfersRequest(this.service, customer);
                }

                /// <summary>Returns a high-level summary of content transfers for a given customer.</summary>
                public class QueryContentTransfersRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1QueryContentTransfersResponse>
                {
                    /// <summary>Constructs a new QueryContentTransfers request.</summary>
                    public QueryContentTransfersRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                    {
                        Customer = customer;
                        InitParameters();
                    }

                    /// <summary>Required. The customer ID in the format "customers/{customer_id}".</summary>
                    [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Customer { get; private set; }

                    /// <summary>
                    /// Optional. The filter to apply to the request. For syntax, see AIP-160. Data is not available for
                    /// events older than 180 days, and may be unavailable or inaccurate for time ranges less than 4
                    /// hours. If `event_time` is not specified, results will be returned for the last 30 days.
                    /// Supported fields for filtering: - `event_time` Supported operators: - `&amp;gt;=` and
                    /// `&amp;lt;=` for `event_time` Supported conjunctions: - `AND` Example: `event_time &amp;gt;=
                    /// "2024-01-01T00:00:00Z" AND event_time &amp;lt;= "2024-01-02T00:00:00Z"`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryContentTransfers";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+customer}/enterprise/securityInsights:queryContentTransfers";

                    /// <summary>Initializes QueryContentTransfers parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                        {
                            Name = "customer",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^customers/[^/]+$",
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

                /// <summary>
                /// Returns summaries of content transfers for a given metric and breakdown dimension.
                /// </summary>
                /// <param name="customer">Required. The customer ID in the format "customers/{customer_id}".</param>
                public virtual QueryContentTransfersBreakdownsRequest QueryContentTransfersBreakdowns(string customer)
                {
                    return new QueryContentTransfersBreakdownsRequest(this.service, customer);
                }

                /// <summary>
                /// Returns summaries of content transfers for a given metric and breakdown dimension.
                /// </summary>
                public class QueryContentTransfersBreakdownsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1QueryContentTransfersBreakdownsResponse>
                {
                    /// <summary>Constructs a new QueryContentTransfersBreakdowns request.</summary>
                    public QueryContentTransfersBreakdownsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                    {
                        Customer = customer;
                        InitParameters();
                    }

                    /// <summary>Required. The customer ID in the format "customers/{customer_id}".</summary>
                    [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Customer { get; private set; }

                    /// <summary>
                    /// Optional. The dimension to break down the content transfers by. Defaults to USER.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("breakdown", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<BreakdownEnum> Breakdown { get; set; }

                    /// <summary>
                    /// Optional. The dimension to break down the content transfers by. Defaults to USER.
                    /// </summary>
                    public enum BreakdownEnum
                    {
                        /// <summary>Unspecified breakdown dimension. Defaults to USER.</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_BREAKDOWN_DIMENSION_UNSPECIFIED")]
                        CONTENTTRANSFERSBREAKDOWNDIMENSIONUNSPECIFIED = 0,

                        /// <summary>Breakdown by user.</summary>
                        [Google.Apis.Util.StringValueAttribute("USER")]
                        USER = 1,

                        /// <summary>Breakdown by event domain.</summary>
                        [Google.Apis.Util.StringValueAttribute("EVENT_DOMAIN")]
                        EVENTDOMAIN = 2,

                        /// <summary>Breakdown by content category.</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_CATEGORY")]
                        CONTENTCATEGORY = 3,
                    }

                    /// <summary>
                    /// Optional. The filter to apply to the request. For syntax, see AIP-160. Data is not available for
                    /// events older than 180 days or more recent than 48 hours ago. If `event_time` is not specified,
                    /// results will end 48 hours ago. Supported fields for filtering: - `user` - `event_domain` -
                    /// `content_category` - `event_time` Filtering by `user` or `event_domain` requires the `breakdown`
                    /// dimension to be set to the corresponding value (e.g., you must set `breakdown = USER` to filter
                    /// by `user`). Supported operators: - `=` for `user`, `event_domain`, and `content_category`. -
                    /// `&amp;lt;=` for `event_time`. Supported conjunctions: - `AND` Example: `user = "testuser" AND
                    /// event_time &amp;lt;= "2024-01-02T00:00:00Z"`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Optional. The fixed time range to return the breakdowns for. Defaults to
                    /// FIXED_TIME_RANGE_FOUR_WEEKS. Fixed time ranges are used to allow for precomputation and optimize
                    /// response times.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("fixedTimeRange", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<FixedTimeRangeEnum> FixedTimeRange { get; set; }

                    /// <summary>
                    /// Optional. The fixed time range to return the breakdowns for. Defaults to
                    /// FIXED_TIME_RANGE_FOUR_WEEKS. Fixed time ranges are used to allow for precomputation and optimize
                    /// response times.
                    /// </summary>
                    public enum FixedTimeRangeEnum
                    {
                        /// <summary>Unspecified fixed time range. Defaults to FIXED_TIME_RANGE_FOUR_WEEKS.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_UNSPECIFIED")]
                        FIXEDTIMERANGEUNSPECIFIED = 0,

                        /// <summary>Four hours.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_FOUR_HOURS")]
                        FIXEDTIMERANGEFOURHOURS = 1,

                        /// <summary>One day.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_ONE_DAY")]
                        FIXEDTIMERANGEONEDAY = 2,

                        /// <summary>One week.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_ONE_WEEK")]
                        FIXEDTIMERANGEONEWEEK = 3,

                        /// <summary>Four weeks.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_FOUR_WEEKS")]
                        FIXEDTIMERANGEFOURWEEKS = 4,
                    }

                    /// <summary>
                    /// Optional. The metric to return the breakdowns for. Defaults to
                    /// CONTENT_TRANSFERS_METRIC_TOTAL_TRANSFERS.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("metric", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<MetricEnum> Metric { get; set; }

                    /// <summary>
                    /// Optional. The metric to return the breakdowns for. Defaults to
                    /// CONTENT_TRANSFERS_METRIC_TOTAL_TRANSFERS.
                    /// </summary>
                    public enum MetricEnum
                    {
                        /// <summary>
                        /// Unspecified content transfers metric. Defaults to CONTENT_TRANSFERS_METRIC_TOTAL_TRANSFERS.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_UNSPECIFIED")]
                        CONTENTTRANSFERSMETRICUNSPECIFIED = 0,

                        /// <summary>
                        /// The total number of content transfers (sensitive and non-sensitive). This is the sum of the
                        /// total_uploads, total_downloads, and total_prints.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_TOTAL_TRANSFERS")]
                        CONTENTTRANSFERSMETRICTOTALTRANSFERS = 1,

                        /// <summary>The total number of content uploads (sensitive and non-sensitive).</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_TOTAL_UPLOADS")]
                        CONTENTTRANSFERSMETRICTOTALUPLOADS = 2,

                        /// <summary>The total number of content downloads (sensitive and non-sensitive).</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_TOTAL_DOWNLOADS")]
                        CONTENTTRANSFERSMETRICTOTALDOWNLOADS = 3,

                        /// <summary>The total number of content prints (sensitive and non-sensitive).</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_TOTAL_PRINTS")]
                        CONTENTTRANSFERSMETRICTOTALPRINTS = 4,

                        /// <summary>
                        /// The total number of sensitive content transfers. This is the sum of the sensitive_uploads,
                        /// sensitive_downloads, and sensitive_prints.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_TOTAL_SENSITIVE_TRANSFERS")]
                        CONTENTTRANSFERSMETRICTOTALSENSITIVETRANSFERS = 5,

                        /// <summary>The number of sensitive content uploads.</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_SENSITIVE_UPLOADS")]
                        CONTENTTRANSFERSMETRICSENSITIVEUPLOADS = 6,

                        /// <summary>The number of sensitive content downloads.</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_SENSITIVE_DOWNLOADS")]
                        CONTENTTRANSFERSMETRICSENSITIVEDOWNLOADS = 7,

                        /// <summary>The number of sensitive content prints.</summary>
                        [Google.Apis.Util.StringValueAttribute("CONTENT_TRANSFERS_METRIC_SENSITIVE_PRINTS")]
                        CONTENTTRANSFERSMETRICSENSITIVEPRINTS = 8,
                    }

                    /// <summary>
                    /// Optional. The maximum number of breakdowns to return. The service may return fewer than this
                    /// value. If unspecified, at most 50 breakdowns will be returned. The maximum value is 1000; values
                    /// above 1000 will be coerced to 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. A page token, received from a previous `QueryContentTransfersBreakdowns` call. Provide
                    /// this to retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `QueryContentTransfersBreakdowns` must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryContentTransfersBreakdowns";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+customer}/enterprise/securityInsights:queryContentTransfersBreakdowns";

                    /// <summary>Initializes QueryContentTransfersBreakdowns parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                        {
                            Name = "customer",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^customers/[^/]+$",
                        });
                        RequestParameters.Add("breakdown", new Google.Apis.Discovery.Parameter
                        {
                            Name = "breakdown",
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
                        RequestParameters.Add("fixedTimeRange", new Google.Apis.Discovery.Parameter
                        {
                            Name = "fixedTimeRange",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("metric", new Google.Apis.Discovery.Parameter
                        {
                            Name = "metric",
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
                /// Returns a high-level summary of URL visits for a given customer. Requires a Chrome Enterprise
                /// Premium subscription. If the customer does not have this subscription, query results will be empty.
                /// </summary>
                /// <param name="customer">Required. The customer ID in the format "customers/{customer_id}".</param>
                public virtual QueryUrlVisitsRequest QueryUrlVisits(string customer)
                {
                    return new QueryUrlVisitsRequest(this.service, customer);
                }

                /// <summary>
                /// Returns a high-level summary of URL visits for a given customer. Requires a Chrome Enterprise
                /// Premium subscription. If the customer does not have this subscription, query results will be empty.
                /// </summary>
                public class QueryUrlVisitsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1QueryUrlVisitsResponse>
                {
                    /// <summary>Constructs a new QueryUrlVisits request.</summary>
                    public QueryUrlVisitsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                    {
                        Customer = customer;
                        InitParameters();
                    }

                    /// <summary>Required. The customer ID in the format "customers/{customer_id}".</summary>
                    [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Customer { get; private set; }

                    /// <summary>
                    /// Optional. The filter to apply to the request. For syntax, see AIP-160. Data is not available for
                    /// events older than 180 days, and may be unavailable or inaccurate for time ranges less than 4
                    /// hours. If `event_time` is not specified, results will be returned for the last 30 days.
                    /// Supported fields for filtering: - `event_time` Supported operators: - `&amp;gt;=` and
                    /// `&amp;lt;=` for `event_time` Supported conjunctions: - `AND` Example: `event_time &amp;gt;=
                    /// "2024-01-01T00:00:00Z" AND event_time &amp;lt;= "2024-01-02T00:00:00Z"`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryUrlVisits";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+customer}/enterprise/securityInsights:queryUrlVisits";

                    /// <summary>Initializes QueryUrlVisits parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                        {
                            Name = "customer",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^customers/[^/]+$",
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

                /// <summary>
                /// Returns summaries of URL visits for a given metric and breakdown dimension. Requires a Chrome
                /// Enterprise Premium subscription. If the customer does not have this subscription, query results will
                /// be empty.
                /// </summary>
                /// <param name="customer">Required. The customer ID in the format "customers/{customer_id}".</param>
                public virtual QueryUrlVisitsBreakdownsRequest QueryUrlVisitsBreakdowns(string customer)
                {
                    return new QueryUrlVisitsBreakdownsRequest(this.service, customer);
                }

                /// <summary>
                /// Returns summaries of URL visits for a given metric and breakdown dimension. Requires a Chrome
                /// Enterprise Premium subscription. If the customer does not have this subscription, query results will
                /// be empty.
                /// </summary>
                public class QueryUrlVisitsBreakdownsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1QueryUrlVisitsBreakdownsResponse>
                {
                    /// <summary>Constructs a new QueryUrlVisitsBreakdowns request.</summary>
                    public QueryUrlVisitsBreakdownsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                    {
                        Customer = customer;
                        InitParameters();
                    }

                    /// <summary>Required. The customer ID in the format "customers/{customer_id}".</summary>
                    [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Customer { get; private set; }

                    /// <summary>Optional. The dimension to break down the URL visits by. Defaults to USER.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("breakdown", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<BreakdownEnum> Breakdown { get; set; }

                    /// <summary>Optional. The dimension to break down the URL visits by. Defaults to USER.</summary>
                    public enum BreakdownEnum
                    {
                        /// <summary>Unspecified breakdown dimension. Defaults to USER.</summary>
                        [Google.Apis.Util.StringValueAttribute("URL_VISITS_BREAKDOWN_DIMENSION_UNSPECIFIED")]
                        URLVISITSBREAKDOWNDIMENSIONUNSPECIFIED = 0,

                        /// <summary>Breakdown by user.</summary>
                        [Google.Apis.Util.StringValueAttribute("USER")]
                        USER = 1,

                        /// <summary>Breakdown by event domain.</summary>
                        [Google.Apis.Util.StringValueAttribute("EVENT_DOMAIN")]
                        EVENTDOMAIN = 2,
                    }

                    /// <summary>
                    /// Optional. The filter to apply to the request. For syntax, see AIP-160. Data is not available for
                    /// events older than 180 days or more recent than 48 hours ago. If `event_time` is not specified,
                    /// results will end 48 hours ago. Supported fields for filtering: - `user` - `event_domain` -
                    /// `event_time` Filtering by `user` or `event_domain` requires the `breakdown` dimension to be set
                    /// to the corresponding value (e.g., you must set `breakdown = USER` to filter by `user`).
                    /// Supported operators: - `=` for `user` and `event_domain`. - `&amp;lt;=` for `event_time`.
                    /// Supported conjunctions: - `AND` Example: `user = "testuser" AND event_time &amp;lt;=
                    /// "2024-01-02T00:00:00Z"`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Optional. The fixed time range to return the breakdowns for. Defaults to
                    /// FIXED_TIME_RANGE_FOUR_WEEKS. Fixed time ranges are used to allow for precomputation and optimize
                    /// response times.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("fixedTimeRange", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<FixedTimeRangeEnum> FixedTimeRange { get; set; }

                    /// <summary>
                    /// Optional. The fixed time range to return the breakdowns for. Defaults to
                    /// FIXED_TIME_RANGE_FOUR_WEEKS. Fixed time ranges are used to allow for precomputation and optimize
                    /// response times.
                    /// </summary>
                    public enum FixedTimeRangeEnum
                    {
                        /// <summary>Unspecified fixed time range. Defaults to FIXED_TIME_RANGE_FOUR_WEEKS.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_UNSPECIFIED")]
                        FIXEDTIMERANGEUNSPECIFIED = 0,

                        /// <summary>Four hours.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_FOUR_HOURS")]
                        FIXEDTIMERANGEFOURHOURS = 1,

                        /// <summary>One day.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_ONE_DAY")]
                        FIXEDTIMERANGEONEDAY = 2,

                        /// <summary>One week.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_ONE_WEEK")]
                        FIXEDTIMERANGEONEWEEK = 3,

                        /// <summary>Four weeks.</summary>
                        [Google.Apis.Util.StringValueAttribute("FIXED_TIME_RANGE_FOUR_WEEKS")]
                        FIXEDTIMERANGEFOURWEEKS = 4,
                    }

                    /// <summary>
                    /// Optional. The metric to return the breakdowns for. Defaults to
                    /// URL_VISITS_METRIC_TOTAL_SUSPICIOUS_URL_VISITS.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("metric", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<MetricEnum> Metric { get; set; }

                    /// <summary>
                    /// Optional. The metric to return the breakdowns for. Defaults to
                    /// URL_VISITS_METRIC_TOTAL_SUSPICIOUS_URL_VISITS.
                    /// </summary>
                    public enum MetricEnum
                    {
                        /// <summary>
                        /// Unspecified URL visits metric. Defaults to URL_VISITS_METRIC_TOTAL_SUSPICIOUS_URL_VISITS.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("URL_VISITS_METRIC_UNSPECIFIED")]
                        URLVISITSMETRICUNSPECIFIED = 0,

                        /// <summary>
                        /// The total number of suspicious URL visits. This is the sum of the high_risk_url_visits,
                        /// medium_risk_url_visits, and low_risk_url_visits.
                        /// </summary>
                        [Google.Apis.Util.StringValueAttribute("URL_VISITS_METRIC_TOTAL_SUSPICIOUS_URL_VISITS")]
                        URLVISITSMETRICTOTALSUSPICIOUSURLVISITS = 1,

                        /// <summary>The number of suspicious URL visits with high risk.</summary>
                        [Google.Apis.Util.StringValueAttribute("URL_VISITS_METRIC_HIGH_RISK_URL_VISITS")]
                        URLVISITSMETRICHIGHRISKURLVISITS = 2,

                        /// <summary>The number of suspicious URL visits with medium risk.</summary>
                        [Google.Apis.Util.StringValueAttribute("URL_VISITS_METRIC_MEDIUM_RISK_URL_VISITS")]
                        URLVISITSMETRICMEDIUMRISKURLVISITS = 3,

                        /// <summary>The number of suspicious URL visits with low risk.</summary>
                        [Google.Apis.Util.StringValueAttribute("URL_VISITS_METRIC_LOW_RISK_URL_VISITS")]
                        URLVISITSMETRICLOWRISKURLVISITS = 4,
                    }

                    /// <summary>
                    /// Optional. The maximum number of breakdowns to return. The service may return fewer than this
                    /// value. If unspecified, at most 50 breakdowns will be returned. The maximum value is 1000; values
                    /// above 1000 will be coerced to 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. A page token, received from a previous `QueryUrlVisitsBreakdowns` call. Provide this
                    /// to retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `QueryUrlVisitsBreakdowns` must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "queryUrlVisitsBreakdowns";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+customer}/enterprise/securityInsights:queryUrlVisitsBreakdowns";

                    /// <summary>Initializes QueryUrlVisitsBreakdowns parameter list.</summary>
                    protected override void InitParameters()
                    {
                        base.InitParameters();
                        RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                        {
                            Name = "customer",
                            IsRequired = true,
                            ParameterType = "path",
                            DefaultValue = null,
                            Pattern = @"^customers/[^/]+$",
                        });
                        RequestParameters.Add("breakdown", new Google.Apis.Discovery.Parameter
                        {
                            Name = "breakdown",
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
                        RequestParameters.Add("fixedTimeRange", new Google.Apis.Discovery.Parameter
                        {
                            Name = "fixedTimeRange",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                        RequestParameters.Add("metric", new Google.Apis.Discovery.Parameter
                        {
                            Name = "metric",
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

        /// <summary>Gets the Profiles resource.</summary>
        public virtual ProfilesResource Profiles { get; }

        /// <summary>The "profiles" collection of methods.</summary>
        public class ProfilesResource
        {
            private const string Resource = "profiles";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ProfilesResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                Commands = new CommandsResource(service);
            }

            /// <summary>Gets the Commands resource.</summary>
            public virtual CommandsResource Commands { get; }

            /// <summary>The "commands" collection of methods.</summary>
            public class CommandsResource
            {
                private const string Resource = "commands";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public CommandsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Creates a Chrome browser profile remote command.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}
                /// </param>
                public virtual CreateRequest Create(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowserProfileCommand body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Creates a Chrome browser profile remote command.</summary>
                public class CreateRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowserProfileCommand>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowserProfileCommand body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowserProfileCommand Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/commands";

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
                            Pattern = @"^customers/[^/]+/profiles/[^/]+$",
                        });
                    }
                }

                /// <summary>Gets a Chrome browser profile remote command.</summary>
                /// <param name="name">
                /// Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}/commands/{command_id}
                /// </param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Gets a Chrome browser profile remote command.</summary>
                public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowserProfileCommand>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}/commands/{command_id}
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
                            Pattern = @"^customers/[^/]+/profiles/[^/]+/commands/[^/]+$",
                        });
                    }
                }

                /// <summary>Lists remote commands of a Chrome browser profile.</summary>
                /// <param name="parent">
                /// Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>Lists remote commands of a Chrome browser profile.</summary>
                public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ListChromeBrowserProfileCommandsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. The maximum number of commands to return. The default page size is 100 if page_size is
                    /// unspecified, and the maximum page size allowed is 100.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Optional. The page token used to retrieve a specific page of the listing request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/commands";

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
                            Pattern = @"^customers/[^/]+/profiles/[^/]+$",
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

            /// <summary>Deletes the data collected from a Chrome browser profile.</summary>
            /// <param name="name">Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}</param>
            public virtual DeleteRequest Delete(string name)
            {
                return new DeleteRequest(this.service, name);
            }

            /// <summary>Deletes the data collected from a Chrome browser profile.</summary>
            public class DeleteRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleProtobufEmpty>
            {
                /// <summary>Constructs a new Delete request.</summary>
                public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}</summary>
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
                        Pattern = @"^customers/[^/]+/profiles/[^/]+$",
                    });
                }
            }

            /// <summary>Gets a Chrome browser profile with customer ID and profile permanent ID.</summary>
            /// <param name="name">Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}</param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>Gets a Chrome browser profile with customer ID and profile permanent ID.</summary>
            public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ChromeBrowserProfile>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer_id}/profiles/{profile_permanent_id}</summary>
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
                        Pattern = @"^customers/[^/]+/profiles/[^/]+$",
                    });
                }
            }

            /// <summary>
            /// Lists Chrome browser profiles of a customer based on the given search and sorting criteria.
            /// </summary>
            /// <param name="parent">Required. Format: customers/{customer_id}</param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>
            /// Lists Chrome browser profiles of a customer based on the given search and sorting criteria.
            /// </summary>
            public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1ListChromeBrowserProfilesResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>Required. Format: customers/{customer_id}</summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Optional. The filter used to filter profiles. The following fields can be used in the filter: -
                /// profile_id - display_name - user_email - last_activity_time - last_policy_sync_time -
                /// last_status_report_time - first_enrollment_time - os_platform_type - os_version - browser_version -
                /// browser_channel - policy_count - extension_count - identity_provider - affiliation_state -
                /// os_platform_version - ouId Any of the above fields can be used to specify a filter, and filtering by
                /// multiple fields is supported with AND operator. String type fields and enum type fields support '='
                /// and '!=' operators. The integer type and the timestamp type fields support '=', '!=', '&amp;lt;',
                /// '&amp;gt;', '&amp;lt;=' and '&amp;gt;=' operators. Timestamps expect an RFC-3339 formatted string
                /// (e.g. 2012-04-21T11:30:00-04:00). Wildcard '*' can be used with a string type field filter. In
                /// addition, string literal filtering is also supported, for example, 'ABC' as a filter maps to a
                /// filter that checks if any of the filterable string type fields contains 'ABC'. Organization unit
                /// number can be used as a filtering criteria here by specifying 'ouId = ${your_org_unit_id}', please
                /// note that only single OU ID matching is supported.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. The fields used to specify the ordering of the results. The supported fields are: -
                /// profile_id - display_name - user_email - last_activity_time - last_policy_sync_time -
                /// last_status_report_time - first_enrollment_time - os_platform_type - os_version - browser_version -
                /// browser_channel - policy_count - extension_count - identity_provider - affiliation_state -
                /// os_platform_version By default, sorting is in ascending order, to specify descending order for a
                /// field, a suffix " desc" should be added to the field name. The default ordering is the descending
                /// order of last_status_report_time.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// Optional. The maximum number of profiles to return. The default page size is 100 if page_size is
                /// unspecified, and the maximum page size allowed is 200.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. The page token used to retrieve a specific page of the listing request.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+parent}/profiles";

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
                        Pattern = @"^customers/[^/]+$",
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

        /// <summary>Gets the Reports resource.</summary>
        public virtual ReportsResource Reports { get; }

        /// <summary>The "reports" collection of methods.</summary>
        public class ReportsResource
        {
            private const string Resource = "reports";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ReportsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>Get a count of active devices per set time frames.</summary>
            /// <param name="customer">
            /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
            /// </param>
            public virtual CountActiveDevicesRequest CountActiveDevices(string customer)
            {
                return new CountActiveDevicesRequest(this.service, customer);
            }

            /// <summary>Get a count of active devices per set time frames.</summary>
            public class CountActiveDevicesRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountActiveDevicesResponse>
            {
                /// <summary>Constructs a new CountActiveDevices request.</summary>
                public CountActiveDevicesRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Day of a month. Must be from 1 to 31 and valid for the year and month, or 0 to specify a year by
                /// itself or a year and month where the day isn't significant.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("date.day", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateDay { get; set; }

                /// <summary>
                /// Month of a year. Must be from 1 to 12, or 0 to specify a year without a month and day.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("date.month", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateMonth { get; set; }

                /// <summary>Year of the date. Must be from 1 to 9999, or 0 to specify a date without a year.</summary>
                [Google.Apis.Util.RequestParameterAttribute("date.year", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateYear { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countActiveDevices";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countActiveDevices";

                /// <summary>Initializes CountActiveDevices parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("date.day", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.day",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("date.month", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.month",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("date.year", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.year",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>
            /// Count of Chrome Browsers that have been recently enrolled, have new policy to be synced, or have no
            /// recent activity.
            /// </summary>
            /// <param name="customer">Required. The customer ID or "my_customer" prefixed with "customers/".</param>
            public virtual CountChromeBrowsersNeedingAttentionRequest CountChromeBrowsersNeedingAttention(string customer)
            {
                return new CountChromeBrowsersNeedingAttentionRequest(this.service, customer);
            }

            /// <summary>
            /// Count of Chrome Browsers that have been recently enrolled, have new policy to be synced, or have no
            /// recent activity.
            /// </summary>
            public class CountChromeBrowsersNeedingAttentionRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeBrowsersNeedingAttentionResponse>
            {
                /// <summary>Constructs a new CountChromeBrowsersNeedingAttention request.</summary>
                public CountChromeBrowsersNeedingAttentionRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>Required. The customer ID or "my_customer" prefixed with "customers/".</summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Optional. The ID of the organizational unit. If omitted, all data will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeBrowsersNeedingAttention";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countChromeBrowsersNeedingAttention";

                /// <summary>Initializes CountChromeBrowsersNeedingAttention parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Get a count of Chrome crash events.</summary>
            /// <param name="customer">Customer ID.</param>
            public virtual CountChromeCrashEventsRequest CountChromeCrashEvents(string customer)
            {
                return new CountChromeCrashEventsRequest(this.service, customer);
            }

            /// <summary>Get a count of Chrome crash events.</summary>
            public class CountChromeCrashEventsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeCrashEventsResponse>
            {
                /// <summary>Constructs a new CountChromeCrashEvents request.</summary>
                public CountChromeCrashEventsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>Customer ID.</summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Query string to filter results, AND-separated fields in EBNF syntax. Supported filter fields: *
                /// major_browser_version * minor_browser_version * browser_channel * device_platform * past_number_days
                /// Example: `major_browser_version = 'M115' AND past_number_days = '28'`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Field used to order results. Supported order by fields: * browser_version * count * date
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// If specified, only count the number of crash events of the devices in this organizational unit.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeCrashEvents";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countChromeCrashEvents";

                /// <summary>Initializes CountChromeCrashEvents parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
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
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>
            /// Generate report of the number of devices expiring in each month of the selected time frame. Devices are
            /// grouped by auto update expiration date and model. Further information can be found
            /// [here](https://support.google.com/chrome/a/answer/10564947).
            /// </summary>
            /// <param name="customer">Required. The customer ID or "my_customer" prefixed with "customers/".</param>
            public virtual CountChromeDevicesReachingAutoExpirationDateRequest CountChromeDevicesReachingAutoExpirationDate(string customer)
            {
                return new CountChromeDevicesReachingAutoExpirationDateRequest(this.service, customer);
            }

            /// <summary>
            /// Generate report of the number of devices expiring in each month of the selected time frame. Devices are
            /// grouped by auto update expiration date and model. Further information can be found
            /// [here](https://support.google.com/chrome/a/answer/10564947).
            /// </summary>
            public class CountChromeDevicesReachingAutoExpirationDateRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeDevicesReachingAutoExpirationDateResponse>
            {
                /// <summary>Constructs a new CountChromeDevicesReachingAutoExpirationDate request.</summary>
                public CountChromeDevicesReachingAutoExpirationDateRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>Required. The customer ID or "my_customer" prefixed with "customers/".</summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Optional. Maximum expiration date in format yyyy-mm-dd in UTC timezone. If included returns all
                /// devices that have already expired and devices with auto expiration date equal to or earlier than the
                /// maximum date.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("maxAueDate", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string MaxAueDate { get; set; }

                /// <summary>
                /// Optional. Maximum expiration date in format yyyy-mm-dd in UTC timezone. If included returns all
                /// devices that have already expired and devices with auto expiration date equal to or later than the
                /// minimum date.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("minAueDate", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string MinAueDate { get; set; }

                /// <summary>
                /// Optional. The organizational unit ID, if omitted, will return data for all organizational units.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeDevicesReachingAutoExpirationDate";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countChromeDevicesReachingAutoExpirationDate";

                /// <summary>Initializes CountChromeDevicesReachingAutoExpirationDate parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("maxAueDate", new Google.Apis.Discovery.Parameter
                    {
                        Name = "maxAueDate",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("minAueDate", new Google.Apis.Discovery.Parameter
                    {
                        Name = "minAueDate",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>
            /// Counts of ChromeOS devices that have not synced policies or have lacked user activity in the past 28
            /// days, are out of date, or are not complaint. Further information can be found here
            /// https://support.google.com/chrome/a/answer/10564947
            /// </summary>
            /// <param name="customer">Required. The customer ID or "my_customer" prefixed with "customers/".</param>
            public virtual CountChromeDevicesThatNeedAttentionRequest CountChromeDevicesThatNeedAttention(string customer)
            {
                return new CountChromeDevicesThatNeedAttentionRequest(this.service, customer);
            }

            /// <summary>
            /// Counts of ChromeOS devices that have not synced policies or have lacked user activity in the past 28
            /// days, are out of date, or are not complaint. Further information can be found here
            /// https://support.google.com/chrome/a/answer/10564947
            /// </summary>
            public class CountChromeDevicesThatNeedAttentionRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeDevicesThatNeedAttentionResponse>
            {
                /// <summary>Constructs a new CountChromeDevicesThatNeedAttention request.</summary>
                public CountChromeDevicesThatNeedAttentionRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>Required. The customer ID or "my_customer" prefixed with "customers/".</summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Optional. The ID of the organizational unit. If omitted, all data will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Required. Mask of the fields that should be populated in the returned report.</summary>
                [Google.Apis.Util.RequestParameterAttribute("readMask", Google.Apis.Util.RequestParameterType.Query)]
                public virtual object ReadMask { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeDevicesThatNeedAttention";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countChromeDevicesThatNeedAttention";

                /// <summary>Initializes CountChromeDevicesThatNeedAttention parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("readMask", new Google.Apis.Discovery.Parameter
                    {
                        Name = "readMask",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>
            /// Counts of devices with a specific hardware specification from the requested hardware type (for example
            /// model name, processor type). Further information can be found here
            /// https://support.google.com/chrome/a/answer/10564947
            /// </summary>
            /// <param name="customer">Required. The customer ID or "my_customer".</param>
            public virtual CountChromeHardwareFleetDevicesRequest CountChromeHardwareFleetDevices(string customer)
            {
                return new CountChromeHardwareFleetDevicesRequest(this.service, customer);
            }

            /// <summary>
            /// Counts of devices with a specific hardware specification from the requested hardware type (for example
            /// model name, processor type). Further information can be found here
            /// https://support.google.com/chrome/a/answer/10564947
            /// </summary>
            public class CountChromeHardwareFleetDevicesRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeHardwareFleetDevicesResponse>
            {
                /// <summary>Constructs a new CountChromeHardwareFleetDevices request.</summary>
                public CountChromeHardwareFleetDevicesRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>Required. The customer ID or "my_customer".</summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Optional. The ID of the organizational unit. If omitted, all data will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Required. Mask of the fields that should be populated in the returned report.</summary>
                [Google.Apis.Util.RequestParameterAttribute("readMask", Google.Apis.Util.RequestParameterType.Query)]
                public virtual object ReadMask { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeHardwareFleetDevices";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countChromeHardwareFleetDevices";

                /// <summary>Initializes CountChromeHardwareFleetDevices parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("readMask", new Google.Apis.Discovery.Parameter
                    {
                        Name = "readMask",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Generate report of installed Chrome versions on managed profiles.</summary>
            /// <param name="customer">
            /// Required. Customer id or "my_customer" to use the customer associated to the account making the request.
            /// </param>
            public virtual CountChromeProfileVersionsRequest CountChromeProfileVersions(string customer)
            {
                return new CountChromeProfileVersionsRequest(this.service, customer);
            }

            /// <summary>Generate report of installed Chrome versions on managed profiles.</summary>
            public class CountChromeProfileVersionsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeProfileVersionsResponse>
            {
                /// <summary>Constructs a new CountChromeProfileVersions request.</summary>
                public CountChromeProfileVersionsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Optional. Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations
                /// are not supported in this filter. Supported filter fields: * last_active_date
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>The ID of the organizational unit. If omitted, all data will be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Optional. Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Token to specify the page of the request to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeProfileVersions";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countChromeProfileVersions";

                /// <summary>Initializes CountChromeProfileVersions parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                    {
                        Name = "filter",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

            /// <summary>Generate report of installed Chrome versions.</summary>
            /// <param name="customer">
            /// Required. Customer id or "my_customer" to use the customer associated to the account making the request.
            /// </param>
            public virtual CountChromeVersionsRequest CountChromeVersions(string customer)
            {
                return new CountChromeVersionsRequest(this.service, customer);
            }

            /// <summary>Generate report of installed Chrome versions.</summary>
            public class CountChromeVersionsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountChromeVersionsResponse>
            {
                /// <summary>Constructs a new CountChromeVersions request.</summary>
                public CountChromeVersionsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations are not
                /// supported in this filter. Supported filter fields: * last_active_date
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>The ID of the organizational unit.</summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Token to specify the page of the request to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countChromeVersions";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countChromeVersions";

                /// <summary>Initializes CountChromeVersions parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("filter", new Google.Apis.Discovery.Parameter
                    {
                        Name = "filter",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

            /// <summary>Get a count of devices per boot type.</summary>
            /// <param name="customer">
            /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
            /// </param>
            public virtual CountDevicesPerBootTypeRequest CountDevicesPerBootType(string customer)
            {
                return new CountDevicesPerBootTypeRequest(this.service, customer);
            }

            /// <summary>Get a count of devices per boot type.</summary>
            public class CountDevicesPerBootTypeRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountDevicesPerBootTypeResponse>
            {
                /// <summary>Constructs a new CountDevicesPerBootType request.</summary>
                public CountDevicesPerBootTypeRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Day of a month. Must be from 1 to 31 and valid for the year and month, or 0 to specify a year by
                /// itself or a year and month where the day isn't significant.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("date.day", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateDay { get; set; }

                /// <summary>
                /// Month of a year. Must be from 1 to 12, or 0 to specify a year without a month and day.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("date.month", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateMonth { get; set; }

                /// <summary>Year of the date. Must be from 1 to 9999, or 0 to specify a date without a year.</summary>
                [Google.Apis.Util.RequestParameterAttribute("date.year", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateYear { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countDevicesPerBootType";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countDevicesPerBootType";

                /// <summary>Initializes CountDevicesPerBootType parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("date.day", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.day",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("date.month", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.month",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("date.year", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.year",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Get a count of devices per channel.</summary>
            /// <param name="customer">
            /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
            /// </param>
            public virtual CountDevicesPerReleaseChannelRequest CountDevicesPerReleaseChannel(string customer)
            {
                return new CountDevicesPerReleaseChannelRequest(this.service, customer);
            }

            /// <summary>Get a count of devices per channel.</summary>
            public class CountDevicesPerReleaseChannelRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountDevicesPerReleaseChannelResponse>
            {
                /// <summary>Constructs a new CountDevicesPerReleaseChannel request.</summary>
                public CountDevicesPerReleaseChannelRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Day of a month. Must be from 1 to 31 and valid for the year and month, or 0 to specify a year by
                /// itself or a year and month where the day isn't significant.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("date.day", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateDay { get; set; }

                /// <summary>
                /// Month of a year. Must be from 1 to 12, or 0 to specify a year without a month and day.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("date.month", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateMonth { get; set; }

                /// <summary>Year of the date. Must be from 1 to 9999, or 0 to specify a date without a year.</summary>
                [Google.Apis.Util.RequestParameterAttribute("date.year", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> DateYear { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countDevicesPerReleaseChannel";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countDevicesPerReleaseChannel";

                /// <summary>Initializes CountDevicesPerReleaseChannel parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("date.day", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.day",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("date.month", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.month",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("date.year", new Google.Apis.Discovery.Parameter
                    {
                        Name = "date.year",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Generate report of app installations.</summary>
            /// <param name="customer">
            /// Required. Customer id or "my_customer" to use the customer associated to the account making the request.
            /// </param>
            public virtual CountInstalledAppsRequest CountInstalledApps(string customer)
            {
                return new CountInstalledAppsRequest(this.service, customer);
            }

            /// <summary>Generate report of app installations.</summary>
            public class CountInstalledAppsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountInstalledAppsResponse>
            {
                /// <summary>Constructs a new CountInstalledApps request.</summary>
                public CountInstalledAppsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations are not
                /// supported in this filter. Supported filter fields: * app_name * app_type * install_type *
                /// number_of_permissions * total_install_count * latest_profile_active_date * permission_name * app_id
                /// * manifest_versions * risk_score
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Field used to order results. Supported order by fields: * app_name * app_type * install_type *
                /// number_of_permissions * total_install_count * app_id * manifest_versions * risk_score
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>The ID of the organizational unit.</summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Token to specify the page of the request to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countInstalledApps";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countInstalledApps";

                /// <summary>Initializes CountInstalledApps parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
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
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

            /// <summary>Get a summary of printing done by each printer.</summary>
            /// <param name="customer">
            /// Required. Customer ID prefixed with "customers/" or "customers/my_customer" to use the customer
            /// associated to the account making the request.
            /// </param>
            public virtual CountPrintJobsByPrinterRequest CountPrintJobsByPrinter(string customer)
            {
                return new CountPrintJobsByPrinterRequest(this.service, customer);
            }

            /// <summary>Get a summary of printing done by each printer.</summary>
            public class CountPrintJobsByPrinterRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountPrintJobsByPrinterResponse>
            {
                /// <summary>Constructs a new CountPrintJobsByPrinter request.</summary>
                public CountPrintJobsByPrinterRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer ID prefixed with "customers/" or "customers/my_customer" to use the customer
                /// associated to the account making the request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations are not
                /// supported in this filter. Note: Only &amp;gt;= and &amp;lt;= comparators are supported in this
                /// filter. Supported filter fields: * complete_time
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Field used to order results. If omitted, results will be ordered in ascending order of the 'printer'
                /// field. Supported order_by fields: * printer * job_count * device_count * user_count
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Token to specify the page of the response to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// The ID of the organizational unit for printers. If specified, only data for printers from the
                /// specified organizational unit will be returned. If omitted, data for printers from all
                /// organizational units will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("printerOrgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PrinterOrgUnitId { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countPrintJobsByPrinter";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countPrintJobsByPrinter";

                /// <summary>Initializes CountPrintJobsByPrinter parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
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
                    RequestParameters.Add("printerOrgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "printerOrgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Get a summary of printing done by each user.</summary>
            /// <param name="customer">
            /// Required. Customer ID prefixed with "customers/" or "customers/my_customer" to use the customer
            /// associated to the account making the request.
            /// </param>
            public virtual CountPrintJobsByUserRequest CountPrintJobsByUser(string customer)
            {
                return new CountPrintJobsByUserRequest(this.service, customer);
            }

            /// <summary>Get a summary of printing done by each user.</summary>
            public class CountPrintJobsByUserRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1CountPrintJobsByUserResponse>
            {
                /// <summary>Constructs a new CountPrintJobsByUser request.</summary>
                public CountPrintJobsByUserRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer ID prefixed with "customers/" or "customers/my_customer" to use the customer
                /// associated to the account making the request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations are not
                /// supported in this filter. Note: Only &amp;gt;= and &amp;lt;= comparators are supported in this
                /// filter. Supported filter fields: * complete_time
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Field used to order results. If omitted, results will be ordered in ascending order of the
                /// 'user_email' field. Supported order_by fields: * user_email * job_count * printer_count *
                /// device_count
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Token to specify the page of the response to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// The ID of the organizational unit for printers. If specified, only print jobs initiated with
                /// printers from the specified organizational unit will be counted. If omitted, all print jobs will be
                /// counted.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("printerOrgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PrinterOrgUnitId { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "countPrintJobsByUser";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:countPrintJobsByUser";

                /// <summary>Initializes CountPrintJobsByUser parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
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
                    RequestParameters.Add("printerOrgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "printerOrgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>Get a list of print jobs.</summary>
            /// <param name="customer">
            /// Required. Customer ID prefixed with "customers/" or "customers/my_customer" to use the customer
            /// associated to the account making the request.
            /// </param>
            public virtual EnumeratePrintJobsRequest EnumeratePrintJobs(string customer)
            {
                return new EnumeratePrintJobsRequest(this.service, customer);
            }

            /// <summary>Get a list of print jobs.</summary>
            public class EnumeratePrintJobsRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1EnumeratePrintJobsResponse>
            {
                /// <summary>Constructs a new EnumeratePrintJobs request.</summary>
                public EnumeratePrintJobsRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer ID prefixed with "customers/" or "customers/my_customer" to use the customer
                /// associated to the account making the request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations are not
                /// supported in this filter. Note: Only &amp;gt;= and &amp;lt;= comparators are supported for
                /// `complete_time`. Note: Only = comparator supported for `user_id` and `printer_id`. Supported filter
                /// fields: * complete_time * printer_id * user_id
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Field used to order results. If not specified, results will be ordered in descending order of the
                /// `complete_time` field. Supported order by fields: * title * state * create_time * complete_time *
                /// document_page_count * color_mode * duplex_mode * printer * user_email
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// The number of print jobs in the page from 0 to 100 inclusive, if page_size is not specified or zero,
                /// the size will be 50.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// A page token received from a previous `EnumeratePrintJobs` call. Provide this to retrieve the
                /// subsequent page. If omitted, the first page of results will be returned. When paginating, all other
                /// parameters provided to `EnumeratePrintJobs` must match the call that provided the page token.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// The ID of the organizational unit for printers. If specified, only print jobs submitted to printers
                /// from the specified organizational unit will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("printerOrgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PrinterOrgUnitId { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "enumeratePrintJobs";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:enumeratePrintJobs";

                /// <summary>Initializes EnumeratePrintJobs parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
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
                    RequestParameters.Add("printerOrgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "printerOrgUnitId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>
            /// Generate report of managed Chrome browser devices that have a specified app installed.
            /// </summary>
            /// <param name="customer">
            /// Required. Customer id or "my_customer" to use the customer associated to the account making the request.
            /// </param>
            public virtual FindInstalledAppDevicesRequest FindInstalledAppDevices(string customer)
            {
                return new FindInstalledAppDevicesRequest(this.service, customer);
            }

            /// <summary>
            /// Generate report of managed Chrome browser devices that have a specified app installed.
            /// </summary>
            public class FindInstalledAppDevicesRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1FindInstalledAppDevicesResponse>
            {
                /// <summary>Constructs a new FindInstalledAppDevices request.</summary>
                public FindInstalledAppDevicesRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Unique identifier of the app. For Chrome apps and extensions, the 32-character id (e.g.
                /// ehoadneljpdggcbbknedodolkkjodefl). For Android apps, the package name (e.g. com.evernote).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("appId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string AppId { get; set; }

                /// <summary>
                /// Type of the app. Optional. If not provided, an app type will be inferred from the format of the app
                /// ID.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("appType", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<AppTypeEnum> AppType { get; set; }

                /// <summary>
                /// Type of the app. Optional. If not provided, an app type will be inferred from the format of the app
                /// ID.
                /// </summary>
                public enum AppTypeEnum
                {
                    /// <summary>App type not specified.</summary>
                    [Google.Apis.Util.StringValueAttribute("APP_TYPE_UNSPECIFIED")]
                    APPTYPEUNSPECIFIED = 0,

                    /// <summary>Chrome extension.</summary>
                    [Google.Apis.Util.StringValueAttribute("EXTENSION")]
                    EXTENSION = 1,

                    /// <summary>Chrome app.</summary>
                    [Google.Apis.Util.StringValueAttribute("APP")]
                    APP = 2,

                    /// <summary>Chrome theme.</summary>
                    [Google.Apis.Util.StringValueAttribute("THEME")]
                    THEME = 3,

                    /// <summary>Chrome hosted app.</summary>
                    [Google.Apis.Util.StringValueAttribute("HOSTED_APP")]
                    HOSTEDAPP = 4,

                    /// <summary>ARC++ app.</summary>
                    [Google.Apis.Util.StringValueAttribute("ANDROID_APP")]
                    ANDROIDAPP = 5,
                }

                /// <summary>
                /// Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations are not
                /// supported in this filter. Supported filter fields: * last_active_date
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>Field used to order results. Supported order by fields: * machine * device_id</summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>The ID of the organizational unit.</summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Token to specify the page of the request to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "findInstalledAppDevices";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:findInstalledAppDevices";

                /// <summary>Initializes FindInstalledAppDevices parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("appId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "appId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("appType", new Google.Apis.Discovery.Parameter
                    {
                        Name = "appType",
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
                    RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orderBy",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

            /// <summary>Generate report of managed Chrome profiles that have a specified app installed.</summary>
            /// <param name="customer">
            /// Required. Customer id or "my_customer" to use the customer associated to the account making the request.
            /// </param>
            public virtual FindInstalledAppProfilesRequest FindInstalledAppProfiles(string customer)
            {
                return new FindInstalledAppProfilesRequest(this.service, customer);
            }

            /// <summary>Generate report of managed Chrome profiles that have a specified app installed.</summary>
            public class FindInstalledAppProfilesRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1FindInstalledAppProfilesResponse>
            {
                /// <summary>Constructs a new FindInstalledAppProfiles request.</summary>
                public FindInstalledAppProfilesRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Required. Unique identifier of the app. For Chrome apps and extensions, the 32-character id (e.g.
                /// ehoadneljpdggcbbknedodolkkjodefl). For Android apps, the package name (e.g. com.evernote).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("appId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string AppId { get; set; }

                /// <summary>
                /// Type of the app. Optional. If not provided, an app type will be inferred from the format of the app
                /// ID.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("appType", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<AppTypeEnum> AppType { get; set; }

                /// <summary>
                /// Type of the app. Optional. If not provided, an app type will be inferred from the format of the app
                /// ID.
                /// </summary>
                public enum AppTypeEnum
                {
                    /// <summary>App type not specified.</summary>
                    [Google.Apis.Util.StringValueAttribute("APP_TYPE_UNSPECIFIED")]
                    APPTYPEUNSPECIFIED = 0,

                    /// <summary>Chrome extension.</summary>
                    [Google.Apis.Util.StringValueAttribute("EXTENSION")]
                    EXTENSION = 1,

                    /// <summary>Chrome app.</summary>
                    [Google.Apis.Util.StringValueAttribute("APP")]
                    APP = 2,

                    /// <summary>Chrome theme.</summary>
                    [Google.Apis.Util.StringValueAttribute("THEME")]
                    THEME = 3,

                    /// <summary>Chrome hosted app.</summary>
                    [Google.Apis.Util.StringValueAttribute("HOSTED_APP")]
                    HOSTEDAPP = 4,

                    /// <summary>ARC++ app.</summary>
                    [Google.Apis.Util.StringValueAttribute("ANDROID_APP")]
                    ANDROIDAPP = 5,
                }

                /// <summary>
                /// Optional. Query string to filter results, AND-separated fields in EBNF syntax. Note: OR operations
                /// are not supported in this filter. Supported filter fields: * last_active_date
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. Field used to order results. Supported order by fields: * email * profile_id *
                /// profile_permanent_id
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>Optional. The ID of the organizational unit.</summary>
                [Google.Apis.Util.RequestParameterAttribute("orgUnitId", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrgUnitId { get; set; }

                /// <summary>Optional. Maximum number of results to return. Maximum and default are 100.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>Optional. Token to specify the page of the request to be returned.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "findInstalledAppProfiles";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:findInstalledAppProfiles";

                /// <summary>Initializes FindInstalledAppProfiles parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("appId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "appId",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("appType", new Google.Apis.Discovery.Parameter
                    {
                        Name = "appType",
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
                    RequestParameters.Add("orderBy", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orderBy",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("orgUnitId", new Google.Apis.Discovery.Parameter
                    {
                        Name = "orgUnitId",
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

            /// <summary>Find SaaS usage reports of a customer based on the given search and sorting criteria.</summary>
            /// <param name="customer">
            /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
            /// </param>
            public virtual FindSaasUsageRequest FindSaasUsage(string customer)
            {
                return new FindSaasUsageRequest(this.service, customer);
            }

            /// <summary>Find SaaS usage reports of a customer based on the given search and sorting criteria.</summary>
            public class FindSaasUsageRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1FindSaasUsageReportsResponse>
            {
                /// <summary>Constructs a new FindSaasUsage request.</summary>
                public FindSaasUsageRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>
                /// Optional. The filter expression to narrow down the SaaS reports to return. Supported operators are:
                /// =, !=, &amp;lt;, &amp;lt;=, &amp;gt;, &amp;gt;=, :. Logical operators AND, OR, and NOT are
                /// supported. Supported fields: * app * org_unit_id * first_navigation_time * last_navigation_time *
                /// category * organization * founded_year * headquarters * primary_domain * domains *
                /// encryption_protocols * visits_count * distinct_users_count * distinct_browsers_count *
                /// content_transfer_count Example: `(first_navigation_time &amp;lt; "2026-01-31T00:00:00Z" AND
                /// last_navigation_time &amp;gt; "2026-01-01T00:00:00Z") AND visits_count &amp;gt; 100`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. The order by expression to sort the SaaS reports. Supported fields: * app * category *
                /// organization * founded_year * headquarters * primary_domain * visits_count * distinct_users_count *
                /// distinct_browsers_count * content_transfer_count Default order is ascending. To specify descending
                /// order for a field, append " desc". Example: `visits_count desc`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// Optional. The maximum number of reports to return. The service may return fewer than this value. If
                /// unspecified, at most 100 reports will be returned. The maximum value is 200; values above 200 will
                /// be coerced to 200.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token, received from a previous `FindSaasUsageReports` call. Provide this to
                /// retrieve the subsequent page. When paginating, all other parameters provided to
                /// `FindSaasUsageReports` must match the call that provided the page token.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "findSaasUsage";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:findSaasUsage";

                /// <summary>Initializes FindSaasUsage parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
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
            /// Find SaaS usage reports of a customer grouped by browsers based on the given search and sorting
            /// criteria.
            /// </summary>
            /// <param name="customer">
            /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
            /// </param>
            public virtual FindSaasUsageBrowsersRequest FindSaasUsageBrowsers(string customer)
            {
                return new FindSaasUsageBrowsersRequest(this.service, customer);
            }

            /// <summary>
            /// Find SaaS usage reports of a customer grouped by browsers based on the given search and sorting
            /// criteria.
            /// </summary>
            public class FindSaasUsageBrowsersRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1FindSaasUsageBrowsersResponse>
            {
                /// <summary>Constructs a new FindSaasUsageBrowsers request.</summary>
                public FindSaasUsageBrowsersRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>Required. The name of the SaaS application (e.g., `ChatGPT`, `Gemini`).</summary>
                [Google.Apis.Util.RequestParameterAttribute("app", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string App { get; set; }

                /// <summary>
                /// Optional. The filter expression to narrow down the SaaS browser reports to return. Supported
                /// operators are: =, !=, &amp;lt;, &amp;lt;=, &amp;gt;, &amp;gt;=, :. Logical operators AND, OR, and
                /// NOT are supported. Supported fields: * machine * os_platform * first_navigation_time *
                /// last_navigation_time * org_unit_id
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. The order by expression to sort the SaaS browser reports. Supported fields: * machine *
                /// os_platform * first_navigation_time * last_navigation_time Default order is ascending. To specify
                /// descending order for a field, append " desc".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// Optional. The maximum number of browsers to return. The service may return fewer than this value. If
                /// unspecified, at most 100 browsers will be returned. The maximum value is 200; values above 200 will
                /// be coerced to 200.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token, received from a previous `FindSaasUsageBrowsers` call. Provide this to
                /// retrieve the subsequent page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "findSaasUsageBrowsers";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:findSaasUsageBrowsers";

                /// <summary>Initializes FindSaasUsageBrowsers parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("app", new Google.Apis.Discovery.Parameter
                    {
                        Name = "app",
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
            /// Find SaaS usage reports of a customer grouped by profiles based on the given search and sorting
            /// criteria.
            /// </summary>
            /// <param name="customer">
            /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
            /// </param>
            public virtual FindSaasUsageProfilesRequest FindSaasUsageProfiles(string customer)
            {
                return new FindSaasUsageProfilesRequest(this.service, customer);
            }

            /// <summary>
            /// Find SaaS usage reports of a customer grouped by profiles based on the given search and sorting
            /// criteria.
            /// </summary>
            public class FindSaasUsageProfilesRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1FindSaasUsageProfilesResponse>
            {
                /// <summary>Constructs a new FindSaasUsageProfiles request.</summary>
                public FindSaasUsageProfilesRequest(Google.Apis.Services.IClientService service, string customer) : base(service)
                {
                    Customer = customer;
                    InitParameters();
                }

                /// <summary>
                /// Required. Obfuscated customer ID prefixed with "customers/C" or "customers/my_customer".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("customer", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Customer { get; private set; }

                /// <summary>Required. The name of the SaaS application (e.g., `ChatGPT`, `Gemini`).</summary>
                [Google.Apis.Util.RequestParameterAttribute("app", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string App { get; set; }

                /// <summary>
                /// Optional. The filter expression to narrow down the SaaS profile reports to return. Supported
                /// operators are: =, !=, &amp;lt;, &amp;lt;=, &amp;gt;, &amp;gt;=, :. Logical operators AND, OR, and
                /// NOT are supported. Supported fields: * email * org_unit_id * os_platform * first_navigation_time *
                /// last_navigation_time
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string Filter { get; set; }

                /// <summary>
                /// Optional. The order by expression to sort the SaaS profile reports. Supported fields: * email *
                /// os_platform * first_navigation_time * last_navigation_time Default order is ascending. To specify
                /// descending order for a field, append " desc".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("orderBy", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string OrderBy { get; set; }

                /// <summary>
                /// Optional. The maximum number of reports to return. The service may return fewer than this value. If
                /// unspecified, at most 100 reports will be returned. The maximum value is 200; values above 200 will
                /// be coerced to 200.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token, received from a previous `FindSaasUsageProfiles` call. Provide this to
                /// retrieve the subsequent page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "findSaasUsageProfiles";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+customer}/reports:findSaasUsageProfiles";

                /// <summary>Initializes FindSaasUsageProfiles parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("customer", new Google.Apis.Discovery.Parameter
                    {
                        Name = "customer",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^customers/[^/]+$",
                    });
                    RequestParameters.Add("app", new Google.Apis.Discovery.Parameter
                    {
                        Name = "app",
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

        /// <summary>Gets the Telemetry resource.</summary>
        public virtual TelemetryResource Telemetry { get; }

        /// <summary>The "telemetry" collection of methods.</summary>
        public class TelemetryResource
        {
            private const string Resource = "telemetry";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public TelemetryResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
                Devices = new DevicesResource(service);
                Events = new EventsResource(service);
                NotificationConfigs = new NotificationConfigsResource(service);
                Users = new UsersResource(service);
            }

            /// <summary>Gets the Devices resource.</summary>
            public virtual DevicesResource Devices { get; }

            /// <summary>The "devices" collection of methods.</summary>
            public class DevicesResource
            {
                private const string Resource = "devices";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public DevicesResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Get telemetry device.</summary>
                /// <param name="name">Required. Name of the `TelemetryDevice` to return.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Get telemetry device.</summary>
                public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1TelemetryDevice>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Name of the `TelemetryDevice` to return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Required. Read mask to specify which fields to return. Supported read_mask paths are: - name -
                    /// org_unit_id - device_id - serial_number - cpu_info - cpu_status_report - memory_info -
                    /// memory_status_report - network_info - network_diagnostics_report - network_status_report -
                    /// os_update_status - graphics_info - graphics_status_report - battery_info - battery_status_report
                    /// - storage_info - storage_status_report - thunderbolt_info - audio_status_report -
                    /// boot_performance_report - heartbeat_status_report - network_bandwidth_report -
                    /// peripherals_report - kiosk_app_status_report - app_report - runtime_counters_report
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("readMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object ReadMask { get; set; }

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
                            Pattern = @"^customers/[^/]+/telemetry/devices/[^/]+$",
                        });
                        RequestParameters.Add("readMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "readMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>List all telemetry devices.</summary>
                /// <param name="parent">
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>List all telemetry devices.</summary>
                public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1ListTelemetryDevicesResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                    /// request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Only include resources that match the filter. Requests that don't specify a
                    /// "reports_timestamp" value will default to returning only recent reports. Specify
                    /// "reports_timestamp&amp;gt;=0" to get all report data. Supported filter fields: * `org_unit_id` *
                    /// `serial_number` * `device_id` * `reports_timestamp`: Accepts either the Unix Epoch milliseconds
                    /// format or the RFC3339 UTC "Zulu" format with nanosecond resolution and up to nine fractional
                    /// digits. Both formats should be surrounded by simple double quotes. Examples:
                    /// "2014-10-02T15:01:23Z", "2014-10-02T15:01:23.045123456Z", "1679283943823". * `status`: Equality
                    /// (`=`) only; accepts the case-insensitive values `ACTIVE` (default unless filtering by
                    /// `device_id`), `DISABLED`, `DEPROVISIONED`, or `ALL` (any of those three states). May be
                    /// specified at most once and cannot be combined with `device_id`.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Maximum number of results to return. Default value is 100. Maximum value is 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// Token to specify next page in the list. When paginating, all other parameters provided to
                    /// `ListTelemetryDevices` must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// Required. Read mask to specify which fields to return. Supported read_mask paths are: - name -
                    /// org_unit_id - device_id - serial_number - cpu_info - cpu_status_report - memory_info -
                    /// memory_status_report - network_info - network_diagnostics_report - network_status_report -
                    /// os_update_status - graphics_info - graphics_status_report - battery_info - battery_status_report
                    /// - storage_info - storage_status_report - thunderbolt_info - audio_status_report -
                    /// boot_performance_report - heartbeat_status_report - network_bandwidth_report -
                    /// peripherals_report - kiosk_app_status_report - app_report - runtime_counters_report
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("readMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object ReadMask { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/telemetry/devices";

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
                            Pattern = @"^customers/[^/]+$",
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
                        RequestParameters.Add("readMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "readMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }

            /// <summary>Gets the Events resource.</summary>
            public virtual EventsResource Events { get; }

            /// <summary>The "events" collection of methods.</summary>
            public class EventsResource
            {
                private const string Resource = "events";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public EventsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>List telemetry events.</summary>
                /// <param name="parent">
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>List telemetry events.</summary>
                public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1ListTelemetryEventsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                    /// request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Optional. Only include resources that match the filter. Although this parameter is currently
                    /// optional, this parameter will be required- please specify at least 1 event type. Supported
                    /// filter fields: - device_id - user_id - device_org_unit_id - user_org_unit_id - timestamp -
                    /// event_type The "timestamp" filter accepts either the Unix Epoch milliseconds format or the
                    /// RFC3339 UTC "Zulu" format with nanosecond resolution and up to nine fractional digits. Both
                    /// formats should be surrounded by simple double quotes. Examples: "2014-10-02T15:01:23Z",
                    /// "2014-10-02T15:01:23.045123456Z", "1679283943823".
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Optional. Maximum number of results to return. Default value is 100. Maximum value is 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Optional. Token to specify next page in the list.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// Required. Read mask to specify which fields to return. Although currently required, this field
                    /// will become optional, while the filter parameter with an event type will be come required.
                    /// Supported read_mask paths are: - device - user - audio_severe_underrun_event -
                    /// usb_peripherals_event - https_latency_change_event - network_state_change_event -
                    /// wifi_signal_strength_event - vpn_connection_state_change_event - app_install_event -
                    /// app_uninstall_event - app_launch_event - os_crash_event - external_displays_event
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("readMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object ReadMask { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/telemetry/events";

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
                            Pattern = @"^customers/[^/]+$",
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
                        RequestParameters.Add("readMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "readMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }

            /// <summary>Gets the NotificationConfigs resource.</summary>
            public virtual NotificationConfigsResource NotificationConfigs { get; }

            /// <summary>The "notificationConfigs" collection of methods.</summary>
            public class NotificationConfigsResource
            {
                private const string Resource = "notificationConfigs";

                /// <summary>The service which this resource belongs to.</summary>
                private readonly Google.Apis.Services.IClientService service;

                /// <summary>Constructs a new resource.</summary>
                public NotificationConfigsResource(Google.Apis.Services.IClientService service)
                {
                    this.service = service;
                }

                /// <summary>Create a telemetry notification config.</summary>
                /// <param name="body">The body of the request.</param>
                /// <param name="parent">
                /// Required. The parent resource where this notification config will be created. Format:
                /// `customers/{customer}`
                /// </param>
                public virtual CreateRequest Create(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1TelemetryNotificationConfig body, string parent)
                {
                    return new CreateRequest(this.service, body, parent);
                }

                /// <summary>Create a telemetry notification config.</summary>
                public class CreateRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1TelemetryNotificationConfig>
                {
                    /// <summary>Constructs a new Create request.</summary>
                    public CreateRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1TelemetryNotificationConfig body, string parent) : base(service)
                    {
                        Parent = parent;
                        Body = body;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The parent resource where this notification config will be created. Format:
                    /// `customers/{customer}`
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>Gets or sets the body of this request.</summary>
                    Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1TelemetryNotificationConfig Body { get; set; }

                    /// <summary>Returns the body of the request.</summary>
                    protected override object GetBody() => Body;

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "create";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "POST";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/telemetry/notificationConfigs";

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
                            Pattern = @"^customers/[^/]+$",
                        });
                    }
                }

                /// <summary>Delete a telemetry notification config.</summary>
                /// <param name="name">
                /// Required. The name of the notification config to delete. Format:
                /// `customers/{customer}/telemetry/notificationConfigs/{notification_config}`
                /// </param>
                public virtual DeleteRequest Delete(string name)
                {
                    return new DeleteRequest(this.service, name);
                }

                /// <summary>Delete a telemetry notification config.</summary>
                public class DeleteRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleProtobufEmpty>
                {
                    /// <summary>Constructs a new Delete request.</summary>
                    public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. The name of the notification config to delete. Format:
                    /// `customers/{customer}/telemetry/notificationConfigs/{notification_config}`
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
                            Pattern = @"^customers/[^/]+/telemetry/notificationConfigs/[^/]+$",
                        });
                    }
                }

                /// <summary>List all telemetry notification configs.</summary>
                /// <param name="parent">Required. The parent which owns the notification configs.</param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>List all telemetry notification configs.</summary>
                public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1ListTelemetryNotificationConfigsResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>Required. The parent which owns the notification configs.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// The maximum number of notification configs to return. The service may return fewer than this
                    /// value. If unspecified, at most 100 notification configs will be returned. The maximum value is
                    /// 100; values above 100 will be coerced to 100.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>
                    /// A page token, received from a previous `ListTelemetryNotificationConfigs` call. Provide this to
                    /// retrieve the subsequent page. When paginating, all other parameters provided to
                    /// `ListTelemetryNotificationConfigs` must match the call that provided the page token.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/telemetry/notificationConfigs";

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
                            Pattern = @"^customers/[^/]+$",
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

                /// <summary>Get telemetry user.</summary>
                /// <param name="name">Required. Name of the `TelemetryUser` to return.</param>
                public virtual GetRequest Get(string name)
                {
                    return new GetRequest(this.service, name);
                }

                /// <summary>Get telemetry user.</summary>
                public class GetRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1TelemetryUser>
                {
                    /// <summary>Constructs a new Get request.</summary>
                    public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                    {
                        Name = name;
                        InitParameters();
                    }

                    /// <summary>Required. Name of the `TelemetryUser` to return.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Name { get; private set; }

                    /// <summary>
                    /// Read mask to specify which fields to return. Supported read_mask paths are: - name - org_unit_id
                    /// - user_id - user_email - user_device.device_id - user_device.audio_status_report -
                    /// user_device.device_activity_report - user_device.network_bandwidth_report -
                    /// user_device.peripherals_report - user_device.app_report
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("readMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object ReadMask { get; set; }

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
                            Pattern = @"^customers/[^/]+/telemetry/users/[^/]+$",
                        });
                        RequestParameters.Add("readMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "readMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }

                /// <summary>List all telemetry users.</summary>
                /// <param name="parent">
                /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                /// request.
                /// </param>
                public virtual ListRequest List(string parent)
                {
                    return new ListRequest(this.service, parent);
                }

                /// <summary>List all telemetry users.</summary>
                public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementV1ListTelemetryUsersResponse>
                {
                    /// <summary>Constructs a new List request.</summary>
                    public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                    {
                        Parent = parent;
                        InitParameters();
                    }

                    /// <summary>
                    /// Required. Customer id or "my_customer" to use the customer associated to the account making the
                    /// request.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                    public virtual string Parent { get; private set; }

                    /// <summary>
                    /// Only include resources that match the filter. Supported filter fields: - user_id -
                    /// user_org_unit_id
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("filter", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string Filter { get; set; }

                    /// <summary>
                    /// Maximum number of results to return. Default value is 100. Maximum value is 1000.
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual System.Nullable<int> PageSize { get; set; }

                    /// <summary>Token to specify next page in the list.</summary>
                    [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual string PageToken { get; set; }

                    /// <summary>
                    /// Read mask to specify which fields to return. Supported read_mask paths are: - name - org_unit_id
                    /// - user_id - user_email - user_device.device_id - user_device.audio_status_report -
                    /// user_device.device_activity_report - user_device.network_bandwidth_report -
                    /// user_device.peripherals_report - user_device.app_report
                    /// </summary>
                    [Google.Apis.Util.RequestParameterAttribute("readMask", Google.Apis.Util.RequestParameterType.Query)]
                    public virtual object ReadMask { get; set; }

                    /// <summary>Gets the method name.</summary>
                    public override string MethodName => "list";

                    /// <summary>Gets the HTTP method.</summary>
                    public override string HttpMethod => "GET";

                    /// <summary>Gets the REST path.</summary>
                    public override string RestPath => "v1/{+parent}/telemetry/users";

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
                            Pattern = @"^customers/[^/]+$",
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
                        RequestParameters.Add("readMask", new Google.Apis.Discovery.Parameter
                        {
                            Name = "readMask",
                            IsRequired = false,
                            ParameterType = "query",
                            DefaultValue = null,
                            Pattern = null,
                        });
                    }
                }
            }
        }

        /// <summary>Gets the ThirdPartyProfileUsers resource.</summary>
        public virtual ThirdPartyProfileUsersResource ThirdPartyProfileUsers { get; }

        /// <summary>The "thirdPartyProfileUsers" collection of methods.</summary>
        public class ThirdPartyProfileUsersResource
        {
            private const string Resource = "thirdPartyProfileUsers";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ThirdPartyProfileUsersResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Moves a third party chrome profile user to a destination OU. All profiles associated to that user will
            /// be moved to the destination OU.
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Required. Format: customers/{customer_id}/thirdPartyProfileUsers/{third_party_profile_user_id}
            /// </param>
            public virtual MoveRequest Move(Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveThirdPartyProfileUserRequest body, string name)
            {
                return new MoveRequest(this.service, body, name);
            }

            /// <summary>
            /// Moves a third party chrome profile user to a destination OU. All profiles associated to that user will
            /// be moved to the destination OU.
            /// </summary>
            public class MoveRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveThirdPartyProfileUserResponse>
            {
                /// <summary>Constructs a new Move request.</summary>
                public MoveRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveThirdPartyProfileUserRequest body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. Format: customers/{customer_id}/thirdPartyProfileUsers/{third_party_profile_user_id}
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1MoveThirdPartyProfileUserRequest Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "move";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/{+name}:move";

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
                        Pattern = @"^customers/[^/]+/thirdPartyProfileUsers/[^/]+$",
                    });
                }
            }
        }

        /// <summary>
        /// Gets the aggregated subscription and license information for a given customer as a singleton resource. Note:
        /// Because the data is snapshotted for ChromeOS devices, the exact numbers can be delayed by up to 10 seconds.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the customer subscription info to retrieve. Format:
        /// customers/{customer}/subscriptionInfo
        /// </param>
        public virtual GetSubscriptionInfoRequest GetSubscriptionInfo(string name)
        {
            return new GetSubscriptionInfoRequest(this.service, name);
        }

        /// <summary>
        /// Gets the aggregated subscription and license information for a given customer as a singleton resource. Note:
        /// Because the data is snapshotted for ChromeOS devices, the exact numbers can be delayed by up to 10 seconds.
        /// </summary>
        public class GetSubscriptionInfoRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleChromeManagementVersionsV1SubscriptionInfo>
        {
            /// <summary>Constructs a new GetSubscriptionInfo request.</summary>
            public GetSubscriptionInfoRequest(Google.Apis.Services.IClientService service, string name) : base(service)
            {
                Name = name;
                InitParameters();
            }

            /// <summary>
            /// Required. The resource name of the customer subscription info to retrieve. Format:
            /// customers/{customer}/subscriptionInfo
            /// </summary>
            [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
            public virtual string Name { get; private set; }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "getSubscriptionInfo";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "v1/{+name}";

            /// <summary>Initializes GetSubscriptionInfo parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                RequestParameters.Add("name", new Google.Apis.Discovery.Parameter
                {
                    Name = "name",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = @"^customers/[^/]+/subscriptionInfo$",
                });
            }
        }
    }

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
        /// Starts asynchronous cancellation on a long-running operation. The server makes a best effort to cancel the
        /// operation, but success is not guaranteed. If the server doesn't support this method, it returns
        /// `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other methods to check whether
        /// the cancellation succeeded or whether the operation completed despite cancellation. On successful
        /// cancellation, the operation is not deleted; instead, it becomes an operation with an Operation.error value
        /// with a google.rpc.Status.code of `1`, corresponding to `Code.CANCELLED`.
        /// </summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="name">The name of the operation resource to be cancelled.</param>
        public virtual CancelRequest Cancel(Google.Apis.ChromeManagement.v1.Data.GoogleLongrunningCancelOperationRequest body, string name)
        {
            return new CancelRequest(this.service, body, name);
        }

        /// <summary>
        /// Starts asynchronous cancellation on a long-running operation. The server makes a best effort to cancel the
        /// operation, but success is not guaranteed. If the server doesn't support this method, it returns
        /// `google.rpc.Code.UNIMPLEMENTED`. Clients can use Operations.GetOperation or other methods to check whether
        /// the cancellation succeeded or whether the operation completed despite cancellation. On successful
        /// cancellation, the operation is not deleted; instead, it becomes an operation with an Operation.error value
        /// with a google.rpc.Status.code of `1`, corresponding to `Code.CANCELLED`.
        /// </summary>
        public class CancelRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleProtobufEmpty>
        {
            /// <summary>Constructs a new Cancel request.</summary>
            public CancelRequest(Google.Apis.Services.IClientService service, Google.Apis.ChromeManagement.v1.Data.GoogleLongrunningCancelOperationRequest body, string name) : base(service)
            {
                Name = name;
                Body = body;
                InitParameters();
            }

            /// <summary>The name of the operation resource to be cancelled.</summary>
            [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
            public virtual string Name { get; private set; }

            /// <summary>Gets or sets the body of this request.</summary>
            Google.Apis.ChromeManagement.v1.Data.GoogleLongrunningCancelOperationRequest Body { get; set; }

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
                    Pattern = @"^operations/.*$",
                });
            }
        }

        /// <summary>
        /// Deletes a long-running operation. This method indicates that the client is no longer interested in the
        /// operation result. It does not cancel the operation. If the server doesn't support this method, it returns
        /// `google.rpc.Code.UNIMPLEMENTED`.
        /// </summary>
        /// <param name="name">The name of the operation resource to be deleted.</param>
        public virtual DeleteRequest Delete(string name)
        {
            return new DeleteRequest(this.service, name);
        }

        /// <summary>
        /// Deletes a long-running operation. This method indicates that the client is no longer interested in the
        /// operation result. It does not cancel the operation. If the server doesn't support this method, it returns
        /// `google.rpc.Code.UNIMPLEMENTED`.
        /// </summary>
        public class DeleteRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleProtobufEmpty>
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
                    Pattern = @"^operations/.*$",
                });
            }
        }

        /// <summary>
        /// Lists operations that match the specified filter in the request. If the server doesn't support this method,
        /// it returns `UNIMPLEMENTED`.
        /// </summary>
        /// <param name="name">The name of the operation's parent resource.</param>
        public virtual ListRequest List(string name)
        {
            return new ListRequest(this.service, name);
        }

        /// <summary>
        /// Lists operations that match the specified filter in the request. If the server doesn't support this method,
        /// it returns `UNIMPLEMENTED`.
        /// </summary>
        public class ListRequest : ChromeManagementBaseServiceRequest<Google.Apis.ChromeManagement.v1.Data.GoogleLongrunningListOperationsResponse>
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
            /// When set to `true`, operations that are reachable are returned as normal, and those that are unreachable
            /// are returned in the ListOperationsResponse.unreachable field. This can only be `true` when reading
            /// across collections. For example, when `parent` is set to `"projects/example/locations/-"`. This field is
            /// not supported by default and will result in an `UNIMPLEMENTED` error if set unless explicitly documented
            /// otherwise in service or product specific documentation.
            /// </summary>
            [Google.Apis.Util.RequestParameterAttribute("returnPartialSuccess", Google.Apis.Util.RequestParameterType.Query)]
            public virtual System.Nullable<bool> ReturnPartialSuccess { get; set; }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "list";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "v1/{+name}";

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
                    Pattern = @"^operations$",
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
namespace Google.Apis.ChromeManagement.v1.Data
{
    /// <summary>Android app information.</summary>
    public class GoogleChromeManagementV1AndroidAppInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Permissions requested by an Android app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("permissions")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1AndroidAppPermission> Permissions { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Permission requested by an Android app.</summary>
    public class GoogleChromeManagementV1AndroidAppPermission : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The type of the permission.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Resource representing app details.</summary>
    public class GoogleChromeManagementV1AppDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Android app information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("androidAppInfo")]
        public virtual GoogleChromeManagementV1AndroidAppInfo AndroidAppInfo { get; set; }

        /// <summary>
        /// Output only. Unique store identifier for the item. Examples: "gmbmikajjgmnabiglmofipeabaddhgne" for the Save
        /// to Google Drive Chrome extension, "com.google.android.apps.docs" for the Google Drive Android app.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>
        /// Output only. The category IDs of the app, which are the same as stored in the Web Store item. It's expected
        /// that there is only one category ID.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("categoryIds")]
        public virtual System.Collections.Generic.IList<string> CategoryIds { get; set; }

        /// <summary>Output only. Chrome Web Store app information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeAppInfo")]
        public virtual GoogleChromeManagementV1ChromeAppInfo ChromeAppInfo { get; set; }

        /// <summary>Output only. App's description.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Output only. The uri for the detail page of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detailUri")]
        public virtual string DetailUri { get; set; }

        /// <summary>Output only. App's display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        private string _firstPublishTimeRaw;

        private object _firstPublishTime;

        /// <summary>Output only. First published time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstPublishTime")]
        public virtual string FirstPublishTimeRaw
        {
            get => _firstPublishTimeRaw;
            set
            {
                _firstPublishTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _firstPublishTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FirstPublishTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FirstPublishTimeDateTimeOffset instead.")]
        public virtual object FirstPublishTime
        {
            get => _firstPublishTime;
            set
            {
                _firstPublishTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _firstPublishTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="FirstPublishTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FirstPublishTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FirstPublishTimeRaw);
            set => FirstPublishTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Home page or Website uri.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("homepageUri")]
        public virtual string HomepageUri { get; set; }

        /// <summary>
        /// Output only. A link to an image that can be used as an icon for the product. For Chrome Web Store items, the
        /// link is temporary and may stop working after some time. Don't store it; get the app details again for a
        /// current link.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iconUri")]
        public virtual string IconUri { get; set; }

        /// <summary>Output only. Indicates if the app has to be paid for OR has paid content.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isPaidApp")]
        public virtual System.Nullable<bool> IsPaidApp { get; set; }

        private string _latestPublishTimeRaw;

        private object _latestPublishTime;

        /// <summary>Output only. Latest published time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("latestPublishTime")]
        public virtual string LatestPublishTimeRaw
        {
            get => _latestPublishTimeRaw;
            set
            {
                _latestPublishTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _latestPublishTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LatestPublishTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LatestPublishTimeDateTimeOffset instead.")]
        public virtual object LatestPublishTime
        {
            get => _latestPublishTime;
            set
            {
                _latestPublishTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _latestPublishTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LatestPublishTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LatestPublishTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LatestPublishTimeRaw);
            set => LatestPublishTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. Format: name=customers/{customer_id}/apps/{chrome|android|web}/{app_id}@{version}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. The URI pointing to the privacy policy of the app, if it was provided by the developer.
        /// Version-specific field that will only be set when the requested app version is found.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("privacyPolicyUri")]
        public virtual string PrivacyPolicyUri { get; set; }

        /// <summary>Output only. The publisher of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publisher")]
        public virtual string Publisher { get; set; }

        /// <summary>
        /// Output only. Number of reviews received. Chrome Web Store review information will always be for the latest
        /// version of an app.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reviewNumber")]
        public virtual System.Nullable<long> ReviewNumber { get; set; }

        /// <summary>
        /// Output only. The rating of the app (on 5 stars). Chrome Web Store review information will always be for the
        /// latest version of an app.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reviewRating")]
        public virtual System.Nullable<float> ReviewRating { get; set; }

        /// <summary>
        /// Output only. App version. A new revision is committed whenever a new version of the app is published.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("revisionId")]
        public virtual string RevisionId { get; set; }

        /// <summary>Output only. Information about a partial service error if applicable.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceError")]
        public virtual GoogleRpcStatus ServiceError { get; set; }

        /// <summary>Output only. App type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>App report.</summary>
    public class GoogleChromeManagementV1AppReport : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Timestamp when the report was collected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>App usage data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("usageData")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1AppUsageData> UsageData { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>App usage data.</summary>
    public class GoogleChromeManagementV1AppUsageData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>App id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>Application instance id. This will be unique per window/instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstanceId")]
        public virtual string AppInstanceId { get; set; }

        /// <summary>Type of app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appType")]
        public virtual string AppType { get; set; }

        /// <summary>App foreground running time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("runningDuration")]
        public virtual object RunningDuration { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Status data for storage. * This field is telemetry information and this will change over time as the device is
    /// utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceAudioStatus](https://chromeenterprise.google/policies/#ReportDeviceAudioStatus) * Data Collection
    /// Frequency: 10 minutes * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online: No
    /// * Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_AUDIO_REPORT
    /// </summary>
    public class GoogleChromeManagementV1AudioStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Active input device's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("inputDevice")]
        public virtual string InputDevice { get; set; }

        /// <summary>Output only. Active input device's gain in [0, 100].</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("inputGain")]
        public virtual System.Nullable<int> InputGain { get; set; }

        /// <summary>Output only. Is active input device mute or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("inputMute")]
        public virtual System.Nullable<bool> InputMute { get; set; }

        /// <summary>Output only. Active output device's name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("outputDevice")]
        public virtual string OutputDevice { get; set; }

        /// <summary>Output only. Is active output device mute or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("outputMute")]
        public virtual System.Nullable<bool> OutputMute { get; set; }

        /// <summary>Output only. Active output device's volume in [0, 100].</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("outputVolume")]
        public virtual System.Nullable<int> OutputVolume { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the sample was collected on device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information about the battery. * This field provides device information, which is static and will not change
    /// over time. * Data for this field is controlled via policy:
    /// [ReportDevicePowerStatus](https://chromeenterprise.google/policies/#ReportDevicePowerStatus) * Data Collection
    /// Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online: No
    /// * Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_BATTERY_INFO
    /// </summary>
    public class GoogleChromeManagementV1BatteryInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Design capacity (mAmpere-hours).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("designCapacity")]
        public virtual System.Nullable<long> DesignCapacity { get; set; }

        /// <summary>Output only. Designed minimum output voltage (mV)</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("designMinVoltage")]
        public virtual System.Nullable<int> DesignMinVoltage { get; set; }

        /// <summary>Output only. The date the battery was manufactured.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manufactureDate")]
        public virtual GoogleTypeDate ManufactureDate { get; set; }

        /// <summary>Output only. Battery manufacturer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manufacturer")]
        public virtual string Manufacturer { get; set; }

        /// <summary>Output only. Battery serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual string SerialNumber { get; set; }

        /// <summary>Output only. Technology of the battery. Example: Li-ion</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("technology")]
        public virtual string Technology { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Sampling data for battery. * This field is telemetry information and this will change over time as the device is
    /// utilized. * Data for this field is controlled via policy:
    /// [ReportDevicePowerStatus](https://chromeenterprise.google/policies/#ReportDevicePowerStatus) * Data Collection
    /// Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online: No
    /// * Reported for affiliated users only: N/A
    /// </summary>
    public class GoogleChromeManagementV1BatterySampleReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Battery charge percentage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chargeRate")]
        public virtual System.Nullable<int> ChargeRate { get; set; }

        /// <summary>Output only. Battery current (mA).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("current")]
        public virtual System.Nullable<long> Current { get; set; }

        /// <summary>
        /// Output only. The battery discharge rate measured in mW. Positive if the battery is being discharged,
        /// negative if it's being charged.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dischargeRate")]
        public virtual System.Nullable<int> DischargeRate { get; set; }

        /// <summary>Output only. Battery remaining capacity (mAmpere-hours).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("remainingCapacity")]
        public virtual System.Nullable<long> RemainingCapacity { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the sample was collected on device</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Battery status read from sysfs. Example: Discharging</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual string Status { get; set; }

        /// <summary>Output only. Temperature in Celsius degrees.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("temperature")]
        public virtual System.Nullable<int> Temperature { get; set; }

        /// <summary>Output only. Battery voltage (millivolt).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("voltage")]
        public virtual System.Nullable<long> Voltage { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Status data for battery. * This field is telemetry information and this will change over time as the device is
    /// utilized. * Data for this field is controlled via policy:
    /// [ReportDevicePowerStatus](https://chromeenterprise.google/policies/#ReportDevicePowerStatus) * Data Collection
    /// Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online: No
    /// * Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_BATTERY_REPORT
    /// </summary>
    public class GoogleChromeManagementV1BatteryStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Battery health.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("batteryHealth")]
        public virtual string BatteryHealth { get; set; }

        /// <summary>Output only. Cycle count.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cycleCount")]
        public virtual System.Nullable<int> CycleCount { get; set; }

        /// <summary>Output only. Full charge capacity (mAmpere-hours).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullChargeCapacity")]
        public virtual System.Nullable<long> FullChargeCapacity { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the sample was collected on device</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Sampling data for the battery sorted in a decreasing order of report_time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sample")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1BatterySampleReport> Sample { get; set; }

        /// <summary>Output only. Battery serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual string SerialNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Boot performance report of a device. * This field is telemetry information and this will change over time as the
    /// device is utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceBootMode](https://chromeenterprise.google/policies/#ReportDeviceBootMode) * Data Collection
    /// Frequency: On every boot up event * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache:
    /// If the device is offline, the collected data is stored locally, and will be reported when the device is next
    /// online: Yes * Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_OS_REPORT
    /// </summary>
    public class GoogleChromeManagementV1BootPerformanceReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Total time to boot up.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootUpDuration")]
        public virtual object BootUpDuration { get; set; }

        private string _bootUpTimeRaw;

        private object _bootUpTime;

        /// <summary>The timestamp when power came on.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootUpTime")]
        public virtual string BootUpTimeRaw
        {
            get => _bootUpTimeRaw;
            set
            {
                _bootUpTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _bootUpTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="BootUpTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use BootUpTimeDateTimeOffset instead.")]
        public virtual object BootUpTime
        {
            get => _bootUpTime;
            set
            {
                _bootUpTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _bootUpTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="BootUpTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? BootUpTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(BootUpTimeRaw);
            set => BootUpTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Timestamp when the report was collected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Total time since shutdown start to power off.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shutdownDuration")]
        public virtual object ShutdownDuration { get; set; }

        /// <summary>The shutdown reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shutdownReason")]
        public virtual string ShutdownReason { get; set; }

        private string _shutdownTimeRaw;

        private object _shutdownTime;

        /// <summary>The timestamp when shutdown.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shutdownTime")]
        public virtual string ShutdownTimeRaw
        {
            get => _shutdownTimeRaw;
            set
            {
                _shutdownTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _shutdownTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ShutdownTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ShutdownTimeDateTimeOffset instead.")]
        public virtual object ShutdownTime
        {
            get => _shutdownTime;
            set
            {
                _shutdownTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _shutdownTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ShutdownTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ShutdownTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ShutdownTimeRaw);
            set => ShutdownTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a browser version and its install count.</summary>
    public class GoogleChromeManagementV1BrowserVersion : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The release channel of the installed browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channel")]
        public virtual string Channel { get; set; }

        /// <summary>Output only. Count grouped by device_system and major version</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<long> Count { get; set; }

        /// <summary>Output only. Version of the system-specified operating system.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceOsVersion")]
        public virtual string DeviceOsVersion { get; set; }

        /// <summary>Output only. The device operating system.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("system")]
        public virtual string System { get; set; }

        /// <summary>Output only. The full version of the installed browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Chrome Web Store app information.</summary>
    public class GoogleChromeManagementV1ChromeAppInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Whether the app or extension is built and maintained by Google. Version-specific field that
        /// will only be set when the requested app version is found.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleOwned")]
        public virtual System.Nullable<bool> GoogleOwned { get; set; }

        /// <summary>
        /// Output only. Whether the app or extension is in a published state in the Chrome Web Store.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isCwsHosted")]
        public virtual System.Nullable<bool> IsCwsHosted { get; set; }

        /// <summary>Output only. Whether an app supports policy for extensions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isExtensionPolicySupported")]
        public virtual System.Nullable<bool> IsExtensionPolicySupported { get; set; }

        /// <summary>Output only. Whether the app is only for Kiosk mode on ChromeOS devices</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isKioskOnly")]
        public virtual System.Nullable<bool> IsKioskOnly { get; set; }

        /// <summary>Output only. Whether the app or extension is a theme.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isTheme")]
        public virtual System.Nullable<bool> IsTheme { get; set; }

        /// <summary>Output only. Whether this app is enabled for Kiosk mode on ChromeOS devices</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kioskEnabled")]
        public virtual System.Nullable<bool> KioskEnabled { get; set; }

        /// <summary>Output only. The version of this extension's manifest.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manifestVersion")]
        public virtual System.Nullable<long> ManifestVersion { get; set; }

        /// <summary>Output only. The minimum number of users using this app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minUserCount")]
        public virtual System.Nullable<int> MinUserCount { get; set; }

        /// <summary>
        /// Output only. Every custom permission requested by the app. Version-specific field that will only be set when
        /// the requested app version is found.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("permissions")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1ChromeAppPermission> Permissions { get; set; }

        /// <summary>Output only. Contains risk assessment data for the Chrome extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("riskAssessment")]
        public virtual GoogleChromeManagementV1RiskAssessmentData RiskAssessment { get; set; }

        /// <summary>
        /// Output only. Every permission giving access to domains or broad host patterns. ( e.g. www.google.com). This
        /// includes the matches from content scripts as well as hosts in the permissions node of the manifest.
        /// Version-specific field that will only be set when the requested app version is found.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("siteAccess")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1ChromeAppSiteAccess> SiteAccess { get; set; }

        /// <summary>
        /// Output only. The app developer has enabled support for their app. Version-specific field that will only be
        /// set when the requested app version is found.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("supportEnabled")]
        public virtual System.Nullable<bool> SupportEnabled { get; set; }

        /// <summary>Output only. Types of an item in the Chrome Web Store</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Permission requested by a Chrome app or extension.</summary>
    public class GoogleChromeManagementV1ChromeAppPermission : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. If available, whether this permissions grants the app/extension access to user data.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("accessUserData")]
        public virtual System.Nullable<bool> AccessUserData { get; set; }

        /// <summary>
        /// Output only. If available, a URI to a page that has documentation for the current permission.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentationUri")]
        public virtual string DocumentationUri { get; set; }

        /// <summary>Output only. The type of the permission.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details of an app installation request.</summary>
    public class GoogleChromeManagementV1ChromeAppRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Format: app_details=customers/{customer_id}/apps/chrome/{app_id}</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appDetails")]
        public virtual string AppDetails { get; set; }

        /// <summary>
        /// Output only. Unique store identifier for the app. Example: "gmbmikajjgmnabiglmofipeabaddhgne" for the Save
        /// to Google Drive Chrome extension.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>Output only. The uri for the detail page of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detailUri")]
        public virtual string DetailUri { get; set; }

        /// <summary>Output only. App's display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. A link to an image that can be used as an icon for the product. The link is temporary and may
        /// stop working after some time. Don't store it; request the data again for a current link.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iconUri")]
        public virtual string IconUri { get; set; }

        private string _latestRequestTimeRaw;

        private object _latestRequestTime;

        /// <summary>Output only. The timestamp of the most recently made request for this app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("latestRequestTime")]
        public virtual string LatestRequestTimeRaw
        {
            get => _latestRequestTimeRaw;
            set
            {
                _latestRequestTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _latestRequestTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LatestRequestTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LatestRequestTimeDateTimeOffset instead.")]
        public virtual object LatestRequestTime
        {
            get => _latestRequestTime;
            set
            {
                _latestRequestTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _latestRequestTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LatestRequestTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LatestRequestTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LatestRequestTimeRaw);
            set => LatestRequestTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Total count of requests for this app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestCount")]
        public virtual System.Nullable<long> RequestCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represent one host permission.</summary>
    public class GoogleChromeManagementV1ChromeAppSiteAccess : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. This can contain very specific hosts, or patterns like "*.com" for instance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostMatch")]
        public virtual string HostMatch { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing the number of active devices.</summary>
    public class GoogleChromeManagementV1CountActiveDevicesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of active devices in the 7 days leading up to the date specified in the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sevenDaysCount")]
        public virtual System.Nullable<long> SevenDaysCount { get; set; }

        /// <summary>Number of active devices in the 30 days leading up to the date specified in the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thirtyDaysCount")]
        public virtual System.Nullable<long> ThirtyDaysCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing summary of requested app installations.</summary>
    public class GoogleChromeManagementV1CountChromeAppRequestsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Token to specify the next page in the list.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Count of requested apps matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("requestedApps")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1ChromeAppRequest> RequestedApps { get; set; }

        /// <summary>Total number of matching app requests.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing counts for browsers that need attention.</summary>
    public class GoogleChromeManagementV1CountChromeBrowsersNeedingAttentionResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of browsers that haven’t had any recent activity</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("noRecentActivityCount")]
        public virtual System.Nullable<long> NoRecentActivityCount { get; set; }

        /// <summary>Number of browsers that are pending an OS update</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pendingBrowserUpdateCount")]
        public virtual System.Nullable<long> PendingBrowserUpdateCount { get; set; }

        /// <summary>Number of browsers that have been recently enrolled</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("recentlyEnrolledCount")]
        public virtual System.Nullable<long> RecentlyEnrolledCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Response contains a list of CrashEventCountByVersionPerDay which count the chrome crash at the certain date.
    /// </summary>
    public class GoogleChromeManagementV1CountChromeCrashEventsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Crash event counts grouped by date and browser version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crashEventCounts")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1CountChromeCrashEventsResponseCrashEventCount> CrashEventCounts { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The `count` of the Chrome crash events at the `date`.</summary>
    public class GoogleChromeManagementV1CountChromeCrashEventsResponseCrashEventCount : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Browser version this is counting.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserVersion")]
        public virtual string BrowserVersion { get; set; }

        /// <summary>Total count of crash events.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<long> Count { get; set; }

        /// <summary>Date of the crash event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("date")]
        public virtual GoogleTypeDate Date { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Response containing a list of devices expiring in each month of a selected time frame. Counts are grouped by
    /// model and Auto Update Expiration date.
    /// </summary>
    public class GoogleChromeManagementV1CountChromeDevicesReachingAutoExpirationDateResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of reports sorted by auto update expiration date in ascending order.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceAueCountReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DeviceAueCountReport> DeviceAueCountReports { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing counts for devices that need attention.</summary>
    public class GoogleChromeManagementV1CountChromeDevicesThatNeedAttentionResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of ChromeOS devices have not synced policies in the past 28 days.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("noRecentPolicySyncCount")]
        public virtual System.Nullable<long> NoRecentPolicySyncCount { get; set; }

        /// <summary>Number of ChromeOS devices that have not seen any user activity in the past 28 days.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("noRecentUserActivityCount")]
        public virtual System.Nullable<long> NoRecentUserActivityCount { get; set; }

        /// <summary>Number of devices whose OS version is not compliant.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osVersionNotCompliantCount")]
        public virtual System.Nullable<long> OsVersionNotCompliantCount { get; set; }

        /// <summary>Number of devices that are pending an OS update.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pendingUpdate")]
        public virtual System.Nullable<long> PendingUpdate { get; set; }

        /// <summary>Number of devices that are unable to apply a policy due to an OS version mismatch.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unsupportedPolicyCount")]
        public virtual System.Nullable<long> UnsupportedPolicyCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Response containing a list of devices with a specific type of hardware specification from the requested hardware
    /// type.
    /// </summary>
    public class GoogleChromeManagementV1CountChromeHardwareFleetDevicesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The DeviceHardwareCountReport for device cpu type (for example Intel(R) Core(TM) i7-10610U CPU @ 1.80GHz).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DeviceHardwareCountReport> CpuReports { get; set; }

        /// <summary>The DeviceHardwareCountReport for device memory amount in gigabytes (for example 16).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DeviceHardwareCountReport> MemoryReports { get; set; }

        /// <summary>The DeviceHardwareCountReport for device model type (for example Acer C7 Chromebook).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("modelReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DeviceHardwareCountReport> ModelReports { get; set; }

        /// <summary>The DeviceHardwareCountReport for device storage amount in gigabytes (for example 128).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DeviceHardwareCountReport> StorageReports { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing requested managed profile versions details and counts.</summary>
    public class GoogleChromeManagementV1CountChromeProfileVersionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Token to specify the next page of the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of all browser versions reported for profiles and their install counts.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileBrowserVersions")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1BrowserVersion> ProfileBrowserVersions { get; set; }

        /// <summary>Total number browser versions matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing requested browser versions details and counts.</summary>
    public class GoogleChromeManagementV1CountChromeVersionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of all browser versions and their install counts.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserVersions")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1BrowserVersion> BrowserVersions { get; set; }

        /// <summary>Token to specify the next page of the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Total number browser versions matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing the number of devices with the given boot type.</summary>
    public class GoogleChromeManagementV1CountDevicesPerBootTypeResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of devices with dev boot type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("devBootTypeCount")]
        public virtual System.Nullable<long> DevBootTypeCount { get; set; }

        /// <summary>Number of devices with unreported boot type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreportedBootTypeCount")]
        public virtual System.Nullable<long> UnreportedBootTypeCount { get; set; }

        /// <summary>Number of devices with verified boot type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("verifiedBootTypeCount")]
        public virtual System.Nullable<long> VerifiedBootTypeCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing the number of devices with the given channel.</summary>
    public class GoogleChromeManagementV1CountDevicesPerReleaseChannelResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of devices with beta release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("betaChannelCount")]
        public virtual System.Nullable<long> BetaChannelCount { get; set; }

        /// <summary>Number of devices with canary release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("canaryChannelCount")]
        public virtual System.Nullable<long> CanaryChannelCount { get; set; }

        /// <summary>Number of devices with dev release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("devChannelCount")]
        public virtual System.Nullable<long> DevChannelCount { get; set; }

        /// <summary>Number of devices with ltc release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ltcChannelCount")]
        public virtual System.Nullable<long> LtcChannelCount { get; set; }

        /// <summary>Number of devices with lts release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ltsChannelCount")]
        public virtual System.Nullable<long> LtsChannelCount { get; set; }

        /// <summary>Number of devices with stable release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stableChannelCount")]
        public virtual System.Nullable<long> StableChannelCount { get; set; }

        /// <summary>Number of devices with an unreported release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unreportedChannelCount")]
        public virtual System.Nullable<long> UnreportedChannelCount { get; set; }

        /// <summary>Number of devices with unsupported release channel.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unsupportedChannelCount")]
        public virtual System.Nullable<long> UnsupportedChannelCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing details of queried installed apps.</summary>
    public class GoogleChromeManagementV1CountInstalledAppsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of installed apps matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installedApps")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1InstalledApp> InstalledApps { get; set; }

        /// <summary>Token to specify the next page of the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Total number of installed apps matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Response containing a summary printing report for each printer from the specified organizational unit for the
    /// requested time interval.
    /// </summary>
    public class GoogleChromeManagementV1CountPrintJobsByPrinterResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Pagination token for requesting the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of PrinterReports matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printerReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1PrinterReport> PrinterReports { get; set; }

        /// <summary>Total number of printers matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Response containing a summary printing report for each user that has initiated a print job with a printer from
    /// the specified organizational unit during the requested time interval.
    /// </summary>
    public class GoogleChromeManagementV1CountPrintJobsByUserResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Pagination token for requesting the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Total number of users matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>List of UserPrintReports matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userPrintReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1UserPrintReport> UserPrintReports { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// CPU specifications for the device * This field provides device information, which is static and will not change
    /// over time. * Data for this field is controlled via policy:
    /// [ReportDeviceCpuInfo](https://chromeenterprise.google/policies/#ReportDeviceCpuInfo) * Data Collection
    /// Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online: No
    /// * Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_CPU_INFO
    /// </summary>
    public class GoogleChromeManagementV1CpuInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Architecture type for the CPU. * This field provides device information, which is static and
        /// will not change over time. * Data for this field is controlled via policy:
        /// [ReportDeviceCpuInfo](https://chromeenterprise.google/policies/#ReportDeviceCpuInfo) * Data Collection
        /// Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If
        /// the device is offline, the collected data is stored locally, and will be reported when the device is next
        /// online: No * Reported for affiliated users only: N/A
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("architecture")]
        public virtual string Architecture { get; set; }

        /// <summary>
        /// Output only. Whether keylocker is configured.`TRUE` = Enabled; `FALSE` = disabled. Only reported if
        /// keylockerSupported = `TRUE`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keylockerConfigured")]
        public virtual System.Nullable<bool> KeylockerConfigured { get; set; }

        /// <summary>Output only. Whether keylocker is supported.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keylockerSupported")]
        public virtual System.Nullable<bool> KeylockerSupported { get; set; }

        /// <summary>Output only. The max CPU clock speed in kHz.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxClockSpeed")]
        public virtual System.Nullable<int> MaxClockSpeed { get; set; }

        /// <summary>Output only. The CPU model name. Example: Intel(R) Core(TM) i5-8250U CPU @ 1.60GHz</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("model")]
        public virtual string Model { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Provides information about the status of the CPU. * This field is telemetry information and this will change
    /// over time as the device is utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceCpuInfo](https://chromeenterprise.google/policies/#ReportDeviceCpuInfo) * Data Collection
    /// Frequency: Every 10 minutes * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online: No
    /// * Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_CPU_REPORT
    /// </summary>
    public class GoogleChromeManagementV1CpuStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. CPU temperature sample info per CPU core in Celsius</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuTemperatureInfo")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1CpuTemperatureInfo> CpuTemperatureInfo { get; set; }

        /// <summary>Output only. Sample of CPU utilization (0-100 percent).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuUtilizationPct")]
        public virtual System.Nullable<int> CpuUtilizationPct { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>
        /// Output only. The timestamp in milliseconds representing time at which this report was sampled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Frequency the report is sampled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sampleFrequency")]
        public virtual object SampleFrequency { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// CPU temperature of a device. Sampled per CPU core in Celsius. * This field is telemetry information and this
    /// will change over time as the device is utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceCpuInfo](https://chromeenterprise.google/policies/#ReportDeviceCpuInfo) * Data Collection
    /// Frequency: Every 10 minutes * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online: No
    /// * Reported for affiliated users only: N/A
    /// </summary>
    public class GoogleChromeManagementV1CpuTemperatureInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. CPU label. Example: Core 0</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("label")]
        public virtual string Label { get; set; }

        /// <summary>Output only. CPU temperature in Celsius.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("temperatureCelsius")]
        public virtual System.Nullable<int> TemperatureCelsius { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a device reporting Chrome browser information.</summary>
    public class GoogleChromeManagementV1Device : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The ID of the device that reported this Chrome browser information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceId")]
        public virtual string DeviceId { get; set; }

        /// <summary>Output only. The name of the machine within its local network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machine")]
        public virtual string Machine { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Device activity report. * Granular permission needed: TELEMETRY_API_DEVICE_ACTIVITY_REPORT</summary>
    public class GoogleChromeManagementV1DeviceActivityReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Device activity state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceActivityState")]
        public virtual string DeviceActivityState { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the report was collected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Report for CountChromeDevicesPerAueDateResponse, contains the count of devices of a specific model and auto
    /// update expiration range.
    /// </summary>
    public class GoogleChromeManagementV1DeviceAueCountReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Enum value of month corresponding to the auto update expiration date in UTC time zone. If the device is
        /// already expired, this field is empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aueMonth")]
        public virtual string AueMonth { get; set; }

        /// <summary>
        /// Int value of year corresponding to the Auto Update Expiration date in UTC time zone. If the device is
        /// already expired, this field is empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("aueYear")]
        public virtual System.Nullable<long> AueYear { get; set; }

        /// <summary>Count of devices of this model.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<long> Count { get; set; }

        /// <summary>Boolean value for whether or not the device has already expired.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expired")]
        public virtual System.Nullable<bool> Expired { get; set; }

        /// <summary>Public model name of the devices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("model")]
        public virtual string Model { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Report for CountChromeDevicesPerHardwareSpecResponse, contains the count of devices with a unique hardware
    /// specification.
    /// </summary>
    public class GoogleChromeManagementV1DeviceHardwareCountReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Public name of the hardware specification.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bucket")]
        public virtual string Bucket { get; set; }

        /// <summary>Count of devices with a unique hardware specification.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<long> Count { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Details of a device requesting an extension, including the name of the device and the justification of the
    /// request.
    /// </summary>
    public class GoogleChromeManagementV1DeviceRequestingExtensionDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The name of a device that has requested the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceName")]
        public virtual string DeviceName { get; set; }

        /// <summary>Request justification as entered by the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("justification")]
        public virtual string Justification { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Status of the single storage device.</summary>
    public class GoogleChromeManagementV1DiskInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Number of bytes read since last boot.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bytesReadThisSession")]
        public virtual System.Nullable<long> BytesReadThisSession { get; set; }

        /// <summary>Output only. Number of bytes written since last boot.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bytesWrittenThisSession")]
        public virtual System.Nullable<long> BytesWrittenThisSession { get; set; }

        /// <summary>
        /// Output only. Time spent discarding since last boot. Discarding is writing to clear blocks which are no
        /// longer in use. Supported on kernels 4.18+.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("discardTimeThisSession")]
        public virtual object DiscardTimeThisSession { get; set; }

        /// <summary>Output only. Disk health.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("health")]
        public virtual string Health { get; set; }

        /// <summary>
        /// Output only. Counts the time the disk and queue were busy, so unlike the fields above, parallel requests are
        /// not counted multiple times.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ioTimeThisSession")]
        public virtual object IoTimeThisSession { get; set; }

        /// <summary>Output only. Disk manufacturer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manufacturer")]
        public virtual string Manufacturer { get; set; }

        /// <summary>Output only. Disk model.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("model")]
        public virtual string Model { get; set; }

        /// <summary>Output only. Time spent reading from disk since last boot.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("readTimeThisSession")]
        public virtual object ReadTimeThisSession { get; set; }

        /// <summary>Output only. Disk serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual string SerialNumber { get; set; }

        /// <summary>Output only. Disk size.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sizeBytes")]
        public virtual System.Nullable<long> SizeBytes { get; set; }

        /// <summary>Output only. Disk type: eMMC / NVMe / ATA / SCSI.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>Output only. Disk volumes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("volumeIds")]
        public virtual System.Collections.Generic.IList<string> VolumeIds { get; set; }

        /// <summary>Output only. Time spent writing to disk since last boot.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("writeTimeThisSession")]
        public virtual object WriteTimeThisSession { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of a display device.</summary>
    public class GoogleChromeManagementV1DisplayDevice : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Display height in millimeters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayHeightMm")]
        public virtual System.Nullable<int> DisplayHeightMm { get; set; }

        /// <summary>Output only. Display device name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. Display width in millimeters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayWidthMm")]
        public virtual System.Nullable<int> DisplayWidthMm { get; set; }

        /// <summary>Output only. EDID version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edidVersion")]
        public virtual string EdidVersion { get; set; }

        /// <summary>Output only. Is display internal or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("internal")]
        public virtual System.Nullable<bool> Internal__ { get; set; }

        /// <summary>Output only. Year of manufacture.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manufactureYear")]
        public virtual System.Nullable<int> ManufactureYear { get; set; }

        /// <summary>Output only. Three letter manufacturer ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manufacturerId")]
        public virtual string ManufacturerId { get; set; }

        /// <summary>Output only. Manufacturer product code.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("modelId")]
        public virtual System.Nullable<int> ModelId { get; set; }

        /// <summary>Output only. Serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual System.Nullable<int> SerialNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information for a display.</summary>
    public class GoogleChromeManagementV1DisplayInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Represents the graphics card device id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceId")]
        public virtual System.Nullable<long> DeviceId { get; set; }

        /// <summary>Output only. Display device name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. EDID version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edidVersion")]
        public virtual string EdidVersion { get; set; }

        /// <summary>Output only. Indicates if display is internal or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isInternal")]
        public virtual System.Nullable<bool> IsInternal { get; set; }

        /// <summary>Output only. Refresh rate in Hz.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("refreshRate")]
        public virtual System.Nullable<int> RefreshRate { get; set; }

        /// <summary>Output only. Resolution height in pixels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolutionHeight")]
        public virtual System.Nullable<int> ResolutionHeight { get; set; }

        /// <summary>Output only. Resolution width in pixels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolutionWidth")]
        public virtual System.Nullable<int> ResolutionWidth { get; set; }

        /// <summary>Output only. Serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual System.Nullable<int> SerialNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing a list of print jobs.</summary>
    public class GoogleChromeManagementV1EnumeratePrintJobsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be used in a subsequent request to retrieve the next page. If this field is omitted,
        /// there are no subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>List of requested print jobs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printJobs")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1PrintJob> PrintJobs { get; set; }

        /// <summary>Total number of print jobs matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing a list of devices that have requested the queried extension.</summary>
    public class GoogleChromeManagementV1FetchDevicesRequestingExtensionResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Details of devices that have requested the queried extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceDetails")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DeviceRequestingExtensionDetails> DeviceDetails { get; set; }

        /// <summary>Optional. Token to specify the next page in the list. Token expires after 1 day.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Optional. Total number of devices in response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing a list of users that have requested the queried extension.</summary>
    public class GoogleChromeManagementV1FetchUsersRequestingExtensionResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Token to specify the next page in the list.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Total number of users in response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>Details of users that have requested the queried extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userDetails")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1UserRequestingExtensionDetails> UserDetails { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing a list of devices with queried app installed.</summary>
    public class GoogleChromeManagementV1FindInstalledAppDevicesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A list of devices which have the app installed. Sorted in ascending alphabetical order on the Device.machine
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("devices")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1Device> Devices { get; set; }

        /// <summary>Token to specify the next page of the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Total number of devices matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response containing a list of profiles with queried app installed.</summary>
    public class GoogleChromeManagementV1FindInstalledAppProfilesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Token to specify the next page of the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>
        /// A list of profiles which have the app installed. Sorted in ascending alphabetical order on the profile.Email
        /// field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profiles")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1ProfileAppInstallInstance> Profiles { get; set; }

        /// <summary>Total number of profiles matching request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<int> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to `FindSaasUsageBrowsers` method.</summary>
    public class GoogleChromeManagementV1FindSaasUsageBrowsersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A token, which can be sent as `page_token` to retrieve the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of SaaS usage browser reports.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("saasUsageBrowsers")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1SaasUsageBrowser> SaasUsageBrowsers { get; set; }

        /// <summary>Total number of SaaS usage browser reports that match the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to `FindSaasUsageProfiles` method.</summary>
    public class GoogleChromeManagementV1FindSaasUsageProfilesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of SaaS usage profile reports.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1SaasUsageProfileReport> ProfileReports { get; set; }

        /// <summary>Total number of SaaS usage profile reports that match the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to `FindSaasUsage` method.</summary>
    public class GoogleChromeManagementV1FindSaasUsageReportsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The list of SaaS usage reports.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("saasReports")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1SaasUsageReport> SaasReports { get; set; }

        /// <summary>Total number of SaaS usage reports that match the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of a graphics adapter (GPU).</summary>
    public class GoogleChromeManagementV1GraphicsAdapterInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Adapter name. Example: Mesa DRI Intel(R) UHD Graphics 620 (Kabylake GT2).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("adapter")]
        public virtual string Adapter { get; set; }

        /// <summary>Output only. Represents the graphics card device id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceId")]
        public virtual System.Nullable<long> DeviceId { get; set; }

        /// <summary>Output only. Version of the GPU driver.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("driverVersion")]
        public virtual string DriverVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information of the graphics subsystem. * This field provides device information, which is static and will not
    /// change over time. * Data for this field is controlled via policy:
    /// [ReportDeviceGraphicsStatus](https://chromeenterprise.google/policies/#ReportDeviceGraphicsStatus) * Data
    /// Collection Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes *
    /// Cache: If the device is offline, the collected data is stored locally, and will be reported when the device is
    /// next online: No * Reported for affiliated users only: N/A * Granular permission needed:
    /// TELEMETRY_API_GRAPHICS_INFO
    /// </summary>
    public class GoogleChromeManagementV1GraphicsInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Information about the graphics adapter (GPU).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("adapterInfo")]
        public virtual GoogleChromeManagementV1GraphicsAdapterInfo AdapterInfo { get; set; }

        /// <summary>Output only. Information about the display(s) of the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayDevices")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DisplayDevice> DisplayDevices { get; set; }

        /// <summary>Output only. Is ePrivacy screen supported or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eprivacySupported")]
        public virtual System.Nullable<bool> EprivacySupported { get; set; }

        /// <summary>Output only. Information about the internal touch screen(s) of the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("touchScreenInfo")]
        public virtual GoogleChromeManagementV1TouchScreenInfo TouchScreenInfo { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information of the graphics subsystem. * This field is telemetry information and this will change over time as
    /// the device is utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceGraphicsInfo](https://chromeenterprise.google/policies/#ReportDeviceGraphicsInfo) * Data Collection
    /// Frequency: 3 hours. * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the device
    /// is offline, the collected data is stored locally, and will be reported when the device is next online: No *
    /// Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_GRAPHICS_REPORT
    /// </summary>
    public class GoogleChromeManagementV1GraphicsStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Information about the displays for the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displays")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DisplayInfo> Displays { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Time at which the graphics data was reported.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Heartbeat status report of a device. * Available for Kiosks * This field provides online/offline/unknown status
    /// of a device and will only be included if the status has changed (e.g. Online -&amp;gt; Offline) * Data for this
    /// field is controlled via policy: [HeartbeatEnabled](https://chromeenterprise.google/policies/#HeartbeatEnabled)
    /// [More
    /// Info](https://support.google.com/chrome/a/answer/6179663#:~:text=On%20the%20Chrome,device%20status%20alerts) *
    /// Heartbeat Frequency: 2 mins * Note: If a device goes offline, it can take up to 12 minutes for the online status
    /// of the device to be updated * Cache: If the device is offline, the collected data is stored locally, and will be
    /// reported when the device is next online: N/A * Reported for affiliated users only: N/A * Granular permission
    /// needed: TELEMETRY_API_DEVICE_ACTIVITY_REPORT
    /// </summary>
    public class GoogleChromeManagementV1HeartbeatStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Timestamp of when status changed was detected</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>State the device changed to</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Data that describes the result of the HTTPS latency diagnostics routine, with the HTTPS requests issued to
    /// Google websites.
    /// </summary>
    public class GoogleChromeManagementV1HttpsLatencyRoutineData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. HTTPS latency if routine succeeded or failed because of HIGH_LATENCY or VERY_HIGH_LATENCY.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("latency")]
        public virtual object Latency { get; set; }

        /// <summary>Output only. HTTPS latency routine problem if a problem occurred.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("problem")]
        public virtual string Problem { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes an installed app.</summary>
    public class GoogleChromeManagementV1InstalledApp : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Unique identifier of the app. For Chrome apps and extensions, the 32-character id (e.g.
        /// ehoadneljpdggcbbknedodolkkjodefl). For Android apps, the package name (e.g. com.evernote).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>Output only. How the app was installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstallType")]
        public virtual string AppInstallType { get; set; }

        /// <summary>Output only. Source of the installed app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appSource")]
        public virtual string AppSource { get; set; }

        /// <summary>Output only. Type of the app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appType")]
        public virtual string AppType { get; set; }

        /// <summary>Output only. Count of browser devices with this app installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserDeviceCount")]
        public virtual System.Nullable<long> BrowserDeviceCount { get; set; }

        /// <summary>Output only. Description of the installed app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Output only. Whether the app is disabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Output only. Name of the installed app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. Homepage uri of the installed app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("homepageUri")]
        public virtual string HomepageUri { get; set; }

        /// <summary>Output only. Count of ChromeOS users with this app installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osUserCount")]
        public virtual System.Nullable<long> OsUserCount { get; set; }

        /// <summary>Output only. Permissions of the installed app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("permissions")]
        public virtual System.Collections.Generic.IList<string> Permissions { get; set; }

        /// <summary>Output only. Count of Chrome Profiles with this app installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileCount")]
        public virtual System.Nullable<long> ProfileCount { get; set; }

        /// <summary>Output only. If available, the risk assessment data about this extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("riskAssessment")]
        public virtual GoogleChromeManagementV1RiskAssessmentData RiskAssessment { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Kiosk app status report of a device. * Available for Kiosks * This field provides the app id and version number
    /// running on a kiosk device and the timestamp of when the report was last updated * Data for this field is
    /// controlled via policy:
    /// [ReportDeviceSessionStatus](https://chromeenterprise.google/policies/#ReportDeviceSessionStatus) * Data
    /// Collection Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes *
    /// Cache: If the device is offline, the collected data is stored locally, and will be reported when the device is
    /// next online: No * Reported for affiliated users only: N/A * Granular permission needed:
    /// TELEMETRY_API_APPS_REPORT
    /// </summary>
    public class GoogleChromeManagementV1KioskAppStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>App id of kiosk app for example "mdmkkicfmmkgmpkmkdikhlbggogpicma"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>App version number of kiosk app for example "1.10.118"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appVersion")]
        public virtual string AppVersion { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Timestamp of when report was collected</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    public class GoogleChromeManagementV1ListTelemetryDevicesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Telemetry devices returned in the response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("devices")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1TelemetryDevice> Devices { get; set; }

        /// <summary>Token to specify next page in the list.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for listing telemetry events for a customer.</summary>
    public class GoogleChromeManagementV1ListTelemetryEventsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Token to specify next page in the list.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Telemetry events returned in the response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("telemetryEvents")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1TelemetryEvent> TelemetryEvents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for listing notification configs for a customer.</summary>
    public class GoogleChromeManagementV1ListTelemetryNotificationConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The telemetry notification configs from the specified customer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("telemetryNotificationConfigs")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1TelemetryNotificationConfig> TelemetryNotificationConfigs { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for listing telemetry users for a customer.</summary>
    public class GoogleChromeManagementV1ListTelemetryUsersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Token to specify next page in the list.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Telemetry users returned in the response.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("telemetryUsers")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1TelemetryUser> TelemetryUsers { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Memory information of a device. * This field has both telemetry and device information: - `totalRamBytes` -
    /// Device information - `availableRamBytes` - Telemetry information - `totalMemoryEncryption` - Device information
    /// * Data for this field is controlled via policy:
    /// [ReportDeviceMemoryInfo](https://chromeenterprise.google/policies/#ReportDeviceMemoryInfo) * Data Collection
    /// Frequency: - `totalRamBytes` - Only at upload - `availableRamBytes` - Every 10 minutes - `totalMemoryEncryption`
    /// - at device startup * Default Data Reporting Frequency: - `totalRamBytes` - 3 hours - `availableRamBytes` - 3
    /// hours - `totalMemoryEncryption` - at device startup - Policy Controlled: Yes * Cache: If the device is offline,
    /// the collected data is stored locally, and will be reported when the device is next online: only for
    /// `totalMemoryEncryption` * Reported for affiliated users only: N/A * Granular permission needed:
    /// TELEMETRY_API_MEMORY_INFO
    /// </summary>
    public class GoogleChromeManagementV1MemoryInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Amount of available RAM in bytes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availableRamBytes")]
        public virtual System.Nullable<long> AvailableRamBytes { get; set; }

        /// <summary>Output only. Total memory encryption info for the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalMemoryEncryption")]
        public virtual GoogleChromeManagementV1TotalMemoryEncryptionInfo TotalMemoryEncryption { get; set; }

        /// <summary>Output only. Total RAM in bytes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalRamBytes")]
        public virtual System.Nullable<long> TotalRamBytes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Contains samples of memory status reports. * This field is telemetry information and this will change over time
    /// as the device is utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceMemoryInfo](https://chromeenterprise.google/policies/#ReportDeviceMemoryInfo) * Data Collection
    /// Frequency: Only at upload, SystemRamFreeByes is collected every 10 minutes * Default Data Reporting Frequency:
    /// Every 3 hours - Policy Controlled: Yes * Cache: If the device is offline, the collected data is stored locally,
    /// and will be reported when the device is next online: No * Reported for affiliated users only: N/A * Granular
    /// permission needed: TELEMETRY_API_MEMORY_REPORT
    /// </summary>
    public class GoogleChromeManagementV1MemoryStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Number of page faults during this collection</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pageFaults")]
        public virtual System.Nullable<int> PageFaults { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>
        /// Output only. The timestamp in milliseconds representing time at which this report was sampled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Frequency the report is sampled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sampleFrequency")]
        public virtual object SampleFrequency { get; set; }

        /// <summary>Output only. Amount of free RAM in bytes (unreliable due to Garbage Collection).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("systemRamFreeBytes")]
        public virtual System.Nullable<long> SystemRamFreeBytes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Network bandwidth report. * Granular permission needed: TELEMETRY_API_NETWORK_REPORT</summary>
    public class GoogleChromeManagementV1NetworkBandwidthReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Download speed in kilobits per second.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("downloadSpeedKbps")]
        public virtual System.Nullable<long> DownloadSpeedKbps { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the report was collected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Details about the network device. * This field provides device information, which is static and will not change
    /// over time. * Data for this field is controlled via policy:
    /// [ReportNetworkDeviceConfiguration](https://chromeenterprise.google/policies/#ReportNetworkDeviceConfiguration) *
    /// Data Collection Frequency: At device startup * Default Data Reporting Frequency: At device startup - Policy
    /// Controlled: Yes * Cache: If the device is offline, the collected data is stored locally, and will be reported
    /// when the device is next online: Yes * Reported for affiliated users only: N/A
    /// </summary>
    public class GoogleChromeManagementV1NetworkDevice : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The integrated circuit card ID associated with the device's sim card.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iccid")]
        public virtual string Iccid { get; set; }

        /// <summary>Output only. IMEI (if applicable) of the corresponding network device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imei")]
        public virtual string Imei { get; set; }

        /// <summary>Output only. MAC address (if applicable) of the corresponding network device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("macAddress")]
        public virtual string MacAddress { get; set; }

        /// <summary>Output only. The mobile directory number associated with the device's sim card.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mdn")]
        public virtual string Mdn { get; set; }

        /// <summary>Output only. MEID (if applicable) of the corresponding network device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("meid")]
        public virtual string Meid { get; set; }

        /// <summary>Output only. Network device type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Network testing results to determine the health of the device's network connection, for example whether the
    /// HTTPS latency is high or normal. * Granular permission needed: TELEMETRY_API_NETWORK_REPORT
    /// </summary>
    public class GoogleChromeManagementV1NetworkDiagnosticsReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. HTTPS latency test data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpsLatencyData")]
        public virtual GoogleChromeManagementV1HttpsLatencyRoutineData HttpsLatencyData { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the diagnostics were collected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Network device information. * This field provides device information, which is static and will not change over
    /// time. * Data for this field is controlled via policy:
    /// [ReportNetworkDeviceConfiguration](https://chromeenterprise.google/policies/#ReportNetworkDeviceConfiguration) *
    /// Data Collection Frequency: At device startup * Default Data Reporting Frequency: At device startup - Policy
    /// Controlled: Yes * Cache: If the device is offline, the collected data is stored locally, and will be reported
    /// when the device is next online: Yes * Reported for affiliated users only: N/A * Granular permission needed:
    /// TELEMETRY_API_NETWORK_INFO
    /// </summary>
    public class GoogleChromeManagementV1NetworkInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. List of network devices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkDevices")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1NetworkDevice> NetworkDevices { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// State of visible/configured networks. * This field is telemetry information and this will change over time as
    /// the device is utilized. * Data for this field is controlled via policy:
    /// [ReportNetworkStatus](https://chromeenterprise.google/policies/#ReportNetworkStatus) * Data Collection
    /// Frequency: 60 minutes * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes * Cache: If the
    /// device is offline, the collected data is stored locally, and will be reported when the device is next online:
    /// Yes * Reported for affiliated users only: Yes * Granular permission needed: TELEMETRY_API_NETWORK_REPORT
    /// </summary>
    public class GoogleChromeManagementV1NetworkStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Current connection state of the network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionState")]
        public virtual string ConnectionState { get; set; }

        /// <summary>Output only. Network connection type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionType")]
        public virtual string ConnectionType { get; set; }

        /// <summary>Output only. Whether the wifi encryption key is turned off.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionOn")]
        public virtual System.Nullable<bool> EncryptionOn { get; set; }

        /// <summary>Output only. Gateway IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gatewayIpAddress")]
        public virtual string GatewayIpAddress { get; set; }

        /// <summary>Output only. The gateway IPv6 for this interface, if detected</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gatewayIpv6Address")]
        public virtual string GatewayIpv6Address { get; set; }

        /// <summary>Output only. Network connection guid.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("guid")]
        public virtual string Guid { get; set; }

        /// <summary>
        /// Output only. IPv6 addresses assigned to this network, if any. Each address is a string in standard IPv6 text
        /// representation (e.g., "2001:db8::1").
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ipv6Address")]
        public virtual System.Collections.Generic.IList<string> Ipv6Address { get; set; }

        /// <summary>Output only. LAN IP address.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lanIpAddress")]
        public virtual string LanIpAddress { get; set; }

        /// <summary>
        /// Output only. The maximum downstream bandwidth in Kilobits per second (Kbps), if reported by the network
        /// interface or connection.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("linkDownSpeedKbps")]
        public virtual System.Nullable<long> LinkDownSpeedKbps { get; set; }

        /// <summary>Output only. Whether the network was detected as metered.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metered")]
        public virtual System.Nullable<bool> Metered { get; set; }

        /// <summary>Output only. Receiving bit rate measured in Megabits per second.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("receivingBitRateMbps")]
        public virtual System.Nullable<long> ReceivingBitRateMbps { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Time at which the network state was reported.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Frequency the report is sampled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sampleFrequency")]
        public virtual object SampleFrequency { get; set; }

        /// <summary>Output only. Signal strength for wireless networks measured in decibels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalStrengthDbm")]
        public virtual System.Nullable<int> SignalStrengthDbm { get; set; }

        /// <summary>Output only. Transmission bit rate measured in Megabits per second.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transmissionBitRateMbps")]
        public virtual System.Nullable<long> TransmissionBitRateMbps { get; set; }

        /// <summary>Output only. Transmission power measured in decibels.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transmissionPowerDbm")]
        public virtual System.Nullable<int> TransmissionPowerDbm { get; set; }

        /// <summary>
        /// Output only. Wifi link quality. Value ranges from [0, 70]. 0 indicates no signal and 70 indicates a strong
        /// signal.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wifiLinkQuality")]
        public virtual System.Nullable<long> WifiLinkQuality { get; set; }

        /// <summary>Output only. Wifi power management enabled</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wifiPowerManagementEnabled")]
        public virtual System.Nullable<bool> WifiPowerManagementEnabled { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Contains information regarding the current OS update status. * This field is telemetry information and this will
    /// change over time as the device is utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceOsUpdateStatus](https://chromeenterprise.google/policies/#ReportDeviceOsUpdateStatus) * Data
    /// Collection Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes *
    /// Cache: If the device is offline, the collected data is stored locally, and will be reported when the device is
    /// next online: No * Reported for affiliated users only: N/A * Granular permission needed: TELEMETRY_API_OS_REPORT
    /// </summary>
    public class GoogleChromeManagementV1OsUpdateStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _lastRebootTimeRaw;

        private object _lastRebootTime;

        /// <summary>Output only. Timestamp of the last reboot.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastRebootTime")]
        public virtual string LastRebootTimeRaw
        {
            get => _lastRebootTimeRaw;
            set
            {
                _lastRebootTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastRebootTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastRebootTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastRebootTimeDateTimeOffset instead.")]
        public virtual object LastRebootTime
        {
            get => _lastRebootTime;
            set
            {
                _lastRebootTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastRebootTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastRebootTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastRebootTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastRebootTimeRaw);
            set => LastRebootTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastUpdateCheckTimeRaw;

        private object _lastUpdateCheckTime;

        /// <summary>Output only. Timestamp of the last update check.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastUpdateCheckTime")]
        public virtual string LastUpdateCheckTimeRaw
        {
            get => _lastUpdateCheckTimeRaw;
            set
            {
                _lastUpdateCheckTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastUpdateCheckTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastUpdateCheckTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastUpdateCheckTimeDateTimeOffset instead.")]
        public virtual object LastUpdateCheckTime
        {
            get => _lastUpdateCheckTime;
            set
            {
                _lastUpdateCheckTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastUpdateCheckTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastUpdateCheckTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastUpdateCheckTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastUpdateCheckTimeRaw);
            set => LastUpdateCheckTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastUpdateTimeRaw;

        private object _lastUpdateTime;

        /// <summary>Output only. Timestamp of the last successful update.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastUpdateTime")]
        public virtual string LastUpdateTimeRaw
        {
            get => _lastUpdateTimeRaw;
            set
            {
                _lastUpdateTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastUpdateTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastUpdateTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastUpdateTimeDateTimeOffset instead.")]
        public virtual object LastUpdateTime
        {
            get => _lastUpdateTime;
            set
            {
                _lastUpdateTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastUpdateTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastUpdateTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastUpdateTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastUpdateTimeRaw);
            set => LastUpdateTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. New platform version of the os image being downloaded and applied. It is only set when update
        /// status is OS_IMAGE_DOWNLOAD_IN_PROGRESS or OS_UPDATE_NEED_REBOOT. Note this could be a dummy "0.0.0.0" for
        /// OS_UPDATE_NEED_REBOOT status for some edge cases, e.g. update engine is restarted without a reboot.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newPlatformVersion")]
        public virtual string NewPlatformVersion { get; set; }

        /// <summary>Output only. New requested platform version from the pending updated kiosk app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newRequestedPlatformVersion")]
        public virtual string NewRequestedPlatformVersion { get; set; }

        /// <summary>Output only. Current state of the os update.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("updateState")]
        public virtual string UpdateState { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Peripherals report. * Granular permission needed: TELEMETRY_API_PERIPHERALS_REPORT</summary>
    public class GoogleChromeManagementV1PeripheralsReport : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the report was collected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Reports of all usb connected devices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("usbPeripheralReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1UsbPeripheralReport> UsbPeripheralReport { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a request to print a document that has been submitted to a printer.</summary>
    public class GoogleChromeManagementV1PrintJob : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Color mode.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("colorMode")]
        public virtual string ColorMode { get; set; }

        private string _completeTimeRaw;

        private object _completeTime;

        /// <summary>Print job completion timestamp.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("completeTime")]
        public virtual string CompleteTimeRaw
        {
            get => _completeTimeRaw;
            set
            {
                _completeTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _completeTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CompleteTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CompleteTimeDateTimeOffset instead.")]
        public virtual object CompleteTime
        {
            get => _completeTime;
            set
            {
                _completeTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _completeTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CompleteTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CompleteTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CompleteTimeRaw);
            set => CompleteTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Number of copies.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("copyCount")]
        public virtual System.Nullable<int> CopyCount { get; set; }

        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Print job creation timestamp.</summary>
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

        /// <summary>Number of pages in the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentPageCount")]
        public virtual System.Nullable<int> DocumentPageCount { get; set; }

        /// <summary>Duplex mode.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("duplexMode")]
        public virtual string DuplexMode { get; set; }

        /// <summary>Unique ID of the print job.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>Name of the printer used for printing.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printer")]
        public virtual string Printer { get; set; }

        /// <summary>API ID of the printer used for printing.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printerId")]
        public virtual string PrinterId { get; set; }

        /// <summary>The final state of the job.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>The title of the document.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual string Title { get; set; }

        /// <summary>The primary e-mail address of the user who submitted the print job.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userEmail")]
        public virtual string UserEmail { get; set; }

        /// <summary>The unique Directory API ID of the user who submitted the print job.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userId")]
        public virtual string UserId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Report for CountPrintJobsByPrinter, contains statistics on printer usage. Contains the total number of print
    /// jobs initiated with this printer, the number of users and the number of devices that have initiated at least one
    /// print job with this printer.
    /// </summary>
    public class GoogleChromeManagementV1PrinterReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of chrome devices that have been used to send print jobs to the specified printer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceCount")]
        public virtual System.Nullable<long> DeviceCount { get; set; }

        /// <summary>Number of print jobs sent to the printer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jobCount")]
        public virtual System.Nullable<long> JobCount { get; set; }

        /// <summary>Printer name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printer")]
        public virtual string Printer { get; set; }

        /// <summary>Printer API ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printerId")]
        public virtual string PrinterId { get; set; }

        /// <summary>Printer model.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printerModel")]
        public virtual string PrinterModel { get; set; }

        /// <summary>Number of users that have sent print jobs to the printer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userCount")]
        public virtual System.Nullable<long> UserCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a profile reporting Chrome Profile information.</summary>
    public class GoogleChromeManagementV1ProfileAppInstallInstance : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The email of the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("email")]
        public virtual string Email { get; set; }

        /// <summary>Output only. The Chrome client side profile ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileId")]
        public virtual string ProfileId { get; set; }

        /// <summary>Output only. The organizational unit id of the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileOrgUnitId")]
        public virtual string ProfileOrgUnitId { get; set; }

        /// <summary>
        /// Output only. Profile permanent ID is the unique identifier of a profile within one customer.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profilePermanentId")]
        public virtual string ProfilePermanentId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Risk assessment for a Chrome extension.</summary>
    public class GoogleChromeManagementV1RiskAssessment : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Risk assessment for the extension. Currently, this is a numerical value, and its interpretation is specific
        /// to each risk assessment provider.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("assessment")]
        public virtual string Assessment { get; set; }

        /// <summary>A URL that a user can navigate to for more information about the risk assessment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detailsUrl")]
        public virtual string DetailsUrl { get; set; }

        /// <summary>The version of the extension that this assessment applies to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Risk assessment data about an extension/app.</summary>
    public class GoogleChromeManagementV1RiskAssessmentData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Individual risk assessments.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("entries")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1RiskAssessmentEntry> Entries { get; set; }

        /// <summary>
        /// Overall assessed risk level across all entries. This will be the highest risk level from all entries.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("overallRiskLevel")]
        public virtual string OverallRiskLevel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>One risk assessment entry.</summary>
    public class GoogleChromeManagementV1RiskAssessmentEntry : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The risk assessment provider from which this entry comes from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provider")]
        public virtual string Provider { get; set; }

        /// <summary>Output only. The details of the provider's risk assessment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("riskAssessment")]
        public virtual GoogleChromeManagementV1RiskAssessment RiskAssessment { get; set; }

        /// <summary>Output only. The bucketed risk level for the risk assessment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("riskLevel")]
        public virtual string RiskLevel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Runtime counters retrieved from CPU. Currently the runtime counters telemetry is only supported by Intel vPro
    /// PSR on Gen 14+.
    /// </summary>
    public class GoogleChromeManagementV1RuntimeCountersReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Number of times that the device has entered into the hibernation state. Currently obtained via the PSR,
        /// count from S0-&amp;gt;S4.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enterHibernationCount")]
        public virtual System.Nullable<long> EnterHibernationCount { get; set; }

        /// <summary>
        /// Number of times that the device has entered into the power-off state. Currently obtained via the PSR, count
        /// from S0-&amp;gt;S5.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enterPoweroffCount")]
        public virtual System.Nullable<long> EnterPoweroffCount { get; set; }

        /// <summary>
        /// Number of times that the device has entered into the sleep state. Currently obtained via the PSR, count from
        /// S0-&amp;gt;S3.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enterSleepCount")]
        public virtual System.Nullable<long> EnterSleepCount { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Timestamp when the report was collected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Total lifetime runtime. Currently always S0 runtime from Intel vPro PSR.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uptimeRuntimeDuration")]
        public virtual object UptimeRuntimeDuration { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details of a SaaS usage browser.</summary>
    public class GoogleChromeManagementV1SaasUsageBrowser : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The device permanent ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("devicePermanentId")]
        public virtual string DevicePermanentId { get; set; }

        private string _firstNavigationTimeRaw;

        private object _firstNavigationTime;

        /// <summary>Output only. The timestamp when the application was first navigated to by this browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstNavigationTime")]
        public virtual string FirstNavigationTimeRaw
        {
            get => _firstNavigationTimeRaw;
            set
            {
                _firstNavigationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _firstNavigationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FirstNavigationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FirstNavigationTimeDateTimeOffset instead.")]
        public virtual object FirstNavigationTime
        {
            get => _firstNavigationTime;
            set
            {
                _firstNavigationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _firstNavigationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="FirstNavigationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FirstNavigationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FirstNavigationTimeRaw);
            set => FirstNavigationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastNavigationTimeRaw;

        private object _lastNavigationTime;

        /// <summary>Output only. The timestamp when the application was last navigated to by this browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastNavigationTime")]
        public virtual string LastNavigationTimeRaw
        {
            get => _lastNavigationTimeRaw;
            set
            {
                _lastNavigationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastNavigationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastNavigationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastNavigationTimeDateTimeOffset instead.")]
        public virtual object LastNavigationTime
        {
            get => _lastNavigationTime;
            set
            {
                _lastNavigationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastNavigationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastNavigationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastNavigationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastNavigationTimeRaw);
            set => LastNavigationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The machine name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machine")]
        public virtual string Machine { get; set; }

        /// <summary>Output only. The ID of the organizational unit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>Output only. The OS platform.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osPlatform")]
        public virtual string OsPlatform { get; set; }

        /// <summary>Output only. The OS version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osVersion")]
        public virtual string OsVersion { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single SaaS report entry grouped by profile.</summary>
    public class GoogleChromeManagementV1SaasUsageProfileReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The email of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("email")]
        public virtual string Email { get; set; }

        private string _firstNavigationTimeRaw;

        private object _firstNavigationTime;

        /// <summary>Output only. The timestamp when the application was first navigated to by this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstNavigationTime")]
        public virtual string FirstNavigationTimeRaw
        {
            get => _firstNavigationTimeRaw;
            set
            {
                _firstNavigationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _firstNavigationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FirstNavigationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FirstNavigationTimeDateTimeOffset instead.")]
        public virtual object FirstNavigationTime
        {
            get => _firstNavigationTime;
            set
            {
                _firstNavigationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _firstNavigationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="FirstNavigationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FirstNavigationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FirstNavigationTimeRaw);
            set => FirstNavigationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastNavigationTimeRaw;

        private object _lastNavigationTime;

        /// <summary>Output only. The timestamp when the application was last navigated to by this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastNavigationTime")]
        public virtual string LastNavigationTimeRaw
        {
            get => _lastNavigationTimeRaw;
            set
            {
                _lastNavigationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastNavigationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastNavigationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastNavigationTimeDateTimeOffset instead.")]
        public virtual object LastNavigationTime
        {
            get => _lastNavigationTime;
            set
            {
                _lastNavigationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastNavigationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastNavigationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastNavigationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastNavigationTimeRaw);
            set => LastNavigationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The ID of the organizational unit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>Output only. The OS platform.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osPlatform")]
        public virtual string OsPlatform { get; set; }

        /// <summary>Output only. The OS version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osVersion")]
        public virtual string OsVersion { get; set; }

        /// <summary>Output only. The permanent ID of the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profilePermanentId")]
        public virtual string ProfilePermanentId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a single SaaS report entry.</summary>
    public class GoogleChromeManagementV1SaasUsageReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The name of the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("app")]
        public virtual string App { get; set; }

        /// <summary>Output only. The category of the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("category")]
        public virtual string Category { get; set; }

        /// <summary>Output only. Provides information about content transfer events, if available.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentTransferDetails")]
        public virtual GoogleChromeManagementV1SaasUsageReportContentTransferDetails ContentTransferDetails { get; set; }

        /// <summary>Output only. Number of distinct browsers that visited the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("distinctBrowsersCount")]
        public virtual System.Nullable<long> DistinctBrowsersCount { get; set; }

        /// <summary>Output only. Number of distinct users who visited the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("distinctUsersCount")]
        public virtual System.Nullable<long> DistinctUsersCount { get; set; }

        /// <summary>Output only. A list of domains and subdomains associated with the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domains")]
        public virtual System.Collections.Generic.IList<string> Domains { get; set; }

        /// <summary>Output only. A list of encryption protocols used to access the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionProtocols")]
        public virtual System.Collections.Generic.IList<string> EncryptionProtocols { get; set; }

        private string _firstNavigationTimeRaw;

        private object _firstNavigationTime;

        /// <summary>Output only. The timestamp when the application was first navigated to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstNavigationTime")]
        public virtual string FirstNavigationTimeRaw
        {
            get => _firstNavigationTimeRaw;
            set
            {
                _firstNavigationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _firstNavigationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FirstNavigationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FirstNavigationTimeDateTimeOffset instead.")]
        public virtual object FirstNavigationTime
        {
            get => _firstNavigationTime;
            set
            {
                _firstNavigationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _firstNavigationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="FirstNavigationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FirstNavigationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FirstNavigationTimeRaw);
            set => FirstNavigationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The year the organization was founded.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("foundedYear")]
        public virtual System.Nullable<int> FoundedYear { get; set; }

        /// <summary>Output only. The headquarters location of the organization.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("headquarters")]
        public virtual string Headquarters { get; set; }

        private string _lastNavigationTimeRaw;

        private object _lastNavigationTime;

        /// <summary>Output only. The timestamp when the application was last navigated to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastNavigationTime")]
        public virtual string LastNavigationTimeRaw
        {
            get => _lastNavigationTimeRaw;
            set
            {
                _lastNavigationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastNavigationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastNavigationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastNavigationTimeDateTimeOffset instead.")]
        public virtual object LastNavigationTime
        {
            get => _lastNavigationTime;
            set
            {
                _lastNavigationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastNavigationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastNavigationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastNavigationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastNavigationTimeRaw);
            set => LastNavigationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The ID of the organizational unit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>Output only. The organization that develops the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("organization")]
        public virtual string Organization { get; set; }

        /// <summary>Output only. The primary domain of the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("primaryDomain")]
        public virtual string PrimaryDomain { get; set; }

        /// <summary>Output only. Total number of visits to the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("visitsCount")]
        public virtual System.Nullable<long> VisitsCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Provides information about content transfer events, if available.</summary>
    public class GoogleChromeManagementV1SaasUsageReportContentTransferDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Total number of content transfers associated with the application.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentTransferCount")]
        public virtual System.Nullable<long> ContentTransferCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Status data for storage. * This field is telemetry information and this will change over time as the device is
    /// utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceStorageStatus](https://chromeenterprise.google/policies/#ReportDeviceStorageStatus) * Data
    /// Collection Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes *
    /// Cache: If the device is offline, the collected data is stored locally, and will be reported when the device is
    /// next online: No * Reported for affiliated users only: N/A * Granular permission needed:
    /// TELEMETRY_API_STORAGE_INFO
    /// </summary>
    public class GoogleChromeManagementV1StorageInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The available space for user data storage in the device in bytes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availableDiskBytes")]
        public virtual System.Nullable<long> AvailableDiskBytes { get; set; }

        /// <summary>The total space for user data storage in the device in bytes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalDiskBytes")]
        public virtual System.Nullable<long> TotalDiskBytes { get; set; }

        /// <summary>Information for disk volumes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("volume")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1StorageInfoDiskVolume> Volume { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information for disk volumes</summary>
    public class GoogleChromeManagementV1StorageInfoDiskVolume : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Free storage space in bytes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageFreeBytes")]
        public virtual System.Nullable<long> StorageFreeBytes { get; set; }

        /// <summary>Total storage space in bytes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageTotalBytes")]
        public virtual System.Nullable<long> StorageTotalBytes { get; set; }

        /// <summary>Disk volume id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("volumeId")]
        public virtual string VolumeId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Status data for storage. * This field is telemetry information and this will change over time as the device is
    /// utilized. * Data for this field is controlled via policy:
    /// [ReportDeviceStorageStatus](https://chromeenterprise.google/policies/#ReportDeviceStorageStatus) * Data
    /// Collection Frequency: Only at Upload * Default Data Reporting Frequency: 3 hours - Policy Controlled: Yes *
    /// Cache: If the device is offline, the collected data is stored locally, and will be reported when the device is
    /// next online: No * Reported for affiliated users only: N/A * Granular permission needed:
    /// TELEMETRY_API_STORAGE_REPORT
    /// </summary>
    public class GoogleChromeManagementV1StorageStatusReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Reports on disk.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disk")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DiskInfo> Disk { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Output only. Timestamp of when the sample was collected on device</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>App installation data.</summary>
    public class GoogleChromeManagementV1TelemetryAppInstallEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>App id. For PWAs this is the start URL, and for extensions this is the extension id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>App installation reason.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstallReason")]
        public virtual string AppInstallReason { get; set; }

        /// <summary>App installation source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstallSource")]
        public virtual string AppInstallSource { get; set; }

        /// <summary>App installation time depending on the app lifecycle.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstallTime")]
        public virtual string AppInstallTime { get; set; }

        /// <summary>Type of app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appType")]
        public virtual string AppType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>App launch data.</summary>
    public class GoogleChromeManagementV1TelemetryAppLaunchEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>App id. For PWAs this is the start URL, and for extensions this is the extension id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>App launch source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appLaunchSource")]
        public virtual string AppLaunchSource { get; set; }

        /// <summary>Type of app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appType")]
        public virtual string AppType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>App uninstall data.</summary>
    public class GoogleChromeManagementV1TelemetryAppUninstallEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>App id. For PWAs this is the start URL, and for extensions this is the extension id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appId")]
        public virtual string AppId { get; set; }

        /// <summary>Type of app.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appType")]
        public virtual string AppType { get; set; }

        /// <summary>App uninstall source.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appUninstallSource")]
        public virtual string AppUninstallSource { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// `TelemetryAudioSevereUnderrunEvent` is triggered when a audio devices run out of buffer data for more than 5
    /// seconds. * Granular permission needed: TELEMETRY_API_AUDIO_REPORT
    /// </summary>
    public class GoogleChromeManagementV1TelemetryAudioSevereUnderrunEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Telemetry data collected from a managed device. * Granular permission needed: TELEMETRY_API_DEVICE
    /// </summary>
    public class GoogleChromeManagementV1TelemetryDevice : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. App reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1AppReport> AppReport { get; set; }

        /// <summary>
        /// Output only. Audio reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("audioStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1AudioStatusReport> AudioStatusReport { get; set; }

        /// <summary>Output only. Information on battery specs for the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("batteryInfo")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1BatteryInfo> BatteryInfo { get; set; }

        /// <summary>Output only. Battery reports collected periodically.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("batteryStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1BatteryStatusReport> BatteryStatusReport { get; set; }

        /// <summary>Output only. Boot performance reports of the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bootPerformanceReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1BootPerformanceReport> BootPerformanceReport { get; set; }

        /// <summary>Output only. Information regarding CPU specs for the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuInfo")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1CpuInfo> CpuInfo { get; set; }

        /// <summary>
        /// Output only. CPU status reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cpuStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1CpuStatusReport> CpuStatusReport { get; set; }

        /// <summary>Output only. Google Workspace Customer whose enterprise enrolled the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customer")]
        public virtual string Customer { get; set; }

        /// <summary>
        /// Output only. The unique Directory API ID of the device. This value is the same as the Admin Console's
        /// Directory API ID in the ChromeOS Devices tab
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceId")]
        public virtual string DeviceId { get; set; }

        /// <summary>Output only. Contains information regarding Graphic peripherals for the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("graphicsInfo")]
        public virtual GoogleChromeManagementV1GraphicsInfo GraphicsInfo { get; set; }

        /// <summary>Output only. Graphics reports collected periodically.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("graphicsStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1GraphicsStatusReport> GraphicsStatusReport { get; set; }

        /// <summary>
        /// Output only. Heartbeat status report containing timestamps periodically sorted in decreasing order of
        /// report_time
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("heartbeatStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1HeartbeatStatusReport> HeartbeatStatusReport { get; set; }

        /// <summary>Output only. Kiosk app status report for the kiosk device</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kioskAppStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1KioskAppStatusReport> KioskAppStatusReport { get; set; }

        /// <summary>Output only. Information regarding memory specs for the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryInfo")]
        public virtual GoogleChromeManagementV1MemoryInfo MemoryInfo { get; set; }

        /// <summary>
        /// Output only. Memory status reports collected periodically sorted decreasing by report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memoryStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1MemoryStatusReport> MemoryStatusReport { get; set; }

        /// <summary>Output only. Resource name of the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Network bandwidth reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkBandwidthReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1NetworkBandwidthReport> NetworkBandwidthReport { get; set; }

        /// <summary>Output only. Network diagnostics collected periodically.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkDiagnosticsReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1NetworkDiagnosticsReport> NetworkDiagnosticsReport { get; set; }

        /// <summary>Output only. Network devices information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkInfo")]
        public virtual GoogleChromeManagementV1NetworkInfo NetworkInfo { get; set; }

        /// <summary>Output only. Network specs collected periodically.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1NetworkStatusReport> NetworkStatusReport { get; set; }

        /// <summary>Output only. Organization unit ID of the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>Output only. Contains relevant information regarding ChromeOS update status.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osUpdateStatus")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1OsUpdateStatus> OsUpdateStatus { get; set; }

        /// <summary>
        /// Output only. Peripherals reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("peripheralsReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1PeripheralsReport> PeripheralsReport { get; set; }

        /// <summary>
        /// Output only. Runtime counters reports collected device lifetime runtime, as well as the counts of
        /// S0-&amp;gt;S3, S0-&amp;gt;S4, and S0-&amp;gt;S5 transitions, meaning entering into sleep, hibernation, and
        /// power-off states
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("runtimeCountersReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1RuntimeCountersReport> RuntimeCountersReport { get; set; }

        /// <summary>
        /// Output only. Device serial number. This value is the same as the Admin Console's Serial Number in the
        /// ChromeOS Devices tab.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual string SerialNumber { get; set; }

        /// <summary>Output only. Information of storage specs for the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageInfo")]
        public virtual GoogleChromeManagementV1StorageInfo StorageInfo { get; set; }

        /// <summary>Output only. Storage reports collected periodically.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("storageStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1StorageStatusReport> StorageStatusReport { get; set; }

        /// <summary>Output only. Information on Thunderbolt bus.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thunderboltInfo")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1ThunderboltInfo> ThunderboltInfo { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information about a device associated with telemetry data. * Granular Permission needed: TELEMETRY_API_DEVICE
    /// </summary>
    public class GoogleChromeManagementV1TelemetryDeviceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The unique Directory API ID of the device. This value is the same as the Admin Console's
        /// Directory API ID in the ChromeOS Devices tab.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceId")]
        public virtual string DeviceId { get; set; }

        /// <summary>Output only. Organization unit ID of the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Telemetry data reported by a managed device.</summary>
    public class GoogleChromeManagementV1TelemetryEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Payload for app install event. Present only when `event_type` is `APP_INSTALLED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appInstallEvent")]
        public virtual GoogleChromeManagementV1TelemetryAppInstallEvent AppInstallEvent { get; set; }

        /// <summary>
        /// Output only. Payload for app launch event.Present only when `event_type` is `APP_LAUNCHED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appLaunchEvent")]
        public virtual GoogleChromeManagementV1TelemetryAppLaunchEvent AppLaunchEvent { get; set; }

        /// <summary>
        /// Output only. Payload for app uninstall event. Present only when `event_type` is `APP_UNINSTALLED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appUninstallEvent")]
        public virtual GoogleChromeManagementV1TelemetryAppUninstallEvent AppUninstallEvent { get; set; }

        /// <summary>
        /// Output only. Payload for audio severe underrun event. Present only when the `event_type` field is
        /// `AUDIO_SEVERE_UNDERRUN`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("audioSevereUnderrunEvent")]
        public virtual GoogleChromeManagementV1TelemetryAudioSevereUnderrunEvent AudioSevereUnderrunEvent { get; set; }

        /// <summary>Output only. Information about the device associated with the event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("device")]
        public virtual GoogleChromeManagementV1TelemetryDeviceInfo Device { get; set; }

        /// <summary>The event type of the current event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventType")]
        public virtual string EventType { get; set; }

        /// <summary>
        /// Output only. Payload for external display connected/disconnected event. Present only when `event_type` is
        /// `EXTERNAL_DISPLAY_CONNECTED` or `EXTERNAL_DISPLAY_DISCONNECTED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalDisplaysEvent")]
        public virtual GoogleChromeManagementV1TelemetryExternalDisplayEvent ExternalDisplaysEvent { get; set; }

        /// <summary>
        /// Output only. Payload for HTTPS latency change event. Present only when `event_type` is
        /// `NETWORK_HTTPS_LATENCY_CHANGE`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpsLatencyChangeEvent")]
        public virtual GoogleChromeManagementV1TelemetryHttpsLatencyChangeEvent HttpsLatencyChangeEvent { get; set; }

        /// <summary>Output only. Resource name of the event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Payload for network connection state change event. Present only when `event_type` is
        /// `NETWORK_STATE_CHANGE`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkStateChangeEvent")]
        public virtual GoogleChromeManagementV1TelemetryNetworkConnectionStateChangeEvent NetworkStateChangeEvent { get; set; }

        /// <summary>Output only. Payload for OS crash event. Present only when `event_type` is `OS_CRASH`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osCrashEvent")]
        public virtual GoogleChromeManagementV1TelemetryOsCrashEvent OsCrashEvent { get; set; }

        private string _reportTimeRaw;

        private object _reportTime;

        /// <summary>Timestamp that represents when the event was reported.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportTime")]
        public virtual string ReportTimeRaw
        {
            get => _reportTimeRaw;
            set
            {
                _reportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _reportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ReportTimeDateTimeOffset instead.")]
        public virtual object ReportTime
        {
            get => _reportTime;
            set
            {
                _reportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _reportTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="ReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ReportTimeRaw);
            set => ReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. Payload for usb peripherals event. Present only when the `event_type` field is either
        /// `USB_ADDED` or `USB_REMOVED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("usbPeripheralsEvent")]
        public virtual GoogleChromeManagementV1TelemetryUsbPeripheralsEvent UsbPeripheralsEvent { get; set; }

        /// <summary>Output only. Information about the user associated with the event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("user")]
        public virtual GoogleChromeManagementV1TelemetryUserInfo User { get; set; }

        /// <summary>
        /// Output only. Payload for VPN connection state change event. Present only when `event_type` is
        /// `VPN_CONNECTION_STATE_CHANGE`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vpnConnectionStateChangeEvent")]
        public virtual GoogleChromeManagementV1TelemetryNetworkConnectionStateChangeEvent VpnConnectionStateChangeEvent { get; set; }

        /// <summary>
        /// Output only. Payload for WiFi signal strength events. Present only when `event_type` is
        /// `WIFI_SIGNAL_STRENGTH_LOW` or `WIFI_SIGNAL_STRENGTH_RECOVERED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wifiSignalStrengthEvent")]
        public virtual GoogleChromeManagementV1TelemetryNetworkSignalStrengthEvent WifiSignalStrengthEvent { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configures how the telemetry events should be filtered.</summary>
    public class GoogleChromeManagementV1TelemetryEventNotificationFilter : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Only sends the notifications for events of these types. Must not be empty.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventTypes")]
        public virtual System.Collections.Generic.IList<string> EventTypes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>External display data.</summary>
    public class GoogleChromeManagementV1TelemetryExternalDisplayData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>The EDID version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("edidVersion")]
        public virtual string EdidVersion { get; set; }

        /// <summary>The refresh rate.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("refreshRate")]
        public virtual System.Nullable<long> RefreshRate { get; set; }

        /// <summary>The horizontal resolution.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolutionHorizontal")]
        public virtual System.Nullable<int> ResolutionHorizontal { get; set; }

        /// <summary>The vertical resolution.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolutionVertical")]
        public virtual System.Nullable<int> ResolutionVertical { get; set; }

        /// <summary>The serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual System.Nullable<int> SerialNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>External display connected/disconnected event payload.</summary>
    public class GoogleChromeManagementV1TelemetryExternalDisplayEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of external displays that were connected/disconnected.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalDisplayData")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1TelemetryExternalDisplayData> ExternalDisplayData { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Https latency routine is run periodically and `TelemetryHttpsLatencyChangeEvent` is triggered if a latency
    /// problem was detected or if the device has recovered from a latency problem. * Granular permission needed:
    /// TELEMETRY_API_NETWORK_REPORT
    /// </summary>
    public class GoogleChromeManagementV1TelemetryHttpsLatencyChangeEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>HTTPS latency routine data that triggered the event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpsLatencyRoutineData")]
        public virtual GoogleChromeManagementV1HttpsLatencyRoutineData HttpsLatencyRoutineData { get; set; }

        /// <summary>Current HTTPS latency state.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("httpsLatencyState")]
        public virtual string HttpsLatencyState { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// `TelemetryNetworkConnectionStateChangeEvent` is triggered on network connection state changes. * Granular
    /// permission needed: TELEMETRY_API_NETWORK_REPORT
    /// </summary>
    public class GoogleChromeManagementV1TelemetryNetworkConnectionStateChangeEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Current connection state of the network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectionState")]
        public virtual string ConnectionState { get; set; }

        /// <summary>Unique identifier of the network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("guid")]
        public virtual string Guid { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// `TelemetryNetworkSignalStrengthEvent` is triggered on WiFi signal strength events. * Granular permission needed:
    /// TELEMETRY_API_NETWORK_REPORT
    /// </summary>
    public class GoogleChromeManagementV1TelemetryNetworkSignalStrengthEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Unique identifier of the network.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("guid")]
        public virtual string Guid { get; set; }

        /// <summary>Signal strength RSSI value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signalStrengthDbm")]
        public virtual System.Nullable<int> SignalStrengthDbm { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration to receive notifications of telemetry data.</summary>
    public class GoogleChromeManagementV1TelemetryNotificationConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Google Workspace customer that owns the resource.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customer")]
        public virtual string Customer { get; set; }

        /// <summary>Only send notifications for telemetry data matching this filter.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("filter")]
        public virtual GoogleChromeManagementV1TelemetryNotificationFilter Filter { get; set; }

        /// <summary>The pubsub topic to which notifications are published to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleCloudPubsubTopic")]
        public virtual string GoogleCloudPubsubTopic { get; set; }

        /// <summary>Output only. Resource name of the notification configuration.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configures how the telemetry data should be filtered.</summary>
    public class GoogleChromeManagementV1TelemetryNotificationFilter : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>If set, only sends notifications for telemetry data coming from this device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceId")]
        public virtual string DeviceId { get; set; }

        /// <summary>If set, only sends notifications for telemetry data coming from devices in this org unit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceOrgUnitId")]
        public virtual string DeviceOrgUnitId { get; set; }

        /// <summary>Only sends notifications for the telemetry events matching this filter.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("telemetryEventNotificationFilter")]
        public virtual GoogleChromeManagementV1TelemetryEventNotificationFilter TelemetryEventNotificationFilter { get; set; }

        /// <summary>
        /// If set, only sends notifications for telemetry data coming from devices owned by this user.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userEmail")]
        public virtual string UserEmail { get; set; }

        /// <summary>
        /// If set, only sends notifications for telemetry data coming from devices owned by users in this org unit.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userOrgUnitId")]
        public virtual string UserOrgUnitId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>OS crash data.</summary>
    public class GoogleChromeManagementV1TelemetryOsCrashEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Crash id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crashId")]
        public virtual string CrashId { get; set; }

        /// <summary>Crash type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crashType")]
        public virtual string CrashType { get; set; }

        /// <summary>Session type.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sessionType")]
        public virtual string SessionType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// `TelemetryUsbPeripheralsEvent` is triggered USB devices are either added or removed. * Granular permission
    /// needed: TELEMETRY_API_PERIPHERALS_REPORT
    /// </summary>
    public class GoogleChromeManagementV1TelemetryUsbPeripheralsEvent : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of usb devices that were either added or removed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("usbPeripheralReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1UsbPeripheralReport> UsbPeripheralReport { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Telemetry data collected from a managed user. * Granular permission needed: TELEMETRY_API_USER
    /// </summary>
    public class GoogleChromeManagementV1TelemetryUser : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>G Suite Customer whose enterprise enrolled the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customer")]
        public virtual string Customer { get; set; }

        /// <summary>Resource name of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Organization unit of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>Telemetry data collected from a managed user and device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userDevice")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1TelemetryUserDevice> UserDevice { get; set; }

        /// <summary>Email address of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userEmail")]
        public virtual string UserEmail { get; set; }

        /// <summary>Directory ID of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userId")]
        public virtual string UserId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Telemetry data collected for a managed user and device. * Granular permission needed: TELEMETRY_API_DEVICE
    /// </summary>
    public class GoogleChromeManagementV1TelemetryUserDevice : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. App reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1AppReport> AppReport { get; set; }

        /// <summary>
        /// Output only. Audio reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("audioStatusReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1AudioStatusReport> AudioStatusReport { get; set; }

        /// <summary>
        /// Output only. Device activity reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceActivityReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1DeviceActivityReport> DeviceActivityReport { get; set; }

        /// <summary>
        /// The unique Directory API ID of the device. This value is the same as the Admin Console's Directory API ID in
        /// the ChromeOS Devices tab.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceId")]
        public virtual string DeviceId { get; set; }

        /// <summary>
        /// Output only. Network bandwidth reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("networkBandwidthReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1NetworkBandwidthReport> NetworkBandwidthReport { get; set; }

        /// <summary>
        /// Output only. Peripherals reports collected periodically sorted in a decreasing order of report_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("peripheralsReport")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1PeripheralsReport> PeripheralsReport { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information about a user associated with telemetry data. * Granular permission needed: TELEMETRY_API_USER
    /// </summary>
    public class GoogleChromeManagementV1TelemetryUserInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. User's email.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("email")]
        public virtual string Email { get; set; }

        /// <summary>Output only. Organization unit ID of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Thunderbolt bus info. * This field provides device information, which is static and will not change over time. *
    /// Data for this field is controlled via policy:
    /// [ReportDeviceSecurityStatus](https://chromeenterprise.google/policies/#ReportDeviceSecurityStatus) * Data
    /// Collection Frequency: At device startup * Default Data Reporting Frequency: At device startup - Policy
    /// Controlled: No * Cache: If the device is offline, the collected data is stored locally, and will be reported
    /// when the device is next online: Yes * Reported for affiliated users only: N/A * Granular permission needed:
    /// TELEMETRY_API_BUS_DEVICE_INFO
    /// </summary>
    public class GoogleChromeManagementV1ThunderboltInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Security level of the Thunderbolt bus.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("securityLevel")]
        public virtual string SecurityLevel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Memory encryption information of a device. * This field provides device information, which is static and will
    /// not change over time. * Data for this field is controlled via policy:
    /// [ReportDeviceMemoryInfo](https://chromeenterprise.google/policies/#ReportDeviceMemoryInfo) * Data Collection
    /// Frequency: At device startup * Default Data Reporting Frequency: At device startup - Policy Controlled: Yes *
    /// Cache: If the device is offline, the collected data is stored locally, and will be reported when the device is
    /// next online: Yes * Reported for affiliated users only: N/A
    /// </summary>
    public class GoogleChromeManagementV1TotalMemoryEncryptionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Memory encryption algorithm.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionAlgorithm")]
        public virtual string EncryptionAlgorithm { get; set; }

        /// <summary>The state of memory encryption on the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("encryptionState")]
        public virtual string EncryptionState { get; set; }

        /// <summary>The length of the encryption keys.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyLength")]
        public virtual System.Nullable<long> KeyLength { get; set; }

        /// <summary>The maximum number of keys that can be used for encryption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxKeys")]
        public virtual System.Nullable<long> MaxKeys { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of an internal touch screen device.</summary>
    public class GoogleChromeManagementV1TouchScreenDevice : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Touch screen device display name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Output only. Touch screen device is stylus capable or not.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("stylusCapable")]
        public virtual System.Nullable<bool> StylusCapable { get; set; }

        /// <summary>Output only. Number of touch points supported on the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("touchPointCount")]
        public virtual System.Nullable<int> TouchPointCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information on the device touch screen.</summary>
    public class GoogleChromeManagementV1TouchScreenInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. List of the internal touch screen devices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("devices")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementV1TouchScreenDevice> Devices { get; set; }

        /// <summary>Output only. Touchpad library name used by the input stack.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("touchpadLibrary")]
        public virtual string TouchpadLibrary { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>USB connected peripheral report.</summary>
    public class GoogleChromeManagementV1UsbPeripheralReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Categories the device belongs to https://www.usb.org/defined-class-codes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("categories")]
        public virtual System.Collections.Generic.IList<string> Categories { get; set; }

        /// <summary>Output only. Class ID https://www.usb.org/defined-class-codes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("classId")]
        public virtual System.Nullable<int> ClassId { get; set; }

        /// <summary>Output only. Firmware version</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firmwareVersion")]
        public virtual string FirmwareVersion { get; set; }

        /// <summary>Output only. Device name, model name, or product name</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. Product ID</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pid")]
        public virtual System.Nullable<int> Pid { get; set; }

        /// <summary>Output only. Subclass ID https://www.usb.org/defined-class-codes</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subclassId")]
        public virtual System.Nullable<int> SubclassId { get; set; }

        /// <summary>Output only. Vendor name</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vendor")]
        public virtual string Vendor { get; set; }

        /// <summary>Output only. Vendor ID</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vid")]
        public virtual System.Nullable<int> Vid { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Report for CountPrintJobsByUser, contains printing statistics for a user. Contains the number of printers, the
    /// number of devices used to initiate print jobs, and the number of print jobs initiated.
    /// </summary>
    public class GoogleChromeManagementV1UserPrintReport : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Number of chrome devices that have been used to initiate print jobs by the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceCount")]
        public virtual System.Nullable<long> DeviceCount { get; set; }

        /// <summary>Number of print jobs initiated by the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("jobCount")]
        public virtual System.Nullable<long> JobCount { get; set; }

        /// <summary>Number of printers used by the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("printerCount")]
        public virtual System.Nullable<long> PrinterCount { get; set; }

        /// <summary>The primary e-mail address of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userEmail")]
        public virtual string UserEmail { get; set; }

        /// <summary>The unique Directory API ID of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userId")]
        public virtual string UserId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Details of a user requesting an extension, including the email and the justification.</summary>
    public class GoogleChromeManagementV1UserRequestingExtensionDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The e-mail address of a user that has requested the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("email")]
        public virtual string Email { get; set; }

        /// <summary>Request justification as entered by the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("justification")]
        public virtual string Justification { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information for annually recurring subscriptions/licenses.</summary>
    public class GoogleChromeManagementVersionsV1AnnualSubscriptionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. License counts for this subscription.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("counts")]
        public virtual GoogleChromeManagementVersionsV1LicenseCounts Counts { get; set; }

        private string _subscriptionEndTimeRaw;

        private object _subscriptionEndTime;

        /// <summary>Output only. The date when the current subscription period ends.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subscriptionEndTime")]
        public virtual string SubscriptionEndTimeRaw
        {
            get => _subscriptionEndTimeRaw;
            set
            {
                _subscriptionEndTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _subscriptionEndTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="SubscriptionEndTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use SubscriptionEndTimeDateTimeOffset instead.")]
        public virtual object SubscriptionEndTime
        {
            get => _subscriptionEndTime;
            set
            {
                _subscriptionEndTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _subscriptionEndTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="SubscriptionEndTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? SubscriptionEndTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(SubscriptionEndTimeRaw);
            set => SubscriptionEndTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of public key associated with a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1AttestationCredential : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _keyRotationTimeRaw;

        private object _keyRotationTime;

        /// <summary>Output only. Latest rotation timestamp of the public key rotation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyRotationTime")]
        public virtual string KeyRotationTimeRaw
        {
            get => _keyRotationTimeRaw;
            set
            {
                _keyRotationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _keyRotationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="KeyRotationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use KeyRotationTimeDateTimeOffset instead.")]
        public virtual object KeyRotationTime
        {
            get => _keyRotationTime;
            set
            {
                _keyRotationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _keyRotationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="KeyRotationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? KeyRotationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(KeyRotationTimeRaw);
            set => KeyRotationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Trust level of the public key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyTrustLevel")]
        public virtual string KeyTrustLevel { get; set; }

        /// <summary>Output only. Type of the public key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyType")]
        public virtual string KeyType { get; set; }

        /// <summary>Output only. Value of the public key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publicKey")]
        public virtual string PublicKey { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A specific installation of Chrome on a device with managed Chrome browsers.</summary>
    public class GoogleChromeManagementVersionsV1Browser : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Browser version installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserVersion")]
        public virtual string BrowserVersion { get; set; }

        /// <summary>Output only. The channel of the browser installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("channel")]
        public virtual string Channel { get; set; }

        /// <summary>Output only. The path to the Chrome.exe executable for this browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("executablePath")]
        public virtual string ExecutablePath { get; set; }

        private string _lastPolicyFetchTimeRaw;

        private object _lastPolicyFetchTime;

        /// <summary>
        /// Output only. The time when the last request to fetch policies succeeded on this Chrome browser.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastPolicyFetchTime")]
        public virtual string LastPolicyFetchTimeRaw
        {
            get => _lastPolicyFetchTimeRaw;
            set
            {
                _lastPolicyFetchTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastPolicyFetchTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastPolicyFetchTimeDateTimeOffset instead.")]
        public virtual object LastPolicyFetchTime
        {
            get => _lastPolicyFetchTime;
            set
            {
                _lastPolicyFetchTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastPolicyFetchTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastPolicyFetchTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastPolicyFetchTimeRaw);
            set => LastPolicyFetchTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastStatusReportTimeRaw;

        private object _lastStatusReportTime;

        /// <summary>Output only. The time when the last report was received from this Chrome browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastStatusReportTime")]
        public virtual string LastStatusReportTimeRaw
        {
            get => _lastStatusReportTimeRaw;
            set
            {
                _lastStatusReportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastStatusReportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastStatusReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastStatusReportTimeDateTimeOffset instead.")]
        public virtual object LastStatusReportTime
        {
            get => _lastStatusReportTime;
            set
            {
                _lastStatusReportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastStatusReportTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastStatusReportTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastStatusReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastStatusReportTimeRaw);
            set => LastStatusReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. Pending version of a browser is installed. This field is only set when the current active
        /// browser has a different version as in "browser_version".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pendingInstallVersion")]
        public virtual string PendingInstallVersion { get; set; }

        /// <summary>Output only. List of all plugins installed on this Chrome browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("plugins")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1Plugin> Plugins { get; set; }

        /// <summary>Output only. The list of profiles for this browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profiles")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1Profile> Profiles { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A Chrome browser user.</summary>
    public class GoogleChromeManagementVersionsV1BrowserUser : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _lastStatusReportTimeRaw;

        private object _lastStatusReportTime;

        /// <summary>Output only. The time when this user info last reported a status.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastStatusReportTime")]
        public virtual string LastStatusReportTimeRaw
        {
            get => _lastStatusReportTimeRaw;
            set
            {
                _lastStatusReportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastStatusReportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastStatusReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastStatusReportTimeDateTimeOffset instead.")]
        public virtual object LastStatusReportTime
        {
            get => _lastStatusReportTime;
            set
            {
                _lastStatusReportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastStatusReportTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastStatusReportTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastStatusReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastStatusReportTimeRaw);
            set => LastStatusReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The user name of the user that signed into chrome.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userName")]
        public virtual string UserName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A certificate provisioning process.</summary>
    public class GoogleChromeManagementVersionsV1CertificateProvisioningProcess : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The client certificate is being provisioned for a ChromeOS device. This contains information
        /// about the device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeOsDevice")]
        public virtual GoogleChromeManagementVersionsV1ChromeOsDevice ChromeOsDevice { get; set; }

        /// <summary>
        /// Output only. The client certificate is being provisioned for a ChromeOS user. This contains information
        /// about the current user session.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeOsUserSession")]
        public virtual GoogleChromeManagementVersionsV1ChromeOsUserSession ChromeOsUserSession { get; set; }

        /// <summary>
        /// Output only. A message describing why this `CertificateProvisioningProcess` has failed. Presence of this
        /// field indicates that the `CertificateProvisioningProcess` has failed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("failureMessage")]
        public virtual string FailureMessage { get; set; }

        /// <summary>Output only. The CA connection is a generic CA connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("genericCaConnection")]
        public virtual GoogleChromeManagementVersionsV1GenericCaConnection GenericCaConnection { get; set; }

        /// <summary>Output only. The profile is a generic certificate provisioning profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("genericProfile")]
        public virtual GoogleChromeManagementVersionsV1GenericProfile GenericProfile { get; set; }

        /// <summary>
        /// Output only. The issued certificate for this `CertificateProvisioningProcess` in PEM format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("issuedCertificate")]
        public virtual string IssuedCertificate { get; set; }

        /// <summary>
        /// Identifier. Resource name of the `CertificateProvisioningProcess`. The name pattern is given as
        /// `customers/{customer}/certificateProvisioningProcesses/{certificate_provisioning_process}` with `{customer}`
        /// being the obfuscated customer id and `{certificate_provisioning_process}` being the certificate provisioning
        /// process id.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. The ID of the certificate provisioning profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("provisioningProfileId")]
        public virtual string ProvisioningProfileId { get; set; }

        /// <summary>Output only. The CA connection is a SCEP CA connection.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scepCaConnection")]
        public virtual GoogleChromeManagementVersionsV1ScepCaConnection ScepCaConnection { get; set; }

        /// <summary>Output only. The profile is a SCEP certificate provisioning profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scepProfile")]
        public virtual GoogleChromeManagementVersionsV1ScepProfile ScepProfile { get; set; }

        /// <summary>
        /// Output only. The data that the client was asked to sign. This field is only present after the `SignData`
        /// operation has been initiated.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signData")]
        public virtual string SignData { get; set; }

        /// <summary>
        /// Output only. The signature of `signature_algorithm`, generated using the client's private key using
        /// `signature_algorithm`. This field is only present after the `SignData` operation has finished.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signature")]
        public virtual string Signature { get; set; }

        /// <summary>
        /// Output only. The signature algorithm that the client and backend components use when processing `sign_data`.
        /// If the `profile_type` is a `GenericProfile`, this field will only be present after the `SignData` operation
        /// was initiated. If the `profile_type` is a `ScepProfile`, the field will always be present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signatureAlgorithm")]
        public virtual string SignatureAlgorithm { get; set; }

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>
        /// Output only. Server-generated timestamp of when the certificate provisioning process has been created.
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

        /// <summary>
        /// Output only. The public key for which a certificate should be provisioned. Represented as a DER-encoded
        /// X.509 SubjectPublicKeyInfo.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subjectPublicKeyInfo")]
        public virtual string SubjectPublicKeyInfo { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response from checking the enablement status of insights for the customer.</summary>
    public class GoogleChromeManagementVersionsV1CheckEnablementStatusResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The state of the insights feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insightsState")]
        public virtual string InsightsState { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A device with managed Chrome Browsers.</summary>
    public class GoogleChromeManagementVersionsV1ChromeBrowser : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Asset identifier as annotated by the administrator or specified during enrollment.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotatedAssetId")]
        public virtual string AnnotatedAssetId { get; set; }

        /// <summary>Optional. Address or location of the device as annotated by the administrator.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotatedLocation")]
        public virtual string AnnotatedLocation { get; set; }

        /// <summary>Optional. Notes about this device as annotated by the administrator.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotatedNotes")]
        public virtual string AnnotatedNotes { get; set; }

        /// <summary>Optional. User of the device as annotated by the administrator.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotatedUser")]
        public virtual string AnnotatedUser { get; set; }

        /// <summary>Output only. The attestation credential used for Device Trust Connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("attestationCredential")]
        public virtual GoogleChromeManagementVersionsV1AttestationCredential AttestationCredential { get; set; }

        /// <summary>Output only. Unique identifier of Chrome Browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserPermanentId")]
        public virtual string BrowserPermanentId { get; set; }

        /// <summary>Output only. List of all browser versions installed on this device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserVersions")]
        public virtual System.Collections.Generic.IList<string> BrowserVersions { get; set; }

        /// <summary>Output only. List of Chrome browsers installed on this device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browsers")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1Browser> Browsers { get; set; }

        /// <summary>Output only. The history of identifiers reported to this device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceIdentifiersHistory")]
        public virtual GoogleChromeManagementVersionsV1DeviceIdentifiersHistory DeviceIdentifiersHistory { get; set; }

        /// <summary>
        /// Output only. The number of distinct extensions installed on all the Chrome browsers of this device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionCount")]
        public virtual System.Nullable<long> ExtensionCount { get; set; }

        private string _lastActivityTimeRaw;

        private object _lastActivityTime;

        /// <summary>
        /// Output only. The time of the last activity on the device device either from reporting, policy fetching or
        /// registration.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastActivityTime")]
        public virtual string LastActivityTimeRaw
        {
            get => _lastActivityTimeRaw;
            set
            {
                _lastActivityTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastActivityTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastActivityTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastActivityTimeDateTimeOffset instead.")]
        public virtual object LastActivityTime
        {
            get => _lastActivityTime;
            set
            {
                _lastActivityTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastActivityTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastActivityTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastActivityTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastActivityTimeRaw);
            set => LastActivityTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The last user who logged into a Chrome browser on this device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastDeviceUser")]
        public virtual string LastDeviceUser { get; set; }

        /// <summary>Output only. List of recent browser users, in descending order by last report time.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastDeviceUsers")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1BrowserUser> LastDeviceUsers { get; set; }

        private string _lastPolicyFetchTimeRaw;

        private object _lastPolicyFetchTime;

        /// <summary>Output only. The time the last policy fetch succeeded on this device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastPolicyFetchTime")]
        public virtual string LastPolicyFetchTimeRaw
        {
            get => _lastPolicyFetchTimeRaw;
            set
            {
                _lastPolicyFetchTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastPolicyFetchTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastPolicyFetchTimeDateTimeOffset instead.")]
        public virtual object LastPolicyFetchTime
        {
            get => _lastPolicyFetchTime;
            set
            {
                _lastPolicyFetchTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastPolicyFetchTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastPolicyFetchTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastPolicyFetchTimeRaw);
            set => LastPolicyFetchTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastRegistrationTimeRaw;

        private object _lastRegistrationTime;

        /// <summary>Output only. The time the device last tried to register.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastRegistrationTime")]
        public virtual string LastRegistrationTimeRaw
        {
            get => _lastRegistrationTimeRaw;
            set
            {
                _lastRegistrationTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastRegistrationTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastRegistrationTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastRegistrationTimeDateTimeOffset instead.")]
        public virtual object LastRegistrationTime
        {
            get => _lastRegistrationTime;
            set
            {
                _lastRegistrationTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastRegistrationTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastRegistrationTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastRegistrationTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastRegistrationTimeRaw);
            set => LastRegistrationTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastStatusReportTimeRaw;

        private object _lastStatusReportTime;

        /// <summary>Output only. The time the device last sent a status report.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastStatusReportTime")]
        public virtual string LastStatusReportTimeRaw
        {
            get => _lastStatusReportTimeRaw;
            set
            {
                _lastStatusReportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastStatusReportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastStatusReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastStatusReportTimeDateTimeOffset instead.")]
        public virtual object LastStatusReportTime
        {
            get => _lastStatusReportTime;
            set
            {
                _lastStatusReportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastStatusReportTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastStatusReportTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastStatusReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastStatusReportTimeRaw);
            set => LastStatusReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. The list of all device level policies set for extensions installed in Chrome on this device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineExtensionPolicies")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ExtensionPolicy> MachineExtensionPolicies { get; set; }

        /// <summary>Output only. Machine name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineName")]
        public virtual string MachineName { get; set; }

        /// <summary>
        /// Output only. The list of all device level policies set for Chrome browsers on this device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machinePolicies")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1Policy> MachinePolicies { get; set; }

        /// <summary>Identifier. Format: customers/{customer_id}/chromeBrowsers/{browser_permanent_id}</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        private string _omahaRecentFetchTimeRaw;

        private object _omahaRecentFetchTime;

        /// <summary>
        /// Output only. Recent policy fetch activity by Omaha. Not necessarily the last fetch since this field is only
        /// updated daily.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("omahaRecentFetchTime")]
        public virtual string OmahaRecentFetchTimeRaw
        {
            get => _omahaRecentFetchTimeRaw;
            set
            {
                _omahaRecentFetchTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _omahaRecentFetchTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="OmahaRecentFetchTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use OmahaRecentFetchTimeDateTimeOffset instead.")]
        public virtual object OmahaRecentFetchTime
        {
            get => _omahaRecentFetchTime;
            set
            {
                _omahaRecentFetchTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _omahaRecentFetchTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="OmahaRecentFetchTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? OmahaRecentFetchTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(OmahaRecentFetchTimeRaw);
            set => OmahaRecentFetchTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The obfuscated organizational unit ID of the browser.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>Output only. Device CPU architecture.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osArchitecture")]
        public virtual string OsArchitecture { get; set; }

        /// <summary>Output only. Device Os platform.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osPlatform")]
        public virtual string OsPlatform { get; set; }

        /// <summary>Output only. Device Os platform and version combined.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osPlatformVersion")]
        public virtual string OsPlatformVersion { get; set; }

        /// <summary>Output only. Device Os Version.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osVersion")]
        public virtual string OsVersion { get; set; }

        /// <summary>
        /// Output only. The number of distinct policies set on all the Chrome browsers of this device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyCount")]
        public virtual System.Nullable<long> PolicyCount { get; set; }

        /// <summary>Output only. The device's serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual string SerialNumber { get; set; }

        /// <summary>
        /// Output only. The initial device id sent by the first Chrome browser that enrolled this device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("virtualDeviceId")]
        public virtual string VirtualDeviceId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A representation of a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1ChromeBrowserProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The specific affiliation state of the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("affiliationState")]
        public virtual string AffiliationState { get; set; }

        /// <summary>Optional. Location of the profile annotated by the admin.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotatedLocation")]
        public virtual string AnnotatedLocation { get; set; }

        /// <summary>Optional. User of the profile annotated by the admin.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annotatedUser")]
        public virtual string AnnotatedUser { get; set; }

        /// <summary>Output only. Attestation credential information of the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("attestationCredential")]
        public virtual GoogleChromeManagementVersionsV1AttestationCredential AttestationCredential { get; set; }

        /// <summary>Output only. Channel of the browser on which the profile exists.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserChannel")]
        public virtual string BrowserChannel { get; set; }

        /// <summary>Output only. Version of the browser on which the profile exists.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserVersion")]
        public virtual string BrowserVersion { get; set; }

        /// <summary>
        /// Output only. Basic information of the device on which the profile exists. This information is only available
        /// for the affiliated profiles.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceInfo")]
        public virtual GoogleChromeManagementVersionsV1DeviceInfo DeviceInfo { get; set; }

        /// <summary>Output only. Profile display name set by client.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>
        /// Output only. Etag of this ChromeBrowserProfile resource. This etag can be used with UPDATE operation to
        /// ensure consistency.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("etag")]
        public virtual string ETag { get; set; }

        /// <summary>Output only. Number of extensions installed on the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionCount")]
        public virtual System.Nullable<long> ExtensionCount { get; set; }

        private string _firstEnrollmentTimeRaw;

        private object _firstEnrollmentTime;

        /// <summary>Output only. Timestamp of the first enrollment of the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstEnrollmentTime")]
        public virtual string FirstEnrollmentTimeRaw
        {
            get => _firstEnrollmentTimeRaw;
            set
            {
                _firstEnrollmentTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _firstEnrollmentTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FirstEnrollmentTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FirstEnrollmentTimeDateTimeOffset instead.")]
        public virtual object FirstEnrollmentTime
        {
            get => _firstEnrollmentTime;
            set
            {
                _firstEnrollmentTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _firstEnrollmentTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="FirstEnrollmentTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FirstEnrollmentTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FirstEnrollmentTimeRaw);
            set => FirstEnrollmentTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Identify provider of the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("identityProvider")]
        public virtual string IdentityProvider { get; set; }

        private string _lastActivityTimeRaw;

        private object _lastActivityTime;

        /// <summary>Output only. Timestamp of the latest activity by the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastActivityTime")]
        public virtual string LastActivityTimeRaw
        {
            get => _lastActivityTimeRaw;
            set
            {
                _lastActivityTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastActivityTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastActivityTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastActivityTimeDateTimeOffset instead.")]
        public virtual object LastActivityTime
        {
            get => _lastActivityTime;
            set
            {
                _lastActivityTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastActivityTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastActivityTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastActivityTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastActivityTimeRaw);
            set => LastActivityTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastPolicyFetchTimeRaw;

        private object _lastPolicyFetchTime;

        /// <summary>Output only. Timestamp of the latest policy fetch by the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastPolicyFetchTime")]
        public virtual string LastPolicyFetchTimeRaw
        {
            get => _lastPolicyFetchTimeRaw;
            set
            {
                _lastPolicyFetchTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastPolicyFetchTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastPolicyFetchTimeDateTimeOffset instead.")]
        public virtual object LastPolicyFetchTime
        {
            get => _lastPolicyFetchTime;
            set
            {
                _lastPolicyFetchTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastPolicyFetchTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastPolicyFetchTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastPolicyFetchTimeRaw);
            set => LastPolicyFetchTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastPolicySyncTimeRaw;

        private object _lastPolicySyncTime;

        /// <summary>Output only. Timestamp of the latest policy sync by the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastPolicySyncTime")]
        public virtual string LastPolicySyncTimeRaw
        {
            get => _lastPolicySyncTimeRaw;
            set
            {
                _lastPolicySyncTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastPolicySyncTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastPolicySyncTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastPolicySyncTimeDateTimeOffset instead.")]
        public virtual object LastPolicySyncTime
        {
            get => _lastPolicySyncTime;
            set
            {
                _lastPolicySyncTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastPolicySyncTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastPolicySyncTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastPolicySyncTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastPolicySyncTimeRaw);
            set => LastPolicySyncTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastStatusReportTimeRaw;

        private object _lastStatusReportTime;

        /// <summary>Output only. Timestamp of the latest status report by the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastStatusReportTime")]
        public virtual string LastStatusReportTimeRaw
        {
            get => _lastStatusReportTimeRaw;
            set
            {
                _lastStatusReportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastStatusReportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastStatusReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastStatusReportTimeDateTimeOffset instead.")]
        public virtual object LastStatusReportTime
        {
            get => _lastStatusReportTime;
            set
            {
                _lastStatusReportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastStatusReportTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastStatusReportTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastStatusReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastStatusReportTimeRaw);
            set => LastStatusReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Identifier. Format: customers/{customer_id}/profiles/{profile_permanent_id}</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. OS platform of the device on which the profile exists.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osPlatformType")]
        public virtual string OsPlatformType { get; set; }

        /// <summary>
        /// Output only. Major OS platform version of the device on which the profile exists, from profile reporting.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osPlatformVersion")]
        public virtual string OsPlatformVersion { get; set; }

        /// <summary>Output only. OS version of the device on which the profile exists.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("osVersion")]
        public virtual string OsVersion { get; set; }

        /// <summary>Output only. Number of policies applied on the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyCount")]
        public virtual System.Nullable<long> PolicyCount { get; set; }

        /// <summary>Output only. Chrome client side profile ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileId")]
        public virtual string ProfileId { get; set; }

        /// <summary>
        /// Output only. Profile permanent ID is the unique identifier of a profile within one customer.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profilePermanentId")]
        public virtual string ProfilePermanentId { get; set; }

        /// <summary>
        /// Output only. Detailed reporting data of the profile. This information is only available when the profile
        /// reporting policy is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingData")]
        public virtual GoogleChromeManagementVersionsV1ReportingData ReportingData { get; set; }

        /// <summary>Output only. Whether the profile supports FCM notifications.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("supportsFcmNotifications")]
        public virtual System.Nullable<bool> SupportsFcmNotifications { get; set; }

        /// <summary>Output only. Email address of the user to which the profile belongs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userEmail")]
        public virtual string UserEmail { get; set; }

        /// <summary>Output only. Unique Directory API ID of the user that can be used in Admin SDK Users API.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userId")]
        public virtual string UserId { get; set; }
    }

    /// <summary>A representation of a remote command for a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1ChromeBrowserProfileCommand : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Result of the remote command.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commandResult")]
        public virtual GoogleChromeManagementVersionsV1ChromeBrowserProfileCommandCommandResult CommandResult { get; set; }

        /// <summary>Output only. State of the remote command.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commandState")]
        public virtual string CommandState { get; set; }

        /// <summary>
        /// Required. Type of the remote command. Supported commands: "clearBrowsingData" and "extensionUpdateCheck".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("commandType")]
        public virtual string CommandType { get; set; }

        private string _issueTimeRaw;

        private object _issueTime;

        /// <summary>Output only. Timestamp of the issurance of the remote command.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("issueTime")]
        public virtual string IssueTimeRaw
        {
            get => _issueTimeRaw;
            set
            {
                _issueTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _issueTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="IssueTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use IssueTimeDateTimeOffset instead.")]
        public virtual object IssueTime
        {
            get => _issueTime;
            set
            {
                _issueTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _issueTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="IssueTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? IssueTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(IssueTimeRaw);
            set => IssueTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Identifier. Format: customers/{customer_id}/profiles/{profile_permanent_id}/commands/{command_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Required. Payload of the remote command. The payload for "clearBrowsingData" command supports: - fields
        /// "clearCache" and "clearCookies" - values of boolean type. The payload for "extensionUpdateCheck" should be
        /// empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("payload")]
        public virtual System.Collections.Generic.IDictionary<string, object> Payload { get; set; }

        /// <summary>Output only. Valid duration of the remote command.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("validDuration")]
        public virtual object ValidDuration { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Result of the execution of a command.</summary>
    public class GoogleChromeManagementVersionsV1ChromeBrowserProfileCommandCommandResult : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _clientExecutionTimeRaw;

        private object _clientExecutionTime;

        /// <summary>Output only. Timestamp of the client execution of the remote command.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("clientExecutionTime")]
        public virtual string ClientExecutionTimeRaw
        {
            get => _clientExecutionTimeRaw;
            set
            {
                _clientExecutionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _clientExecutionTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ClientExecutionTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ClientExecutionTimeDateTimeOffset instead.")]
        public virtual object ClientExecutionTime
        {
            get => _clientExecutionTime;
            set
            {
                _clientExecutionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _clientExecutionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="ClientExecutionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ClientExecutionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ClientExecutionTimeRaw);
            set => ClientExecutionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Result code that indicates the type of error or success of the command.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resultCode")]
        public virtual string ResultCode { get; set; }

        /// <summary>Output only. Result type of the remote command.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resultType")]
        public virtual string ResultType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes the ChromeOS device that a `CertificateProvisioningProcess` belongs to.</summary>
    public class GoogleChromeManagementVersionsV1ChromeOsDevice : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The unique Directory API ID of the device. This value is the same as the Admin Console's
        /// Directory API ID in the ChromeOS Devices tab.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceDirectoryApiId")]
        public virtual string DeviceDirectoryApiId { get; set; }

        /// <summary>
        /// Output only. Device serial number. This value is the same as the Admin Console's Serial Number in the
        /// ChromeOS Devices tab.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual string SerialNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes the ChromeOS user session that a `CertificateProvisioningProcess` belongs to.</summary>
    public class GoogleChromeManagementVersionsV1ChromeOsUserSession : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. This field contains information about the ChromeOS device that the user session is running on.
        /// It is only set if the user is affiliated, i.e., if the user is managed by the same organization that manages
        /// the ChromeOS device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeOsDevice")]
        public virtual GoogleChromeManagementVersionsV1ChromeOsDevice ChromeOsDevice { get; set; }

        /// <summary>Output only. The unique Directory API ID of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userDirectoryApiId")]
        public virtual string UserDirectoryApiId { get; set; }

        /// <summary>Output only. The primary e-mail address of the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userPrimaryEmail")]
        public virtual string UserPrimaryEmail { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for claiming a certificate provisioning process.</summary>
    public class GoogleChromeManagementVersionsV1ClaimCertificateProvisioningProcessRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The instance id of the caller.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("callerInstanceId")]
        public virtual string CallerInstanceId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for claiming a certificate provisioning process.</summary>
    public class GoogleChromeManagementVersionsV1ClaimCertificateProvisioningProcessResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A representation of a connector config.</summary>
    public class GoogleChromeManagementVersionsV1ConnectorConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The details of the connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("details")]
        public virtual GoogleChromeManagementVersionsV1ConnectorConfigDetails Details { get; set; }

        /// <summary>Required. The display name of the config. Must be at most 100 characters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayName")]
        public virtual string DisplayName { get; set; }

        /// <summary>Identifier. Format: customers/{customer}/connectorConfigs/{connector_config}</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. The status of the connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("status")]
        public virtual GoogleChromeManagementVersionsV1ConnectorConfigStatus Status { get; set; }

        /// <summary>Required. The type of the connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The details of the connector config.</summary>
    public class GoogleChromeManagementVersionsV1ConnectorConfigDetails : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>CrowdStrike connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crowdStrikeConfig")]
        public virtual GoogleChromeManagementVersionsV1CrowdStrikeConfig CrowdStrikeConfig { get; set; }

        /// <summary>CrowdStrike Falcon Next Gen connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crowdStrikeFalconNextGenConfig")]
        public virtual GoogleChromeManagementVersionsV1CrowdStrikeFalconNextGenConfig CrowdStrikeFalconNextGenConfig { get; set; }

        /// <summary>CrowdStrike XDR connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("crowdStrikeXdrConfig")]
        public virtual GoogleChromeManagementVersionsV1CrowdStrikeXdrConfig CrowdStrikeXdrConfig { get; set; }

        /// <summary>Device trust connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceTrustConfig")]
        public virtual GoogleChromeManagementVersionsV1DeviceTrustConfig DeviceTrustConfig { get; set; }

        /// <summary>Google SecOps connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleSecOpsConfig")]
        public virtual GoogleChromeManagementVersionsV1GoogleSecOpsConfig GoogleSecOpsConfig { get; set; }

        /// <summary>MIP label connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mipLabelConfig")]
        public virtual GoogleChromeManagementVersionsV1MipLabelConfig MipLabelConfig { get; set; }

        /// <summary>Palo Alto Networks connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("paloAltoNetworksConfig")]
        public virtual GoogleChromeManagementVersionsV1PaloAltoNetworksConfig PaloAltoNetworksConfig { get; set; }

        /// <summary>Pub/Sub connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pubSubConfig")]
        public virtual GoogleChromeManagementVersionsV1PubSubConfig PubSubConfig { get; set; }

        /// <summary>Pub/Sub XDR connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pubSubXdrConfig")]
        public virtual GoogleChromeManagementVersionsV1PubSubXdrConfig PubSubXdrConfig { get; set; }

        /// <summary>Secure gateway connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("secureGatewayConfig")]
        public virtual GoogleChromeManagementVersionsV1SecureGatewayConfig SecureGatewayConfig { get; set; }

        /// <summary>Splunk connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("splunkConfig")]
        public virtual GoogleChromeManagementVersionsV1SplunkConfig SplunkConfig { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The status of the connector config.</summary>
    public class GoogleChromeManagementVersionsV1ConnectorConfigStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _failureStartTimeRaw;

        private object _failureStartTime;

        /// <summary>
        /// Output only. Field recording time of the earliest failure since the last success event. This field is only
        /// set when the state is `DISABLED_BY_FAILURES`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("failureStartTime")]
        public virtual string FailureStartTimeRaw
        {
            get => _failureStartTimeRaw;
            set
            {
                _failureStartTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _failureStartTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FailureStartTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FailureStartTimeDateTimeOffset instead.")]
        public virtual object FailureStartTime
        {
            get => _failureStartTime;
            set
            {
                _failureStartTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _failureStartTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="FailureStartTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FailureStartTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FailureStartTimeRaw);
            set => FailureStartTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. The state of the connector config. The connector state is disabled if the connector has not
        /// successfully sent an event in the last 24 hours.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        private string _updateTimeRaw;

        private object _updateTime;

        /// <summary>
        /// Output only. Field recording time of most recent modification of the status. For `ENABLED`, this is the time
        /// the status was changed to `ENABLED`. For `DISABLED_BY_FAILURES`, this is the time of the most recent failed
        /// attempt to send an event to this config.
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

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A content transfers summary for a given breakdown dimension.</summary>
    public class GoogleChromeManagementVersionsV1ContentTransfersBreakdown : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The content category of the content transfers.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentCategory")]
        public virtual string ContentCategory { get; set; }

        /// <summary>The event domain of the content transfers.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventDomain")]
        public virtual string EventDomain { get; set; }

        /// <summary>The summary of content transfers for the breakdown dimension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("summary")]
        public virtual GoogleChromeManagementVersionsV1ContentTransfersSummary Summary { get; set; }

        /// <summary>The user that transferred the content.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("user")]
        public virtual string User { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Summary of content transfers for a given metric.</summary>
    public class GoogleChromeManagementVersionsV1ContentTransfersSummary : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The count of the content transfers metric.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<long> Count { get; set; }

        /// <summary>The type of content transfers metric.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metric")]
        public virtual string Metric { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CrowdStrike connector config.</summary>
    public class GoogleChromeManagementVersionsV1CrowdStrikeConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Input only. API key to use on the ingestion API. Must be at most 50 characters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiKey")]
        public virtual string ApiKey { get; set; }

        /// <summary>
        /// Required. Host to identify the customer specific server to receive the events. Must be at most 256
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>Required. The reporting settings for the CrowdStrike config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingSettings")]
        public virtual GoogleChromeManagementVersionsV1ReportingSettings ReportingSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CrowdStrike Falcon Next Gen connector config.</summary>
    public class GoogleChromeManagementVersionsV1CrowdStrikeFalconNextGenConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Input only. API key to use on the ingestion API. Must be at most 50 characters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiKey")]
        public virtual string ApiKey { get; set; }

        /// <summary>
        /// Required. Host to identify the customer specific server to receive the events. Must be at most 256
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>Required. The reporting settings for the CrowdStrike Falcon Next Gen config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingSettings")]
        public virtual GoogleChromeManagementVersionsV1ReportingSettings ReportingSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>CrowdStrike XDR connector config.</summary>
    public class GoogleChromeManagementVersionsV1CrowdStrikeXdrConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Input only. API key to use on the ingestion API. Must be at most 256 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiKey")]
        public virtual string ApiKey { get; set; }

        /// <summary>
        /// Required. Host to identify the customer specific server to receive the events. Must be at most 256
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>Required. The XDR settings for the CrowdStrike XDR config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("xdrSettings")]
        public virtual GoogleChromeManagementVersionsV1XdrSettings XdrSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Collection of device identifiers.</summary>
    public class GoogleChromeManagementVersionsV1DeviceIdentifiers : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The device's host name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostName")]
        public virtual string HostName { get; set; }

        /// <summary>Output only. The name of the machine associated with the device.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machineName")]
        public virtual string MachineName { get; set; }

        /// <summary>Output only. The device's serial number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serialNumber")]
        public virtual string SerialNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>History of device identifiers reported from a device.</summary>
    public class GoogleChromeManagementVersionsV1DeviceIdentifiersHistory : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The device id is potentially being used by multiple devices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceIdCollision")]
        public virtual System.Nullable<bool> DeviceIdCollision { get; set; }

        private string _lastDeviceIdCollisionDetectionTimeRaw;

        private object _lastDeviceIdCollisionDetectionTime;

        /// <summary>Output only. The last time we detected the device id collision.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastDeviceIdCollisionDetectionTime")]
        public virtual string LastDeviceIdCollisionDetectionTimeRaw
        {
            get => _lastDeviceIdCollisionDetectionTimeRaw;
            set
            {
                _lastDeviceIdCollisionDetectionTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastDeviceIdCollisionDetectionTimeRaw = value;
            }
        }

        /// <summary>
        /// <seealso cref="object"/> representation of <see cref="LastDeviceIdCollisionDetectionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastDeviceIdCollisionDetectionTimeDateTimeOffset instead.")]
        public virtual object LastDeviceIdCollisionDetectionTime
        {
            get => _lastDeviceIdCollisionDetectionTime;
            set
            {
                _lastDeviceIdCollisionDetectionTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastDeviceIdCollisionDetectionTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of
        /// <see cref="LastDeviceIdCollisionDetectionTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastDeviceIdCollisionDetectionTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastDeviceIdCollisionDetectionTimeRaw);
            set => LastDeviceIdCollisionDetectionTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Output only. List of device identifiers sent by this device. In descending order by last_activity_time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("records")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1DeviceIdentifiersRecord> Records { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Record of the device identifiers and when they were reported.</summary>
    public class GoogleChromeManagementVersionsV1DeviceIdentifiersRecord : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _firstRecordTimeRaw;

        private object _firstRecordTime;

        /// <summary>Output only. The first time these identifiers were reported.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("firstRecordTime")]
        public virtual string FirstRecordTimeRaw
        {
            get => _firstRecordTimeRaw;
            set
            {
                _firstRecordTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _firstRecordTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="FirstRecordTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use FirstRecordTimeDateTimeOffset instead.")]
        public virtual object FirstRecordTime
        {
            get => _firstRecordTime;
            set
            {
                _firstRecordTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _firstRecordTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="FirstRecordTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? FirstRecordTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(FirstRecordTimeRaw);
            set => FirstRecordTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. Device identifiers.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("identifiers")]
        public virtual GoogleChromeManagementVersionsV1DeviceIdentifiers Identifiers { get; set; }

        private string _lastActivityTimeRaw;

        private object _lastActivityTime;

        /// <summary>
        /// Output only. The time of the last activity of these identifiers either from reporting, policy fetching or
        /// registration.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastActivityTime")]
        public virtual string LastActivityTimeRaw
        {
            get => _lastActivityTimeRaw;
            set
            {
                _lastActivityTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastActivityTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastActivityTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastActivityTimeDateTimeOffset instead.")]
        public virtual object LastActivityTime
        {
            get => _lastActivityTime;
            set
            {
                _lastActivityTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastActivityTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastActivityTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastActivityTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastActivityTimeRaw);
            set => LastActivityTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of a device that runs a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1DeviceInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Device ID that identifies the affiliated device on which the profile exists. If the device type
        /// is CHROME_BROWSER, then this represents a unique Directory API ID of the device that can be used in Admin
        /// SDK Browsers API.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("affiliatedDeviceId")]
        public virtual string AffiliatedDeviceId { get; set; }

        /// <summary>Output only. Type of the device on which the profile exists.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("deviceType")]
        public virtual string DeviceType { get; set; }

        /// <summary>Output only. Hostname of the device on which the profile exists.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hostname")]
        public virtual string Hostname { get; set; }

        /// <summary>
        /// Output only. Machine name of the device on which the profile exists. On platforms which do not report the
        /// machine name (currently iOS and Android) this is instead set to the browser's device_id - but note that this
        /// is a different device_id than the |affiliated_device_id|.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("machine")]
        public virtual string Machine { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Device trust config for device trust connectors.</summary>
    public class GoogleChromeManagementVersionsV1DeviceTrustConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The scope at which this configuration will be applied. Note that this only applies to Chrome
        /// browser, as in ChromeOS it's always applied.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("scope")]
        public virtual string Scope { get; set; }

        /// <summary>
        /// Required. A list of email addresses of the service accounts which are allowed to call the Verified Access
        /// API with full access.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceAccounts")]
        public virtual System.Collections.Generic.IList<string> ServiceAccounts { get; set; }

        /// <summary>Optional. The service provider for the device trust connector.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("serviceProvider")]
        public virtual string ServiceProvider { get; set; }

        /// <summary>
        /// Required. List of URLs allowed to be part of the attestation flow to get the set of signals from the
        /// machine. URLs must have HTTPS scheme, e.g. "https://example.com". Wildcards, *, are allowed. For detailed
        /// information on valid URL patterns, please see
        /// https://cloud.google.com/docs/chrome-enterprise/policies/url-patterns.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("urlMatchers")]
        public virtual System.Collections.Generic.IList<string> UrlMatchers { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request to disable insights for the customer.</summary>
    public class GoogleChromeManagementVersionsV1DisableInsightsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response from disabling insights for the customer.</summary>
    public class GoogleChromeManagementVersionsV1DisableInsightsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The state of the insights feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insightsState")]
        public virtual string InsightsState { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request to enable insights for the customer.</summary>
    public class GoogleChromeManagementVersionsV1EnableInsightsRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The Organizational Units to set up required connectors for. Organizational Units are provided as
        /// paths relative to root. If this field is not set, connectors will be set up at root OU (as if it were set to
        /// ["/"]). Example: ["/corp/sales", "/eng"]
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("targetOus")]
        public virtual System.Collections.Generic.IList<string> TargetOus { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response from enabling insights for the customer.</summary>
    public class GoogleChromeManagementVersionsV1EnableInsightsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The state of the insights feature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("insightsState")]
        public virtual string InsightsState { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Enrollment token for a chrome device.</summary>
    public class GoogleChromeManagementVersionsV1EnrollmentToken : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _createTimeRaw;

        private object _createTime;

        /// <summary>Output only. The creation time of the token.</summary>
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

        /// <summary>Output only. The id of the user who created the token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creatorId")]
        public virtual string CreatorId { get; set; }

        /// <summary>Output only. The obfuscated ID of the customer to whom this token is associated.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customerId")]
        public virtual string CustomerId { get; set; }

        /// <summary>
        /// Identifier. The resource name of the enrollment token. Format:
        /// customers/{customer}/enrollmentTokens/{token_permanent_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Optional. Obfuscated ID of the organization unit this token is associated with. If not set, the token is
        /// created for the root organization unit.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        private string _revokeTimeRaw;

        private object _revokeTime;

        /// <summary>Output only. The revocation time of the token, null if the token is not revoked.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("revokeTime")]
        public virtual string RevokeTimeRaw
        {
            get => _revokeTimeRaw;
            set
            {
                _revokeTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _revokeTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="RevokeTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use RevokeTimeDateTimeOffset instead.")]
        public virtual object RevokeTime
        {
            get => _revokeTime;
            set
            {
                _revokeTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _revokeTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="RevokeTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? RevokeTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(RevokeTimeRaw);
            set => RevokeTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The id of the user who revoked the token, null if the token is not revoked.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("revokerId")]
        public virtual string RevokerId { get; set; }

        /// <summary>Output only. The state of the token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>
        /// Output only. The value of the token stored on the device and used to identify it to the management service
        /// handling the enrollment request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("token")]
        public virtual string Token { get; set; }

        /// <summary>
        /// Output only. Unique identifier of the enrollment token used to access information on tokens.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tokenPermanentId")]
        public virtual string TokenPermanentId { get; set; }

        /// <summary>
        /// Optional. The device type this token is used for. If not set, defaults to
        /// `ENROLLMENT_TOKEN_TYPE_CHROME_BROWSER`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tokenType")]
        public virtual string TokenType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information about extensions installed on profile reported on an installed Chrome on a device with managed
    /// chrome browsers.
    /// </summary>
    public class GoogleChromeManagementVersionsV1Extension : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The type of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("appType")]
        public virtual string AppType { get; set; }

        /// <summary>Output only. If the extension is controlled by a browser policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("configuredAppPolicy")]
        public virtual string ConfiguredAppPolicy { get; set; }

        /// <summary>Output only. The localized description of this extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Output only. Whether the extension is disabled.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disabled")]
        public virtual System.Nullable<bool> Disabled { get; set; }

        /// <summary>Output only. The id of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionId")]
        public virtual string ExtensionId { get; set; }

        /// <summary>Output only. The localized name of this extension as reported by Chrome.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionName")]
        public virtual string ExtensionName { get; set; }

        /// <summary>Output only. The URL of the homepage for this extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("homepageUri")]
        public virtual string HomepageUri { get; set; }

        /// <summary>Output only. The list of icons available for this extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("icons")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ExtensionIcon> Icons { get; set; }

        /// <summary>Output only. The way the extension was installed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installType")]
        public virtual string InstallType { get; set; }

        /// <summary>Output only. The manifest version of this extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manifestVersion")]
        public virtual System.Nullable<int> ManifestVersion { get; set; }

        /// <summary>Output only. The list of permissions required for this extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("permissions")]
        public virtual System.Collections.Generic.IList<string> Permissions { get; set; }

        /// <summary>Output only. The version of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>An icon of a Chrome browser extension.</summary>
    public class GoogleChromeManagementVersionsV1ExtensionIcon : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The size of the extension icon.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("size")]
        public virtual System.Nullable<int> Size { get; set; }

        /// <summary>Output only. The URL to the extension icon.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uri")]
        public virtual string Uri { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The reported policies applied to an extension installed on a Chrome profile.</summary>
    public class GoogleChromeManagementVersionsV1ExtensionPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The id of the extension the policies are applied to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionId")]
        public virtual string ExtensionId { get; set; }

        /// <summary>Output only. The name of the extension the policies are applied to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionName")]
        public virtual string ExtensionName { get; set; }

        /// <summary>Output only. List of policies applied to this extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policies")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1Policy> Policies { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a generic Certificate Authority Connection.</summary>
    public class GoogleChromeManagementVersionsV1GenericCaConnection : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. A string that references the administrator-provided configuration for the certification
        /// authority service.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caConnectionAdapterConfigReference")]
        public virtual string CaConnectionAdapterConfigReference { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a generic certificate provisioning profile.</summary>
    public class GoogleChromeManagementVersionsV1GenericProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. A string that references the administrator-provided configuration for the certificate
        /// provisioning profile.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileAdapterConfigReference")]
        public virtual string ProfileAdapterConfigReference { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Google SecOps connector config.</summary>
    public class GoogleChromeManagementVersionsV1GoogleSecOpsConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Input only. API key to use on the ingestion API. Must be 39 characters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiKey")]
        public virtual string ApiKey { get; set; }

        /// <summary>
        /// Required. Host of ingestion API endpoint. Allows customer to upload events to servers in specific
        /// geographical regions. Existing configs that don't have this setting default to US. Must be at most 256
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>Required. The reporting settings for the Google SecOps config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingSettings")]
        public virtual GoogleChromeManagementVersionsV1ReportingSettings ReportingSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Resource counts for a specific license type.</summary>
    public class GoogleChromeManagementVersionsV1LicenseCounts : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Total number of licenses currently assigned to users or devices.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("assignedCount")]
        public virtual System.Nullable<long> AssignedCount { get; set; }

        /// <summary>Output only. Total number of licenses purchased.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalPurchasedCount")]
        public virtual System.Nullable<long> TotalPurchasedCount { get; set; }

        /// <summary>Output only. Total number of licenses available for assignment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unassignedCount")]
        public virtual System.Nullable<long> UnassignedCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to ListChromeBrowserProfileCommands method.</summary>
    public class GoogleChromeManagementVersionsV1ListChromeBrowserProfileCommandsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of commands returned.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeBrowserProfileCommands")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ChromeBrowserProfileCommand> ChromeBrowserProfileCommands { get; set; }

        /// <summary>The pagination token that can be used to list the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>Total size represents an estimated number of resources returned.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to ListChromeBrowserProfiles method.</summary>
    public class GoogleChromeManagementVersionsV1ListChromeBrowserProfilesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of profiles returned.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeBrowserProfiles")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ChromeBrowserProfile> ChromeBrowserProfiles { get; set; }

        /// <summary>The pagination token that can be used to list the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>
        /// Total size represents an estimated number of resources returned. Not guaranteed to be accurate above 10k
        /// profiles.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalSize")]
        public virtual System.Nullable<long> TotalSize { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to ListChromeBrowsers method.</summary>
    public class GoogleChromeManagementVersionsV1ListChromeBrowsersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of Chrome Browser device objects.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeBrowsers")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ChromeBrowser> ChromeBrowsers { get; set; }

        /// <summary>Token used to access next page of this result.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to ListConnectorConfigs method.</summary>
    public class GoogleChromeManagementVersionsV1ListConnectorConfigsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The list of connector configs returned.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("connectorConfigs")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ConnectorConfig> ConnectorConfigs { get; set; }

        /// <summary>
        /// The page token used to retrieve the next page of the listing request. If the token is empty, there are no
        /// more pages to retrieve.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response that contains a list of tokens.</summary>
    public class GoogleChromeManagementVersionsV1ListEnrollmentTokensResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of Chrome device enrollment tokens.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enrollmentTokens")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1EnrollmentToken> EnrollmentTokens { get; set; }

        /// <summary>
        /// Token to retrieve the next page of results, or empty if there are no more results in the list.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>MIP label connector config.</summary>
    public class GoogleChromeManagementVersionsV1MipLabelConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Domain can be used optionally for the corner case where one Dasher customer ID maps to multiple
        /// Microsoft tenant ID. Each domain can be verified with at most one Microsoft tenant.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("domains")]
        public virtual System.Collections.Generic.IList<string> Domains { get; set; }

        /// <summary>Required. Microsoft tenant ID.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("microsoftTenantId")]
        public virtual string MicrosoftTenantId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request to MoveChromeBrowsers method.</summary>
    public class GoogleChromeManagementVersionsV1MoveChromeBrowsersRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. ID of the destination organizational unit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationOrgUnitId")]
        public virtual string DestinationOrgUnitId { get; set; }

        /// <summary>
        /// Required. List of resource IDs of Chrome Browser Devices to move. A maximum of 600 browsers may be moved per
        /// request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceIds")]
        public virtual System.Collections.Generic.IList<string> ResourceIds { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response to MoveChromeBrowsers method.</summary>
    public class GoogleChromeManagementVersionsV1MoveChromeBrowsersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request to MoveThirdPartyProfileUser method.</summary>
    public class GoogleChromeManagementVersionsV1MoveThirdPartyProfileUserRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Destination organizational unit where the third party chrome profile user will be moved to.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationOrgUnit")]
        public virtual string DestinationOrgUnit { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for MoveThirdPartyProfileUser method.</summary>
    public class GoogleChromeManagementVersionsV1MoveThirdPartyProfileUserResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The moved third party profile user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thirdPartyProfileUser")]
        public virtual GoogleChromeManagementVersionsV1ThirdPartyProfileUser ThirdPartyProfileUser { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Palo Alto Networks connector config.</summary>
    public class GoogleChromeManagementVersionsV1PaloAltoNetworksConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Input only. API key to use on the ingestion API. Must be at most 256 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("apiKey")]
        public virtual string ApiKey { get; set; }

        /// <summary>
        /// Required. Host to identify the customer specific server to receive the events. Must be at most 256
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>Required. The reporting settings for the Palo Alto Networks config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingSettings")]
        public virtual GoogleChromeManagementVersionsV1ReportingSettings ReportingSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information for perpetual licenses.</summary>
    public class GoogleChromeManagementVersionsV1PerpetualLicenseInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Number of standalone perpetual upgrades that were previously enrolled and later unenrolled for
        /// RMA, warranty, or repair reasons, and are only available to be reused on a same model device. Conditionally
        /// available licenses are a subset of the Assigned total.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("conditionallyAvailableCount")]
        public virtual System.Nullable<long> ConditionallyAvailableCount { get; set; }

        /// <summary>Output only. License counts for the perpetual SKU.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("counts")]
        public virtual GoogleChromeManagementVersionsV1LicenseCounts Counts { get; set; }

        /// <summary>
        /// Output only. Number of perpetual upgrades that were purchased but are no longer available for enrollment.
        /// These are perpetual upgrades that were enrolled to a device that has since been retired, and the upgrade
        /// cannot be transferred or re-used on a different device. Retired licenses are a subset of the Assigned total.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("retiredCount")]
        public virtual System.Nullable<long> RetiredCount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information about a Chrome browser plugin installed on a reported Chrome installation on a device with managed
    /// Chrome browsers.
    /// </summary>
    public class GoogleChromeManagementVersionsV1Plugin : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The description of the installed plugin.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Output only. The filename of the installed plugin.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("filename")]
        public virtual string Filename { get; set; }

        /// <summary>Output only. The name of the installed plugin.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pluginName")]
        public virtual string PluginName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The applied policy reported by a managed Chrome browser. The policy can be applied at various scopes (machine,
    /// profile, extension).
    /// </summary>
    public class GoogleChromeManagementVersionsV1Policy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. A localized string with all the errors reported when trying to apply this policy, if any.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual string Error { get; set; }

        /// <summary>Output only. The name of the policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyName")]
        public virtual string PolicyName { get; set; }

        /// <summary>Output only. The source of the policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual string Source { get; set; }

        /// <summary>Output only. The value of the policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A profile reported on an installation of Chrome on a device with managed chrome browsers.</summary>
    public class GoogleChromeManagementVersionsV1Profile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The email of the user signed in to this profile, if any.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeSignedInUserEmail")]
        public virtual string ChromeSignedInUserEmail { get; set; }

        /// <summary>Output only. The list of extensions with applied extension policies.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionPolicies")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ExtensionPolicy> ExtensionPolicies { get; set; }

        /// <summary>Output only. The list of extensions installed for this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensions")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1Extension> Extensions { get; set; }

        /// <summary>Output only. A unique ID for this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        private string _lastPolicyFetchTimeRaw;

        private object _lastPolicyFetchTime;

        /// <summary>Output only. The time when the last request to fetch policies succeeded for this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastPolicyFetchTime")]
        public virtual string LastPolicyFetchTimeRaw
        {
            get => _lastPolicyFetchTimeRaw;
            set
            {
                _lastPolicyFetchTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastPolicyFetchTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastPolicyFetchTimeDateTimeOffset instead.")]
        public virtual object LastPolicyFetchTime
        {
            get => _lastPolicyFetchTime;
            set
            {
                _lastPolicyFetchTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastPolicyFetchTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastPolicyFetchTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastPolicyFetchTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastPolicyFetchTimeRaw);
            set => LastPolicyFetchTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _lastStatusReportTimeRaw;

        private object _lastStatusReportTime;

        /// <summary>Output only. The time when the last report was received from this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastStatusReportTime")]
        public virtual string LastStatusReportTimeRaw
        {
            get => _lastStatusReportTimeRaw;
            set
            {
                _lastStatusReportTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastStatusReportTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastStatusReportTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastStatusReportTimeDateTimeOffset instead.")]
        public virtual object LastStatusReportTime
        {
            get => _lastStatusReportTime;
            set
            {
                _lastStatusReportTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastStatusReportTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastStatusReportTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastStatusReportTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastStatusReportTimeRaw);
            set => LastStatusReportTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The name given to this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profileName")]
        public virtual string ProfileName { get; set; }

        /// <summary>Output only. The number of safe browsing warnings that were shown on this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("safeBrowsingWarnings")]
        public virtual System.Nullable<long> SafeBrowsingWarnings { get; set; }

        /// <summary>
        /// Output only. The number of safe browsing warnings that were clicked through on this profile.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("safeBrowsingWarningsClickThroughs")]
        public virtual System.Nullable<long> SafeBrowsingWarningsClickThroughs { get; set; }

        private string _safeBrowsingWarningsResetTimeRaw;

        private object _safeBrowsingWarningsResetTime;

        /// <summary>Output only. The last time the safe browsing warning info was reset to 0.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("safeBrowsingWarningsResetTime")]
        public virtual string SafeBrowsingWarningsResetTimeRaw
        {
            get => _safeBrowsingWarningsResetTimeRaw;
            set
            {
                _safeBrowsingWarningsResetTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _safeBrowsingWarningsResetTimeRaw = value;
            }
        }

        /// <summary>
        /// <seealso cref="object"/> representation of <see cref="SafeBrowsingWarningsResetTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use SafeBrowsingWarningsResetTimeDateTimeOffset instead.")]
        public virtual object SafeBrowsingWarningsResetTime
        {
            get => _safeBrowsingWarningsResetTime;
            set
            {
                _safeBrowsingWarningsResetTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _safeBrowsingWarningsResetTime = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="SafeBrowsingWarningsResetTimeRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? SafeBrowsingWarningsResetTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(SafeBrowsingWarningsResetTimeRaw);
            set => SafeBrowsingWarningsResetTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>Output only. The list of Chrome browser policies applied to this profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("userPolicies")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1Policy> UserPolicies { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Pub/Sub connector config.</summary>
    public class GoogleChromeManagementVersionsV1PubSubConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The reporting settings for the Pub/Sub config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingSettings")]
        public virtual GoogleChromeManagementVersionsV1ReportingSettings ReportingSettings { get; set; }

        /// <summary>
        /// Required. The full path to the topic to send the event to. Must be at most 1000 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("topicFullPath")]
        public virtual string TopicFullPath { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Pub/Sub XDR connector config.</summary>
    public class GoogleChromeManagementVersionsV1PubSubXdrConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The full path to the topic to send the event to. Must be at most 1000 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("topicFullPath")]
        public virtual string TopicFullPath { get; set; }

        /// <summary>Required. The XDR settings for the Pub/Sub XDR config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("xdrSettings")]
        public virtual GoogleChromeManagementVersionsV1XdrSettings XdrSettings { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for QueryContentTransfersBreakdowns.</summary>
    public class GoogleChromeManagementVersionsV1QueryContentTransfersBreakdownsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The content transfer breakdowns from the specified insight.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentTransfersBreakdowns")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ContentTransfersBreakdown> ContentTransfersBreakdowns { get; set; }

        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for QueryContentTransfers.</summary>
    public class GoogleChromeManagementVersionsV1QueryContentTransfersResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A collection of summaries for various content transfers metrics.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("summaries")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ContentTransfersSummary> Summaries { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for QueryUrlVisitsBreakdowns.</summary>
    public class GoogleChromeManagementVersionsV1QueryUrlVisitsBreakdownsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The URL visit breakdowns from the specified insight.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("urlVisitsBreakdowns")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1UrlVisitsBreakdown> UrlVisitsBreakdowns { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for QueryUrlVisits.</summary>
    public class GoogleChromeManagementVersionsV1QueryUrlVisitsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A collection of summaries for various URL visit metrics.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("summaries")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1UrlVisitsSummary> Summaries { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Reporting data of a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1ReportingData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Executable path of the installed Chrome browser. A valid path is included only in affiliated
        /// profiles.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("browserExecutablePath")]
        public virtual string BrowserExecutablePath { get; set; }

        /// <summary>Output only. Information of the extensions installed on the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionData")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ReportingDataExtensionData> ExtensionData { get; set; }

        /// <summary>Output only. Information of the policies applied on the extensions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionPolicyData")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ReportingDataExtensionPolicyData> ExtensionPolicyData { get; set; }

        /// <summary>
        /// Output only. Updated version of a browser, if it is different from the active browser version.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installedBrowserVersion")]
        public virtual string InstalledBrowserVersion { get; set; }

        /// <summary>Output only. Information of the policies applied on the profile.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyData")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ReportingDataPolicyData> PolicyData { get; set; }

        /// <summary>Output only. Path of the profile. A valid path is included only in affiliated profiles.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("profilePath")]
        public virtual string ProfilePath { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of conflicting policy applied on a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1ReportingDataConflictingPolicyData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Source of the policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual string Source { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of an extension installed on a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1ReportingDataExtensionData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Description of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Output only. ID of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionId")]
        public virtual string ExtensionId { get; set; }

        /// <summary>Output only. Type of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionType")]
        public virtual string ExtensionType { get; set; }

        /// <summary>Output only. The URL of the homepage of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("homepageUri")]
        public virtual string HomepageUri { get; set; }

        /// <summary>Output only. Installation type of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installationType")]
        public virtual string InstallationType { get; set; }

        /// <summary>Output only. Represents whether the user disabled the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isDisabled")]
        public virtual System.Nullable<bool> IsDisabled { get; set; }

        /// <summary>Output only. Represents whether the extension is from the webstore.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isWebstoreExtension")]
        public virtual System.Nullable<bool> IsWebstoreExtension { get; set; }

        /// <summary>Output only. Manifest version of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("manifestVersion")]
        public virtual System.Nullable<int> ManifestVersion { get; set; }

        /// <summary>Output only. Name of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. Permissions requested by the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("permissions")]
        public virtual System.Collections.Generic.IList<string> Permissions { get; set; }

        /// <summary>Output only. Version of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of the policies applied on an extension.</summary>
    public class GoogleChromeManagementVersionsV1ReportingDataExtensionPolicyData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. ID of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionId")]
        public virtual string ExtensionId { get; set; }

        /// <summary>Output only. Name of the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("extensionName")]
        public virtual string ExtensionName { get; set; }

        /// <summary>Output only. Information of the policies applied on the extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyData")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ReportingDataPolicyData> PolicyData { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Information of a policy applied on a Chrome browser profile.</summary>
    public class GoogleChromeManagementVersionsV1ReportingDataPolicyData : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Conflicting policy information.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("conflicts")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1ReportingDataConflictingPolicyData> Conflicts { get; set; }

        /// <summary>Output only. Error message of the policy, if any.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual string Error { get; set; }

        /// <summary>Output only. Name of the policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. Source of the policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual string Source { get; set; }

        /// <summary>Output only. Value of the policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Reporting settings for connector configs.</summary>
    public class GoogleChromeManagementVersionsV1ReportingSettings : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. The list of user and browser events that are enabled for this connector. An empty list disables
        /// all default events, and using `ALL_DEFAULT_EVENTS` will enable all default events.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabledDefaultEvents")]
        public virtual System.Collections.Generic.IList<string> EnabledDefaultEvents { get; set; }

        /// <summary>
        /// Optional. The list of device events that are enabled for this config. An empty list disables all device
        /// events, and using `ALL_DEVICE_EVENTS` will enable all device events.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabledDeviceEvents")]
        public virtual System.Collections.Generic.IList<string> EnabledDeviceEvents { get; set; }

        /// <summary>
        /// Optional. The list of opt-in events that are enabled for this config. An empty list disables all opt-in
        /// events, and using `ALL_OPT_IN_EVENTS` will enable all opt-in events.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabledOptInEvents")]
        public virtual System.Collections.Generic.IList<string> EnabledOptInEvents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request to revoke a token.</summary>
    public class GoogleChromeManagementVersionsV1RevokeEnrollmentTokenRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a SCEP Certificate Authority Connection.</summary>
    public class GoogleChromeManagementVersionsV1ScepCaConnection : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. A string that references the administrator-provided configuration for the certification
        /// authority service.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("caConnectionAdapterConfigReference")]
        public virtual string CaConnectionAdapterConfigReference { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a SCEP certificate provisioning profile.</summary>
    public class GoogleChromeManagementVersionsV1ScepProfile : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The certificate template name as defined by the admin on their on-prem infrastructure. The
        /// Certificate Authority uses this name to identify the certificate template.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificateTemplateName")]
        public virtual string CertificateTemplateName { get; set; }

        /// <summary>Output only. The country of the subject.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("country")]
        public virtual string Country { get; set; }

        /// <summary>Output only. The allowed key usages for certificate's key.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("keyUsages")]
        public virtual System.Collections.Generic.IList<string> KeyUsages { get; set; }

        /// <summary>Output only. The locality of the subject.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locality")]
        public virtual string Locality { get; set; }

        /// <summary>Output only. The name of the organization the subject belongs to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("organization")]
        public virtual string Organization { get; set; }

        /// <summary>Output only. The organizational units of the subject.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("organizationalUnits")]
        public virtual System.Collections.Generic.IList<string> OrganizationalUnits { get; set; }

        /// <summary>Output only. The state of the subject.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("state")]
        public virtual string State { get; set; }

        /// <summary>Output only. The subject alternative names.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subjectAltNames")]
        public virtual System.Collections.Generic.IList<GoogleChromeManagementVersionsV1SubjectAltName> SubjectAltNames { get; set; }

        /// <summary>Output only. The common name of the subject.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subjectCommonName")]
        public virtual string SubjectCommonName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Secure gateway connector config.</summary>
    public class GoogleChromeManagementVersionsV1SecureGatewayConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The enabled platforms for the secure gateway connector config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enabledPlatforms")]
        public virtual System.Collections.Generic.IList<string> EnabledPlatforms { get; set; }

        /// <summary>
        /// Required. The resource ID of the secure gateway connector config. Must be at most 256 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceId")]
        public virtual string ResourceId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for marking a certificate provisioning process as failed.</summary>
    public class GoogleChromeManagementVersionsV1SetFailureRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. A message describing the failure details. It is displayed on the ChromeOS client device.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("errorMessage")]
        public virtual string ErrorMessage { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for publishing a failure for a certificate provisioning process.</summary>
    public class GoogleChromeManagementVersionsV1SetFailureResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Metadata for the long-running operation returned by signData.</summary>
    public class GoogleChromeManagementVersionsV1SignDataMetadata : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _startTimeRaw;

        private object _startTime;

        /// <summary>Output only. Start time of the SignData operation.</summary>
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
    /// Request message for requesting a signature from the client that initated a certificate provisioning process.
    /// </summary>
    public class GoogleChromeManagementVersionsV1SignDataRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The data that the client was asked to sign.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signData")]
        public virtual string SignData { get; set; }

        /// <summary>
        /// Required. The signature algorithm that the adapter expects the client and backend components to use when
        /// processing `sign_data`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("signatureAlgorithm")]
        public virtual string SignatureAlgorithm { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Response message for requesting a signature from the client that initated a certificate provisioning process.
    /// </summary>
    public class GoogleChromeManagementVersionsV1SignDataResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The certificate provisioning process. The signature generated by the client will be available
        /// in the `signature` field of `CertificateProvisioningProcess`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificateProvisioningProcess")]
        public virtual GoogleChromeManagementVersionsV1CertificateProvisioningProcess CertificateProvisioningProcess { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Splunk connector config.</summary>
    public class GoogleChromeManagementVersionsV1SplunkConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. Input only. The data input's HTTP Event Collector token to use as an Authorization header. Must be
        /// at most 50 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hecToken")]
        public virtual string HecToken { get; set; }

        /// <summary>
        /// Required. Host to identify the customer specific server to receive the events. Must be at most 256
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("host")]
        public virtual string Host { get; set; }

        /// <summary>Optional. The port number to use. If not set, the default Splunk port is used.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("portNumber")]
        public virtual System.Nullable<int> PortNumber { get; set; }

        /// <summary>Required. The reporting settings for the Splunk config.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingSettings")]
        public virtual GoogleChromeManagementVersionsV1ReportingSettings ReportingSettings { get; set; }

        /// <summary>
        /// Optional. Optional source name to override the default one set in the Splunk admin console. Must be at most
        /// 100 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("source")]
        public virtual string Source { get; set; }

        /// <summary>Optional. Whether to use an unsecure HTTP scheme. Defaults to false (HTTPS).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unsecureScheme")]
        public virtual System.Nullable<bool> UnsecureScheme { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Describes a subject alternative name.</summary>
    public class GoogleChromeManagementVersionsV1SubjectAltName : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. The type of the SubjectAltName extension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>Output only. The value of the subject alternative name with respect to the `type`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Singleton resource representing the subscription and license information for a given customer.
    /// </summary>
    public class GoogleChromeManagementVersionsV1SubscriptionInfo : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Output only. Details for Chrome Enterprise Upgrade Annual SKU.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromeEnterpriseUpgradeAnnual")]
        public virtual GoogleChromeManagementVersionsV1AnnualSubscriptionInfo ChromeEnterpriseUpgradeAnnual { get; set; }

        /// <summary>Output only. Details for Chrome Ent/Edu Upgrade Perpetual SKU.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("chromePerpetualUpgrade")]
        public virtual GoogleChromeManagementVersionsV1PerpetualLicenseInfo ChromePerpetualUpgrade { get; set; }

        /// <summary>Output only. Details for Kiosk &amp; Signage Upgrade Annual SKU.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("kioskSignageUpgradeAnnual")]
        public virtual GoogleChromeManagementVersionsV1AnnualSubscriptionInfo KioskSignageUpgradeAnnual { get; set; }

        /// <summary>
        /// Identifier. The resource name of the customer subscription info. Format:
        /// customers/{customer}/subscriptionInfo
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A representation of non-Google (third party) user that is associated with a managed Chrome profile.
    /// </summary>
    public class GoogleChromeManagementVersionsV1ThirdPartyProfileUser : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Identifier. Format: customers/{customer_id}/thirdPartyProfileUsers/{third_party_profile_user_id}
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Output only. The ID of the organizational unit assigned to the user.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("orgUnitId")]
        public virtual string OrgUnitId { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Request message for uploading an issued certificate for a certificate provisioning process.</summary>
    public class GoogleChromeManagementVersionsV1UploadCertificateRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The issued certificate in PEM format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificatePem")]
        public virtual string CertificatePem { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for publishing an issued certificate for a certificate provisioning process.</summary>
    public class GoogleChromeManagementVersionsV1UploadCertificateResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A URL visits summary for a given breakdown dimension.</summary>
    public class GoogleChromeManagementVersionsV1UrlVisitsBreakdown : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The event domain of the URL visits.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventDomain")]
        public virtual string EventDomain { get; set; }

        /// <summary>The summary of URL visits for the breakdown dimension.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("summary")]
        public virtual GoogleChromeManagementVersionsV1UrlVisitsSummary Summary { get; set; }

        /// <summary>The user that visited the URL.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("user")]
        public virtual string User { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Summary of URL visits for a given metric.</summary>
    public class GoogleChromeManagementVersionsV1UrlVisitsSummary : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The count of the URL visits metric.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("count")]
        public virtual System.Nullable<long> Count { get; set; }

        /// <summary>The type of URL visits metric.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("metric")]
        public virtual string Metric { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>XDR settings for connector configs.</summary>
    public class GoogleChromeManagementVersionsV1XdrSettings : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. Whether to enable all XDR events.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("enableAllXdrEvents")]
        public virtual System.Nullable<bool> EnableAllXdrEvents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The request message for Operations.CancelOperation.</summary>
    public class GoogleLongrunningCancelOperationRequest : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The response message for Operations.ListOperations.</summary>
    public class GoogleLongrunningListOperationsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The standard List next-page token.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>A list of operations that matches the specified filter in the request.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("operations")]
        public virtual System.Collections.Generic.IList<GoogleLongrunningOperation> Operations { get; set; }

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

    /// <summary>This resource represents a long-running operation that is the result of a network API call.</summary>
    public class GoogleLongrunningOperation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// If the value is `false`, it means the operation is still in progress. If `true`, the operation is completed,
        /// and either `error` or `response` is available.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("done")]
        public virtual System.Nullable<bool> Done { get; set; }

        /// <summary>The error result of the operation in case of failure or cancellation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("error")]
        public virtual GoogleRpcStatus Error { get; set; }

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
    /// A generic empty message that you can re-use to avoid defining duplicated empty messages in your APIs. A typical
    /// example is to use it as the request or the response type of an API method. For instance: service Foo { rpc
    /// Bar(google.protobuf.Empty) returns (google.protobuf.Empty); }
    /// </summary>
    public class GoogleProtobufEmpty : Google.Apis.Requests.IDirectResponseSchema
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
    public class GoogleRpcStatus : Google.Apis.Requests.IDirectResponseSchema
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
}
