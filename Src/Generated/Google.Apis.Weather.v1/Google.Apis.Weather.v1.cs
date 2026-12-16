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

namespace Google.Apis.Weather.v1
{
    /// <summary>The Weather Service.</summary>
    public class WeatherService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "v1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public WeatherService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public WeatherService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            CurrentConditions = new CurrentConditionsResource(this);
            Forecast = new ForecastResource(this);
            History = new HistoryResource(this);
            MapTypes = new MapTypesResource(this);
            PublicAlerts = new PublicAlertsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://weather.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://weather.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "weather";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Weather API.</summary>
        public class Scope
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public static string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Weather API.</summary>
        public static class ScopeConstants
        {
            /// <summary>
            /// See, edit, configure, and delete your Google Cloud data and see the email address for your Google
            /// Account.
            /// </summary>
            public const string CloudPlatform = "https://www.googleapis.com/auth/cloud-platform";
        }

        /// <summary>Gets the CurrentConditions resource.</summary>
        public virtual CurrentConditionsResource CurrentConditions { get; }

        /// <summary>Gets the Forecast resource.</summary>
        public virtual ForecastResource Forecast { get; }

        /// <summary>Gets the History resource.</summary>
        public virtual HistoryResource History { get; }

        /// <summary>Gets the MapTypes resource.</summary>
        public virtual MapTypesResource MapTypes { get; }

