/*
Copyright 2013 Google Inc

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using Google.Apis.Core.Util;
using Google.Apis.Logging;
using Google.Apis.Testing;
using Google.Apis.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Http
{
    /// <summary>
    /// A message handler which contains the main logic of our HTTP requests. It contains a list of 
    /// <see cref="IHttpUnsuccessfulResponseHandler"/>s for handling abnormal responses, a list of 
    /// <see cref="IHttpExceptionHandler"/>s for handling exception in a request and a list of 
    /// <see cref="IHttpExecuteInterceptor"/>s for intercepting a request before it has been sent to the server.
    /// It also contains important properties like number of tries, follow redirect, etc.
    /// </summary>
    public class ConfigurableMessageHandler : DelegatingHandler
    {
        /// <summary>The class logger.</summary>
        private static readonly ILogger Logger = ApplicationContext.Logger.ForType<ConfigurableMessageHandler>();

        /// <summary>Maximum allowed number of tries.</summary>
        [VisibleForTestOnly]
        public const int MaxAllowedNumTries = 20;

        /// <summary>
        /// Key for unsuccessful response handlers in an <see cref="HttpRequestMessage"/> options.
        /// </summary>
        public const string UnsuccessfulResponseHandlerKey = "__UnsuccessfulResponseHandlerKey";

        /// <summary>
        /// Key for exception handlers in an <see cref="HttpRequestMessage"/> options.
        /// </summary>
        public const string ExceptionHandlerKey = "__ExceptionHandlerKey";

        /// <summary>
        /// Key for execute handlers in an <see cref="HttpRequestMessage"/> options.
        /// </summary>
        public const string ExecuteInterceptorKey = "__ExecuteInterceptorKey";

        /// <summary>
        /// Key for a stream response interceptor provider in an <see cref="HttpRequestMessage"/> options.
        /// </summary>
        public const string ResponseStreamInterceptorProviderKey = "__ResponseStreamInterceptorProviderKey";

        /// <summary>
        /// Key for a credential in a <see cref="HttpRequestMessage"/> options.
        /// </summary>
        public const string CredentialKey = "__CredentialKey";

        /// <summary>
        /// Key for a universe domain in a <see cref="HttpRequestMessage"/> options.
        /// </summary>
        internal const string UniverseDomainKey = "__UniverseDomainKey";

        /// <summary>
        /// Key for request specific max retries.
        /// </summary>
        public const string MaxRetriesKey = "__MaxRetriesKey";

        /// <summary>
        /// Key for indicating in an <see cref="HttpRequestMessage"/> options whether the request has followed a redirect
        /// to a different origin than its initial request URI.
        /// </summary>
        public const string HasCrossedOriginKey = "__HasCrossedOriginKey";

        /// <summary>The current API version of this client library.</summary>
        private static readonly string ApiVersion = Google.Apis.Util.Utilities.GetLibraryVersion();

        /// <summary>The User-Agent suffix header which contains the <see cref="ApiVersion"/>.</summary>
        private static readonly string UserAgentSuffix = "google-api-dotnet-client/" + ApiVersion + " (gzip)";

        #region IHttpUnsuccessfulResponseHandler, IHttpExceptionHandler and IHttpExecuteInterceptor lists

        #region Lock objects

        // The following lock objects are used to lock the list of handlers and interceptors in order to be able to
        // iterate over them from several threads and to keep this class thread-safe.
        private readonly object unsuccessfulResponseHandlersLock = new object();
        private readonly object exceptionHandlersLock = new object();
        private readonly object executeInterceptorsLock = new object();

        #endregion

        /// <summary>A list of <see cref="IHttpUnsuccessfulResponseHandler"/>.</summary>
        private readonly IList<IHttpUnsuccessfulResponseHandler> unsuccessfulResponseHandlers =
            new List<IHttpUnsuccessfulResponseHandler>();

        /// <summary>A list of <see cref="IHttpExceptionHandler"/>.</summary>
        private readonly IList<IHttpExceptionHandler> exceptionHandlers =
            new List<IHttpExceptionHandler>();

        /// <summary>A list of <see cref="IHttpExecuteInterceptor"/>.</summary>
        private readonly IList<IHttpExecuteInterceptor> executeInterceptors =
            new List<IHttpExecuteInterceptor>();

        /// <summary>
        /// Gets a list of <see cref="IHttpUnsuccessfulResponseHandler"/>s.
        /// <remarks>
        /// Since version 1.10, <see cref="AddUnsuccessfulResponseHandler"/> and
        /// <see cref="RemoveUnsuccessfulResponseHandler"/> were added in order to keep this class thread-safe.
        /// More information is available on
        /// <a href="https://github.com/google/google-api-dotnet-client/issues/592">#592</a>.
        /// </remarks>
        /// </summary>
        [Obsolete("Use AddUnsuccessfulResponseHandler or RemoveUnsuccessfulResponseHandler instead.")]
        public IList<IHttpUnsuccessfulResponseHandler> UnsuccessfulResponseHandlers
        {
            get { return unsuccessfulResponseHandlers; }
        }

        /// <summary>Adds the specified handler to the list of unsuccessful response handlers.</summary>
        public void AddUnsuccessfulResponseHandler(IHttpUnsuccessfulResponseHandler handler)
        {
            lock (unsuccessfulResponseHandlersLock)
            {
                unsuccessfulResponseHandlers.Add(handler);
            }
        }

        /// <summary>Removes the specified handler from the list of unsuccessful response handlers.</summary>
        public void RemoveUnsuccessfulResponseHandler(IHttpUnsuccessfulResponseHandler handler)
        {
            lock (unsuccessfulResponseHandlersLock)
            {
                unsuccessfulResponseHandlers.Remove(handler);
            }
        }

        /// <summary>
        /// Gets a list of <see cref="IHttpExceptionHandler"/>s.
        /// <remarks>
        /// Since version 1.10, <see cref="AddExceptionHandler"/> and <see cref="RemoveExceptionHandler"/> were added
        /// in order to keep this class thread-safe.  More information is available on
        /// <a href="https://github.com/google/google-api-dotnet-client/issues/592">#592</a>.
        /// </remarks>
        /// </summary>
        [Obsolete("Use AddExceptionHandler or RemoveExceptionHandler instead.")]
        public IList<IHttpExceptionHandler> ExceptionHandlers
        {
            get { return exceptionHandlers; }
        }

        /// <summary>Adds the specified handler to the list of exception handlers.</summary>
        public void AddExceptionHandler(IHttpExceptionHandler handler)
        {
            lock (exceptionHandlersLock)
            {
                exceptionHandlers.Add(handler);
            }
        }

        /// <summary>Removes the specified handler from the list of exception handlers.</summary>
        public void RemoveExceptionHandler(IHttpExceptionHandler handler)
        {
            lock (exceptionHandlersLock)
            {
                exceptionHandlers.Remove(handler);
            }
        }

        /// <summary>
        /// Gets a list of <see cref="IHttpExecuteInterceptor"/>s.
        /// <remarks>
        /// Since version 1.10, <see cref="AddExecuteInterceptor"/> and <see cref="RemoveExecuteInterceptor"/> were
        /// added in order to keep this class thread-safe.  More information is available on
        /// <a href="https://github.com/google/google-api-dotnet-client/issues/592">#592</a>.
        /// </remarks>
        /// </summary>
        [Obsolete("Use AddExecuteInterceptor or RemoveExecuteInterceptor instead.")]
        public IList<IHttpExecuteInterceptor> ExecuteInterceptors
        {
            get { return executeInterceptors; }
        }

        /// <summary>Adds the specified interceptor to the list of execute interceptors.</summary>
        public void AddExecuteInterceptor(IHttpExecuteInterceptor interceptor)
        {
            lock (executeInterceptorsLock)
            {
                executeInterceptors.Add(interceptor);
            }
        }

        /// <summary>Removes the specified interceptor from the list of execute interceptors.</summary>
        public void RemoveExecuteInterceptor(IHttpExecuteInterceptor interceptor)
        {
            lock (executeInterceptorsLock)
            {
                executeInterceptors.Remove(interceptor);
            }
        }

        #endregion

        private int _loggingRequestId = 0;

        private ILogger _instanceLogger = Logger;

        /// <summary>
        /// For testing only.
        /// This defaults to the static <see cref="Logger"/>, but can be overridden for fine-grain testing. 
        /// </summary>
        internal ILogger InstanceLogger
        {
            get { return _instanceLogger; }
            set { _instanceLogger = value.ForType<ConfigurableMessageHandler>(); }
        }

        /// <summary>Number of tries. Default is <c>3</c>.</summary>
        private int numTries = 3;

        /// <summary>
        /// Gets or sets the number of tries that will be allowed to execute. Retries occur as a result of either
        /// <see cref="IHttpUnsuccessfulResponseHandler"/> or <see cref="IHttpExceptionHandler"/> which handles the
        /// abnormal HTTP response or exception before being terminated. 
        /// Set <c>1</c> for not retrying requests. The default value is <c>3</c>.
        /// <remarks>
        /// The number of allowed redirects (3xx) is defined by <see cref="NumRedirects"/>. This property defines
        /// only the allowed tries for >=400 responses, or when an exception is thrown. For example if you set 
        /// <see cref="NumTries"/> to 1 and <see cref="NumRedirects"/> to 5, the library will send up to five redirect
        /// requests, but will not send any retry requests due to an error HTTP status code.
        /// </remarks>
        /// </summary>
        public int NumTries
        {
            get { return numTries; }
            set
            {
                if (value > MaxAllowedNumTries || value < 1)
                {
                    throw new ArgumentOutOfRangeException("NumTries");
                }
                numTries = value;
            }
        }

        /// <summary>Number of redirects allowed. Default is <c>10</c>.</summary>
        private int numRedirects = 10;

        /// <summary>
        /// Gets or sets the number of redirects that will be allowed to execute. The default value is <c>10</c>.
        /// See <see cref="NumTries"/> for more information.
        /// </summary>
        public int NumRedirects
        {
            get { return numRedirects; }
            set
            {
                if (value > MaxAllowedNumTries || value < 1)
                {
                    throw new ArgumentOutOfRangeException("NumRedirects");
                }
                numRedirects = value;
            }
        }

        /// <summary>
        /// Gets or sets whether the handler should follow a redirect when a redirect response is received. Default 
        /// value is <c>false</c>.
        /// </summary>
        public bool FollowRedirect { get; set; }

        /// <summary>
        /// Gets or sets whether redirects to a different origin may be followed when <see cref="FollowRedirect"/>
        /// is also <c>true</c>. Default value is <c>false</c>.
        /// </summary>
        /// <remarks>
        /// This option only takes effect when <see cref="FollowRedirect"/> is <c>true</c> and supports cross-origin
        /// media redirects such as <c>MapsPlaces.v1</c> <c>Places.Photos.GetMedia</c>
        /// (<c>places.googleapis.com</c> to <c>lh3.googleusercontent.com</c>). Cross-origin redirects are restricted to
        /// bodyless <c>GET</c> and <c>HEAD</c> requests and strip sensitive headers (<c>Authorization</c>,
        /// <c>Proxy-Authorization</c>, <c>Cookie</c>, <c>Host</c>, <c>Referer</c>, <c>If-*</c>, <c>x-goog-*</c>
        /// auth/encryption/quota/API key headers, metadata headers, and related headers) before sending cross-origin
        /// requests. For all subsequent hops, <see cref="HasCrossedOriginKey"/> is set to <c>true</c> in the request
        /// options so execution interceptors can opt out, and
        /// <see cref="HandleUnsuccessfulResponseArgs.HasCrossedOrigin"/> and
        /// <see cref="HandleExceptionArgs.HasCrossedOrigin"/> are set to <c>true</c>.
        /// </remarks>
        public bool AllowCrossOriginRedirects { get; set; }

        /// <summary>Gets or sets whether logging is enabled. Default value is <c>true</c>.</summary>
        public bool IsLoggingEnabled { get; set; }

        /// <summary>
        /// Specifies the type(s) of request/response events to log.
        /// </summary>
        [Flags]
        public enum LogEventType
        {
            /// <summary>
            /// Log no request/response information.
            /// </summary>
            None = 0,

            /// <summary>
            /// Log the request URI.
            /// </summary>
            RequestUri = 1,

            /// <summary>
            /// Log the request headers.
            /// </summary>
            RequestHeaders = 2,

            /// <summary>
            /// Log the request body. The body is assumed to be ASCII, and non-printable charaters are replaced by '.'.
            /// Warning: This causes the body content to be buffered in memory, so use with care for large requests.
            /// </summary>
            RequestBody = 4,

            /// <summary>
            /// Log the response status.
            /// </summary>
            ResponseStatus = 8,

            /// <summary>
            /// Log the response headers.
            /// </summary>
            ResponseHeaders = 16,

            /// <summary>
            /// Log the response body. The body is assumed to be ASCII, and non-printable characters are replaced by '.'.
            /// Warning: This causes the body content to be buffered in memory, so use with care for large responses.
            /// </summary>
            ResponseBody = 32,

            /// <summary>
            /// Log abnormal response messages.
            /// </summary>
            ResponseAbnormal = 64,
        }

        /// <summary>
        /// The request/response types to log.
        /// </summary>
        public LogEventType LogEvents { get; set; }

        /// <summary>Gets or sets the application name which will be used on the User-Agent header.</summary>
        public string ApplicationName { get; set; }

        /// <summary>Gets or sets the value set for the x-goog-api-client header.</summary>
        public string GoogleApiClientHeader { get; set; }

        /// <summary>
        /// The credential to apply to all requests made with this client,
        /// unless theres a specific call credential set.
        /// If <see cref="Credential"/> implements <see cref="IHttpUnsuccessfulResponseHandler"/>
        /// then it will also be included as a handler of an unsuccessful response.
        /// </summary>
        public IHttpExecuteInterceptor Credential { get; set; }

        /// <summary>
        /// The universe domain to include as an option in the request.
        /// This may be used by the <see cref="Credential"/> to validate against its own universe domain.
        /// May be null, in which case no universe domain will be included in the request.
        /// </summary>
        public string UniverseDomain { get; set; }

        /// <summary>Constructs a new configurable message handler.</summary>
        public ConfigurableMessageHandler(HttpMessageHandler httpMessageHandler)
            : base(httpMessageHandler)
        {
            // set default values
            FollowRedirect = false;
            IsLoggingEnabled = true;
            LogEvents = LogEventType.RequestUri | LogEventType.ResponseStatus | LogEventType.ResponseAbnormal;
        }

        private void LogHeaders(string initialText, HttpHeaders headers1, HttpHeaders headers2)
        {
            var headers = (headers1 ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>())
                .Concat(headers2 ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>()).ToList();
            var args = new object[headers.Count * 2];
            var fmt = new StringBuilder(headers.Count * 32);
            fmt.Append(initialText);
            var argBuilder = new StringBuilder();
            for (int i = 0; i < headers.Count; i++)
            {
                fmt.Append($"\n  [{{{i * 2}}}] '{{{1 + i * 2}}}'");
                args[i * 2] = headers[i].Key;
                argBuilder.Clear();
                args[1 + i * 2] = FormatHeaderValueForLogging(headers[i].Key, headers[i].Value);
            }
            InstanceLogger.Debug(fmt.ToString(), args);
        }

        private static bool ShouldRedactHeaderForLogging(string headerName)
        {
            if (s_redactedLogHeaders.Contains(headerName))
            {
                return true;
            }
            foreach (var prefix in s_redactedLogHeaderPrefixes)
            {
                if (headerName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static string FormatHeaderValueForLogging(string headerName, IEnumerable<string> values)
        {
            if (ShouldRedactHeaderForLogging(headerName))
            {
                return UriUtilities.RedactedPlaceholder;
            }
            // Some headers (e.g. Location, Referer) contain URIs that may be partially redacted.
            if (s_uriLogHeaders.Contains(headerName))
            {
                return string.Join("; ", values.Select(UriUtilities.RedactUriString));
            }
            return string.Join("; ", values);
        }

        private async Task LogBody(string fmtText, HttpContent content)
        {
            // This buffers the body content within the HttpContent if required.
            var bodyBytes = content != null ? await content.ReadAsByteArrayAsync().ConfigureAwait(false) : new byte[0];
            char[] bodyChars = new char[bodyBytes.Length];
            for (int i = 0; i < bodyBytes.Length; i++)
            {
                var b = bodyBytes[i];
                bodyChars[i] = b >= 32 && b <= 126 ? (char) b : '.';
            }
            InstanceLogger.Debug(fmtText, new string(bodyChars));
        }

        /// <summary>
        /// The main logic of sending a request to the server. This send method adds the User-Agent header to a request
        /// with <see cref="ApplicationName"/> and the library version. It also calls interceptors before each attempt,
        /// and unsuccessful response handler or exception handlers when abnormal response or exception occurred.
        /// </summary>
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var loggable = IsLoggingEnabled && InstanceLogger.IsDebugEnabled;
            string loggingRequestId = "";
            if (loggable)
            {
                loggingRequestId = Interlocked.Increment(ref _loggingRequestId).ToString("X8");
            }

            int maxRetries = GetEffectiveMaxRetries(request);
            int triesRemaining = maxRetries;
            int redirectRemaining = NumRedirects;

            Exception lastException = null;

            // Set User-Agent header.
            var userAgent = (ApplicationName == null ? "" : ApplicationName + " ") + UserAgentSuffix;
            // TODO: setting the User-Agent won't work on Silverlight. We may need to create a special callback here to 
            // set it correctly.
            request.Headers.Add("User-Agent", userAgent);
            var apiClientHeader = GoogleApiClientHeader;
            if (apiClientHeader != null)
            {
                request.Headers.Add("x-goog-api-client", apiClientHeader);
            }

            // Set the universe domain as a request option. Credentials may use it to validate it
            // against their own universe domain.
            if (UniverseDomain is not null)
            {
                request.SetOption(UniverseDomainKey, UniverseDomain);
            }

            Uri initialUri = request.RequestUri;
            bool hasCrossedOrigin = false;
            HttpResponseMessage response = null;
            do // While (triesRemaining > 0)
            {
                response?.Dispose();
                response = null;
                lastException = null;

                // Check after previous response (if any) has been disposed of.
                cancellationToken.ThrowIfCancellationRequested();

                await ExecuteInterceptorsAsync(request, cancellationToken).ConfigureAwait(false);

                if (hasCrossedOrigin)
                {
                    StripSensitiveHeadersOnCrossOrigin(request);
                }

                if (loggable)
                {
                    if ((LogEvents & LogEventType.RequestUri) != 0)
                    {
                        InstanceLogger.Debug("Request[{0}] (triesRemaining={1}) URI: '{2}'",
                            loggingRequestId, triesRemaining, UriUtilities.RedactForLogging(request.RequestUri));
                    }
                    if ((LogEvents & LogEventType.RequestHeaders) != 0)
                    {
                        LogHeaders($"Request[{loggingRequestId}] Headers:", request.Headers, request.Content?.Headers);
                    }
                    if ((LogEvents & LogEventType.RequestBody) != 0)
                    {
                        await LogBody($"Request[{loggingRequestId}] Body: '{{0}}'", request.Content).ConfigureAwait(false);
                    }
                }
                try
                {
                    // Send the request!
                    response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }

                // Decrease the number of retries.
                if (response == null || ((int) response.StatusCode >= 400 || (int) response.StatusCode < 200))
                {
                    triesRemaining--;
                }

                // Exception was thrown, try to handle it.
                if (response == null)
                {
                    var exceptionHandled = await HandleExceptionAsync(
                        request, lastException, maxRetries, triesRemaining, hasCrossedOrigin, cancellationToken).ConfigureAwait(false);

                    if (!exceptionHandled)
                    {
                        InstanceLogger.Error(lastException,
                            "Response[{0}] Exception was thrown while executing a HTTP request and it wasn't handled", loggingRequestId);
                        throw lastException;
                    }
                    else if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                    {
                        InstanceLogger.Debug("Response[{0}] Exception {1} was thrown, but it was handled by an exception handler",
                            loggingRequestId, lastException.Message);
                    }
                }
                else
                {
                    if (loggable)
                    {
                        if ((LogEvents & LogEventType.ResponseStatus) != 0)
                        {
                            InstanceLogger.Debug("Response[{0}] Response status: {1} '{2}'", loggingRequestId, response.StatusCode, response.ReasonPhrase);
                        }
                        if ((LogEvents & LogEventType.ResponseHeaders) != 0)
                        {
                            LogHeaders($"Response[{loggingRequestId}] Headers:", response.Headers, response.Content?.Headers);
                        }
                        if ((LogEvents & LogEventType.ResponseBody) != 0)
                        {
                            await LogBody($"Response[{loggingRequestId}] Body: '{{0}}'", response.Content).ConfigureAwait(false);
                        }
                    }
                    if (response.IsSuccessStatusCode)
                    {
                        // No need to retry, the response was successful.
                        triesRemaining = 0;
                    }
                    else
                    {
                        bool errorHandled = await HandleUnsuccessfulResponseAsync(
                            request, response, maxRetries, triesRemaining, hasCrossedOrigin, cancellationToken).ConfigureAwait(false);

                        if (!errorHandled)
                        {
                            if (HandleRedirect(request, response, initialUri, ref redirectRemaining, ref hasCrossedOrigin,
                                out Uri redirectTargetUri))
                            {
                                errorHandled = true;
                                if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                                {
                                    InstanceLogger.Debug("Response[{0}] Redirect response was handled successfully. Redirect to {1}",
                                        loggingRequestId, UriUtilities.FormatOrigin(redirectTargetUri));
                                }
                            }
                            else
                            {
                                if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                                {
                                    InstanceLogger.Debug("Response[{0}] An abnormal response wasn't handled. Status code is {1}",
                                        loggingRequestId, response.StatusCode);
                                }

                                // No need to retry, because no handler handled the abnormal response.
                                triesRemaining = 0;
                            }
                        }
                        else if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                        {
                            InstanceLogger.Debug("Response[{0}] An abnormal response was handled by an unsuccessful response handler. " +
                                "Status Code is {1}", loggingRequestId, response.StatusCode);
                        }
                    }
                }
            } while (triesRemaining > 0); // Not a successful status code but it was handled.

            // If the response is null, we should throw the last exception.
            if (response == null)
            {
                InstanceLogger.Error(lastException, "Request[{0}] Exception was thrown while executing a HTTP request", loggingRequestId);
                throw lastException;
            }
            else if (!response.IsSuccessStatusCode && loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
            {
                InstanceLogger.Debug("Response[{0}] Abnormal response is being returned. Status Code is {1}", loggingRequestId, response.StatusCode);
            }

            return response;
        }

        private static readonly HashSet<string> s_crossOriginSensitiveHeaders =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Host",
                "Referer",
                "X-HTTP-Method-Override",
                "Authorization",
                "Proxy-Authorization",
                "Cookie",
                "Cookie2",
                "x-goog-user-project",
                "x-goog-api-key",
                "x-goog-iam-authorization-token",
                "x-goog-iam-authority-selector",
                "Metadata-Flavor",
            };

        private static readonly string[] s_crossOriginSensitiveHeaderPrefixes =
        {
            "If-",
            "x-goog-encryption-",
            "x-goog-copy-source-encryption-",
            "x-aws-ec2-metadata-token",
        };

        // Headers whose values carry secrets and are redacted in debug logs.
        // Non-secret headers stripped on cross-origin redirects (Host, X-HTTP-Method-Override,
        // Metadata-Flavor, x-goog-user-project, If-*) are kept visible for diagnostics.
        private static readonly HashSet<string> s_redactedLogHeaders =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Authorization",
                "Proxy-Authorization",
                "Cookie",
                "Cookie2",
                "Set-Cookie",
                "x-goog-api-key",
                "x-goog-iam-authorization-token",
                "x-goog-iam-authority-selector",
            };

        private static readonly string[] s_redactedLogHeaderPrefixes =
        {
            "x-goog-encryption-",
            "x-goog-copy-source-encryption-",
            "x-aws-ec2-metadata-token",
        };

        // Headers whose values are URIs that may contain userinfo or sensitive query parameters.
        private static readonly HashSet<string> s_uriLogHeaders =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Location",
                "Referer",
            };

        private async Task ExecuteInterceptorsAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // We keep a local list of the interceptors, since we can't call await inside lock.
            List<IHttpExecuteInterceptor> interceptors;
            lock (executeInterceptorsLock)
            {
                interceptors = executeInterceptors.ToList();
            }
            if (request.TryGetOption(ExecuteInterceptorKey, out List<IHttpExecuteInterceptor> perCallinterceptors))
            {
                interceptors.AddRange(perCallinterceptors);
            }

            foreach (var interceptor in interceptors)
            {
                await interceptor.InterceptAsync(request, cancellationToken).ConfigureAwait(false);
            }

            await CredentialInterceptAsync(request, cancellationToken).ConfigureAwait(false);
        }

        private async Task<bool> HandleExceptionAsync(
            HttpRequestMessage request,
            Exception lastException,
            int maxRetries,
            int triesRemaining,
            bool hasCrossedOrigin,
            CancellationToken cancellationToken)
        {
            var exceptionHandled = false;

            // We keep a local list of the handlers, since we can't call await inside lock.
            List<IHttpExceptionHandler> handlers;
            lock (exceptionHandlersLock)
            {
                handlers = exceptionHandlers.ToList();
            }
            if (request.TryGetOption(ExceptionHandlerKey, out List<IHttpExceptionHandler> perCallHandlers))
            {
                handlers.AddRange(perCallHandlers);
            }

            var handlerArgs = new HandleExceptionArgs
            {
                Request = request,
                Exception = lastException,
                TotalTries = maxRetries,
                CurrentFailedTry = maxRetries - triesRemaining,
                HasCrossedOrigin = hasCrossedOrigin,
                CancellationToken = cancellationToken
            };

            // Try to handle the exception with each handler.
            foreach (var handler in handlers)
            {
                exceptionHandled |= await handler.HandleExceptionAsync(handlerArgs).ConfigureAwait(false);
            }

            return exceptionHandled;
        }

        private async Task<bool> HandleUnsuccessfulResponseAsync(
            HttpRequestMessage request,
            HttpResponseMessage response,
            int maxRetries,
            int triesRemaining,
            bool hasCrossedOrigin,
            CancellationToken cancellationToken)
        {
            bool errorHandled = false;

            // We keep a local list of the handlers, since we can't call await inside lock.
            List<IHttpUnsuccessfulResponseHandler> handlers;
            lock (unsuccessfulResponseHandlersLock)
            {
                handlers = unsuccessfulResponseHandlers.ToList();
            }
            if (request.TryGetOption(UnsuccessfulResponseHandlerKey, out List<IHttpUnsuccessfulResponseHandler> perCallHandlers))
            {
                handlers.AddRange(perCallHandlers);
            }

            var handlerArgs = new HandleUnsuccessfulResponseArgs
            {
                Request = request,
                Response = response,
                TotalTries = maxRetries,
                CurrentFailedTry = maxRetries - triesRemaining,
                HasCrossedOrigin = hasCrossedOrigin,
                CancellationToken = cancellationToken
            };

            foreach (var handler in handlers)
            {
                try
                {
                    errorHandled |= await handler.HandleResponseAsync(handlerArgs).ConfigureAwait(false);
                }
                catch when (DisposeAndReturnFalse(response)) { }

                bool DisposeAndReturnFalse(IDisposable disposable)
                {
                    disposable.Dispose();
                    return false;
                }
            }

            errorHandled |= await CredentialHandleResponseAsync(handlerArgs).ConfigureAwait(false);

            return errorHandled;
        }

        private async Task CredentialInterceptAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var effectiveCredential = GetEffectiveCredential(request);
            if (effectiveCredential != null)
            {
                await effectiveCredential.InterceptAsync(request, cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task<bool> CredentialHandleResponseAsync(HandleUnsuccessfulResponseArgs args)
        {
            var effectiveCredential = GetEffectiveCredential(args.Request);
            if (effectiveCredential is IHttpUnsuccessfulResponseHandler handler)
            {
                return await handler.HandleResponseAsync(args).ConfigureAwait(false);
            }

            return false;
        }

        private IHttpExecuteInterceptor GetEffectiveCredential(HttpRequestMessage request) =>
            request.TryGetOption(CredentialKey, out IHttpExecuteInterceptor callCredential) ? callCredential : Credential;

        private int GetEffectiveMaxRetries(HttpRequestMessage request) =>
            request.TryGetOption(MaxRetriesKey, out int perRequestMaxRetries) ? perRequestMaxRetries : NumTries;

        /// <summary>
        /// Handles a redirect response when redirects are enabled and the target satisfies redirect policy.
        /// </summary>
        /// <returns>Whether this method updated the request and handled the redirect.</returns>
        private bool HandleRedirect(
            HttpRequestMessage request,
            HttpResponseMessage message,
            Uri initialUri,
            ref int redirectRemaining,
            ref bool hasCrossedOrigin,
            out Uri targetUri)
        {
            targetUri = null;
            if (!FollowRedirect || redirectRemaining <= 0)
            {
                return false;
            }

            Uri currentUri = request.RequestUri;
            if (!TryResolveRedirectTarget(message, currentUri, out targetUri) ||
                !IsAllowedRedirectTarget(currentUri, targetUri))
            {
                return false;
            }

            bool isCrossOrigin = !UriUtilities.AreSameOrigin(initialUri, targetUri);
            if (isCrossOrigin && !AllowCrossOriginRedirects)
            {
                return false;
            }

            // Cross-origin hops (and subsequent hops after crossing origin) are restricted to bodyless GET/HEAD;
            // sensitive headers are also stripped in SendAsync before each cross-origin attempt.
            bool crossedOrigin = isCrossOrigin || hasCrossedOrigin;
            if (crossedOrigin && !IsAllowedCrossOriginRequest(request))
            {
                return false;
            }

            if (!ApplyRedirectToRequest(message, request, targetUri))
            {
                return false;
            }

            if (crossedOrigin)
            {
                hasCrossedOrigin = true;
                request.SetOption(HasCrossedOriginKey, true);
            }

            redirectRemaining--;
            return true;
        }

        private static bool IsAllowedCrossOriginRequest(HttpRequestMessage request) =>
            request.Content == null && (request.Method == HttpMethod.Get || request.Method == HttpMethod.Head);

        private static bool IsCrossOriginSensitiveHeader(string headerName)
        {
            if (s_crossOriginSensitiveHeaders.Contains(headerName))
            {
                return true;
            }
            foreach (var prefix in s_crossOriginSensitiveHeaderPrefixes)
            {
                if (headerName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static void StripSensitiveHeadersOnCrossOrigin(HttpRequestMessage request)
        {
            request.Headers.Host = null;
            request.Headers.Referrer = null;
            ClearConditionalHeaders(request);

            var keysToRemove = new List<string>();
            foreach (var header in request.Headers)
            {
                if (IsCrossOriginSensitiveHeader(header.Key))
                {
                    keysToRemove.Add(header.Key);
                }
            }
            foreach (var key in keysToRemove)
            {
                request.Headers.Remove(key);
            }
        }

        private static bool TryResolveRedirectTarget(
            HttpResponseMessage message,
            Uri currentUri,
            out Uri targetUri)
        {
            targetUri = null;

            var location = message.Headers.Location;
            if (!message.IsRedirectStatusCode() || location == null || currentUri == null || !currentUri.IsAbsoluteUri)
            {
                return false;
            }

            // Uri.TryCreate(baseUri, relativeOrAbsoluteUri, ...) handles both relative and absolute Location headers.
            return Uri.TryCreate(currentUri, location, out targetUri) && targetUri.IsAbsoluteUri;
        }

        private static bool IsAllowedRedirectTarget(Uri currentUri, Uri targetUri)
        {
            // Only HTTP and HTTPS targets with valid explicit or default ports (> 0) are allowed.
            if (!UriUtilities.IsHttpOrHttpsScheme(targetUri) || targetUri.Port <= 0)
            {
                return false;
            }

            // Never transition from HTTPS to plaintext HTTP.
            if (string.Equals(currentUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(targetUri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Reject URIs containing embedded user credentials.
            return string.IsNullOrEmpty(targetUri.UserInfo);
        }

        private static bool ApplyRedirectToRequest(HttpResponseMessage message, HttpRequestMessage request, Uri targetUri)
        {
            if (!TryUpdateMethodForRedirect(message.StatusCode, request))
            {
                return false;
            }

            request.RequestUri = targetUri;
            request.Headers.Remove("Authorization");
            ClearConditionalHeaders(request);
            return true;
        }

        private static bool TryUpdateMethodForRedirect(HttpStatusCode statusCode, HttpRequestMessage request)
        {
            // Per RFC 9110: 303 rewrites non-GET/HEAD to GET; 301/302 rewrite POST to GET and do not replay other bodies.
            switch (statusCode)
            {
                case HttpStatusCode.SeeOther:
                    if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Head)
                    {
                        SwitchToGetWithoutContent(request);
                    }
                    return true;

                case HttpStatusCode.Moved:
                case HttpStatusCode.Redirect:
                    if (request.Method == HttpMethod.Post)
                    {
                        SwitchToGetWithoutContent(request);
                        return true;
                    }
                    return request.Method == HttpMethod.Get || request.Method == HttpMethod.Head;

                case HttpStatusCode.TemporaryRedirect:
                    return true;

                default:
                    return false;
            }
        }

        private static void SwitchToGetWithoutContent(HttpRequestMessage request)
        {
            request.Method = HttpMethod.Get;
            request.Content = null;
            request.Headers.TransferEncoding.Clear();
            request.Headers.TransferEncodingChunked = null;
            request.Headers.Remove("X-HTTP-Method-Override");
        }

        private static void ClearConditionalHeaders(HttpRequestMessage request)
        {
            request.Headers.IfMatch.Clear();
            request.Headers.IfNoneMatch.Clear();
            request.Headers.IfModifiedSince = null;
            request.Headers.IfUnmodifiedSince = null;
            request.Headers.Remove("If-Range");
        }
    }
}
