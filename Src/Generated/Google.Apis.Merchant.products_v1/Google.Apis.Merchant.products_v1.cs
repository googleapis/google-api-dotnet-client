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

namespace Google.Apis.Merchant.products_v1
{
    /// <summary>The Merchant Service.</summary>
    public class MerchantService : Google.Apis.Services.BaseClientService
    {
        /// <summary>The API version.</summary>
        public const string Version = "products_v1";

        /// <summary>The discovery version used to generate this service.</summary>
        public static Google.Apis.Discovery.DiscoveryVersion DiscoveryVersionUsed = Google.Apis.Discovery.DiscoveryVersion.Version_1_0;

        /// <summary>Constructs a new service.</summary>
        public MerchantService() : this(new Google.Apis.Services.BaseClientService.Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public MerchantService(Google.Apis.Services.BaseClientService.Initializer initializer) : base(initializer)
        {
            Accounts = new AccountsResource(this);
            BaseUri = GetEffectiveUri(BaseUriOverride, "https://merchantapi.googleapis.com/");
            BatchUri = GetEffectiveUri(null, "https://merchantapi.googleapis.com/batch");
        }

        /// <summary>Gets the service supported features.</summary>
        public override System.Collections.Generic.IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "merchantapi";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri { get; }

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri { get; }

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch";

        /// <summary>Available OAuth 2.0 scopes for use with the Merchant API.</summary>
        public class Scope
        {
            /// <summary>Manage your product listings and accounts for Google Shopping</summary>
            public static string Content = "https://www.googleapis.com/auth/content";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Merchant API.</summary>
        public static class ScopeConstants
        {
            /// <summary>Manage your product listings and accounts for Google Shopping</summary>
            public const string Content = "https://www.googleapis.com/auth/content";
        }

        /// <summary>Gets the Accounts resource.</summary>
        public virtual AccountsResource Accounts { get; }
    }

    /// <summary>A base abstract class for Merchant requests.</summary>
    public abstract class MerchantBaseServiceRequest<TResponse> : Google.Apis.Requests.ClientServiceRequest<TResponse>
    {
        /// <summary>Constructs a new MerchantBaseServiceRequest instance.</summary>
        protected MerchantBaseServiceRequest(Google.Apis.Services.IClientService service) : base(service)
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

        /// <summary>Initializes Merchant parameter list.</summary>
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

    /// <summary>The "accounts" collection of methods.</summary>
    public class AccountsResource
    {
        private const string Resource = "accounts";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly Google.Apis.Services.IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public AccountsResource(Google.Apis.Services.IClientService service)
        {
            this.service = service;
            ProductInputs = new ProductInputsResource(service);
            Products = new ProductsResource(service);
        }

        /// <summary>Gets the ProductInputs resource.</summary>
        public virtual ProductInputsResource ProductInputs { get; }

        /// <summary>The "productInputs" collection of methods.</summary>
        public class ProductInputsResource
        {
            private const string Resource = "productInputs";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ProductInputsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Deletes a product input from your Merchant Center account. After inserting, updating, or deleting a
            /// product input, it may take several minutes before the processed product can be retrieved.
            /// </summary>
            /// <param name="name">
            /// Required. The name of the product input to delete. Format:
            /// `accounts/{account}/productInputs/{productInput}` The {productInput} segment is a unique identifier for
            /// the product. This identifier must be unique within a merchant account and generally follows the
            /// structure: `content_language~feed_label~offer_id`. Example: `en~US~sku123` For legacy local products,
            /// the structure is: `local~content_language~feed_label~offer_id`. Example: `local~en~US~sku123` The format
            /// of the {productInput} segment in the URL is automatically detected by the server, supporting two
            /// options: 1. **Encoded Format**: The `{productInput}` segment is an unpadded base64url encoded string
            /// (RFC 4648 Section 5). The decoded string must result in the `content_language~feed_label~offer_id`
            /// structure. This encoding MUST be used if any part of the product identifier (like `offer_id`) contains
            /// characters such as `/`, `%`, or `~`. * Example: To represent the product ID `en~US~sku/123`, the
            /// `{productInput}` segment must be the unpadded base64url encoding of this string, which is
            /// `ZW5-VVN-c2t1LzEyMw`. The full resource name for the product would be
            /// `accounts/123/productInputs/ZW5-VVN-c2t1LzEyMw`. 2. **Plain Format**: The `{productInput}` segment is
            /// the tilde-separated string `content_language~feed_label~offer_id`. This format is suitable only when
            /// `content_language`, `feed_label`, and `offer_id` do not contain URL-problematic characters like `/`,
            /// `%`, or `~`. We recommend using the **Encoded Format** for all product IDs to ensure correct parsing,
            /// especially those containing special characters. The presence of tilde (`~`) characters in the
            /// `{productInput}` segment is used to differentiate between the two formats.
            /// </param>
            public virtual DeleteRequest Delete(string name)
            {
                return new DeleteRequest(this.service, name);
            }

            /// <summary>
            /// Deletes a product input from your Merchant Center account. After inserting, updating, or deleting a
            /// product input, it may take several minutes before the processed product can be retrieved.
            /// </summary>
            public class DeleteRequest : MerchantBaseServiceRequest<Google.Apis.Merchant.products_v1.Data.Empty>
            {
                /// <summary>Constructs a new Delete request.</summary>
                public DeleteRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// Required. The name of the product input to delete. Format:
                /// `accounts/{account}/productInputs/{productInput}` The {productInput} segment is a unique identifier
                /// for the product. This identifier must be unique within a merchant account and generally follows the
                /// structure: `content_language~feed_label~offer_id`. Example: `en~US~sku123` For legacy local
                /// products, the structure is: `local~content_language~feed_label~offer_id`. Example:
                /// `local~en~US~sku123` The format of the {productInput} segment in the URL is automatically detected
                /// by the server, supporting two options: 1. **Encoded Format**: The `{productInput}` segment is an
                /// unpadded base64url encoded string (RFC 4648 Section 5). The decoded string must result in the
                /// `content_language~feed_label~offer_id` structure. This encoding MUST be used if any part of the
                /// product identifier (like `offer_id`) contains characters such as `/`, `%`, or `~`. * Example: To
                /// represent the product ID `en~US~sku/123`, the `{productInput}` segment must be the unpadded
                /// base64url encoding of this string, which is `ZW5-VVN-c2t1LzEyMw`. The full resource name for the
                /// product would be `accounts/123/productInputs/ZW5-VVN-c2t1LzEyMw`. 2. **Plain Format**: The
                /// `{productInput}` segment is the tilde-separated string `content_language~feed_label~offer_id`. This
                /// format is suitable only when `content_language`, `feed_label`, and `offer_id` do not contain
                /// URL-problematic characters like `/`, `%`, or `~`. We recommend using the **Encoded Format** for all
                /// product IDs to ensure correct parsing, especially those containing special characters. The presence
                /// of tilde (`~`) characters in the `{productInput}` segment is used to differentiate between the two
                /// formats.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>
                /// Required. The primary or supplemental data source from which the product input should be deleted.
                /// Format: `accounts/{account}/dataSources/{datasource}`. For example,
                /// `accounts/123456/dataSources/104628`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("dataSource", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string DataSource { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "delete";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "DELETE";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "products/v1/{+name}";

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
                        Pattern = @"^accounts/[^/]+/productInputs/[^/]+$",
                    });
                    RequestParameters.Add("dataSource", new Google.Apis.Discovery.Parameter
                    {
                        Name = "dataSource",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>
            /// [Uploads a product input to your Merchant Center
            /// account](https://developers.google.com/merchant/api/guides/products/add-manage#add_a_product). You must
            /// have a products [data
            /// source](https://developers.google.com/merchant/api/guides/data-sources/api-sources#create-primary-data-source)
            /// to be able to insert a product. The unique identifier of the data source is passed as a query parameter
            /// in the request URL. If a product input with the same contentLanguage, offerId, and dataSource already
            /// exists, then the product input inserted by this method replaces that entry. After inserting, updating,
            /// or deleting a product input, it may take several minutes before the processed product can be retrieved.
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="parent">
            /// Required. The account where this product will be inserted. Format: `accounts/{account}`
            /// </param>
            public virtual InsertRequest Insert(Google.Apis.Merchant.products_v1.Data.ProductInput body, string parent)
            {
                return new InsertRequest(this.service, body, parent);
            }

            /// <summary>
            /// [Uploads a product input to your Merchant Center
            /// account](https://developers.google.com/merchant/api/guides/products/add-manage#add_a_product). You must
            /// have a products [data
            /// source](https://developers.google.com/merchant/api/guides/data-sources/api-sources#create-primary-data-source)
            /// to be able to insert a product. The unique identifier of the data source is passed as a query parameter
            /// in the request URL. If a product input with the same contentLanguage, offerId, and dataSource already
            /// exists, then the product input inserted by this method replaces that entry. After inserting, updating,
            /// or deleting a product input, it may take several minutes before the processed product can be retrieved.
            /// </summary>
            public class InsertRequest : MerchantBaseServiceRequest<Google.Apis.Merchant.products_v1.Data.ProductInput>
            {
                /// <summary>Constructs a new Insert request.</summary>
                public InsertRequest(Google.Apis.Services.IClientService service, Google.Apis.Merchant.products_v1.Data.ProductInput body, string parent) : base(service)
                {
                    Parent = parent;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Required. The account where this product will be inserted. Format: `accounts/{account}`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// Required. The primary or supplemental product data source name. If the product already exists and
                /// data source provided is different, then the product will be moved to a new data source. For more
                /// information, see [Create a primary data
                /// source](https://developers.google.com/merchant/api/guides/data-sources/api-sources#create-primary-data-source).
                /// Only API data sources are supported. Format: `accounts/{account}/dataSources/{datasource}`. For
                /// example, `accounts/123456/dataSources/104628`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("dataSource", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string DataSource { get; set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.Merchant.products_v1.Data.ProductInput Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "insert";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "POST";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "products/v1/{+parent}/productInputs:insert";

                /// <summary>Initializes Insert parameter list.</summary>
                protected override void InitParameters()
                {
                    base.InitParameters();
                    RequestParameters.Add("parent", new Google.Apis.Discovery.Parameter
                    {
                        Name = "parent",
                        IsRequired = true,
                        ParameterType = "path",
                        DefaultValue = null,
                        Pattern = @"^accounts/[^/]+$",
                    });
                    RequestParameters.Add("dataSource", new Google.Apis.Discovery.Parameter
                    {
                        Name = "dataSource",
                        IsRequired = false,
                        ParameterType = "query",
                        DefaultValue = null,
                        Pattern = null,
                    });
                }
            }

            /// <summary>
            /// Updates the existing product input in your Merchant Center account. The name of the product input to
            /// update is taken from the `name` field within the `ProductInput` resource. After inserting, updating, or
            /// deleting a product input, it may take several minutes before the processed product can be retrieved. For
            /// more information, see [Add and manage
            /// products](https://developers.google.com/merchant/api/guides/products/add-manage) and [Make frequent
            /// updates to your products](https://developers.google.com/merchant/api/guides/products/frequent-updates).
            /// </summary>
            /// <param name="body">The body of the request.</param>
            /// <param name="name">
            /// Identifier. The name of the product. Format: `accounts/{account}/productInputs/{productinput}` The
            /// {productinput} segment is a unique identifier for the product. This identifier must be unique within a
            /// merchant account and generally follows the structure: `content_language~feed_label~offer_id`. Example:
            /// `en~US~sku123` For legacy local products, the structure is:
            /// `local~content_language~feed_label~offer_id`. Example: `local~en~US~sku123` The format of the
            /// {productinput} segment in the URL is automatically detected by the server, supporting two options: 1.
            /// **Encoded Format**: The `{productinput}` segment is an unpadded base64url encoded string (RFC 4648
            /// Section 5). The decoded string must result in the `content_language~feed_label~offer_id` structure. This
            /// encoding MUST be used if any part of the product identifier (like `offer_id`) contains characters such
            /// as `/`, `%`, or `~`. * Example: To represent the product ID `en~US~sku/123`, the `{productinput}`
            /// segment must be the unpadded base64url encoding of this string, which is `ZW5-VVN-c2t1LzEyMw`. The full
            /// resource name for the product would be `accounts/123/productInputs/ZW5-VVN-c2t1LzEyMw`. 2. **Plain
            /// Format**: The `{productinput}` segment is the tilde-separated string
            /// `content_language~feed_label~offer_id`. This format is suitable only when `content_language`,
            /// `feed_label`, and `offer_id` do not contain URL-problematic characters like `/`, `%`, or `~`. We
            /// recommend using the **Encoded Format** for all product IDs to ensure correct parsing, especially those
            /// containing special characters. The presence of tilde (`~`) characters in the `{productinput}` segment is
            /// used to differentiate between the two formats.
            /// </param>
            public virtual PatchRequest Patch(Google.Apis.Merchant.products_v1.Data.ProductInput body, string name)
            {
                return new PatchRequest(this.service, body, name);
            }

            /// <summary>
            /// Updates the existing product input in your Merchant Center account. The name of the product input to
            /// update is taken from the `name` field within the `ProductInput` resource. After inserting, updating, or
            /// deleting a product input, it may take several minutes before the processed product can be retrieved. For
            /// more information, see [Add and manage
            /// products](https://developers.google.com/merchant/api/guides/products/add-manage) and [Make frequent
            /// updates to your products](https://developers.google.com/merchant/api/guides/products/frequent-updates).
            /// </summary>
            public class PatchRequest : MerchantBaseServiceRequest<Google.Apis.Merchant.products_v1.Data.ProductInput>
            {
                /// <summary>Constructs a new Patch request.</summary>
                public PatchRequest(Google.Apis.Services.IClientService service, Google.Apis.Merchant.products_v1.Data.ProductInput body, string name) : base(service)
                {
                    Name = name;
                    Body = body;
                    InitParameters();
                }

                /// <summary>
                /// Identifier. The name of the product. Format: `accounts/{account}/productInputs/{productinput}` The
                /// {productinput} segment is a unique identifier for the product. This identifier must be unique within
                /// a merchant account and generally follows the structure: `content_language~feed_label~offer_id`.
                /// Example: `en~US~sku123` For legacy local products, the structure is:
                /// `local~content_language~feed_label~offer_id`. Example: `local~en~US~sku123` The format of the
                /// {productinput} segment in the URL is automatically detected by the server, supporting two options:
                /// 1. **Encoded Format**: The `{productinput}` segment is an unpadded base64url encoded string (RFC
                /// 4648 Section 5). The decoded string must result in the `content_language~feed_label~offer_id`
                /// structure. This encoding MUST be used if any part of the product identifier (like `offer_id`)
                /// contains characters such as `/`, `%`, or `~`. * Example: To represent the product ID
                /// `en~US~sku/123`, the `{productinput}` segment must be the unpadded base64url encoding of this
                /// string, which is `ZW5-VVN-c2t1LzEyMw`. The full resource name for the product would be
                /// `accounts/123/productInputs/ZW5-VVN-c2t1LzEyMw`. 2. **Plain Format**: The `{productinput}` segment
                /// is the tilde-separated string `content_language~feed_label~offer_id`. This format is suitable only
                /// when `content_language`, `feed_label`, and `offer_id` do not contain URL-problematic characters like
                /// `/`, `%`, or `~`. We recommend using the **Encoded Format** for all product IDs to ensure correct
                /// parsing, especially those containing special characters. The presence of tilde (`~`) characters in
                /// the `{productinput}` segment is used to differentiate between the two formats.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>
                /// Required. The primary or supplemental product data source where `data_source` name identifies the
                /// product input to be updated. Only API data sources are supported. Format:
                /// `accounts/{account}/dataSources/{datasource}`. For example, `accounts/123456/dataSources/104628`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("dataSource", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string DataSource { get; set; }

                /// <summary>
                /// Optional. The list of product attributes to be updated. If the update mask is omitted, then it is
                /// treated as implied field mask equivalent to all fields that are populated (have a non-empty value).
                /// Attributes specified in the update mask without a value specified in the body will be deleted from
                /// the product. Update mask can only be specified for top level fields in attributes and custom
                /// attributes. To specify the update mask for custom attributes you need to add the `custom_attribute.`
                /// prefix. Providing special "*" value for full product replacement is not supported.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("updateMask", Google.Apis.Util.RequestParameterType.Query)]
                public virtual object UpdateMask { get; set; }

                /// <summary>Gets or sets the body of this request.</summary>
                Google.Apis.Merchant.products_v1.Data.ProductInput Body { get; set; }

                /// <summary>Returns the body of the request.</summary>
                protected override object GetBody() => Body;

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "patch";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "PATCH";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "products/v1/{+name}";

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
                        Pattern = @"^accounts/[^/]+/productInputs/[^/]+$",
                    });
                    RequestParameters.Add("dataSource", new Google.Apis.Discovery.Parameter
                    {
                        Name = "dataSource",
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
                }
            }
        }

        /// <summary>Gets the Products resource.</summary>
        public virtual ProductsResource Products { get; }

        /// <summary>The "products" collection of methods.</summary>
        public class ProductsResource
        {
            private const string Resource = "products";

            /// <summary>The service which this resource belongs to.</summary>
            private readonly Google.Apis.Services.IClientService service;

            /// <summary>Constructs a new resource.</summary>
            public ProductsResource(Google.Apis.Services.IClientService service)
            {
                this.service = service;
            }

            /// <summary>
            /// Retrieves the processed product from your Merchant Center account. After inserting, updating, or
            /// deleting a product input, it may take several minutes before the updated final product can be retrieved.
            /// </summary>
            /// <param name="name">
            /// Required. The name of the product. Format: `accounts/{account}/products/{product}` The `{product}`
            /// segment is a unique identifier for the product. This identifier must be unique within a merchant account
            /// and generally follows the structure: `content_language~feed_label~offer_id`. Example: `en~US~sku123` For
            /// legacy local products, the structure is: `local~content_language~feed_label~offer_id`. Example:
            /// `local~en~US~sku123` The format of the `{product}` segment in the URL is automatically detected by the
            /// server, supporting two options: 1. **Encoded Format**: The `{product}` segment is an unpadded base64url
            /// encoded string (RFC 4648 Section 5). The decoded string must result in the
            /// `content_language~feed_label~offer_id` structure. This encoding MUST be used if any part of the product
            /// identifier (like `offer_id`) contains characters such as `/`, `%`, or `~`. * Example: To represent the
            /// product ID `en~US~sku/123`, the `{product}` segment must be the unpadded base64url encoding of this
            /// string, which is `ZW5-VVN-c2t1LzEyMw`. The full resource name for the product would be
            /// `accounts/123/products/ZW5-VVN-c2t1LzEyMw`. 2. **Plain Format**: The `{product}` segment is the
            /// tilde-separated string `content_language~feed_label~offer_id`. This format is suitable only when
            /// `content_language`, `feed_label`, and `offer_id` do not contain URL-problematic characters like `/`,
            /// `%`, or `~`. We recommend using the **Encoded Format** for all product IDs to ensure correct parsing,
            /// especially those containing special characters. The presence of tilde (`~`) characters in the
            /// `{product}` segment is used to differentiate between the two formats. Note: For calls to the v1beta
            /// version, the plain format is `channel~content_language~feed_label~offer_id`, for example:
            /// `accounts/123/products/online~en~US~sku123`.
            /// </param>
            public virtual GetRequest Get(string name)
            {
                return new GetRequest(this.service, name);
            }

            /// <summary>
            /// Retrieves the processed product from your Merchant Center account. After inserting, updating, or
            /// deleting a product input, it may take several minutes before the updated final product can be retrieved.
            /// </summary>
            public class GetRequest : MerchantBaseServiceRequest<Google.Apis.Merchant.products_v1.Data.Product>
            {
                /// <summary>Constructs a new Get request.</summary>
                public GetRequest(Google.Apis.Services.IClientService service, string name) : base(service)
                {
                    Name = name;
                    InitParameters();
                }

                /// <summary>
                /// Required. The name of the product. Format: `accounts/{account}/products/{product}` The `{product}`
                /// segment is a unique identifier for the product. This identifier must be unique within a merchant
                /// account and generally follows the structure: `content_language~feed_label~offer_id`. Example:
                /// `en~US~sku123` For legacy local products, the structure is:
                /// `local~content_language~feed_label~offer_id`. Example: `local~en~US~sku123` The format of the
                /// `{product}` segment in the URL is automatically detected by the server, supporting two options: 1.
                /// **Encoded Format**: The `{product}` segment is an unpadded base64url encoded string (RFC 4648
                /// Section 5). The decoded string must result in the `content_language~feed_label~offer_id` structure.
                /// This encoding MUST be used if any part of the product identifier (like `offer_id`) contains
                /// characters such as `/`, `%`, or `~`. * Example: To represent the product ID `en~US~sku/123`, the
                /// `{product}` segment must be the unpadded base64url encoding of this string, which is
                /// `ZW5-VVN-c2t1LzEyMw`. The full resource name for the product would be
                /// `accounts/123/products/ZW5-VVN-c2t1LzEyMw`. 2. **Plain Format**: The `{product}` segment is the
                /// tilde-separated string `content_language~feed_label~offer_id`. This format is suitable only when
                /// `content_language`, `feed_label`, and `offer_id` do not contain URL-problematic characters like `/`,
                /// `%`, or `~`. We recommend using the **Encoded Format** for all product IDs to ensure correct
                /// parsing, especially those containing special characters. The presence of tilde (`~`) characters in
                /// the `{product}` segment is used to differentiate between the two formats. Note: For calls to the
                /// v1beta version, the plain format is `channel~content_language~feed_label~offer_id`, for example:
                /// `accounts/123/products/online~en~US~sku123`.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("name", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Name { get; private set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "get";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "products/v1/{+name}";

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
                        Pattern = @"^accounts/[^/]+/products/[^/]+$",
                    });
                }
            }

            /// <summary>
            /// Lists the processed products in your Merchant Center account. The response might contain fewer items
            /// than specified by `pageSize`. Rely on `pageToken` to determine if there are more items to be requested.
            /// After inserting, updating, or deleting a product input, it may take several minutes before the updated
            /// processed product can be retrieved. For more information, see [List your products data and product
            /// issues](https://developers.google.com/merchant/api/guides/products/list-products-data-issues).
            /// </summary>
            /// <param name="parent">
            /// Required. The account to list processed products for. Format: `accounts/{account}`
            /// </param>
            public virtual ListRequest List(string parent)
            {
                return new ListRequest(this.service, parent);
            }

            /// <summary>
            /// Lists the processed products in your Merchant Center account. The response might contain fewer items
            /// than specified by `pageSize`. Rely on `pageToken` to determine if there are more items to be requested.
            /// After inserting, updating, or deleting a product input, it may take several minutes before the updated
            /// processed product can be retrieved. For more information, see [List your products data and product
            /// issues](https://developers.google.com/merchant/api/guides/products/list-products-data-issues).
            /// </summary>
            public class ListRequest : MerchantBaseServiceRequest<Google.Apis.Merchant.products_v1.Data.ListProductsResponse>
            {
                /// <summary>Constructs a new List request.</summary>
                public ListRequest(Google.Apis.Services.IClientService service, string parent) : base(service)
                {
                    Parent = parent;
                    InitParameters();
                }

                /// <summary>
                /// Required. The account to list processed products for. Format: `accounts/{account}`
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("parent", Google.Apis.Util.RequestParameterType.Path)]
                public virtual string Parent { get; private set; }

                /// <summary>
                /// The maximum number of products to return. The service may return fewer than this value. The maximum
                /// value is 1000; values above 1000 will be coerced to 1000. If unspecified, the default page size of
                /// 25 products will be returned.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageSize", Google.Apis.Util.RequestParameterType.Query)]
                public virtual System.Nullable<int> PageSize { get; set; }

                /// <summary>
                /// A page token, received from a previous `ListProducts` call. Provide this to retrieve the subsequent
                /// page. When paginating, all other parameters provided to `ListProducts` must match the call that
                /// provided the page token.
                /// </summary>
                [Google.Apis.Util.RequestParameterAttribute("pageToken", Google.Apis.Util.RequestParameterType.Query)]
                public virtual string PageToken { get; set; }

                /// <summary>Gets the method name.</summary>
                public override string MethodName => "list";

                /// <summary>Gets the HTTP method.</summary>
                public override string HttpMethod => "GET";

                /// <summary>Gets the REST path.</summary>
                public override string RestPath => "products/v1/{+parent}/products";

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
                        Pattern = @"^accounts/[^/]+$",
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
namespace Google.Apis.Merchant.products_v1.Data
{
    /// <summary>Information regarding Automated Discounts.</summary>
    public class AutomatedDiscounts : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The current sale price for products with a price optimized using Google Automated Discounts (GAD). Absent if
        /// the information about the GAD_price of the product is not available.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gadPrice")]
        public virtual Price GadPrice { get; set; }

        /// <summary>
        /// The price prior to the application of the first price reduction. Absent if the information about the prior
        /// price of the product is not available.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priorPrice")]
        public virtual Price PriorPrice { get; set; }

        /// <summary>
        /// The price prior to the application of consecutive price reductions. Absent if the information about the
        /// prior price of the product is not available.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priorPriceProgressive")]
        public virtual Price PriorPriceProgressive { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Carrier-based shipping configuration. Allows for setting shipping speed or shipping cost based on a carrier's
    /// provided info.
    /// </summary>
    public class CarrierShipping : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Selected carrier to calculate the shipping price from. Select a carrier from the [available carriers
        /// list](https://support.google.com/merchants/answer/15449142#Supported), for example `AUSTRALIA_POST_REGULAR`.
        /// Price will be calculated by this selected carrier, the location expressed in originPostalCode, along with
        /// the user location to determine the accurate shipping price. Carrier is represented by a carrier service name
        /// or a carrier service ID. Cannot be set together with flatPrice.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("carrierPrice")]
        public virtual string CarrierPrice { get; set; }

        /// <summary>
        /// A flat adjustment on the carrier price. Can be either positive or negative. Cannot be zero. Requires
        /// `carrier_price` to be present. Cannot be set together with flatPrice and carrierPricePercentageAdjustment.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("carrierPriceFlatAdjustment")]
        public virtual Price CarrierPriceFlatAdjustment { get; set; }

        /// <summary>
        /// A percentual adjustment on the carrier price. Can be either positive or negative. Cannot be zero. Requires
        /// `carrier_price` to be present. Cannot be set together with flatPrice and carrierPriceFlatAdjustment.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("carrierPricePercentageAdjustment")]
        public virtual System.Nullable<double> CarrierPricePercentageAdjustment { get; set; }

        /// <summary>
        /// Selected carrier to calculate the shipping speed from. Select a carrier from the [available carriers
        /// list](https://support.google.com/merchants/answer/15449142#Supported), for example `AUSTRALIA_POST_REGULAR`.
        /// Speed will be calculated by this selected carrier, the location expressed in originPostalCode, along with
        /// the user location to determine the accurate delivery speed. Carrier is represented by a carrier service name
        /// or a carrier service ID. Cannot be set together with fixedMaxTransitTime or fixedMinTransitTime.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("carrierTransitTime")]
        public virtual string CarrierTransitTime { get; set; }

        /// <summary>
        /// The [CLDR territory code](http://www.unicode.org/repos/cldr/tags/latest/common/main/en.xml) of the country
        /// to which an item will ship.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("country")]
        public virtual string Country { get; set; }

        /// <summary>
        /// Maximum transit time (inclusive) between when the order has shipped and when it is delivered in business
        /// days. 0 means that the order is delivered on the same day as it ships. Needs to be provided together with
        /// maxHandlingTime. Cannot be set if carrierTransitTime is present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fixedMaxTransitTime")]
        public virtual System.Nullable<long> FixedMaxTransitTime { get; set; }

        /// <summary>
        /// Minimum transit time (inclusive) between when the order has shipped and when it is delivered in business
        /// days. 0 means that the order is delivered on the same day as it ships. fixedMinTransitTime can only be set
        /// if fixedMaxTransitTime is set. Cannot be set if carrierTransitTime is present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fixedMinTransitTime")]
        public virtual System.Nullable<long> FixedMinTransitTime { get; set; }

        /// <summary>
        /// Fixed shipping price, represented as a number with currency. Cannot be set together with carrierPrice or its
        /// adjustments (carrierPriceFlatAdjustment, carrierPricePercentageAdjustment).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flatPrice")]
        public virtual Price FlatPrice { get; set; }

        /// <summary>
        /// Maximum handling time (inclusive) between when the order is received and shipped in business days. 0 means
        /// that the order is shipped on the same day as it is received if it happens before the cut-off time. Both
        /// maxHandlingTime and fixedMaxTransitTime or carrierTransitTime are required if providing shipping speeds.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxHandlingTime")]
        public virtual System.Nullable<long> MaxHandlingTime { get; set; }

        /// <summary>
        /// Minimum handling time (inclusive) between when the order is received and shipped in business days. 0 means
        /// that the order is shipped on the same day as it is received if it happens before the cut-off time.
        /// minHandlingTime can only be set if maxHandlingTime is also set.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minHandlingTime")]
        public virtual System.Nullable<long> MinHandlingTime { get; set; }

        /// <summary>
        /// The source location postal code from which this offer ships. Represented only by a full-length postal code.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("originPostalCode")]
        public virtual string OriginPostalCode { get; set; }

        /// <summary>
        /// The postal code range that the shipping rate applies to, represented by a postal code (eg. `94043`), a
        /// postal code prefix followed by a * wildcard (eg. `94*`), a range between two postal codes (eg.
        /// `94043-98033`) or two postal code prefixes of equal length (eg. `94*-98*`).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postalCode")]
        public virtual string PostalCode { get; set; }

        /// <summary>
        /// The geographic region to which a shipping rate applies. See
        /// [region](https://support.google.com/merchants/answer/6324484) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Product property for the Cloud Retail API. For example, properties for a TV product could be "Screen-Resolution"
    /// or "Screen-Size".
    /// </summary>
    public class CloudExportAdditionalProperties : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Boolean value of the given property. For example for a TV product, "True" or "False" if the screen is UHD.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("boolValue")]
        public virtual System.Nullable<bool> BoolValue { get; set; }

        /// <summary>
        /// Float values of the given property. For example for a TV product 1.2345. Maximum repeatedness of this value
        /// is 400. Values are stored in an arbitrary but consistent order.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("floatValue")]
        public virtual System.Collections.Generic.IList<System.Nullable<float>> FloatValue { get; set; }

        /// <summary>
        /// Integer values of the given property. For example, 1080 for a TV product's Screen Resolution. Maximum
        /// repeatedness of this value is 400. Values are stored in an arbitrary but consistent order.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("intValue")]
        public virtual System.Collections.Generic.IList<System.Nullable<long>> IntValue { get; set; }

        /// <summary>Maximum float value of the given property. For example for a TV product 100.00.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxValue")]
        public virtual System.Nullable<float> MaxValue { get; set; }

        /// <summary>Minimum float value of the given property. For example for a TV product 1.00.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minValue")]
        public virtual System.Nullable<float> MinValue { get; set; }

        /// <summary>
        /// Name of the given property. For example, "Screen-Resolution" for a TV product. Maximum string size is 256
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("propertyName")]
        public virtual string PropertyName { get; set; }

        /// <summary>
        /// Text value of the given property. For example, "8K(UHD)" could be a text value for a TV product. Maximum
        /// repeatedness of this value is 400. Values are stored in an arbitrary but consistent order. Maximum string
        /// size is 256 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("textValue")]
        public virtual System.Collections.Generic.IList<string> TextValue { get; set; }

        /// <summary>
        /// Unit of the given property. For example, "Pixels" for a TV product. Maximum string size is 256B.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unitCode")]
        public virtual string UnitCode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The co2 emission of the vehicle.</summary>
    public class Co2Emissions : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of the co2 emission.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The co2 emission value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<long> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A message that represents custom attributes. Exactly one of `value` or `group_values` must not be empty.
    /// </summary>
    public class CustomAttribute : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Subattributes within this attribute group. If `group_values` is not empty, `value` must be empty.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("groupValues")]
        public virtual System.Collections.Generic.IList<CustomAttribute> GroupValues { get; set; }

        /// <summary>The name of the attribute.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The value of the attribute. If `value` is not empty, `group_values` must be empty.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The destination status of the product status. Equivalent to `StatusPerReportingContext` in Reports API.
    /// </summary>
    public class DestinationStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of country codes (ISO 3166-1 alpha-2) where the offer is approved.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("approvedCountries")]
        public virtual System.Collections.Generic.IList<string> ApprovedCountries { get; set; }

        /// <summary>List of country codes (ISO 3166-1 alpha-2) where the offer is disapproved.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disapprovedCountries")]
        public virtual System.Collections.Generic.IList<string> DisapprovedCountries { get; set; }

        /// <summary>List of country codes (ISO 3166-1 alpha-2) where the offer is pending approval.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pendingCountries")]
        public virtual System.Collections.Generic.IList<string> PendingCountries { get; set; }

        /// <summary>The name of the reporting context.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingContext")]
        public virtual string ReportingContext { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The display address of the property.</summary>
    public class DisplayAddress : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The city such as Seattle, New York, etc.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("city")]
        public virtual string City { get; set; }

        /// <summary>The postal code, such as 94043.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postalCode")]
        public virtual string PostalCode { get; set; }

        /// <summary>The region(state), such as WA, OH, etc.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>The street name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("streetName")]
        public virtual string StreetName { get; set; }

        /// <summary>The street number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("streetNumber")]
        public virtual string StreetNumber { get; set; }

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

    /// <summary>The energy consumption of the vehicle.</summary>
    public class EnergyConsumption : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of the energy consumption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The energy consumption value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Conditions to be met for a product to have free shipping.</summary>
    public class FreeShippingThreshold : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The [CLDR territory code](http://www.unicode.org/repos/cldr/tags/latest/common/main/en.xml) of the country
        /// to which an item will ship.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("country")]
        public virtual string Country { get; set; }

        /// <summary>The minimum product price for the shipping cost to become free. Represented as a number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("priceThreshold")]
        public virtual Price PriceThreshold { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The fuel consumption of the vehicle.</summary>
    public class FuelConsumption : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of the fuel consumption.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The fuel consumption value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Configuration for offer or offer-country level shipping handling cutoff time.</summary>
    public class HandlingCutoffTime : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The [CLDR territory code](http://www.unicode.org/repos/cldr/tags/latest/common/main/en.xml) of the country
        /// to which the handling cutoff time applies.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("country")]
        public virtual string Country { get; set; }

        /// <summary>
        /// The handling cutoff time until which an order has to be placed to be processed in the same day. This is a
        /// string in format of HHMM (e.g. `1530`) for 3:30 PM. If not configured, the cutoff time will be defaulted to
        /// 8AM PST.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cutoffTime")]
        public virtual string CutoffTime { get; set; }

        /// <summary>
        /// [Timezone identifier](https://developers.google.com/adwords/api/docs/appendix/codes-formats#timezone-ids)
        /// For example 'Europe/Zurich'. If not set, the shipping destination timezone will be used.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cutoffTimezone")]
        public virtual string CutoffTimezone { get; set; }

        /// <summary>
        /// This field only applies to same-day delivery. If true, prevents next-day delivery from being shown for this
        /// offer after the cutoff time. This field only applies to same-day delivery offers, for merchants who want to
        /// explicitly disable it.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disableDeliveryAfterCutoff")]
        public virtual System.Nullable<bool> DisableDeliveryAfterCutoff { get; set; }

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

    /// <summary>The ItemLevelIssue of the product status.</summary>
    public class ItemLevelIssue : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>List of country codes (ISO 3166-1 alpha-2) where issue applies to the offer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("applicableCountries")]
        public virtual System.Collections.Generic.IList<string> ApplicableCountries { get; set; }

        /// <summary>The attribute's name, if the issue is caused by a single attribute.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("attribute")]
        public virtual string Attribute { get; set; }

        /// <summary>The error code of the issue.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("code")]
        public virtual string Code { get; set; }

        /// <summary>A short issue description in English.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        /// <summary>A detailed issue description in English.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("detail")]
        public virtual string Detail { get; set; }

        /// <summary>The URL of a web page to help with resolving this issue.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentation")]
        public virtual string Documentation { get; set; }

        /// <summary>The reporting context the issue applies to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingContext")]
        public virtual string ReportingContext { get; set; }

        /// <summary>Whether the issue can be resolved by the business.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resolution")]
        public virtual string Resolution { get; set; }

        /// <summary>How this issue affects serving of the offer.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("severity")]
        public virtual string Severity { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The lease term of the property.</summary>
    public class LeaseTerm : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The duration unit of the lease term.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("durationUnit")]
        public virtual string DurationUnit { get; set; }

        /// <summary>The duration value of the lease term.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("durationValue")]
        public virtual System.Nullable<long> DurationValue { get; set; }

        /// <summary>The type of lease term.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Response message for the ListProducts method.</summary>
    public class ListProductsResponse : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// A token, which can be sent as `page_token` to retrieve the next page. If this field is omitted, there are no
        /// subsequent pages.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("nextPageToken")]
        public virtual string NextPageToken { get; set; }

        /// <summary>
        /// The processed products from the specified account. These are your processed products after applying rules
        /// and supplemental data sources.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("products")]
        public virtual System.Collections.Generic.IList<Product> Products { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A message that represents loyalty points.</summary>
    public class LoyaltyPoints : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Name of loyalty points program. It is recommended to limit the name to 12 full-width characters or 24 Roman
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>The retailer's loyalty points in absolute value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pointsValue")]
        public virtual System.Nullable<long> PointsValue { get; set; }

        /// <summary>
        /// The ratio of a point when converted to currency. Google assumes currency based on Merchant Center settings.
        /// If ratio is left out, it defaults to 1.0.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ratio")]
        public virtual System.Nullable<double> Ratio { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// A message that represents loyalty program. For more information on loyalty programs, see [Overview of loyalty
    /// programs](/merchant/api/guides/loyalty/loyalty-programs).
    /// </summary>
    public class LoyaltyProgram : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The cashback that can be used for future purchases.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cashbackForFutureUse")]
        public virtual Price CashbackForFutureUse { get; set; }

        /// <summary>The amount of loyalty points earned on a purchase.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loyaltyPoints")]
        public virtual System.Nullable<long> LoyaltyPoints { get; set; }

        /// <summary>
        /// A date range during which the item is eligible for member price. If not specified, the member price is
        /// always applicable. The date range is represented by a pair of ISO 8601 dates separated by a space, comma, or
        /// slash.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("memberPriceEffectiveDate")]
        public virtual Interval MemberPriceEffectiveDate { get; set; }

        /// <summary>
        /// The price for members of the given tier, that is, the instant discount price. Must be smaller or equal to
        /// the regular price.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("price")]
        public virtual Price Price { get; set; }

        /// <summary>
        /// The label of the loyalty program. This is an internal label that uniquely identifies the relationship
        /// between a business entity and a loyalty program entity. The label must be provided so that the system can
        /// associate the assets below (for example, price and points) with a business. The corresponding program must
        /// be linked to the Merchant Center account.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("programLabel")]
        public virtual string ProgramLabel { get; set; }

        /// <summary>
        /// The label of the shipping benefit. If the field has value, this offer has loyalty shipping benefit. If the
        /// field value isn't provided, the item is not eligible for loyalty shipping for the given loyalty tier.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingLabel")]
        public virtual string ShippingLabel { get; set; }

        /// <summary>
        /// The label of the tier within the loyalty program. Must match one of the labels within the program.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("tierLabel")]
        public virtual string TierLabel { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The mileage of the vehicle.</summary>
    public class Mileage : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of the mileage.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The distance value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<long> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The pet policy of the property.</summary>
    public class PetPolicy : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The pet types allowed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("petTypes")]
        public virtual System.Collections.Generic.IList<string> PetTypes { get; set; }

        /// <summary>Whether pets are allowed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("petsAllowed")]
        public virtual System.Nullable<bool> PetsAllowed { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The pickup cost of the item.</summary>
    public class PickupCost : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The flat rate pickup cost of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("flatRate")]
        public virtual Price FlatRate { get; set; }

        /// <summary>Optional. The price threshold above which pickup is free of charge.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("freeThreshold")]
        public virtual Price FreeThreshold { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The price represented as a number and currency.</summary>
    public class Price : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The price represented as a number in micros (1 million micros is an equivalent to one's currency standard
        /// unit, for example, 1 USD = 1000000 micros).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("amountMicros")]
        public virtual System.Nullable<long> AmountMicros { get; set; }

        /// <summary>
        /// The currency of the price using three-letter acronyms according to [ISO
        /// 4217](http://en.wikipedia.org/wiki/ISO_4217).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("currencyCode")]
        public virtual string CurrencyCode { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The processed product, built from multiple product inputs after applying rules and supplemental data sources.
    /// This processed product matches what is shown in your Merchant Center account. Each product is built from exactly
    /// one primary data source product input, and multiple supplemental data source inputs. After inserting, updating,
    /// or deleting a product input, it may take several minutes before the updated processed product can be retrieved.
    /// All fields in the processed product and its sub-messages match the name of their corresponding attribute in the
    /// [Product data specification](https://support.google.com/merchants/answer/7052112) with some exceptions. For
    /// product ingestion workflows and status checks, see [Manage
    /// products](https://developers.google.com/merchant/api/guides/products/overview), [Add and manage
    /// products](https://developers.google.com/merchant/api/guides/products/add-manage), and [List your products data
    /// and product issues](https://developers.google.com/merchant/api/guides/products/list-products-data-issues).
    /// </summary>
    public class Product : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. Determines whether the product is
        /// [archived](https://support.google.com/merchants/answer/11909930). To archive or restore your product, visit
        /// Merchant Center products page. Learn also more about [offer
        /// visibility](https://support.google.com/merchants/answer/12488713).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("archived")]
        public virtual System.Nullable<bool> Archived { get; set; }

        /// <summary>Output only. The automated discounts information for the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("automatedDiscounts")]
        public virtual AutomatedDiscounts AutomatedDiscounts { get; set; }

        /// <summary>
        /// Output only. The **unpadded base64url encoded name** of the product. Format:
        /// `accounts/{account}/products/{product}` where the last section `product` is the unpadded base64url encoding
        /// of the `content_language~feed_label~offer_id` name. Example: `accounts/123/products/ZW5-VVN-c2t1LzEyMw` for
        /// the decoded product name `accounts/123/products/en~US~sku/123`. This field can be used directly as input to
        /// the API methods that require the product name to be encoded if it contains special characters, for example
        /// [`GetProduct`](https://developers.google.com/merchant/api/reference/rest/products_v1/accounts.products/get).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("base64EncodedName")]
        public virtual string Base64EncodedName { get; set; }

        /// <summary>
        /// Output only. The two-letter [ISO 639-1](http://en.wikipedia.org/wiki/ISO_639-1) language code for the
        /// product.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentLanguage")]
        public virtual string ContentLanguage { get; set; }

        /// <summary>
        /// Output only. A list of custom (merchant-provided) attributes. It can also be used to submit any attribute of
        /// the data specification in its generic form (for example, `{ "name": "size type", "value": "regular" }`).
        /// This is useful for submitting attributes not explicitly exposed by the API, such as additional attributes
        /// used for Buy on Google.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customAttributes")]
        public virtual System.Collections.Generic.IList<CustomAttribute> CustomAttributes { get; set; }

        /// <summary>Output only. The primary data source of the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dataSource")]
        public virtual string DataSource { get; set; }

        /// <summary>
        /// Output only. The feed label lets you categorize and identify your products. The maximum allowed characters
        /// is 20 and the supported characters are`A-Z`, `0-9`, hyphen and underscore. The feed label must not include
        /// any spaces. For more information, see [Using feed labels](//support.google.com/merchants/answer/14994087)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feedLabel")]
        public virtual string FeedLabel { get; set; }

        /// <summary>
        /// Output only. Determines whether the product is **only** targeting local destinations and whether the product
        /// name should be distinguished with a `local~` prefix. For example,
        /// `accounts/123/products/local~en~US~sku123`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("legacyLocal")]
        public virtual System.Nullable<bool> LegacyLocal { get; set; }

        /// <summary>
        /// The name of the product. Format: `accounts/{account}/products/{product}` where the last section `product`
        /// consists of: `content_language~feed_label~offer_id` example for product name is
        /// `accounts/123/products/en~US~sku123`. A legacy local product name would be
        /// `accounts/123/products/local~en~US~sku123`. Note: For calls to the v1beta version, the `product` section
        /// consists of: `channel~content_language~feed_label~offer_id`, for example:
        /// `accounts/123/products/online~en~US~sku123`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Output only. Your unique identifier for the product. This is the same for the product input and processed
        /// product. Leading and trailing whitespaces are stripped and multiple whitespaces are replaced by a single
        /// whitespace upon submission. This field corresponds to the [ID `[id]`
        /// attribute](https://support.google.com/merchants/answer/6324405) in the [Product data
        /// specification](https://support.google.com/merchants/answer/7052112).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("offerId")]
        public virtual string OfferId { get; set; }

        /// <summary>Output only. A list of strongly-typed product attributes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productAttributes")]
        public virtual ProductAttributes ProductAttributes { get; set; }

        /// <summary>
        /// Output only. The status of a product, data validation issues, that is, information about a product computed
        /// asynchronously.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productStatus")]
        public virtual ProductStatus ProductStatus { get; set; }

        /// <summary>
        /// Output only. Represents the existing version (freshness) of the product, which can be used to preserve the
        /// right order when multiple updates are done at the same time. If set, the insertion is prevented when version
        /// number is lower than the current version number of the existing product. Re-insertion (for example, product
        /// refresh after 30 days) can be performed with the current `version_number`. Only supported for insertions
        /// into primary data sources. If the operation is prevented, the aborted exception will be thrown.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("versionNumber")]
        public virtual System.Nullable<long> VersionNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Product attributes.</summary>
    public class ProductAttributes : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Additional URLs of images of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("additionalImageLinks")]
        public virtual System.Collections.Generic.IList<string> AdditionalImageLinks { get; set; }

        /// <summary>
        /// Used to group items in an arbitrary way. Only for CPA%, discouraged otherwise. For more information, see
        /// [Display ads attribute](https://support.google.com/merchants/answer/6069387).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("adsGrouping")]
        public virtual string AdsGrouping { get; set; }

        /// <summary>Similar to ads_grouping, but only works on CPC.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("adsLabels")]
        public virtual System.Collections.Generic.IList<string> AdsLabels { get; set; }

        /// <summary>
        /// Allows advertisers to override the item URL when the product is shown within the context of Product ads.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("adsRedirect")]
        public virtual string AdsRedirect { get; set; }

        /// <summary>Set to true if the item is targeted towards adults.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("adult")]
        public virtual System.Nullable<bool> Adult { get; set; }

        /// <summary>Target [age group](https://support.google.com/merchants/answer/6324463) of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("ageGroup")]
        public virtual string AgeGroup { get; set; }

        /// <summary>The amenity features for the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("amenityFeature")]
        public virtual System.Collections.Generic.IList<string> AmenityFeature { get; set; }

        /// <summary>
        /// A safeguard in the [automated discounts] (https://support.google.com/merchants/answer/10295759) and "Dynamic
        /// Promotions" (https://support.google.com/merchants/answer/13949249) projects, ensuring that discounts on
        /// business offers do not fall below this value, thereby preserving the offer's value and profitability.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("autoPricingMinPrice")]
        public virtual Price AutoPricingMinPrice { get; set; }

        /// <summary>[Availability](https://support.google.com/merchants/answer/6324448) status of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availability")]
        public virtual string Availability { get; set; }

        private string _availabilityDateRaw;

        private object _availabilityDate;

        /// <summary>
        /// The day a pre-ordered product becomes available for delivery, in [ISO
        /// 8601](http://en.wikipedia.org/wiki/ISO_8601) format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("availabilityDate")]
        public virtual string AvailabilityDateRaw
        {
            get => _availabilityDateRaw;
            set
            {
                _availabilityDate = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _availabilityDateRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="AvailabilityDateRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use AvailabilityDateDateTimeOffset instead.")]
        public virtual object AvailabilityDate
        {
            get => _availabilityDate;
            set
            {
                _availabilityDateRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _availabilityDate = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="AvailabilityDateRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? AvailabilityDateDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(AvailabilityDateRaw);
            set => AvailabilityDateRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The [body style](https://support.google.com/google-ads/answer/14157085) of the vehicle.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("bodyStyle")]
        public virtual string BodyStyle { get; set; }

        /// <summary>
        /// [Brand](https://support.google.com/merchants/answer/6324351) of the item. For example, "Google".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("brand")]
        public virtual string Brand { get; set; }

        /// <summary>URL for the canonical version of your item's landing page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("canonicalLink")]
        public virtual string CanonicalLink { get; set; }

        /// <summary>Rules for carrier-based shipping.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("carrierShipping")]
        public virtual System.Collections.Generic.IList<CarrierShipping> CarrierShipping { get; set; }

        /// <summary>
        /// Product Certifications, for example for energy efficiency labeling of products recorded in the [EU
        /// EPREL](https://eprel.ec.europa.eu/screen/home) database. For more information, see
        /// [Certification](https://support.google.com/merchants/answer/13528839).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certifications")]
        public virtual System.Collections.Generic.IList<ProductCertification> Certifications { get; set; }

        /// <summary>
        /// Whether the vehicle is OEM [certified pre-owned](https://support.google.com/google-ads/answer/14156475).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certifiedPreOwned")]
        public virtual System.Nullable<bool> CertifiedPreOwned { get; set; }

        /// <summary>Extra fields to export to the Cloud Retail program.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("cloudExportAdditionalProperties")]
        public virtual System.Collections.Generic.IList<CloudExportAdditionalProperties> CloudExportAdditionalProperties { get; set; }

        /// <summary>The [co2 emission](https://support.google.com/google-ads/answer/14546146) of the vehicle.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("co2Emissions")]
        public virtual Co2Emissions Co2Emissions { get; set; }

        /// <summary>
        /// [Color](https://support.google.com/merchants/answer/6324487) of the item. For example, "red".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("color")]
        public virtual string Color { get; set; }

        /// <summary>[Condition](https://support.google.com/merchants/answer/6324469) or state of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("condition")]
        public virtual string Condition { get; set; }

        /// <summary>Cost of goods sold. Used for gross profit reporting.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("costOfGoodsSold")]
        public virtual Price CostOfGoodsSold { get; set; }

        /// <summary>
        /// [Custom label 0](https://support.google.com/merchants/answer/6324473) for custom grouping of items in a
        /// Shopping campaign.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customLabel0")]
        public virtual string CustomLabel0 { get; set; }

        /// <summary>
        /// [Custom label 1](https://support.google.com/merchants/answer/6324473) for custom grouping of items in a
        /// Shopping campaign.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customLabel1")]
        public virtual string CustomLabel1 { get; set; }

        /// <summary>
        /// [Custom label 2](https://support.google.com/merchants/answer/6324473) for custom grouping of items in a
        /// Shopping campaign.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customLabel2")]
        public virtual string CustomLabel2 { get; set; }

        /// <summary>
        /// [Custom label 3](https://support.google.com/merchants/answer/6324473) for custom grouping of items in a
        /// Shopping campaign.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customLabel3")]
        public virtual string CustomLabel3 { get; set; }

        /// <summary>
        /// [Custom label 4](https://support.google.com/merchants/answer/6324473) for custom grouping of items in a
        /// Shopping campaign.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customLabel4")]
        public virtual string CustomLabel4 { get; set; }

        /// <summary>
        /// The date the vehicle was first registered. Format: `YYYY-MM`. See the [Date first
        /// registered](https://support.google.com/google-ads/answer/14546138) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("dateFirstRegistered")]
        public virtual string DateFirstRegistered { get; set; }

        /// <summary>Description of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("description")]
        public virtual string Description { get; set; }

        private string _disclosureDateRaw;

        private object _disclosureDate;

        /// <summary>
        /// The date time when an offer becomes visible in search results across Google’s YouTube surfaces, in [ISO
        /// 8601](http://en.wikipedia.org/wiki/ISO_8601) format. See [Disclosure
        /// date](https://support.google.com/merchants/answer/13034208) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("disclosureDate")]
        public virtual string DisclosureDateRaw
        {
            get => _disclosureDateRaw;
            set
            {
                _disclosureDate = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _disclosureDateRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="DisclosureDateRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use DisclosureDateDateTimeOffset instead.")]
        public virtual object DisclosureDate
        {
            get => _disclosureDate;
            set
            {
                _disclosureDateRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _disclosureDate = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="DisclosureDateRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? DisclosureDateDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(DisclosureDateRaw);
            set => DisclosureDateRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The display address of the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayAddress")]
        public virtual DisplayAddress DisplayAddress { get; set; }

        /// <summary>An identifier for an item for dynamic remarketing campaigns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayAdsId")]
        public virtual string DisplayAdsId { get; set; }

        /// <summary>URL directly to your item's landing page for dynamic remarketing campaigns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayAdsLink")]
        public virtual string DisplayAdsLink { get; set; }

        /// <summary>
        /// Advertiser-specified recommendations. For more information, see [Display ads attribute
        /// specification](https://support.google.com/merchants/answer/6069387).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayAdsSimilarIds")]
        public virtual System.Collections.Generic.IList<string> DisplayAdsSimilarIds { get; set; }

        /// <summary>Title of an item for dynamic remarketing campaigns.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayAdsTitle")]
        public virtual string DisplayAdsTitle { get; set; }

        /// <summary>
        /// Offer margin for dynamic remarketing campaigns. For more information, see [Display ads
        /// attribute](https://support.google.com/merchants/answer/6069387).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("displayAdsValue")]
        public virtual System.Nullable<double> DisplayAdsValue { get; set; }

        /// <summary>
        /// Optional. Contains a list of PDF [document URLs](https://support.google.com/merchants/answer/17084656) for
        /// the product. Examples are training manuals, user guides, assembly instructions, package inserts, etc. Must
        /// start with "http://" or "https://"), ASCII characters only, and RFC 3986 compliant.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("documentLinks")]
        public virtual System.Collections.Generic.IList<string> DocumentLinks { get; set; }

        /// <summary>
        /// The [electric range](https://support.google.com/google-ads/answer/15162232) of the vehicle in miles/kms.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("electricRange")]
        public virtual Mileage ElectricRange { get; set; }

        /// <summary>
        /// The [emission standard](https://support.google.com/google-ads/answer/14869021) of the vehicle.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("emissionsStandard")]
        public virtual string EmissionsStandard { get; set; }

        /// <summary>
        /// The [energy consumption](https://support.google.com/google-ads/answer/14546149) of the vehicle.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("energyConsumption")]
        public virtual EnergyConsumption EnergyConsumption { get; set; }

        /// <summary>
        /// The [energy efficiency class](https://support.google.com/merchants/answer/7562785) as defined in EU
        /// directive 2010/30/EU.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("energyEfficiencyClass")]
        public virtual string EnergyEfficiencyClass { get; set; }

        /// <summary>The [engine](https://support.google.com/google-ads/answer/14156068) type of the vehicle.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("engine")]
        public virtual string Engine { get; set; }

        /// <summary>
        /// The list of destinations to exclude for this target (corresponds to unchecked check boxes in Merchant
        /// Center). For more information, see [Excluded
        /// destination](https://support.google.com/merchants/answer/6324486). Note: We recommend setting destinations
        /// on datasources level for most use cases. Use this field within products to only setup exceptions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("excludedDestinations")]
        public virtual System.Collections.Generic.IList<string> ExcludedDestinations { get; set; }

        private string _expirationDateRaw;

        private object _expirationDate;

        /// <summary>
        /// Date on which the item should expire, as specified upon insertion, in [ISO
        /// 8601](http://en.wikipedia.org/wiki/ISO_8601) format. The actual expiration date is exposed in
        /// `productstatuses` as [googleExpirationDate](https://support.google.com/merchants/answer/6324499) and might
        /// be earlier if `expirationDate` is too far in the future.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("expirationDate")]
        public virtual string ExpirationDateRaw
        {
            get => _expirationDateRaw;
            set
            {
                _expirationDate = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _expirationDateRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="ExpirationDateRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use ExpirationDateDateTimeOffset instead.")]
        public virtual object ExpirationDate
        {
            get => _expirationDate;
            set
            {
                _expirationDateRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _expirationDate = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="ExpirationDateRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? ExpirationDateDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(ExpirationDateRaw);
            set => ExpirationDateRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>
        /// Required for multi-seller accounts. Use this attribute if you're a marketplace uploading products for
        /// various sellers to your multi-seller account.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("externalSellerId")]
        public virtual string ExternalSellerId { get; set; }

        /// <summary>Conditions to be met for a product to have free shipping.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("freeShippingThreshold")]
        public virtual System.Collections.Generic.IList<FreeShippingThreshold> FreeShippingThreshold { get; set; }

        /// <summary>
        /// The [fuel consumption](https://support.google.com/google-ads/answer/14543580) of the vehicle.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fuelConsumption")]
        public virtual FuelConsumption FuelConsumption { get; set; }

        /// <summary>
        /// The fuel consumption of the vehicle when the hybrid battery is discharged. See the [Help Center
        /// article](https://support.google.com/google-ads/answer/15162033) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("fuelConsumptionDischargedBattery")]
        public virtual FuelConsumption FuelConsumptionDischargedBattery { get; set; }

        /// <summary>Target [gender](https://support.google.com/merchants/answer/6324479) of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gender")]
        public virtual string Gender { get; set; }

        /// <summary>
        /// Google's category of the item (see [Google product
        /// taxonomy](https://support.google.com/merchants/answer/1705911)). When querying products, this field will
        /// contain the user provided value. There is currently no way to get back the auto assigned google product
        /// categories through the API.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleProductCategory")]
        public virtual string GoogleProductCategory { get; set; }

        /// <summary>
        /// Global Trade Item Numbers ([GTIN](https://support.google.com/merchants/answer/6324461)) of the item. You can
        /// provide up to 10 GTINs.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("gtins")]
        public virtual System.Collections.Generic.IList<string> Gtins { get; set; }

        /// <summary>The handling cutoff times for shipping.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("handlingCutoffTimes")]
        public virtual System.Collections.Generic.IList<HandlingCutoffTime> HandlingCutoffTimes { get; set; }

        /// <summary>
        /// Set this value to false when the item does not have unique product identifiers appropriate to its category,
        /// such as GTIN, MPN, and brand. Defaults to true, if not provided.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("identifierExists")]
        public virtual System.Nullable<bool> IdentifierExists { get; set; }

        /// <summary>URL of an image of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("imageLink")]
        public virtual string ImageLink { get; set; }

        /// <summary>
        /// The list of destinations to include for this target (corresponds to checked check boxes in Merchant Center).
        /// Default destinations are always included unless provided in `excludedDestinations`. For more information,
        /// see [Included destination](https://support.google.com/merchants/answer/7501026). Note: We recommend setting
        /// destinations on datasources level for most use cases. Use this field within products to only setup
        /// exceptions.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("includedDestinations")]
        public virtual System.Collections.Generic.IList<string> IncludedDestinations { get; set; }

        /// <summary>Number and amount of installments to pay for an item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("installment")]
        public virtual ProductInstallment Installment { get; set; }

        /// <summary>
        /// Whether the item is a business-defined sub-API. A [sub-API]
        /// (https://support.google.com/merchants/answer/6324449) is a custom grouping of different products sold by a
        /// business for a single price.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("isBundle")]
        public virtual System.Nullable<bool> IsBundle { get; set; }

        /// <summary>Shared identifier for all variants of the same product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("itemGroupId")]
        public virtual string ItemGroupId { get; set; }

        /// <summary>
        /// Optional. Represents the [title of the product group](https://support.google.com/merchants/answer/17085146)
        /// to which this variant product belongs. This can be used along with the [item group
        /// id](https://support.google.com/merchants/answer/6324507) attribute. It lets you perform better grouping of
        /// variant products, and helps identifying common product characteristics more efficiently.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("itemGroupTitle")]
        public virtual string ItemGroupTitle { get; set; }

        /// <summary>
        /// The latitude of the property. The value must be between -90 (inclusive) and 90 (inclusive), up to 6 decimal
        /// places.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("latitude")]
        public virtual System.Nullable<double> Latitude { get; set; }

        /// <summary>The lease term of the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("leaseTerm")]
        public virtual LeaseTerm LeaseTerm { get; set; }

        /// <summary>
        /// Additional URLs of lifestyle images of the item, used to explicitly identify images that showcase your item
        /// in a real-world context. See the [Help Center article](https://support.google.com/merchants/answer/9103186)
        /// for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lifestyleImageLinks")]
        public virtual System.Collections.Generic.IList<string> LifestyleImageLinks { get; set; }

        /// <summary>URL directly linking to your item's page on your online store.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("link")]
        public virtual string Link { get; set; }

        /// <summary>
        /// [Link template](https://support.google.com/merchants/answer/13871172) for business hosted local storefront.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("linkTemplate")]
        public virtual string LinkTemplate { get; set; }

        /// <summary>
        /// The longitude of the property. The value must be between -180 (inclusive) and 180 (inclusive), up to 6
        /// decimal places.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("longitude")]
        public virtual System.Nullable<double> Longitude { get; set; }

        /// <summary>Loyalty points that users receive after purchasing the item. Japan only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loyaltyPoints")]
        public virtual LoyaltyPoints LoyaltyPoints { get; set; }

        /// <summary>
        /// A list of loyalty program information that is used to surface loyalty benefits (for example, better pricing,
        /// points, etc) to the user of this item.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loyaltyPrograms")]
        public virtual System.Collections.Generic.IList<LoyaltyProgram> LoyaltyPrograms { get; set; }

        /// <summary>
        /// The [material](https://support.google.com/merchants/answer/6324410) of which the item is made. For example,
        /// "Leather" or "Cotton".
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("material")]
        public virtual string Material { get; set; }

        /// <summary>
        /// The [energy efficiency class](https://support.google.com/merchants/answer/7562785) as defined in EU
        /// directive 2010/30/EU.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxEnergyEfficiencyClass")]
        public virtual string MaxEnergyEfficiencyClass { get; set; }

        /// <summary>Maximal product handling time (in business days).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxHandlingTime")]
        public virtual System.Nullable<long> MaxHandlingTime { get; set; }

        /// <summary>Maximum retail price (MRP) of the item. Applicable to India only.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maximumRetailPrice")]
        public virtual Price MaximumRetailPrice { get; set; }

        /// <summary>
        /// The number of miles/kms on the vehicle. See the
        /// [Mileage](https://support.google.com/google-ads/answer/14156166) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mileage")]
        public virtual Mileage Mileage { get; set; }

        /// <summary>
        /// The [energy efficiency class](https://support.google.com/merchants/answer/7562785) as defined in EU
        /// directive 2010/30/EU.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minEnergyEfficiencyClass")]
        public virtual string MinEnergyEfficiencyClass { get; set; }

        /// <summary>Minimal product handling time (in business days).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minHandlingTime")]
        public virtual System.Nullable<long> MinHandlingTime { get; set; }

        /// <summary>
        /// The [minimum value](https://support.google.com/merchants/answer/16989009) in the cart before a customer can
        /// initiate checkout. Supports multiple minimum order values. Different minimum order values can be specified
        /// per country, service and surface. Maximum entries: 100.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minimumOrderValues")]
        public virtual System.Collections.Generic.IList<ProductMinimumOrderValue> MinimumOrderValues { get; set; }

        /// <summary>URL for the mobile-optimized version of your item's landing page.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mobileLink")]
        public virtual string MobileLink { get; set; }

        /// <summary>
        /// [Link template](https://support.google.com/merchants/answer/13870216) for business hosted local storefront
        /// optimized for mobile devices.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mobileLinkTemplate")]
        public virtual string MobileLinkTemplate { get; set; }

        /// <summary>
        /// The [Model](https://support.google.com/google-ads/answer/14154511) of the vehicle, such as `LX`, `EX`, and
        /// others.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("model")]
        public virtual string Model { get; set; }

        /// <summary>
        /// Manufacturer Part Number ([MPN](https://support.google.com/merchants/answer/6324482)) of the item.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mpn")]
        public virtual string Mpn { get; set; }

        /// <summary>The number of identical products in a business-defined multipack.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("multipack")]
        public virtual System.Nullable<long> Multipack { get; set; }

        /// <summary>The neighborhood (locality) of the property, such as `Wallingford`, `Greenwood`, etc.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("neighborhood")]
        public virtual string Neighborhood { get; set; }

        /// <summary>
        /// The number of bathrooms in the property. The value must be greater than 0 and a multiple of 0.5.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("numberOfBathrooms")]
        public virtual System.Nullable<double> NumberOfBathrooms { get; set; }

        /// <summary>
        /// The number of bedrooms in the property. The value must be greater than or equal to 0 and a multiple of 1.0.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("numberOfBedrooms")]
        public virtual System.Nullable<double> NumberOfBedrooms { get; set; }

        /// <summary>
        /// The number of units available for a specific floor plan of the property. The value must be greater than 0.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("numberOfUnits")]
        public virtual System.Nullable<long> NumberOfUnits { get; set; }

        /// <summary>
        /// The item's [pattern](https://support.google.com/merchants/answer/6324483). For example, polka dots.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pattern")]
        public virtual string Pattern { get; set; }

        /// <summary>
        /// Publication of this item will be temporarily [paused](https://support.google.com/merchants/answer/11909930).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pause")]
        public virtual string Pause { get; set; }

        /// <summary>The pet policy for the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("petPolicy")]
        public virtual PetPolicy PetPolicy { get; set; }

        /// <summary>
        /// Optional. The [pickup cost](https://support.google.com/merchants/answer/16988704) for an item when a
        /// customer buys it online and picks it up at a store.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pickupCost")]
        public virtual PickupCost PickupCost { get; set; }

        /// <summary>The [pickup](https://support.google.com/merchants/answer/14634021) option for the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pickupMethod")]
        public virtual string PickupMethod { get; set; }

        /// <summary>
        /// Item store pickup timeline. For more information, see [Pickup
        /// SLA](https://support.google.com/merchants/answer/14635400).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("pickupSla")]
        public virtual string PickupSla { get; set; }

        /// <summary>
        /// Optional. Indicates the [popularity](https://support.google.com/merchants/answer/17085297) of the product in
        /// a merchant's inventory. Using a scale of 0.0 (lowest) to 100.0 (highest).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("popularityRank")]
        public virtual System.Nullable<float> PopularityRank { get; set; }

        /// <summary>Price of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("price")]
        public virtual Price Price { get; set; }

        /// <summary>Technical specification or additional product details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productDetails")]
        public virtual System.Collections.Generic.IList<ProductDetail> ProductDetails { get; set; }

        /// <summary>The product fee for the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productFee")]
        public virtual System.Collections.Generic.IList<ProductFee> ProductFee { get; set; }

        /// <summary>
        /// The height of the product in the units provided. The value must be between 0 (exclusive) and 3000
        /// (inclusive).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productHeight")]
        public virtual ProductDimension ProductHeight { get; set; }

        /// <summary>
        /// Bullet points describing the most relevant [product
        /// highlights](https://support.google.com/merchants/answer/9216100).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productHighlights")]
        public virtual System.Collections.Generic.IList<string> ProductHighlights { get; set; }

        /// <summary>
        /// The length of the product in the units provided. The value must be between 0 (exclusive) and 3000
        /// (inclusive).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productLength")]
        public virtual ProductDimension ProductLength { get; set; }

        /// <summary>
        /// Categories of the item (formatted as in [product data
        /// specification](https://support.google.com/merchants/answer/7052112#product_category)).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productTypes")]
        public virtual System.Collections.Generic.IList<string> ProductTypes { get; set; }

        /// <summary>
        /// The weight of the product in the units provided. The value must be between 0 (exclusive) and 2000
        /// (inclusive).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productWeight")]
        public virtual ProductWeight ProductWeight { get; set; }

        /// <summary>
        /// The width of the product in the units provided. The value must be between 0 (exclusive) and 3000
        /// (inclusive).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productWidth")]
        public virtual ProductDimension ProductWidth { get; set; }

        /// <summary>The unique ID of a promotion.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("promotionIds")]
        public virtual System.Collections.Generic.IList<string> PromotionIds { get; set; }

        /// <summary>The name of the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("propertyName")]
        public virtual string PropertyName { get; set; }

        /// <summary>The type of property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("propertyType")]
        public virtual string PropertyType { get; set; }

        /// <summary>
        /// Optional. Contains user-, merchant-, and manufacturer-authored [questions and
        /// answers](https://support.google.com/merchants/answer/17085211) about the product. Max 30 question and answer
        /// pairs. Max 10000 characters total. Each question can have max 1000 characters. Each answer can have max 1000
        /// characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("questionsAndAnswers")]
        public virtual System.Collections.Generic.IList<QuestionAndAnswer> QuestionsAndAnswers { get; set; }

        /// <summary>
        /// Optional. Specifies how other [products are related](https://support.google.com/merchants/answer/17085213)
        /// to this product.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relatedProducts")]
        public virtual System.Collections.Generic.IList<RelatedProduct> RelatedProducts { get; set; }

        /// <summary>
        /// The return label of the product, used to group products in account-level return policies. Max. 100
        /// characters. For more information, see [Return policy
        /// label](https://support.google.com/merchants/answer/9445425).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("returnPolicyLabel")]
        public virtual string ReturnPolicyLabel { get; set; }

        /// <summary>
        /// Optional. [Return rules](https://support.google.com/merchants/answer/17081382) for the product.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("returns")]
        public virtual System.Collections.Generic.IList<Returns> Returns { get; set; }

        /// <summary>Advertised sale price of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salePrice")]
        public virtual Price SalePrice { get; set; }

        /// <summary>
        /// Date range during which the item is on sale, see [product data
        /// specification](https://support.google.com/merchants/answer/7052112#price_and_availability).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("salePriceEffectiveDate")]
        public virtual Interval SalePriceEffectiveDate { get; set; }

        /// <summary>
        /// The quantity of the product that is available for selling on Google. Supported only for online products.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sellOnGoogleQuantity")]
        public virtual System.Nullable<long> SellOnGoogleQuantity { get; set; }

        /// <summary>Shipping rules.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shipping")]
        public virtual System.Collections.Generic.IList<Shipping> Shipping { get; set; }

        /// <summary>
        /// The business days during which orders can be handled. If not provided, Monday to Friday business days will
        /// be assumed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingHandlingBusinessDays")]
        public virtual System.Collections.Generic.IList<ShippingBusinessDaysConfig> ShippingHandlingBusinessDays { get; set; }

        /// <summary>Height of the item for shipping.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingHeight")]
        public virtual ShippingDimension ShippingHeight { get; set; }

        /// <summary>
        /// The shipping label of the product, used to group products in account-level shipping rules. Max. 100
        /// characters. For more information, see [Shipping label](https://support.google.com/merchants/answer/6324504).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingLabel")]
        public virtual string ShippingLabel { get; set; }

        /// <summary>Length of the item for shipping.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingLength")]
        public virtual ShippingDimension ShippingLength { get; set; }

        /// <summary>
        /// The business days during which orders are in transit. If not provided, Monday to Friday business days will
        /// be assumed.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingTransitBusinessDays")]
        public virtual System.Collections.Generic.IList<ShippingBusinessDaysConfig> ShippingTransitBusinessDays { get; set; }

        /// <summary>Weight of the item for shipping.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingWeight")]
        public virtual ShippingWeight ShippingWeight { get; set; }

        /// <summary>Width of the item for shipping.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingWidth")]
        public virtual ShippingDimension ShippingWidth { get; set; }

        /// <summary>
        /// List of country codes [(ISO 3166-1 alpha-2)](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2) to exclude
        /// the offer from Shopping Ads destination. Countries from this list are removed from countries configured in
        /// data source settings.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shoppingAdsExcludedCountries")]
        public virtual System.Collections.Generic.IList<string> ShoppingAdsExcludedCountries { get; set; }

        /// <summary>The short title of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shortTitle")]
        public virtual string ShortTitle { get; set; }

        /// <summary>
        /// Size of the item. Only one value is allowed. For variants with different sizes, insert a separate product
        /// for each size with the same `itemGroupId` value, see
        /// [Size](https://support.google.com/merchants/answer/6324492).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("size")]
        public virtual string Size { get; set; }

        /// <summary>
        /// System in which the size is specified. Recommended for apparel items. For more information, see [Size
        /// system](https://support.google.com/merchants/answer/6324502).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sizeSystem")]
        public virtual string SizeSystem { get; set; }

        /// <summary>
        /// The cut of the item. It can be used to represent combined size types for apparel items. You can provide up
        /// to two `SizeType` values, for example, `["PETITE", "MATERNITY"]` or `["BIG", "TALL"]`. For more information,
        /// see [Size type](https://support.google.com/merchants/answer/6324497).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sizeTypes")]
        public virtual System.Collections.Generic.IList<string> SizeTypes { get; set; }

        /// <summary>The specialty housing type for the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("specialtyHousingType")]
        public virtual string SpecialtyHousingType { get; set; }

        /// <summary>Structured description, for algorithmically (AI)-generated descriptions.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("structuredDescription")]
        public virtual StructuredDescription StructuredDescription { get; set; }

        /// <summary>Structured title, for algorithmically (AI)-generated titles.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("structuredTitle")]
        public virtual StructuredTitle StructuredTitle { get; set; }

        /// <summary>
        /// Number of periods (weeks, months or years) and amount of payment per period for an item with an associated
        /// subscription contract.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("subscriptionCost")]
        public virtual SubscriptionCost SubscriptionCost { get; set; }

        /// <summary>The list of sustainability incentive programs.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sustainabilityIncentives")]
        public virtual System.Collections.Generic.IList<ProductSustainabilityIncentive> SustainabilityIncentives { get; set; }

        /// <summary>Title of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("title")]
        public virtual string Title { get; set; }

        /// <summary>
        /// The transit time label of the product, used to group product in account-level transit time tables.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("transitTimeLabel")]
        public virtual string TransitTimeLabel { get; set; }

        /// <summary>
        /// The [Trim](https://support.google.com/google-ads/answer/14154176) of the vehicle model, such as `S`, `SV`,
        /// `SL` and others.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("trim")]
        public virtual string Trim { get; set; }

        /// <summary>The unit area of the property, such as `1000 sqft`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unitArea")]
        public virtual UnitArea UnitArea { get; set; }

        /// <summary>The preference of the denominator of the unit price.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unitPricingBaseMeasure")]
        public virtual UnitPricingBaseMeasure UnitPricingBaseMeasure { get; set; }

        /// <summary>The measure and dimension of an item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unitPricingMeasure")]
        public virtual UnitPricingMeasure UnitPricingMeasure { get; set; }

        /// <summary>The utilities included for the property.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("utilitiesIncluded")]
        public virtual System.Collections.Generic.IList<string> UtilitiesIncluded { get; set; }

        /// <summary>
        /// Optional. Contains the [list of all variant-identifying
        /// options](https://support.google.com/merchants/answer/17085214) of this product.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("variantOptions")]
        public virtual System.Collections.Generic.IList<VariantOption> VariantOptions { get; set; }

        /// <summary>
        /// The all-in advertised price for a vehicle, which includes costs for the following – any accessories attached
        /// to the vehicle, environmental levies, extra warranty, fuel, freight, pre-delivery inspection (PDI), dealer
        /// fees for handling licensing, provincial regulatory fees, miscellaneous dealer charges for security etching
        /// and nitrogen tire fill, and factory-to-customer or dealer-to-customer discounts or incentives. See the
        /// [Vehicle all-in price](https://support.google.com/google-ads/answer/14156981) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vehicleAllInPrice")]
        public virtual Price VehicleAllInPrice { get; set; }

        /// <summary>
        /// The miscellaneous expenses like insurance and registration fees of the vehicle. See the [Vehicle
        /// expenses](https://support.google.com/google-ads/answer/15957154) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vehicleExpenses")]
        public virtual Price VehicleExpenses { get; set; }

        /// <summary>
        /// Whether the vehicle is sold with mandatory inspection and maintenance performed before delivery. See the
        /// [Vehicle mandatory inspection included](https://support.google.com/google-ads/answer/15956630) for more
        /// information.`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vehicleMandatoryInspectionIncluded")]
        public virtual System.Nullable<bool> VehicleMandatoryInspectionIncluded { get; set; }

        /// <summary>
        /// The MSRP (Manufacturer Suggested Retail Price) for the vehicle in its current configuration. See the
        /// [Vehicle MSRP](https://support.google.com/google-ads/answer/14154171) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vehicleMsrp")]
        public virtual Price VehicleMsrp { get; set; }

        /// <summary>The [price type](https://support.google.com/google-ads/answer/14592783) of the vehicle.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vehiclePriceType")]
        public virtual string VehiclePriceType { get; set; }

        /// <summary>
        /// Optional. A list of video URLs for the item. Use this attribute to provide more visuals for your product
        /// beyond your image attributes. See the [Help Center
        /// article](https://support.google.com/merchants/answer/15216925) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("videoLinks")]
        public virtual System.Collections.Generic.IList<string> VideoLinks { get; set; }

        /// <summary>
        /// The [Vehicle Identification Number (VIN)](https://support.google.com/google-ads/answer/14154510) of the
        /// vehicle.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("vin")]
        public virtual string Vin { get; set; }

        /// <summary>
        /// URL of the 3D image of the item. See the [Help Center
        /// article](https://support.google.com/merchants/answer/13674896) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("virtualModelLink")]
        public virtual string VirtualModelLink { get; set; }

        /// <summary>The [`warranty`](https://support.google.com/merchants/answer/18562485) of the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("warranty")]
        public virtual Warranty Warranty { get; set; }

        /// <summary>The [Year](https://support.google.com/google-ads/answer/14152816) of the vehicle model.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("year")]
        public virtual System.Nullable<long> Year { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Product [certification](https://support.google.com/merchants/answer/13528839), initially introduced for EU
    /// energy efficiency labeling compliance using the EU EPREL database.
    /// </summary>
    public class ProductCertification : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The certification authority.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificationAuthority")]
        public virtual string CertificationAuthority { get; set; }

        /// <summary>The certification code. Maximum length is 2000 characters.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificationCode")]
        public virtual string CertificationCode { get; set; }

        /// <summary>
        /// Optional. URL to the certification document (eg. `https://www.example.com/document`), for example, the
        /// product data sheet or fiche required by UK's DESNZ or EU's EPREL. Maximum length is 2000 characters. For
        /// more information, see [Certification](https://support.google.com/merchants/answer/13528839).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificationDocumentLink")]
        public virtual string CertificationDocumentLink { get; set; }

        /// <summary>
        /// Optional. URL to the certification label (eg. `https://www.example.com/label`), for example, the energy
        /// efficiency label required by UK's DESNZ or EU's EPREL. Maximum length is 2000 characters. For more
        /// information, see [Certification](https://support.google.com/merchants/answer/13528839).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificationLabelLink")]
        public virtual string CertificationLabelLink { get; set; }

        /// <summary>The name of the certification.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificationName")]
        public virtual string CertificationName { get; set; }

        /// <summary>
        /// The certification value (also known as class, level or grade), for example "A+", "C", "gold". Maximum length
        /// is 2000 characters.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("certificationValue")]
        public virtual string CertificationValue { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The change that happened to the product including old value, new value, country code as the region code and
    /// reporting context.
    /// </summary>
    public class ProductChange : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The new value of the changed resource or attribute. If empty, it means that the product was deleted. Will
        /// have one of these values : (`approved`, `pending`, `disapproved`, ``)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("newValue")]
        public virtual string NewValue { get; set; }

        /// <summary>
        /// The old value of the changed resource or attribute. If empty, it means that the product was created. Will
        /// have one of these values : (`approved`, `pending`, `disapproved`, ``)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("oldValue")]
        public virtual string OldValue { get; set; }

        /// <summary>Countries that have the change (if applicable). Represented in the ISO 3166 format.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("regionCode")]
        public virtual string RegionCode { get; set; }

        /// <summary>
        /// Reporting contexts that have the change (if applicable). Currently this field supports only (`SHOPPING_ADS`,
        /// `LOCAL_INVENTORY_ADS`, `YOUTUBE_SHOPPING`, `YOUTUBE_CHECKOUT`, `YOUTUBE_AFFILIATE`) from the enum value
        /// [ReportingContextEnum](/merchant/api/reference/rest/Shared.Types/ReportingContextEnum)
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("reportingContext")]
        public virtual string ReportingContext { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The product details.</summary>
    public class ProductDetail : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The name of the product detail.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("attributeName")]
        public virtual string AttributeName { get; set; }

        /// <summary>The value of the product detail.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("attributeValue")]
        public virtual string AttributeValue { get; set; }

        /// <summary>The section header used to group a set of product details.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("sectionName")]
        public virtual string SectionName { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The dimension of the product.</summary>
    public class ProductDimension : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The dimension units. Acceptable values are: * "`in`" * "`cm`"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>
        /// Required. The dimension value represented as a number. The value can have a maximum precision of four
        /// decimal places.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The product fee attribute containing type and amount.</summary>
    public class ProductFee : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The amount of product fee.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("amount")]
        public virtual Price Amount { get; set; }

        /// <summary>The type of product fee.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// This resource represents input data you submit for a product, not the processed product that you see in Merchant
    /// Center, in Shopping ads, or across Google surfaces. Product inputs, rules and supplemental data source data are
    /// combined to create the processed Product. For more information, see [Manage
    /// products](https://developers.google.com/merchant/api/guides/products/overview), [Add and manage
    /// products](https://developers.google.com/merchant/api/guides/products/add-manage), [Make frequent updates to your
    /// products](https://developers.google.com/merchant/api/guides/products/frequent-updates), and [Manage API data
    /// sources](https://developers.google.com/merchant/api/guides/data-sources/api-sources#create-primary-data-source).
    /// Required product input attributes to pass data validation checks are primarily defined in the [Products Data
    /// Specification](https://support.google.com/merchants/answer/188494). The following attributes are required:
    /// feedLabel, contentLanguage and offerId. After inserting, updating, or deleting a product input, it may take
    /// several minutes before the processed product can be retrieved. All fields in the product input and its
    /// sub-messages match the English name of their corresponding attribute in the [Products Data
    /// Specification](https://support.google.com/merchants/answer/188494) with [some
    /// exceptions](https://support.google.com/merchants/answer/7052112). The following reference documentation lists
    /// the field names in the **camelCase** casing style while the Products Data Specification lists the names in the
    /// **snake_case** casing style.
    /// </summary>
    public class ProductInput : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Output only. The **unpadded base64url encoded name** of the product input. Format:
        /// `accounts/{account}/productInputs/{productinput}` where the last section `productinput` is the unpadded
        /// base64url encoding of the `content_language~feed_label~offer_id` name. Example:
        /// `accounts/123/productInputs/ZW5-VVN-c2t1LzEyMw` for the decoded product input name
        /// `accounts/123/productInputs/en~US~sku/123`. This field can be used directly as input to the API methods that
        /// require the product input name to be encoded if it contains special characters, for example
        /// [`GetProductInput`](https://developers.google.com/merchant/api/reference/rest/products_v1/accounts.productInputs/get).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("base64EncodedName")]
        public virtual string Base64EncodedName { get; set; }

        /// <summary>
        /// Output only. The **unpadded base64url encoded name** of the processed product. Format:
        /// `accounts/{account}/products/{product}` where the last section `product` is the unpadded base64url encoding
        /// of the `content_language~feed_label~offer_id` name. Example: `accounts/123/products/ZW5-VVN-c2t1LzEyMw` for
        /// the decoded product name `accounts/123/products/en~US~sku/123`. This field can be used directly as input to
        /// the API methods that require the product name to be encoded if it contains special characters, for example
        /// [`GetProduct`](https://developers.google.com/merchant/api/reference/rest/products_v1/accounts.products/get).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("base64EncodedProduct")]
        public virtual string Base64EncodedProduct { get; set; }

        /// <summary>
        /// Required. Immutable. The two-letter [ISO 639-1](http://en.wikipedia.org/wiki/ISO_639-1) language code for
        /// the product.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("contentLanguage")]
        public virtual string ContentLanguage { get; set; }

        /// <summary>
        /// Optional. A list of custom (merchant-provided) attributes. It can also be used for submitting any attribute
        /// of the data specification in its generic form (for example, `{ "name": "size type", "value": "regular" }`).
        /// This is useful for submitting attributes not explicitly exposed by the API. Maximum allowed number of
        /// characters for each custom attribute is 10240 (represents sum of characters for name and value). Maximum
        /// 2500 custom attributes can be set per product, with total size of 102.4kB. Underscores in custom attribute
        /// names are replaced by spaces upon insertion.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("customAttributes")]
        public virtual System.Collections.Generic.IList<CustomAttribute> CustomAttributes { get; set; }

        /// <summary>
        /// Required. Immutable. The feed label that lets you categorize and identify your products. The maximum allowed
        /// characters are 20, and the supported characters are `A-Z`, `0-9`, hyphen, and underscore. The feed label
        /// must not include any spaces. For more information, see [Using feed
        /// labels](//support.google.com/merchants/answer/14994087).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("feedLabel")]
        public virtual string FeedLabel { get; set; }

        /// <summary>
        /// Immutable. Determines whether the product is **only** targeting local destinations and whether the product
        /// name should be distinguished with a `local~` prefix. For example,
        /// `accounts/123/productInputs/local~en~US~sku123`. If a product that is not `legacy_local` is already
        /// targeting local destinations, creating a `legacy_local` product with an otherwise matching name will fail.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("legacyLocal")]
        public virtual System.Nullable<bool> LegacyLocal { get; set; }

        /// <summary>
        /// Identifier. The name of the product. Format: `accounts/{account}/productInputs/{productinput}` The
        /// {productinput} segment is a unique identifier for the product. This identifier must be unique within a
        /// merchant account and generally follows the structure: `content_language~feed_label~offer_id`. Example:
        /// `en~US~sku123` For legacy local products, the structure is: `local~content_language~feed_label~offer_id`.
        /// Example: `local~en~US~sku123` The format of the {productinput} segment in the URL is automatically detected
        /// by the server, supporting two options: 1. **Encoded Format**: The `{productinput}` segment is an unpadded
        /// base64url encoded string (RFC 4648 Section 5). The decoded string must result in the
        /// `content_language~feed_label~offer_id` structure. This encoding MUST be used if any part of the product
        /// identifier (like `offer_id`) contains characters such as `/`, `%`, or `~`. * Example: To represent the
        /// product ID `en~US~sku/123`, the `{productinput}` segment must be the unpadded base64url encoding of this
        /// string, which is `ZW5-VVN-c2t1LzEyMw`. The full resource name for the product would be
        /// `accounts/123/productInputs/ZW5-VVN-c2t1LzEyMw`. 2. **Plain Format**: The `{productinput}` segment is the
        /// tilde-separated string `content_language~feed_label~offer_id`. This format is suitable only when
        /// `content_language`, `feed_label`, and `offer_id` do not contain URL-problematic characters like `/`, `%`, or
        /// `~`. We recommend using the **Encoded Format** for all product IDs to ensure correct parsing, especially
        /// those containing special characters. The presence of tilde (`~`) characters in the `{productinput}` segment
        /// is used to differentiate between the two formats.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Required. Immutable. Your unique identifier for the product. This is the same for the product input and
        /// processed product. Leading and trailing whitespaces are stripped and multiple whitespaces are replaced by a
        /// single whitespace upon submission. This field corresponds to the [ID `[id]`
        /// attribute](https://support.google.com/merchants/answer/6324405) in the [Product data
        /// specification](https://support.google.com/merchants/answer/7052112).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("offerId")]
        public virtual string OfferId { get; set; }

        /// <summary>
        /// Output only. The name of the processed product. Format: `accounts/{account}/products/{product}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("product")]
        public virtual string Product { get; set; }

        /// <summary>Optional. A list of strongly-typed product attributes.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("productAttributes")]
        public virtual ProductAttributes ProductAttributes { get; set; }

        /// <summary>
        /// Optional. Immutable. Represents the existing version (freshness) of the product, which can be used to
        /// preserve the right order when multiple updates are done at the same time. If set, the insertion is prevented
        /// when version number is lower than the current version number of the existing product. Re-insertion (for
        /// example, product refresh after 30 days) can be performed with the current `version_number`. Only supported
        /// for insertions into primary data sources. Do not set this field for updates. Do not set this field for
        /// insertions into supplemental data sources. If the operation is prevented, the aborted exception will be
        /// thrown.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("versionNumber")]
        public virtual System.Nullable<long> VersionNumber { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>A message that represents installment.</summary>
    public class ProductInstallment : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The amount the buyer has to pay per month.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("amount")]
        public virtual Price Amount { get; set; }

        /// <summary>Optional. Annual percentage rate for `credit_type` finance</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("annualPercentageRate")]
        public virtual System.Nullable<double> AnnualPercentageRate { get; set; }

        /// <summary>Type of installment payments.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creditType")]
        public virtual string CreditType { get; set; }

        /// <summary>The up-front down payment amount the buyer has to pay.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("downpayment")]
        public virtual Price Downpayment { get; set; }

        /// <summary>
        /// Optional. The mileage allowance for the lease of the vehicle. Only applicable to vehicle products.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mileageAllowance")]
        public virtual Mileage MileageAllowance { get; set; }

        /// <summary>The number of installments the buyer has to pay.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("months")]
        public virtual System.Nullable<long> Months { get; set; }

        /// <summary>Optional. Total amount the buyer has to pay, including interest.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("totalAmount")]
        public virtual Price TotalAmount { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// [Minimum order value](https://support.google.com/merchants/answer/16989009) in the cart before the checkout is
    /// permitted.
    /// </summary>
    public class ProductMinimumOrderValue : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The [CLDR territory code](http://www.unicode.org/repos/cldr/tags/latest/common/main/en.xml) of the
        /// country to which an item will ship.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("country")]
        public virtual string Country { get; set; }

        /// <summary>Required. The minimum cart or basket value before the checkout is permitted.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("price")]
        public virtual Price Price { get; set; }

        /// <summary>
        /// A free-form description of the service class or delivery speed. This should match the service value set for
        /// the Shipping attribute. See service.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("service")]
        public virtual string Service { get; set; }

        /// <summary>
        /// The surface to which the minimum order value applies. Defaults to `ONLINE_LOCAL` if not configured.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("surface")]
        public virtual string Surface { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The status of a product, data validation issues, that is, information about a product computed asynchronously.
    /// </summary>
    public class ProductStatus : Google.Apis.Requests.IDirectResponseSchema
    {
        private string _creationDateRaw;

        private object _creationDate;

        /// <summary>
        /// Date on which the item has been created, in [ISO 8601](http://en.wikipedia.org/wiki/ISO_8601) format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("creationDate")]
        public virtual string CreationDateRaw
        {
            get => _creationDateRaw;
            set
            {
                _creationDate = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _creationDateRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="CreationDateRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use CreationDateDateTimeOffset instead.")]
        public virtual object CreationDate
        {
            get => _creationDate;
            set
            {
                _creationDateRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _creationDate = value;
            }
        }

        /// <summary><seealso cref="System.DateTimeOffset"/> representation of <see cref="CreationDateRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? CreationDateDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(CreationDateRaw);
            set => CreationDateRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The intended destinations for the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("destinationStatuses")]
        public virtual System.Collections.Generic.IList<DestinationStatus> DestinationStatuses { get; set; }

        private string _googleExpirationDateRaw;

        private object _googleExpirationDate;

        /// <summary>
        /// Date on which the item expires, in [ISO 8601](http://en.wikipedia.org/wiki/ISO_8601) format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("googleExpirationDate")]
        public virtual string GoogleExpirationDateRaw
        {
            get => _googleExpirationDateRaw;
            set
            {
                _googleExpirationDate = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _googleExpirationDateRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="GoogleExpirationDateRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use GoogleExpirationDateDateTimeOffset instead.")]
        public virtual object GoogleExpirationDate
        {
            get => _googleExpirationDate;
            set
            {
                _googleExpirationDateRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _googleExpirationDate = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="GoogleExpirationDateRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? GoogleExpirationDateDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(GoogleExpirationDateRaw);
            set => GoogleExpirationDateRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>A list of all issues associated with the product.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("itemLevelIssues")]
        public virtual System.Collections.Generic.IList<ItemLevelIssue> ItemLevelIssues { get; set; }

        private string _lastUpdateDateRaw;

        private object _lastUpdateDate;

        /// <summary>
        /// Date on which the item has been last updated, in [ISO 8601](http://en.wikipedia.org/wiki/ISO_8601) format.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("lastUpdateDate")]
        public virtual string LastUpdateDateRaw
        {
            get => _lastUpdateDateRaw;
            set
            {
                _lastUpdateDate = Google.Apis.Util.Utilities.DeserializeForGoogleFormat(value);
                _lastUpdateDateRaw = value;
            }
        }

        /// <summary><seealso cref="object"/> representation of <see cref="LastUpdateDateRaw"/>.</summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        [System.ObsoleteAttribute("This property is obsolete and may behave unexpectedly; please use LastUpdateDateDateTimeOffset instead.")]
        public virtual object LastUpdateDate
        {
            get => _lastUpdateDate;
            set
            {
                _lastUpdateDateRaw = Google.Apis.Util.Utilities.SerializeForGoogleFormat(value);
                _lastUpdateDate = value;
            }
        }

        /// <summary>
        /// <seealso cref="System.DateTimeOffset"/> representation of <see cref="LastUpdateDateRaw"/>.
        /// </summary>
        [Newtonsoft.Json.JsonIgnoreAttribute]
        public virtual System.DateTimeOffset? LastUpdateDateDateTimeOffset
        {
            get => Google.Apis.Util.DiscoveryFormat.ParseGoogleDateTimeToDateTimeOffset(LastUpdateDateRaw);
            set => LastUpdateDateRaw = Google.Apis.Util.DiscoveryFormat.FormatDateTimeOffsetToGoogleDateTime(value);
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The message that the merchant will receive to notify about product status change event. For more information,
    /// see [Product status
    /// changes](https://developers.google.com/merchant/api/guides/notifications/product-status-changes).
    /// </summary>
    public class ProductStatusChangeMessage : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The target account that owns the entity that changed. Format : `accounts/{merchant_id}`</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("account")]
        public virtual string Account { get; set; }

        /// <summary>The attribute in the resource that changed, in this case it will be always `Status`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("attribute")]
        public virtual string Attribute { get; set; }

        /// <summary>A message to describe the change that happened to the product</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("changes")]
        public virtual System.Collections.Generic.IList<ProductChange> Changes { get; set; }

        private string _eventTimeRaw;

        private object _eventTime;

        /// <summary>
        /// The time at which the event was generated. If you want to order the notification messages you receive you
        /// should rely on this field not on the order of receiving the notifications.
        /// </summary>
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

        private string _expirationTimeRaw;

        private object _expirationTime;

        /// <summary>
        /// Optional. The product expiration time. This field will not be set if the notification is sent for a product
        /// deletion event.
        /// </summary>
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
        /// The account that manages the merchant's account. can be the same as merchant id if it is standalone account.
        /// Format : `accounts/{service_provider_id}`
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("managingAccount")]
        public virtual string ManagingAccount { get; set; }

        /// <summary>The product name. Format: `accounts/{account}/products/{product}`</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resource")]
        public virtual string Resource { get; set; }

        /// <summary>The product id.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceId")]
        public virtual string ResourceId { get; set; }

        /// <summary>The resource that changed, in this case it will always be `Product`.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("resourceType")]
        public virtual string ResourceType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// Information regarding sustainability-related incentive programs such as rebates or tax relief.
    /// </summary>
    public class ProductSustainabilityIncentive : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The fixed amount of the incentive.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("amount")]
        public virtual Price Amount { get; set; }

        /// <summary>The percentage of the sale price that the incentive is applied to.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("percentage")]
        public virtual System.Nullable<double> Percentage { get; set; }

        /// <summary>Sustainability incentive program.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("type")]
        public virtual string Type { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The weight of the product.</summary>
    public class ProductWeight : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The weight unit. Acceptable values are: * "`g`" * "`kg`" * "`oz`" * "`lb`"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>
        /// Required. The weight represented as a number. The weight can have a maximum precision of four decimal
        /// places.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The question and answer for the product.</summary>
    public class QuestionAndAnswer : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>Required. The [answer](https://support.google.com/merchants/answer/17085211) text.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("answer")]
        public virtual string Answer { get; set; }

        /// <summary>Required. The [question](https://support.google.com/merchants/answer/17085211) text.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("question")]
        public virtual string Question { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Specifies how other products are related to this product.</summary>
    public class RelatedProduct : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The [identifier](https://support.google.com/merchants/answer/17085213) of the related product.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("id")]
        public virtual string Id { get; set; }

        /// <summary>
        /// Required. The [type of the identifier](https://support.google.com/merchants/answer/17085213) of the related
        /// product. For example, [GTIN](https://support.google.com/merchants/answer/6219078) or [product
        /// ID](https://support.google.com/merchants/answer/6324405).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("idType")]
        public virtual string IdType { get; set; }

        /// <summary>
        /// Required. The [type of the relationship](https://support.google.com/merchants/answer/17085213) between this
        /// product and the related product.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("relationshipType")]
        public virtual string RelationshipType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The returns of the product.</summary>
    public class Returns : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The [CLDR territory code](http://www.unicode.org/repos/cldr/tags/latest/common/main/en.xml) of the countries
        /// to which an item can be returned.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("countries")]
        public virtual System.Collections.Generic.IList<string> Countries { get; set; }

        /// <summary>The condition the item must be in to be accepted.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("itemConditions")]
        public virtual System.Collections.Generic.IList<string> ItemConditions { get; set; }

        /// <summary>The physical methods by which the item can be returned.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("methods")]
        public virtual System.Collections.Generic.IList<string> Methods { get; set; }

        /// <summary>The financial outcomes available for a return.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("outcomes")]
        public virtual System.Collections.Generic.IList<string> Outcomes { get; set; }

        /// <summary>The URL of the return policy.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("policyUrl")]
        public virtual string PolicyUrl { get; set; }

        /// <summary>A flat restocking fee penalty.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("restockingFee")]
        public virtual Price RestockingFee { get; set; }

        /// <summary>A percentage restocking fee penalty.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("restockingPercentageFee")]
        public virtual System.Nullable<double> RestockingPercentageFee { get; set; }

        /// <summary>The fixed cost out-of-pocket for a customer to return an item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingFee")]
        public virtual Price ShippingFee { get; set; }

        /// <summary>The type of return shipping fee.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("shippingFeeType")]
        public virtual string ShippingFeeType { get; set; }

        /// <summary>The duration of the return window in days.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowDays")]
        public virtual System.Nullable<long> WindowDays { get; set; }

        /// <summary>Special return window behavior.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("windowType")]
        public virtual string WindowType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The Shipping of the product.</summary>
    public class Shipping : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The [CLDR territory code](http://www.unicode.org/repos/cldr/tags/latest/common/main/en.xml) of the country
        /// to which an item will ship.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("country")]
        public virtual string Country { get; set; }

        /// <summary>
        /// The handling cutoff time until which an order has to be placed to be processed in the same day. This is a
        /// string in format of HHMM (e.g. `1530`) for 3:30 PM. If not configured, the cutoff time will be defaulted to
        /// 8AM PST and `handling_cutoff_timezone` will be ignored.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("handlingCutoffTime")]
        public virtual string HandlingCutoffTime { get; set; }

        /// <summary>
        /// [Timezone identifier](https://developers.google.com/adwords/api/docs/appendix/codes-formats#timezone-ids)
        /// For example `Europe/Zurich`. This field only applies if `handling_cutoff_time` is set. If
        /// `handling_cutoff_time` is set but this field is not set, the shipping destination timezone will be used. If
        /// both fields are not set, the handling cutoff time will default to 8AM PST.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("handlingCutoffTimezone")]
        public virtual string HandlingCutoffTimezone { get; set; }

        /// <summary>The location where the shipping is applicable, represented by a location group name.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locationGroupName")]
        public virtual string LocationGroupName { get; set; }

        /// <summary>
        /// The numeric ID of a location that the shipping rate applies to as defined in the [AdWords
        /// API](https://developers.google.com/adwords/api/docs/appendix/geotargeting).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("locationId")]
        public virtual System.Nullable<long> LocationId { get; set; }

        /// <summary>
        /// Optional. The label of the [loyalty program](https://support.google.com/merchants/answer/6324484). Must
        /// match one of the program labels set in loyalty_programs. When set (in combination with
        /// [loyalty_tier_label](https://support.google.com/merchants/answer/6324484)), this shipping option is only
        /// applicable to loyalty program members of the specified tier.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loyaltyProgramLabel")]
        public virtual string LoyaltyProgramLabel { get; set; }

        /// <summary>
        /// Optional. The label of the [loyalty tier](https://support.google.com/merchants/answer/6324484) within the
        /// loyalty program. Must match one of the tiers set in the loyalty_programs. When set (in combination with
        /// [loyalty_program_label](https://support.google.com/merchants/answer/6324484)), this shipping option is only
        /// applicable to loyalty program members of the specified tier.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("loyaltyTierLabel")]
        public virtual string LoyaltyTierLabel { get; set; }

        /// <summary>
        /// Maximum handling time (inclusive) between when the order is received and shipped in business days. 0 means
        /// that the order is shipped on the same day as it is received if it happens before the cut-off time. Both
        /// maxHandlingTime and maxTransitTime are required if providing shipping speeds. minHandlingTime is optional if
        /// maxHandlingTime is present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxHandlingTime")]
        public virtual System.Nullable<long> MaxHandlingTime { get; set; }

        /// <summary>
        /// Maximum transit time (inclusive) between when the order has shipped and when it is delivered in business
        /// days. 0 means that the order is delivered on the same day as it ships. Both maxHandlingTime and
        /// maxTransitTime are required if providing shipping speeds. minTransitTime is optional if maxTransitTime is
        /// present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("maxTransitTime")]
        public virtual System.Nullable<long> MaxTransitTime { get; set; }

        /// <summary>
        /// Minimum handling time (inclusive) between when the order is received and shipped in business days. 0 means
        /// that the order is shipped on the same day as it is received if it happens before the cut-off time.
        /// minHandlingTime can only be present together with maxHandlingTime; but it is not required if maxHandlingTime
        /// is present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minHandlingTime")]
        public virtual System.Nullable<long> MinHandlingTime { get; set; }

        /// <summary>
        /// Minimum transit time (inclusive) between when the order has shipped and when it is delivered in business
        /// days. 0 means that the order is delivered on the same day as it ships. minTransitTime can only be present
        /// together with maxTransitTime; but it is not required if maxTransitTime is present.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("minTransitTime")]
        public virtual System.Nullable<long> MinTransitTime { get; set; }

        /// <summary>
        /// The postal code range that the shipping rate applies to, represented by a postal code, a postal code prefix
        /// followed by a * wildcard, a range between two postal codes or two postal code prefixes of equal length.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("postalCode")]
        public virtual string PostalCode { get; set; }

        /// <summary>Fixed shipping price, represented as a number.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("price")]
        public virtual Price Price { get; set; }

        /// <summary>
        /// The geographic region to which a shipping rate applies. See
        /// [region](https://support.google.com/merchants/answer/6324484) for more information.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("region")]
        public virtual string Region { get; set; }

        /// <summary>A free-form description of the service class or delivery speed.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("service")]
        public virtual string Service { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>
    /// The business days during which orders are on their path to fulfillment. If not provided, Monday to Friday
    /// business days will be assumed.
    /// </summary>
    public class ShippingBusinessDaysConfig : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Effective days of the week considered for the delivery time calculation. May not be empty. The more business
        /// days included the faster the delivery. Can be set through individual days (e.g. `MTWRF`), or day ranges
        /// (e.g. `Mon-Fri`). For more information about accepted formats, see [Shipping handling business
        /// days](https://support.google.com/merchants/answer/16072859).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("businessDays")]
        public virtual string BusinessDays { get; set; }

        /// <summary>
        /// The [CLDR territory code](http://www.unicode.org/repos/cldr/tags/latest/common/main/en.xml) of the country
        /// to which an item will ship.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("country")]
        public virtual string Country { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The ShippingDimension of the product.</summary>
    public class ShippingDimension : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The dimension of the product used to calculate the shipping cost of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The ShippingWeight of the product.</summary>
    public class ShippingWeight : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The weight of the product used to calculate the shipping cost of the item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Structured description, for algorithmically (AI)-generated descriptions.</summary>
    public class StructuredDescription : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The description text Maximum length is 5000 characters</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("content")]
        public virtual string Content { get; set; }

        /// <summary>
        /// The digital source type. Following [IPTC](https://cv.iptc.org/newscodes/digitalsourcetype).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("digitalSourceType")]
        public virtual string DigitalSourceType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Structured title, for algorithmically (AI)-generated titles.</summary>
    public class StructuredTitle : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The title text Maximum length is 150 characters</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("content")]
        public virtual string Content { get; set; }

        /// <summary>
        /// The digital source type. Following [IPTC](https://cv.iptc.org/newscodes/digitalsourcetype).
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("digitalSourceType")]
        public virtual string DigitalSourceType { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The SubscriptionCost of the product.</summary>
    public class SubscriptionCost : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The amount the buyer has to pay per subscription period.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("amount")]
        public virtual Price Amount { get; set; }

        /// <summary>The type of subscription period. Supported values are: * "`month`" * "`year`" * "`week`"</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("period")]
        public virtual string Period { get; set; }

        /// <summary>The number of subscription periods the buyer has to pay.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("periodLength")]
        public virtual System.Nullable<long> PeriodLength { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The unit area of the property.</summary>
    public class UnitArea : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of area.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The area value.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The UnitPricingBaseMeasure of the product.</summary>
    public class UnitPricingBaseMeasure : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of the denominator.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The denominator of the unit price.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<long> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The UnitPricingMeasure of the product.</summary>
    public class UnitPricingMeasure : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>The unit of the measure.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("unit")]
        public virtual string Unit { get; set; }

        /// <summary>The measure of an item.</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual System.Nullable<double> Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>Additional product variants for the product.</summary>
    public class VariantOption : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// Required. The [name of the variant](https://support.google.com/merchants/answer/17085214). For example,
        /// "Color", "Memory", "Size", "Length"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("name")]
        public virtual string Name { get; set; }

        /// <summary>
        /// Required. The [value of the variant](https://support.google.com/merchants/answer/17085214). For example,
        /// "Red", "128GB", "XL", "100cm"
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("value")]
        public virtual string Value { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }

    /// <summary>The warranty of the product.</summary>
    public class Warranty : Google.Apis.Requests.IDirectResponseSchema
    {
        /// <summary>
        /// The warranty duration in units. Default is in months, can be overridden by the `duration_unit` field.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("duration")]
        public virtual System.Nullable<long> Duration { get; set; }

        /// <summary>
        /// The unit for the warranty duration. Assumed to be `MONTH` if equal to `WARRANTY_DURATION_UNIT_UNSPECIFIED`.
        /// </summary>
        [Newtonsoft.Json.JsonPropertyAttribute("durationUnit")]
        public virtual string DurationUnit { get; set; }

        /// <summary>The warranty mileage (only applies to vehicles).</summary>
        [Newtonsoft.Json.JsonPropertyAttribute("mileage")]
        public virtual Mileage Mileage { get; set; }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag { get; set; }
    }
}