        /// <summary>Gets the PublicAlerts resource.</summary>
        public virtual PublicAlertsResource PublicAlerts { get; }
    }

    /// <summary>A base abstract class for Weather requests.</summary>
    public abstract class WeatherBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new WeatherBaseServiceRequest instance.</summary>
        protected WeatherBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes Weather parameter list.</summary>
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

    /// <summary>The "currentConditions" collection of methods.</summary>
    public class CurrentConditionsResource
    {
        private const string Resource = "currentConditions";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public CurrentConditionsResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
        }

        /// <summary>Returns the current weather conditions at a given location.</summary>
        public virtual LookupRequest Lookup()
        {
            return new LookupRequest(this.service);
        }

        /// <summary>Returns the current weather conditions at a given location.</summary>
        public class LookupRequest : WeatherBaseServiceRequest<Google.Apis.Weather.v1.Data.LookupCurrentConditionsResponse>
        {
            /// <summary>Constructs a new Lookup request.</summary>
            public LookupRequest(Google.Apis.Services.IClientService service) : base(service)
            {
                InitParameters();
            }

            /// <summary>
            /// Optional. Allows the client to choose the language for the response. If data cannot be provided for that
            /// language, the API uses the closest match. Allowed values rely on the IETF BCP-47 standard. The default
            /// value is "en".
            /// </summary>
            [Google.Apis.Util.RequestParameterAttribute("languageCode", Google.Apis.Util.RequestParameterType.Query)]
            public virtual string LanguageCode { get; set; }

            /// <summary>The latitude in degrees. It must be in the range [-90.0, +90.0].</summary>
            [Google.Apis.Util.RequestParameterAttribute("location.latitude", Google.Apis.Util.RequestParameterType.Query)]
            public virtual System.Nullable<double> LocationLatitude { get; set; }

            /// <summary>The longitude in degrees. It must be in the range [-180.0, +180.0].</summary>
            [Google.Apis.Util.RequestParameterAttribute("location.longitude", Google.Apis.Util.RequestParameterType.Query)]
            public virtual System.Nullable<double> LocationLongitude { get; set; }

            /// <summary>
            /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
            /// weather conditions will be in the metric system (default = METRIC).
            /// </summary>
            [Google.Apis.Util.RequestParameterAttribute("unitsSystem", Google.Apis.Util.RequestParameterType.Query)]
            public virtual System.Nullable<UnitsSystemEnum> UnitsSystem { get; set; }

            /// <summary>
            /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
            /// weather conditions will be in the metric system (default = METRIC).
            /// </summary>
            public enum UnitsSystemEnum
            {
                /// <summary>The units system is unspecified.</summary>
                [Google.Apis.Util.StringValueAttribute("UNITS_SYSTEM_UNSPECIFIED")]
                UNITSSYSTEMUNSPECIFIED = 0,

                /// <summary>The imperial units system (e.g. Fahrenheit, miles, etc).</summary>
                [Google.Apis.Util.StringValueAttribute("IMPERIAL")]
                IMPERIAL = 1,

                /// <summary>The metric units system (e.g. Celsius, kilometers, etc).</summary>
                [Google.Apis.Util.StringValueAttribute("METRIC")]
                METRIC = 2,
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "lookup";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "v1/currentConditions:lookup";

            /// <summary>Initializes Lookup parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                RequestParameters.Add("languageCode", new Google.Apis.Discovery.Parameter
                {
                    Name = "languageCode",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null,
                });
                RequestParameters.Add("location.latitude", new Google.Apis.Discovery.Parameter
                {
                    Name = "location.latitude",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null,
                });
                RequestParameters.Add("location.longitude", new Google.Apis.Discovery.Parameter
                {
                    Name = "location.longitude",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null,
                });
                RequestParameters.Add("unitsSystem", new Google.Apis.Discovery.Parameter
                {
                    Name = "unitsSystem",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null,
                });
            }
        }
    }

    /// <summary>The "forecast" collection of methods.</summary>
    public class ForecastResource
    {
        private const string Resource = "forecast";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public ForecastResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
            Days = new DaysResource(service);
            Hours = new HoursResource(service);
            Minutes = new MinutesResource(service);
        }

        /// <summary>Gets the Days resource.</summary>
        public virtual DaysResource Days { get; }

        /// <summary>The "days" collection of methods.</summary>
        public class DaysResource
        {
            private const string Resource = "days";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public DaysResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Returns up to 10 days of daily forecasts at a given location, starting from the current day.
            /// </summary>
            public virtual LookupRequest Lookup()
            {
                return new LookupRequest(this.service);
            }

            /// <summary>
            /// Returns up to 10 days of daily forecasts at a given location, starting from the current day.
            /// </summary>
            public class LookupRequest : WeatherBaseServiceRequest<Google.Apis.Weather.v1.Data.LookupForecastDaysResponse>
            {
                /// <summary>Constructs a new Lookup request.</summary>
                public LookupRequest(Google.Apis.Services.IClientService service) : base(service)
                {
                    InitParameters();
                }

                /// <summary>
                /// Optional. Limits the amount of total days to fetch starting from the current day - a value from 1 to
                /// 10 (inclusive). The default value is the maximum allowed value of 10.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("days", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> Days { get; set; }

                /// <summary>
                /// Optional. Allows the client to choose the language for the response. If data cannot be provided for
                /// that language, the API uses the closest match. Allowed values rely on the IETF BCP-47 standard. The
                /// default value is "en".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("languageCode", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string LanguageCode { get; set; }

                /// <summary>The latitude in degrees. It must be in the range [-90.0, +90.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.latitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLatitude { get; set; }

                /// <summary>The longitude in degrees. It must be in the range [-180.0, +180.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.longitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLongitude { get; set; }

                /// <summary>
                /// Optional. The maximum number of daily forecast records to return per page - a value from 1 to 10
                /// (inclusive). The default value is 5.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token received from a previous request. It is used to retrieve the subsequent page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("unitsSystem", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<UnitsSystemEnum> UnitsSystem { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                public enum UnitsSystemEnum
                {
                    /// <summary>The units system is unspecified.</summary>
                    [Google.Apis.Util.StringValueAttribute("UNITS_SYSTEM_UNSPECIFIED")]
                    UNITSSYSTEMUNSPECIFIED = 0,

                    /// <summary>The imperial units system (e.g. Fahrenheit, miles, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("IMPERIAL")]
                    IMPERIAL = 1,

                    /// <summary>The metric units system (e.g. Celsius, kilometers, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("METRIC")]
                    METRIC = 2,
                }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "lookup";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/forecast/days:lookup";

                /// <summary>Initializes Lookup parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("days", new Google.Apis.Discovery.Parameter
                    {
                        Name = "days",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("languageCode", new Google.Apis.Discovery.Parameter
                    {
                        Name = "languageCode",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("location.latitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.latitude",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("location.longitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.longitude",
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
                    RequestParameters.Add("unitsSystem", new Google.Apis.Discovery.Parameter
                    {
                        Name = "unitsSystem",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }

        /// <summary>Gets the Hours resource.</summary>
        public virtual HoursResource Hours { get; }

        /// <summary>The "hours" collection of methods.</summary>
        public class HoursResource
        {
            private const string Resource = "hours";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public HoursResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Returns up to 240 hours of hourly forecasts at a given location, starting from the current hour.
            /// **Note:** For locations in Japan and South Korea, the maximum available hourly forecast horizon is 72
            /// hours (3 days).
            /// </summary>
            public virtual LookupRequest Lookup()
            {
                return new LookupRequest(this.service);
            }

            /// <summary>
            /// Returns up to 240 hours of hourly forecasts at a given location, starting from the current hour.
            /// **Note:** For locations in Japan and South Korea, the maximum available hourly forecast horizon is 72
            /// hours (3 days).
            /// </summary>
            public class LookupRequest : WeatherBaseServiceRequest<Google.Apis.Weather.v1.Data.LookupForecastHoursResponse>
            {
                /// <summary>Constructs a new Lookup request.</summary>
                public LookupRequest(Google.Apis.Services.IClientService service) : base(service)
                {
                    InitParameters();
                }

                /// <summary>
                /// Optional. Limits the amount of total hours to fetch starting from the current hour - a value from 1
                /// to 240 (inclusive). The default is the maximum allowed value of 240.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("hours", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> Hours { get; set; }

                /// <summary>
                /// Optional. Allows the client to choose the language for the response. If data cannot be provided for
                /// that language, the API uses the closest match. Allowed values rely on the IETF BCP-47 standard. The
                /// default value is "en".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("languageCode", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string LanguageCode { get; set; }

                /// <summary>The latitude in degrees. It must be in the range [-90.0, +90.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.latitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLatitude { get; set; }

                /// <summary>The longitude in degrees. It must be in the range [-180.0, +180.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.longitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLongitude { get; set; }

                /// <summary>
                /// Optional. The maximum number of hourly forecast records to return per page - a value from 1 to 24
                /// (inclusive). The default is the maximum allowed value of 24.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token received from a previous request. It is used to retrieve the subsequent page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("unitsSystem", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<UnitsSystemEnum> UnitsSystem { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                public enum UnitsSystemEnum
                {
                    /// <summary>The units system is unspecified.</summary>
                    [Google.Apis.Util.StringValueAttribute("UNITS_SYSTEM_UNSPECIFIED")]
                    UNITSSYSTEMUNSPECIFIED = 0,

                    /// <summary>The imperial units system (e.g. Fahrenheit, miles, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("IMPERIAL")]
                    IMPERIAL = 1,

                    /// <summary>The metric units system (e.g. Celsius, kilometers, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("METRIC")]
                    METRIC = 2,
                }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "lookup";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/forecast/hours:lookup";

                /// <summary>Initializes Lookup parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("hours", new Google.Apis.Discovery.Parameter
                    {
                        Name = "hours",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("languageCode", new Google.Apis.Discovery.Parameter
                    {
                        Name = "languageCode",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("location.latitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.latitude",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("location.longitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.longitude",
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
                    RequestParameters.Add("unitsSystem", new Google.Apis.Discovery.Parameter
                    {
                        Name = "unitsSystem",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }

        /// <summary>Gets the Minutes resource.</summary>
        public virtual MinutesResource Minutes { get; }

        /// <summary>The "minutes" collection of methods.</summary>
        public class MinutesResource
        {
            private const string Resource = "minutes";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public MinutesResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>Returns minute-level precipitation nowcast events for up to 6 hours.</summary>
            public virtual LookupRequest Lookup()
            {
                return new LookupRequest(this.service);
            }

            /// <summary>Returns minute-level precipitation nowcast events for up to 6 hours.</summary>
            public class LookupRequest : WeatherBaseServiceRequest<Google.Apis.Weather.v1.Data.LookupForecastMinutesResponse>
            {
                /// <summary>Constructs a new Lookup request.</summary>
                public LookupRequest(Google.Apis.Services.IClientService service) : base(service)
                {
                    InitParameters();
                }

                /// <summary>The latitude in degrees. It must be in the range [-90.0, +90.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.latitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLatitude { get; set; }

                /// <summary>The longitude in degrees. It must be in the range [-180.0, +180.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.longitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLongitude { get; set; }

                /// <summary>Optional. The maximum number of forecast records to return per page.</summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token received from a previous request. It is used to retrieve the subsequent page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("unitsSystem", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<UnitsSystemEnum> UnitsSystem { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                public enum UnitsSystemEnum
                {
                    /// <summary>The units system is unspecified.</summary>
                    [Google.Apis.Util.StringValueAttribute("UNITS_SYSTEM_UNSPECIFIED")]
                    UNITSSYSTEMUNSPECIFIED = 0,

                    /// <summary>The imperial units system (e.g. Fahrenheit, miles, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("IMPERIAL")]
                    IMPERIAL = 1,

                    /// <summary>The metric units system (e.g. Celsius, kilometers, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("METRIC")]
                    METRIC = 2,
                }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "lookup";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/forecast/minutes:lookup";

                /// <summary>Initializes Lookup parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("location.latitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.latitude",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("location.longitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.longitude",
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
                    RequestParameters.Add("unitsSystem", new Google.Apis.Discovery.Parameter
                    {
                        Name = "unitsSystem",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }
    }

    /// <summary>The "history" collection of methods.</summary>
    public class HistoryResource
    {
        private const string Resource = "history";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public HistoryResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
            Hours = new HoursResource(service);
        }

        /// <summary>Gets the Hours resource.</summary>
        public virtual HoursResource Hours { get; }

        /// <summary>The "hours" collection of methods.</summary>
        public class HoursResource
        {
            private const string Resource = "hours";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public HoursResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Returns up to 24 hours of hourly historical weather data at a given location, starting from the last
            /// hour.
            /// </summary>
            public virtual LookupRequest Lookup()
            {
                return new LookupRequest(this.service);
            }

            /// <summary>
            /// Returns up to 24 hours of hourly historical weather data at a given location, starting from the last
            /// hour.
            /// </summary>
            public class LookupRequest : WeatherBaseServiceRequest<Google.Apis.Weather.v1.Data.LookupHistoryHoursResponse>
            {
                /// <summary>Constructs a new Lookup request.</summary>
                public LookupRequest(Google.Apis.Services.IClientService service) : base(service)
                {
                    InitParameters();
                }

                /// <summary>
                /// Optional. Limits the amount of total hours to fetch starting from the last hour - a from 1 to 24
                /// (inclusive). The default is the maximum allowed value of 24.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("hours", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> Hours { get; set; }

                /// <summary>
                /// Optional. Allows the client to choose the language for the response. If data cannot be provided for
                /// that language, the API uses the closest match. Allowed values rely on the IETF BCP-47 standard. The
                /// default value is "en".
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("languageCode", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string LanguageCode { get; set; }

                /// <summary>The latitude in degrees. It must be in the range [-90.0, +90.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.latitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLatitude { get; set; }

                /// <summary>The longitude in degrees. It must be in the range [-180.0, +180.0].</summary>
                [Google.Apis.Util.RequestParameterAttribute("location.longitude", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<double> LocationLongitude { get; set; }

                /// <summary>
                /// Optional. The maximum number of hourly historical records to return per page - a value from 1 to 24
                /// (inclusive). The default is the maximum allowed value of 24.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// Optional. A page token received from a previous request. It is used to retrieve the subsequent page.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("unitsSystem", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<UnitsSystemEnum> UnitsSystem { get; set; }

                /// <summary>
                /// Optional. The units system to use for the returned weather conditions. If not provided, the returned
                /// weather conditions will be in the metric system (default = METRIC).
                /// </summary>
                public enum UnitsSystemEnum
                {
                    /// <summary>The units system is unspecified.</summary>
                    [Google.Apis.Util.StringValueAttribute("UNITS_SYSTEM_UNSPECIFIED")]
                    UNITSSYSTEMUNSPECIFIED = 0,

                    /// <summary>The imperial units system (e.g. Fahrenheit, miles, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("IMPERIAL")]
                    IMPERIAL = 1,

                    /// <summary>The metric units system (e.g. Celsius, kilometers, etc).</summary>
                    [Google.Apis.Util.StringValueAttribute("METRIC")]
                    METRIC = 2,
                }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "lookup";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/history/hours:lookup";

                /// <summary>Initializes Lookup parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("hours", new Google.Apis.Discovery.Parameter
                    {
                        Name = "hours",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("languageCode", new Google.Apis.Discovery.Parameter
                    {
                        Name = "languageCode",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("location.latitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.latitude",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("location.longitude", new Google.Apis.Discovery.Parameter
                    {
                        Name = "location.longitude",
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
                    RequestParameters.Add("unitsSystem", new Google.Apis.Discovery.Parameter
                    {
                        Name = "unitsSystem",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }
    }

    /// <summary>The "mapTypes" collection of methods.</summary>
    public class MapTypesResource
    {
        private const string Resource = "mapTypes";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public MapTypesResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
            MapTiles = new MapTilesResource(service);
        }

        /// <summary>Gets the MapTiles resource.</summary>
        public virtual MapTilesResource MapTiles { get; }

        /// <summary>The "mapTiles" collection of methods.</summary>
        public class MapTilesResource
        {
            private const string Resource = "mapTiles";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public MapTilesResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>Returns weather maps for a given location.</summary>
            /// <param name="mapType">
            /// Required. The type of the weather map. Defines the weather event that the map will graphically
            /// represent.
            /// </param>
            /// <param name="zoom">
            /// Required. The map's zoom level. Defines how large or small the contents of a map appear in a map view.
            /// Zoom level 0 is the entire world in a single tile. Zoom level 1 is the entire world in 4 tiles. Zoom
            /// level 2 is the entire world in 16 tiles. Zoom level 16 is the entire world in 65,536 tiles. Allowed
            /// values: 0-16
            /// </param>
            /// <param name="x">
            /// Required. Defines the east-west point in the requested tile. Must be non-negative.
            /// </param>
            /// <param name="y">
            /// Required. Defines the north-south point in the requested tile. Must be non-negative.
            /// </param>
            public virtual LookupMapTileRequest LookupMapTile(LookupMapTileRequest.MapTypeEnum mapType, int zoom, int x, int y)
            {
                return new LookupMapTileRequest(this.service, mapType, zoom, x, y);
            }

            /// <summary>Returns weather maps for a given location.</summary>
            public class LookupMapTileRequest : WeatherBaseServiceRequest<Google.Apis.Weather.v1.Data.HttpBody>
            {
                /// <summary>Constructs a new LookupMapTile request.</summary>
                public LookupMapTileRequest(Google.Apis.Services.IClientService service, MapTypeEnum mapType, int zoom, int x, int y) : base(service)
                {
                    MapType = mapType;
                    Zoom = zoom;
                    X = x;
                    Y = y;
                    InitParameters();
                }

                /// <summary>
                /// Required. The type of the weather map. Defines the weather event that the map will graphically
                /// represent.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("mapType", Google.Apis.Util.RequestParameterType.Path)]
                public virtual MapTypeEnum MapType { get; private set; }

                /// <summary>
                /// Required. The type of the weather map. Defines the weather event that the map will graphically
                /// represent.
                /// </summary>
                public enum MapTypeEnum
                {
                    /// <summary>The default value. Ignores the value if passed as a parameter.</summary>
                    [Google.Apis.Util.StringValueAttribute("MAP_TYPE_UNSPECIFIED")]
                    MAPTYPEUNSPECIFIED = 0,

                    /// <summary>Represents a US precipitation map.</summary>
                    [Google.Apis.Util.StringValueAttribute("US_PRECIPITATION")]
                    USPRECIPITATION = 1,

                    /// <summary>Represents an EU precipitation map.</summary>
                    [Google.Apis.Util.StringValueAttribute("EU_PRECIPITATION")]
                    EUPRECIPITATION = 2,

                    /// <summary>Deprecated: Use `US_PRECIPITATION` instead.</summary>
                    [Google.Apis.Util.StringValueAttribute("US_PRECIPITATION_CURRENT")]
                    USPRECIPITATIONCURRENT = 3,

                    /// <summary>Deprecated: Use `EU_PRECIPITATION` instead.</summary>
                    [Google.Apis.Util.StringValueAttribute("EU_PRECIPITATION_CURRENT")]
                    EUPRECIPITATIONCURRENT = 4,

                    /// <summary>Represents a global precipitation map.</summary>
                    [Google.Apis.Util.StringValueAttribute("GLOBAL_PRECIPITATION")]
                    GLOBALPRECIPITATION = 5,
                }

                /// <summary>
                /// Required. The map's zoom level. Defines how large or small the contents of a map appear in a map
                /// view. Zoom level 0 is the entire world in a single tile. Zoom level 1 is the entire world in 4
                /// tiles. Zoom level 2 is the entire world in 16 tiles. Zoom level 16 is the entire world in 65,536
                /// tiles. Allowed values: 0-16
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("zoom", Google.Apis.Util.RequestParameterType.Path)]
                public virtual int Zoom { get; private set; }

                /// <summary>
                /// Required. Defines the east-west point in the requested tile. Must be non-negative.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("x", Google.Apis.Util.RequestParameterType.Path)]
                public virtual int X { get; private set; }

                /// <summary>
                /// Required. Defines the north-south point in the requested tile. Must be non-negative.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("y", Google.Apis.Util.RequestParameterType.Path)]
                public virtual int Y { get; private set; }

                private object _forecastTime;

                /// <summary>
                /// String representation of <see cref="ForecastTimeDateTimeOffset"/>, formatted for inclusion in the
                /// HTTP request.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("forecastTime", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string ForecastTimeRaw { get; private set; }

                /// <summary><seealso cref="object"/> representation of <see cref="ForecastTimeRaw"/>.</summary>
                [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ForecastTimeDateTimeOffset instead.")]
                public virtual object ForecastTime
                {
                    get => _forecastTime;
                    set
                    {
                        ForecastTimeRaw = Google.Apis.Util.Utilities.ConvertToString(value);
                        _forecastTime = value;
                    }
                }

                public virtual System.DateTimeOffset? ForecastTimeDateTimeOffset
                {
                    get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ForecastTimeRaw);
                    set
                    {
                        ForecastTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
                        _forecastTime = value;
                    }
                }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "lookupMapTile";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "v1/mapTypes/{mapType}/mapTiles/{zoom}/{x}/{y}";

                /// <summary>Initializes LookupMapTile parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("mapType", new Google.Apis.Discovery.Parameter
                    {
                        Name = "mapType",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("zoom", new Google.Apis.Discovery.Parameter
                    {
                        Name = "zoom",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("x", new Google.Apis.Discovery.Parameter
                    {
                        Name = "x",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("y", new Google.Apis.Discovery.Parameter
                    {
                        Name = "y",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = null,
                    });
                    RequestParameters.Add("forecastTime", new Google.Apis.Discovery.Parameter
                    {
                        Name = "forecastTime",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }
        }
    }

    /// <summary>The "publicAlerts" collection of methods.</summary>
    public class PublicAlertsResource
    {
        private const string Resource = "publicAlerts";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public PublicAlertsResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
        }

        /// <summary>Returns public weather alerts for a given location.</summary>
        public virtual LookupRequest Lookup()
        {
            return new LookupRequest(this.service);
        }

        /// <summary>Returns public weather alerts for a given location.</summary>
        public class LookupRequest : WeatherBaseServiceRequest<Google.Apis.Weather.v1.Data.LookupPublicAlertsResponse>
        {
            /// <summary>Constructs a new Lookup request.</summary>
            public LookupRequest(Google.Apis.Services.IClientService service) : base(service)
            {
                InitParameters();
            }

            /// <summary>
            /// Optional. Allows the client to choose the language for the response. If data cannot be provided for that
            /// language, the API uses the closest match. Allowed values rely on the IETF BCP-47 standard. The default
            /// value is "en".
            /// </summary>
            [Google.Apis.Util.RequestParameterAttribute("languageCode", Google.Apis.Util.RequestParameterType.Query)]
            public virtual string LanguageCode { get; set; }

            /// <summary>The latitude in degrees. It must be in the range [-90.0, +90.0].</summary>
            [Google.Apis.Util.RequestParameterAttribute("location.latitude", Google.Apis.Util.RequestParameterType.Query)]
            public virtual System.Nullable<double> LocationLatitude { get; set; }

            /// <summary>The longitude in degrees. It must be in the range [-180.0, +180.0].</summary>
            [Google.Apis.Util.RequestParameterAttribute("location.longitude", Google.Apis.Util.RequestParameterType.Query)]
            public virtual System.Nullable<double> LocationLongitude { get; set; }

            /// <summary>Optional. The maximum number of public weather alert records to return per page.</summary>
            [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
            public virtual System.Nullable<int> PageSize { get; set; }

            /// <summary>
            /// Optional. A page token received from a previous `LookupPublicAlerts` call. Provide this to retrieve the
            /// subsequent page. When paginating, all other parameters provided to `LookupPublicAlerts` must match the
            /// call that provided the page token.
            /// </summary>
            [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
            public virtual string PageToken { get; set; }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "lookup";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "v1/publicAlerts:lookup";

            /// <summary>Initializes Lookup parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                RequestParameters.Add("languageCode", new Google.Apis.Discovery.Parameter
                {
                    Name = "languageCode",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null,
                });
                RequestParameters.Add("location.latitude", new Google.Apis.Discovery.Parameter
                {
                    Name = "location.latitude",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null,
                });
                RequestParameters.Add("location.longitude", new Google.Apis.Discovery.Parameter
                {
                    Name = "location.longitude",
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
namespace Google.Apis.Weather.v1.Data
{
    /// <summary>Represents the atmospheric air pressure conditions.</summary>
    public class AirPressure : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The mean sea level air pressure in millibars.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("meanSeaLevelMillibars")]
        public virtual System.Nullable<float> MeanSeaLevelMillibars { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a set of changes in the current conditions over the last 24 hours.</summary>
    public class CurrentConditionsHistory : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The maximum (high) temperature in the past 24 hours.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxTemperature")]
        public virtual Temperature MaxTemperature { get; set; }

        /// <summary>The minimum (low) temperature in the past 24 hours.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minTemperature")]
        public virtual Temperature MinTemperature { get; set; }

        /// <summary>
        /// The total liquid water equivalent of all precipitation (rain, snow, ice, etc.) that is predicted to fall
        /// over a period of time. Note: QPF is an abbreviation for Quantitative Precipitation Forecast (please see the
        /// QuantitativePrecipitationForecast definition for more details).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("qpf")]
        public virtual QuantitativePrecipitationForecast Qpf { get; set; }

        /// <summary>
        /// The amount of snow that is predicted to fall over a period of time, assuming no melting or compaction. Note:
        /// This is the actual snow amount, not its liquid water equivalent. QPF is an abbreviation for Quantitative
        /// Precipitation Forecast (please see the QuantitativePrecipitationForecast definition for more details).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("snowQpf")]
        public virtual QuantitativePrecipitationForecast SnowQpf { get; set; }

        /// <summary>The current temperature minus the temperature 24 hours ago.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("temperatureChange")]
        public virtual Temperature TemperatureChange { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a link to a data source.</summary>
    public class DataSource : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The URL of the authority's website.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("authorityUri")]
        public virtual string AuthorityUri { get; set; }

        /// <summary>
        /// Official publisher name. Please note that while this field should be localized, it is not guaranteed that it
        /// will be.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>Optional. The publisher of the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("publisher")]
        public virtual string Publisher { get; set; }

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

    /// <summary>
    /// Represents civil time (or occasionally physical time). This type can represent a civil time in one of a few
    /// possible ways: * When utc_offset is set and time_zone is unset: a civil time on a calendar day with a particular
    /// offset from UTC. * When time_zone is set and utc_offset is unset: a civil time on a calendar day in a particular
    /// time zone. * When neither time_zone nor utc_offset is set: a civil time on a calendar day in local time. The
    /// date is relative to the Proleptic Gregorian Calendar. If year, month, or day are 0, the DateTime is considered
    /// not to have a specific year, month, or day respectively. This type may also be used to represent a physical time
    /// if all the date and time fields are set and either case of the `time_offset` oneof is set. Consider using
    /// `Timestamp` message for physical time instead. If your use case also would like to store the user's timezone,
    /// that can be done in another field. This type is more flexible than some applications may want. Make sure to
    /// document and validate your application's limitations.
    /// </summary>
    public class DateTime : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Optional. Day of month. Must be from 1 to 31 and valid for the year and month, or 0 if specifying a datetime
        /// without a day.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("day")]
        public virtual System.Nullable<int> Day { get; set; }

        /// <summary>
        /// Optional. Hours of day in 24 hour format. Should be from 0 to 23, defaults to 0 (midnight). An API may
        /// choose to allow the value "24:00:00" for scenarios like business closing time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("hours")]
        public virtual System.Nullable<int> Hours { get; set; }

        /// <summary>Optional. Minutes of hour of day. Must be from 0 to 59, defaults to 0.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minutes")]
        public virtual System.Nullable<int> Minutes { get; set; }

        /// <summary>
        /// Optional. Month of year. Must be from 1 to 12, or 0 if specifying a datetime without a month.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("month")]
        public virtual System.Nullable<int> Month { get; set; }

        /// <summary>
        /// Optional. Fractions of seconds in nanoseconds. Must be from 0 to 999,999,999, defaults to 0.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nanos")]
        public virtual System.Nullable<int> Nanos { get; set; }

        /// <summary>
        /// Optional. Seconds of minutes of the time. Must normally be from 0 to 59, defaults to 0. An API may allow the
        /// value 60 if it allows leap-seconds.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("seconds")]
        public virtual System.Nullable<int> Seconds { get; set; }

        /// <summary>Time zone.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual TimeZone TimeZone { get; set; }

        /// <summary>
        /// UTC offset. Must be whole seconds, between -18 hours and +18 hours. For example, a UTC offset of -4:00 would
        /// be represented as { seconds: -14400 }.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("utcOffset")]
        public virtual object UtcOffset { get; set; }

        /// <summary>
        /// Optional. Year of date. Must be from 1 to 9999, or 0 if specifying a datetime without a year.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("year")]
        public virtual System.Nullable<int> Year { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a daily forecast record at a given location.</summary>
    public class ForecastDay : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The forecasted weather conditions for the daytime part of the day (7am to 7pm local time). **Note:** This
        /// field is omitted for locations in Japan and South Korea. Use `full_day_forecast` instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("daytimeForecast")]
        public virtual ForecastDayPart DaytimeForecast { get; set; }

        /// <summary>
        /// The local date in the time zone of the location (civil time) which this daily forecast is calculated for.
        /// This field may be used for display purposes on the client.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayDate")]
        public virtual Date DisplayDate { get; set; }

        /// <summary>
        /// The maximum (high) feels-like temperature throughout the day. **Note:** This field returns an empty object
        /// for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feelsLikeMaxTemperature")]
        public virtual Temperature FeelsLikeMaxTemperature { get; set; }

        /// <summary>
        /// The minimum (low) feels-like temperature throughout the day. **Note:** This field returns an empty object
        /// for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feelsLikeMinTemperature")]
        public virtual Temperature FeelsLikeMinTemperature { get; set; }

        /// <summary>
        /// Output only. The forecasted weather conditions for the full 24-hour day (12am to 12am next day, local time).
        /// **Note:** This field is only populated for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fullDayForecast")]
        public virtual ForecastDayPart FullDayForecast { get; set; }

        /// <summary>
        /// The UTC time interval when this forecasted day is starts (inclusive) and ends (exclusive). A day starts at
        /// 7am and ends at 7am next day, local time. For example, if the local time zone is UTC-7, then the interval
        /// will start at the time `14:00:00.000Z` and end at the same hour the next day. **Note:** For locations in
        /// Japan and South Korea, `interval` spans the full 24-hour day from 12am (midnight) to 12am next day, local
        /// time, matching `full_day_forecast.interval`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interval")]
        public virtual Interval Interval { get; set; }

        /// <summary>
        /// The maximum heat index temperature throughout the day. **Note:** This field returns an empty object for
        /// locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxHeatIndex")]
        public virtual Temperature MaxHeatIndex { get; set; }

        /// <summary>The maximum (high) temperature throughout the day.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxTemperature")]
        public virtual Temperature MaxTemperature { get; set; }

        /// <summary>The minimum (low) temperature throughout the day.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minTemperature")]
        public virtual Temperature MinTemperature { get; set; }

        /// <summary>The events related to the moon (e.g. moonrise, moonset).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("moonEvents")]
        public virtual MoonEvents MoonEvents { get; set; }

        /// <summary>
        /// The forecasted weather conditions for the nighttime part of the day (7pm to 7am next day, local time).
        /// **Note:** This field is omitted for locations in Japan and South Korea. Use `full_day_forecast` instead.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nighttimeForecast")]
        public virtual ForecastDayPart NighttimeForecast { get; set; }

        /// <summary>The events related to the sun (e.g. sunrise, sunset).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sunEvents")]
        public virtual SunEvents SunEvents { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a forecast record for a part of the day.</summary>
    public class ForecastDayPart : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Average cloud cover percent. **Note:** This field is omitted from the response for locations in Japan and
        /// South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudCover")]
        public virtual System.Nullable<int> CloudCover { get; set; }

        /// <summary>The accumulated amount of ice for the part of the day.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iceThickness")]
        public virtual IceThickness IceThickness { get; set; }

        /// <summary>
        /// The UTC date and time when this part of the day starts (inclusive) and ends (exclusive). A daytime part
        /// starts at 7am and ends at 7pm the same day, local time, and a nighttime part starts at 7pm and ends at 7am
        /// the next day, local time. For example: If the local time zone is UTC-7, then the daytime interval will start
        /// at the time `14:00:00.000Z` and end at `02:00:00.000Z` the next day and the nighttime interval will start at
        /// `02:00:00.000Z` the next day and end at `14:00:00.000Z` that same day. **Note:** When returned within
        /// `full_day_forecast` (for locations in Japan and South Korea), `interval` starts at 12am (midnight) and ends
        /// at 12am the next day, local time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interval")]
        public virtual Interval Interval { get; set; }

        /// <summary>The forecasted precipitation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precipitation")]
        public virtual Precipitation Precipitation { get; set; }

        /// <summary>The forecasted percent of relative humidity (values from 0 to 100).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relativeHumidity")]
        public virtual System.Nullable<int> RelativeHumidity { get; set; }

        /// <summary>
        /// The average thunderstorm probability. **Note:** This field is omitted from the response for locations in
        /// Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thunderstormProbability")]
        public virtual System.Nullable<int> ThunderstormProbability { get; set; }

        /// <summary>The maximum forecasted ultraviolet (UV) index.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uvIndex")]
        public virtual System.Nullable<int> UvIndex { get; set; }

        /// <summary>The forecasted weather condition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("weatherCondition")]
        public virtual WeatherCondition WeatherCondition { get; set; }

        /// <summary>The average wind direction and maximum speed and gust.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wind")]
        public virtual Wind Wind { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an hourly forecast record at a given location.</summary>
    public class ForecastHour : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The forecasted air pressure conditions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("airPressure")]
        public virtual AirPressure AirPressure { get; set; }

        /// <summary>
        /// The forecasted percentage of the sky covered by clouds (values from 0 to 100). **Note:** This field is
        /// omitted from the response for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudCover")]
        public virtual System.Nullable<int> CloudCover { get; set; }

        /// <summary>The forecasted dew point temperature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dewPoint")]
        public virtual Temperature DewPoint { get; set; }

        /// <summary>
        /// The local date and time in the time zone of the location (civil time) which this hourly forecast is
        /// calculated for. This field may be used for display purposes on the client. Note: this date will consist of
        /// the year, month, day, hour and offset from UTC.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayDateTime")]
        public virtual DateTime DisplayDateTime { get; set; }

        /// <summary>The measure of how the temperature will feel like at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feelsLikeTemperature")]
        public virtual Temperature FeelsLikeTemperature { get; set; }

        /// <summary>
        /// The forecasted heat index temperature. **Note:** For locations in Japan and South Korea, `heatIndex` is
        /// returned for high temperatures and omitted otherwise.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("heatIndex")]
        public virtual Temperature HeatIndex { get; set; }

        /// <summary>The forecasted ice thickness.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iceThickness")]
        public virtual IceThickness IceThickness { get; set; }

        /// <summary>
        /// The one hour interval (in UTC time) this forecast data is valid for (the timestamps are rounded down to the
        /// closest hour).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interval")]
        public virtual Interval Interval { get; set; }

        /// <summary>
        /// True if this hour is between the local sunrise (inclusive) and sunset (exclusive) times. Otherwise, it is
        /// nighttime (between the sunset and the next sunrise). Note: this hour will be considered as daytime or
        /// nighttime if the interval intersects with the local sunrise and sunset times respectively (e.g.: if the
        /// interval is from 5am to 6am and sunrise is at 5:59am, then is_daytime will be true).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isDaytime")]
        public virtual System.Nullable<bool> IsDaytime { get; set; }

        /// <summary>
        /// The forecasted precipitation probability and amount of precipitation accumulated over the last hour.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precipitation")]
        public virtual Precipitation Precipitation { get; set; }

        /// <summary>The forecasted percent of relative humidity (values from 0 to 100).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relativeHumidity")]
        public virtual System.Nullable<int> RelativeHumidity { get; set; }

        /// <summary>The forecasted temperature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("temperature")]
        public virtual Temperature Temperature { get; set; }

        /// <summary>
        /// The forecasted thunderstorm probability (values from 0 to 100). **Note:** This field is omitted from the
        /// response for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thunderstormProbability")]
        public virtual System.Nullable<int> ThunderstormProbability { get; set; }

        /// <summary>The forecasted ultraviolet (UV) index.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uvIndex")]
        public virtual System.Nullable<int> UvIndex { get; set; }

        /// <summary>
        /// The forecasted visibility. **Note:** This field returns an empty object for locations in Japan and South
        /// Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("visibility")]
        public virtual Visibility Visibility { get; set; }

        /// <summary>The foreacasted weather condition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("weatherCondition")]
        public virtual WeatherCondition WeatherCondition { get; set; }

        /// <summary>The forecasted wet bulb temperature, lowest temperature achievable by evaporating water.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wetBulbTemperature")]
        public virtual Temperature WetBulbTemperature { get; set; }

        /// <summary>The forecasted wind conditions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wind")]
        public virtual Wind Wind { get; set; }

        /// <summary>
        /// The forecasted wind chill, air temperature exposed on the skin. **Note:** For locations in Japan and South
        /// Korea, `windChill` is returned for very low temperatures and omitted otherwise.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windChill")]
        public virtual Temperature WindChill { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents an hourly history record at a given location.</summary>
    public class HistoryHour : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The historical air pressure conditions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("airPressure")]
        public virtual AirPressure AirPressure { get; set; }

        /// <summary>The historical percentage of the sky covered by clouds (values from 0 to 100).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudCover")]
        public virtual System.Nullable<int> CloudCover { get; set; }

        /// <summary>The historical dew point temperature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dewPoint")]
        public virtual Temperature DewPoint { get; set; }

        /// <summary>
        /// The local date and time in the time zone of the location (civil time) which this hourly record is calculated
        /// for. This field may be used for display purposes on the client. Note: this date will consist of the year,
        /// month, day, hour and offset from UTC.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayDateTime")]
        public virtual DateTime DisplayDateTime { get; set; }

        /// <summary>The measure of how the temperature felt like at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feelsLikeTemperature")]
        public virtual Temperature FeelsLikeTemperature { get; set; }

        /// <summary>The historical heat index temperature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("heatIndex")]
        public virtual Temperature HeatIndex { get; set; }

        /// <summary>The historical ice thickness.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iceThickness")]
        public virtual IceThickness IceThickness { get; set; }

        /// <summary>
        /// The one hour interval (in UTC time) this historical data is valid for (the timestamps are rounded down to
        /// the closest hour).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("interval")]
        public virtual Interval Interval { get; set; }

        /// <summary>
        /// True if this hour is between the local sunrise (inclusive) and sunset (exclusive) times. Otherwise, it is
        /// nighttime (between the sunset and the next sunrise). Note: this hour will be considered as daytime or
        /// nighttime if the interval intersects with the local sunrise and sunset times respectively (e.g.: if the
        /// interval is from 5am to 6am and sunrise is at 5:59am, then is_daytime will be true).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isDaytime")]
        public virtual System.Nullable<bool> IsDaytime { get; set; }

        /// <summary>
        /// The historical precipitation probability and amount of precipitation accumulated over the last hour.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precipitation")]
        public virtual Precipitation Precipitation { get; set; }

        /// <summary>The historical percent of relative humidity (values from 0 to 100).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relativeHumidity")]
        public virtual System.Nullable<int> RelativeHumidity { get; set; }

        /// <summary>The historical temperature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("temperature")]
        public virtual Temperature Temperature { get; set; }

        /// <summary>The historical thunderstorm probability (values from 0 to 100).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thunderstormProbability")]
        public virtual System.Nullable<int> ThunderstormProbability { get; set; }

        /// <summary>The historical ultraviolet (UV) index.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uvIndex")]
        public virtual System.Nullable<int> UvIndex { get; set; }

        /// <summary>The historical visibility.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("visibility")]
        public virtual Visibility Visibility { get; set; }

        /// <summary>The historical weather condition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("weatherCondition")]
        public virtual WeatherCondition WeatherCondition { get; set; }

        /// <summary>The historical wet bulb temperature, lowest temperature achievable by evaporating water.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wetBulbTemperature")]
        public virtual Temperature WetBulbTemperature { get; set; }

        /// <summary>The historical wind conditions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wind")]
        public virtual Wind Wind { get; set; }

        /// <summary>The historical wind chill, air temperature exposed on the skin.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windChill")]
        public virtual Temperature WindChill { get; set; }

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

    /// <summary>Represents ice thickness conditions.</summary>
    public class IceThickness : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The ice thickness value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thickness")]
        public virtual System.Nullable<float> Thickness { get; set; }

        /// <summary>The code that represents the unit used to measure the ice thickness.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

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

    /// <summary>Localized variant of a text in a particular language.</summary>
    public class LocalizedText : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The text's BCP-47 language code, such as "en-US" or "sr-Latn". For more information, see
        /// http://www.unicode.org/reports/tr35/#Unicode_locale_identifier.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("languageCode")]
        public virtual string LanguageCode { get; set; }

        /// <summary>Localized string in the language corresponding to language_code below.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("text")]
        public virtual string Text { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Response for the LookupCurrentConditions RPC - represents the current weather conditions at the requested
    /// location.
    /// </summary>
    public class LookupCurrentConditionsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The current air pressure conditions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("airPressure")]
        public virtual AirPressure AirPressure { get; set; }

        /// <summary>
        /// The current percentage of the sky covered by clouds (values from 0 to 100). **Note:** This field is omitted
        /// from the response for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudCover")]
        public virtual System.Nullable<int> CloudCover { get; set; }

        /// <summary>The changes in the current conditions over the last 24 hours.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentConditionsHistory")]
        public virtual CurrentConditionsHistory CurrentConditionsHistory { get; set; }

        private string _currentTimeRaw;

        private object _currentTime;

        /// <summary>Current time (UTC) associated with the returned data.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currentTime")]
        public virtual string CurrentTimeRaw
        {
            get => _currentTimeRaw;
            set
            {
                _currentTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _currentTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CurrentTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CurrentTimeDateTimeOffset instead.")]
        public virtual object CurrentTime
        {
            get => _currentTime;
            set
            {
                _currentTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _currentTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CurrentTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CurrentTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CurrentTimeRaw);
            set => CurrentTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The current dew point temperature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dewPoint")]
        public virtual Temperature DewPoint { get; set; }

        /// <summary>The measure of how the temperature currently feels like at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feelsLikeTemperature")]
        public virtual Temperature FeelsLikeTemperature { get; set; }

        /// <summary>
        /// The current heat index temperature. **Note:** For locations in Japan and South Korea, `heatIndex` is
        /// returned for high temperatures and omitted otherwise.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("heatIndex")]
        public virtual Temperature HeatIndex { get; set; }

        /// <summary>
        /// True if the current time at the requested location is between the local sunrise (inclusive) and the sunset
        /// (exclusive) times. Otherwise, it is nighttime (between the sunset and the next sunrise).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isDaytime")]
        public virtual System.Nullable<bool> IsDaytime { get; set; }

        /// <summary>
        /// The current precipitation probability and amount of precipitation accumulated over the last hour.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("precipitation")]
        public virtual Precipitation Precipitation { get; set; }

        /// <summary>The current percent of relative humidity (values from 0 to 100).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relativeHumidity")]
        public virtual System.Nullable<int> RelativeHumidity { get; set; }

        /// <summary>The current temperature.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("temperature")]
        public virtual Temperature Temperature { get; set; }

        /// <summary>
        /// The current thunderstorm probability (values from 0 to 100). **Note:** This field is omitted from the
        /// response for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("thunderstormProbability")]
        public virtual System.Nullable<int> ThunderstormProbability { get; set; }

        /// <summary>The time zone at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual TimeZone TimeZone { get; set; }

        /// <summary>The current ultraviolet (UV) index.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("uvIndex")]
        public virtual System.Nullable<int> UvIndex { get; set; }

        /// <summary>
        /// The current visibility. **Note:** This field returns an empty object for locations in Japan and South Korea.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("visibility")]
        public virtual Visibility Visibility { get; set; }

        /// <summary>The current weather condition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("weatherCondition")]
        public virtual WeatherCondition WeatherCondition { get; set; }

        /// <summary>The current wind conditions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("wind")]
        public virtual Wind Wind { get; set; }

        /// <summary>
        /// The current wind chill, air temperature exposed on the skin. **Note:** For locations in Japan and South
        /// Korea, `windChill` is returned for very low temperatures and omitted otherwise.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windChill")]
        public virtual Temperature WindChill { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the LookupForecastDays RPC.</summary>
    public class LookupForecastDaysResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The daily forecast records, according to the number of days and page size specified in the request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forecastDays")]
        public virtual System.Collections.Generic.IList<ForecastDay> ForecastDays { get; set; }

        /// <summary>The token to retrieve the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The time zone at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual TimeZone TimeZone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the LookupForecastHours RPC.</summary>
    public class LookupForecastHoursResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The hourly forecast records, according to the number of hours and page size specified in the request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("forecastHours")]
        public virtual System.Collections.Generic.IList<ForecastHour> ForecastHours { get; set; }

        /// <summary>
        /// The token to retrieve the next page. **Note:** For locations in Japan and South Korea, pagination terminates
        /// after 72 hours of forecast data have been returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The time zone at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual TimeZone TimeZone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the LookupForecastMinutes RPC.</summary>
    public class LookupForecastMinutesResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The token to retrieve the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The overall timeframe for the predictions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("overallPredictionTimeframe")]
        public virtual Interval OverallPredictionTimeframe { get; set; }

        /// <summary>The minute-level prediction segments.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("segments")]
        public virtual System.Collections.Generic.IList<PrecipitationSegment> Segments { get; set; }

        /// <summary>The time zone at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual TimeZone TimeZone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the LookupHistoryHours RPC.</summary>
    public class LookupHistoryHoursResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The hourly historical records, according to the number of hours and page size specified in the request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("historyHours")]
        public virtual System.Collections.Generic.IList<HistoryHour> HistoryHours { get; set; }

        /// <summary>The token to retrieve the next page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>The time zone at the requested location.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeZone")]
        public virtual TimeZone TimeZone { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response for the LookupPublicAlerts RPC.</summary>
    public class LookupPublicAlertsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token that can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>
        /// The ISO_3166-1 alpha-2 code of the region corresponding to the location provided in the request. The region
        /// is stated using ISO_3166-1_alpha-2.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("regionCode")]
        public virtual string RegionCode { get; set; }

        /// <summary>
        /// The public weather alert records, according to the number of alerts and page size specified in the request.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("weatherAlerts")]
        public virtual System.Collections.Generic.IList<PublicAlerts> WeatherAlerts { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the events related to the moon (e.g. moonrise, moonset).</summary>
    public class MoonEvents : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The moon phase (a.k.a. lunar phase).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("moonPhase")]
        public virtual string MoonPhase { get; set; }

        /// <summary>
        /// The time when the upper limb of the moon appears above the horizon (see
        /// https://en.wikipedia.org/wiki/Moonrise_and_moonset). NOTE: For most cases, there'll be a single moon rise
        /// time per day. In other cases, the list might be empty (e.g. when the moon rises after next day midnight).
        /// However, in unique cases (e.g. in polar regions), the list may contain more than one value. In these cases,
        /// the values are sorted in ascending order.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("moonriseTimes")]
        public virtual System.Collections.Generic.IList<object> MoonriseTimes { get; set; }

        /// <summary>
        /// The time when the upper limb of the moon disappears below the horizon (see
        /// https://en.wikipedia.org/wiki/Moonrise_and_moonset). NOTE: For most cases, there'll be a single moon set
        /// time per day. In other cases, the list might be empty (e.g. when the moon sets after next day midnight).
        /// However, in unique cases (e.g. in polar regions), the list may contain more than one value. In these cases,
        /// the values are sorted in ascending order.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("moonsetTimes")]
        public virtual System.Collections.Generic.IList<object> MoonsetTimes { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a set of precipitation values at a given location.</summary>
    public class Precipitation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The probability of precipitation (values from 0 to 100).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("probability")]
        public virtual PrecipitationProbability Probability { get; set; }

        /// <summary>
        /// The total liquid water equivalent of all precipitation (rain, snow, ice, etc.) that is predicted to fall
        /// over a period of time. Note: QPF is an abbreviation for Quantitative Precipitation Forecast (please see the
        /// QuantitativePrecipitationForecast definition for more details).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("qpf")]
        public virtual QuantitativePrecipitationForecast Qpf { get; set; }

        /// <summary>
        /// The amount of snow that is predicted to fall over a period of time, assuming no melting or compaction. Note:
        /// This is the actual snow amount, not its liquid water equivalent. QPF is an abbreviation for Quantitative
        /// Precipitation Forecast (please see the QuantitativePrecipitationForecast definition for more details).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("snowQpf")]
        public virtual QuantitativePrecipitationForecast SnowQpf { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the probability of precipitation at a given location.</summary>
    public class PrecipitationProbability : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>A percentage from 0 to 100 that indicates the chances of precipitation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("percent")]
        public virtual System.Nullable<int> Percent { get; set; }

        /// <summary>Optional. A code that indicates the type of precipitation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a segment of precipitation forecast data.</summary>
    public class PrecipitationSegment : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Precipitation intensity of the segment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("intensity")]
        public virtual string Intensity { get; set; }

        /// <summary>The chance of precipitation. Values are in percentages ranging from 0 to 100.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("probability")]
        public virtual System.Nullable<int> Probability { get; set; }

        /// <summary>Quantitative precipitation forecast</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("qpf")]
        public virtual QuantitativePrecipitationForecast Qpf { get; set; }

        /// <summary>Snow quantitative precipitation forecast</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("snowfallAmount")]
        public virtual QuantitativePrecipitationForecast SnowfallAmount { get; set; }

        /// <summary>The timeframe relevant to the segment.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timeFrame")]
        public virtual Interval TimeFrame { get; set; }

        /// <summary>The type of precipitation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the public weather alerts.</summary>
    public class PublicAlerts : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unique identifier for this alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alertId")]
        public virtual string AlertId { get; set; }

        /// <summary>The localized title for the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("alertTitle")]
        public virtual LocalizedText AlertTitle { get; set; }

        /// <summary>The name of the area where the alert is issued.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("areaName")]
        public virtual string AreaName { get; set; }

        /// <summary>Optional. The certainty of the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certainty")]
        public virtual string Certainty { get; set; }

        /// <summary>Details of the publisher that issued the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataSource")]
        public virtual DataSource DataSource { get; set; }

        /// <summary>
        /// The latest text describing the alert as issued by the official authority. Please note that while this field
        /// should be localized, it is not guaranteed that it will be.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>Optional. The type of weather event.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("eventType")]
        public virtual string EventType { get; set; }

        private string _expirationTimeRaw;

        private object _expirationTime;

        /// <summary>The expiration time of the event.</summary>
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
        /// Instructions recommended by the publisher. Please note that while this field should be localized, it is not
        /// guaranteed that it will be.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("instruction")]
        public virtual System.Collections.Generic.IList<string> Instruction { get; set; }

        /// <summary>
        /// A GeoJSON representation of the areas where the alert is issued. The GeoJSON data must be in RFC 7946 format
        /// and represent either a Polygon (for a single contiguous area) or a MultiPolygon (for multiple distinct
        /// areas). Example: { "type": "Polygon", "coordinates": [ [ [-1, -1], [-1, 0], [0, 0], [-1, -1] ] ] } A sample
        /// MultiPolygon GeoJson string looks like: { "type": "MultiPolygon", "coordinates": [ [ [0, 0], [-1, 0], [-1,
        /// 1], [0, 0] ], [ [0, 0], [-2, 0], [-2, 2], [0, 0] ] ] }
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("polygon")]
        public virtual string Polygon { get; set; }

        /// <summary>
        /// Safety recommendations directive to the user, these can be provided by the publisher or other authorities.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("safetyRecommendations")]
        public virtual System.Collections.Generic.IList<SafetyRecommendation> SafetyRecommendations { get; set; }

        /// <summary>Optional. The severity level of the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        private string _startTimeRaw;

        private object _startTime;

        /// <summary>The start time of the event.</summary>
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
        /// The time zone offset from UTC for the location of the alert. The value is formatted as a string ending in
        /// 's', e.g., "-14400s" for 4 hours behind UTC.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("timezoneOffset")]
        public virtual string TimezoneOffset { get; set; }

        /// <summary>Optional. The urgency of the alert.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("urgency")]
        public virtual string Urgency { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents the expected amount of melted precipitation accumulated over a specified time period over a specified
    /// area (reference: https://en.wikipedia.org/wiki/Quantitative_precipitation_forecast) - usually abbreviated QPF
    /// for short.
    /// </summary>
    public class QuantitativePrecipitationForecast : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The amount of precipitation, measured as liquid water equivalent, that has accumulated over a period of
        /// time.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("quantity")]
        public virtual System.Nullable<float> Quantity { get; set; }

        /// <summary>The code of the unit used to measure the amount of accumulated precipitation.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a safety recommendation.</summary>
    public class SafetyRecommendation : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A directive to the user. Please note that while this field should be localized, it is not guaranteed that it
        /// will be.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("directive")]
        public virtual string Directive { get; set; }

        /// <summary>
        /// An optional subtext for the directive, which may contain additional context for the user. Please note that
        /// while this field should be localized, it is not guaranteed that it will be.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subtext")]
        public virtual string Subtext { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the events related to the sun (e.g. sunrise, sunset).</summary>
    public class SunEvents : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _sunriseTimeRaw;

        private object _sunriseTime;

        /// <summary>
        /// The time when the sun rises. NOTE: In some unique cases (e.g. north of the artic circle) there may be no
        /// sunrise time for a day. In these cases, this field will be unset.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sunriseTime")]
        public virtual string SunriseTimeRaw
        {
            get => _sunriseTimeRaw;
            set
            {
                _sunriseTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _sunriseTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="SunriseTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use SunriseTimeDateTimeOffset instead.")]
        public virtual object SunriseTime
        {
            get => _sunriseTime;
            set
            {
                _sunriseTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _sunriseTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="SunriseTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? SunriseTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(SunriseTimeRaw);
            set => SunriseTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        private string _sunsetTimeRaw;

        private object _sunsetTime;

        /// <summary>
        /// The time when the sun sets. NOTE: In some unique cases (e.g. north of the artic circle) there may be no
        /// sunset time for a day. In these cases, this field will be unset.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sunsetTime")]
        public virtual string SunsetTimeRaw
        {
            get => _sunsetTimeRaw;
            set
            {
                _sunsetTime = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _sunsetTimeRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="SunsetTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use SunsetTimeDateTimeOffset instead.")]
        public virtual object SunsetTime
        {
            get => _sunsetTime;
            set
            {
                _sunsetTimeRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _sunsetTime = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="SunsetTimeRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? SunsetTimeDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(SunsetTimeRaw);
            set => SunsetTimeRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a temperature value.</summary>
    public class Temperature : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The temperature value (in degrees) in the specified unit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("degrees")]
        public virtual System.Nullable<float> Degrees { get; set; }

        /// <summary>Optional. The code for the unit used to measure the temperature value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a time zone from the [IANA Time Zone Database](https://www.iana.org/time-zones).</summary>
    public class TimeZone : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>IANA Time Zone Database time zone. For example "America/New_York".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>Optional. IANA Time Zone Database version number. For example "2019a".</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("version")]
        public virtual string Version { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents visibility conditions, the distance at which objects can be discerned.</summary>
    public class Visibility : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The visibility distance in the specified unit.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("distance")]
        public virtual System.Nullable<float> Distance { get; set; }

        /// <summary>The code that represents the unit used to measure the distance.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Represents a weather condition for a given location at a given period of time. Disclaimer: Weather icons and
    /// condition codes are subject to change. Google may introduce new codes and icons or update existing ones as
    /// needed. We encourage you to refer to this documentation regularly for the most up-to-date information.
    /// </summary>
    public class WeatherCondition : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The textual description for this weather condition (localized).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual LocalizedText Description { get; set; }

        /// <summary>
        /// The base URI for the icon not including the file type extension. To display the icon, append a theme if
        /// desired and the file type extension (`.png` or `.svg`) to this URI. By default, the icon is light themed,
        /// but `_dark` can be appended for dark mode. For example: "https://maps.gstatic.com/weather/v1/dust.svg" or
        /// "https://maps.gstatic.com/weather/v1/dust_dark.svg", where `icon_base_uri` is
        /// "https://maps.gstatic.com/weather/v1/dust". **Note:** For weather condition types returned only in Japan and
        /// South Korea, `icon_base_uri` returns the `not_available` icon URI.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("iconBaseUri")]
        public virtual string IconBaseUri { get; set; }

        /// <summary>The type of weather condition.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents a set of wind properties.</summary>
    public class Wind : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The direction of the wind, the angle it is coming from.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("direction")]
        public virtual WindDirection Direction { get; set; }

        /// <summary>
        /// The wind gust (sudden increase in the wind speed). **Note:** Wind gust is not supported for locations in
        /// Japan and South Korea across the `currentConditions`, `forecast.hours`, and `forecast.days` endpoints. It is
        /// omitted from the `Wind` object.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gust")]
        public virtual WindSpeed Gust { get; set; }

        /// <summary>The speed of the wind.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("speed")]
        public virtual WindSpeed Speed { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the direction from which the wind originates.</summary>
    public class WindDirection : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The code that represents the cardinal direction from which the wind is blowing.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cardinal")]
        public virtual string Cardinal { get; set; }

        /// <summary>The direction of the wind in degrees (values from 0 to 360).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("degrees")]
        public virtual System.Nullable<int> Degrees { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Represents the speed of the wind.</summary>
    public class WindSpeed : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Optional. The code that represents the unit used to measure the wind speed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The value of the wind speed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<float> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
