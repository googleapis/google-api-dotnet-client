/*
Copyright 2011 Google Inc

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

using Google.Apis.Logging;
using Google.Apis.Util;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Google
{
    /// <summary>Defines the context in which this library runs. It allows setting up custom loggers and performance options.</summary>
    public static class ApplicationContext
    {
        private static ILogger logger;

        // For testing
        internal static void Reset()
        {
            logger = null;
            EnableRequestParameterCache = false;
        }

        private static bool s_enableRequestParameterCache = false;
        /// <summary>
        /// Gets or sets whether to enable caching of request parameter descriptors per request type.
        /// </summary>
        /// <remarks>
        /// <para>
        /// When enabled, <see cref="System.Reflection.PropertyInfo"/> lookups for request parameter
        /// properties are cached per request type, eliminating repeated reflection overhead.
        /// </para>
        /// <para>
        /// Default is <c>false</c>. Set to <c>true</c> early in application startup before making
        /// any API requests. This setting is intended for applications that make many requests and
        /// where reflection overhead has been identified as a bottleneck.
        /// </para>
        /// </remarks>
        public static bool EnableRequestParameterCache
        { 
            get => s_enableRequestParameterCache;
            set
            {
                s_enableRequestParameterCache = value;
                if (s_enableRequestParameterCache)
                {
                    RequestParameterProvider = RequestParameterDescriptorProvider.GetCachedRequestParameterProperties;
                }
                else
                {
                    RequestParameterProvider = RequestParameterDescriptorProvider.GetUncachedRequestParameterProperties;
                    RequestParameterDescriptorProvider.ClearCache();
                }
            }
        }

        /// <summary>
        /// The provider used to obtain request parameter description information from a given type.
        /// <see cref="EnableRequestParameterCache"/> for more information.
        /// </summary>
        public static Func<Type, IEnumerable<PropertyInfo>> RequestParameterProvider { get; private set; } = RequestParameterDescriptorProvider.GetUncachedRequestParameterProperties;

        /// <summary>Returns the logger used within this application context.</summary>
        /// <remarks>
        /// It creates a <see cref="NullLogger"/> if no logger was registered previously.
        /// See <see cref="RegisterLogger(ILogger)"/> for security considerations when enabling logging.
        /// </remarks>
        public static ILogger Logger
        {
            get
            {
                // Register the default null-logger if no other one was set.
                return logger ?? (logger = new NullLogger());
            }
        }

        /// <summary>Registers a logger with this application context.</summary>
        /// <remarks>
        /// Warning: Enabling logging may write sensitive data to logs, including authentication credentials,
        /// tokens, HTTP headers, request URIs, and request or response payloads. Log output is not automatically
        /// redacted. Enable logging for troubleshooting only, avoid enabling it in production, and sanitize
        /// logs before exporting or sharing them.
        /// </remarks>
        /// <exception cref="InvalidOperationException">Thrown if a logger was already registered.</exception>
        public static void RegisterLogger(ILogger loggerToRegister)
        {
            // TODO(peleyal): Reconsider why the library should contain only one logger. Also consider using Tracing!
            if (logger != null && !(logger is NullLogger))
            {
                throw new InvalidOperationException("A logger was already registered with this context.");
            }
            logger = loggerToRegister;
        }
    }
}
