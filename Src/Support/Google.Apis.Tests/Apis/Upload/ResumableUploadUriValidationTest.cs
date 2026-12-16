/*
Copyright 2026 Google Inc

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    https://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using Google.Apis.Http;
using Google.Apis.Services;
using Google.Apis.Tests.Mocks;
using Google.Apis.Upload;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Tests.Apis.Upload;

public class ResumableUploadUriValidationTest
{
    private const int ChunkSize = ResumableUpload.MinimumChunkSize;

    private static byte[] CreatePayload(int length)
    {
        var data = new byte[length];
        for (int i = 0; i < length; i++)
        {
            data[i] = (byte)(i % 251);
        }
        return data;
    }

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    public async Task InitiationRedirect_FailsFastWithoutContactingTargetOrigin(int statusCode)
    {
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.RequestUri.Host == "origin-a.example")
            {
                return RecordingHttpMessageHandler.CreateRedirect(
                    statusCode,
                    "https://origin-b.example/upload?session=s1",
                    "<html>Moved to https://origin-b.example/upload?session=s1</html>");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(1024));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<GoogleApiException>(progress.Exception);
        Assert.Equal((HttpStatusCode)statusCode, ex.HttpStatusCode);
        Assert.Single(handler.Requests);
        Assert.Equal("origin-a.example", handler.Requests[0].RequestUri.Host);
    }

    [Fact]
    public async Task Initiation200WithCrossOriginOrUserInfoLocation_RejectedWithoutPut()
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
            CreateOkWithLocation("https://origin-b.example/upload?tok=q1"));

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(1024));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.Single(handler.Requests);
        Assert.DoesNotContain("tok=q1", ex.Message);

        // UserInfo in Location
        using var userInfoHandler = new RecordingHttpMessageHandler(_ =>
            CreateOkWithLocation("https://user:pass@origin-a.example/upload?tok=q2"));
        using var serviceUserInfo = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(userInfoHandler) },
            "https://origin-a.example/");
        using var userInfoContent = new MemoryStream(CreatePayload(1024));
        var uploaderUserInfo = new TestUpload(serviceUserInfo, "files", "POST", userInfoContent, "application/octet-stream", ChunkSize);

        var progressUserInfo = await uploaderUserInfo.UploadAsync();
        Assert.Equal(UploadStatus.Failed, progressUserInfo.Status);
        var userInfoEx = Assert.IsType<InvalidOperationException>(progressUserInfo.Exception);
        Assert.Single(userInfoHandler.Requests);
        Assert.DoesNotContain("user:pass", userInfoEx.Message);
        Assert.DoesNotContain("tok=q2", userInfoEx.Message);
    }

    [Fact]
    public async Task Initiation200WithRelativeLocation_ResolvesAgainstInitiationOriginAndCompletes()
    {
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                return CreateOkWithLocation("/upload/session-1");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(1024));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Null(progress.Exception);
        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(HttpMethod.Put, handler.Requests[1].Method);
        Assert.Equal("https://origin-a.example/upload/session-1", handler.Requests[1].RequestUri.AbsoluteUri);
    }

    [Theory]
    [InlineData("https://origin-a.example/", "https://origin-a.example/upload?id=1", true)]
    [InlineData("https://origin-a.example/", "http://origin-a.example/upload?id=1", false)]
    [InlineData("https://origin-a.example/", "https://origin-b.example/upload?id=1", false)]
    [InlineData("https://origin-a.example/", "https://origin-a.example:8443/upload?id=1", false)]
    [InlineData("https://origin-a.example/", "https://origin-a.example:0/upload?id=1", false)]
    [InlineData("http://127.0.0.1/", "http://127.0.0.1:0/upload?id=1", false)]
    [InlineData("https://origin-a.example/", "ftp://origin-a.example/upload", false)]
    [InlineData("https://origin-a.example/", "file:///upload", false)]
    [InlineData("https://origin-a.example/", "https://user:pass@origin-a.example/upload?tok=val", false)]
    [InlineData("http://127.0.0.1:8080/", "http://localhost:8080/upload?id=1", true)]
    [InlineData("http://localhost:8080/", "http://127.0.0.1:8080/upload?id=1", true)]
    [InlineData("http://127.0.0.1:8080/", "http://[::1]:8080/upload?id=1", true)]
    [InlineData("http://127.0.0.1:8080/", "http://localhost:9090/upload?id=1", false)]
    [InlineData("https://127.0.0.1:8443/", "https://localhost:8443/upload?id=1", false)]
    public async Task InitiationLocationValidation_Matrix(string baseUri, string locationHeader, bool shouldAccept)
    {
        int calls = 0;
        using var handler = new RecordingHttpMessageHandler(_ =>
        {
            calls++;
            return calls == 1 && locationHeader != null
                ? CreateOkWithLocation(locationHeader)
                : RecordingHttpMessageHandler.CreateOkJson();
        });
        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            baseUri);
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        if (shouldAccept)
        {
            Assert.Equal(UploadStatus.Completed, progress.Status);
            Assert.Equal(2, handler.Requests.Count);
        }
        else
        {
            Assert.Equal(UploadStatus.Failed, progress.Status);
            Assert.IsType<InvalidOperationException>(progress.Exception);
            Assert.Single(handler.Requests);
            Assert.DoesNotContain("user:pass", progress.Exception.Message);
            Assert.DoesNotContain("tok=val", progress.Exception.Message);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task InitiateSessionAsync_MissingOrEmptyLocation_ThrowsInvalidOperationException(string locationHeader)
    {
        using var handler = new RecordingHttpMessageHandler(_ =>
            locationHeader == null ? RecordingHttpMessageHandler.CreateOkJson() : CreateOkWithLocation(locationHeader));
        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        await Assert.ThrowsAsync<InvalidOperationException>(() => uploader.InitiateSessionAsync());
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task InitiateSessionAsync_CrossOriginLocation_ThrowsInvalidOperationException()
    {
        using var handler = new RecordingHttpMessageHandler(_ => CreateOkWithLocation("https://origin-b.example/upload?tok=1"));
        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => uploader.InitiateSessionAsync());
        Assert.DoesNotContain("tok=1", ex.Message);
        Assert.Single(handler.Requests);
    }

    [Theory]
    [InlineData("ftp://origin-a.example/upload")]
    [InlineData("https://user:pass@origin-a.example/upload?tok=1")]
    public async Task UploadAsync_CustomSubclassReturningInvalidSessionUri_FailsWithoutPut(string sessionUri)
    {
        using var handler = new RecordingHttpMessageHandler(_ => RecordingHttpMessageHandler.CreateOkJson());
        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new CustomSessionUriUpload(
            service, "files", "POST", content, "application/octet-stream", ChunkSize, new Uri(sessionUri));

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.DoesNotContain("user:pass", ex.Message);
        Assert.DoesNotContain("tok=1", ex.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task CreateFromUploadUri_RejectsInvalidUris_AndAllowsValidResumeUri()
    {
        var invalidCreationUris = new[]
        {
            new Uri("/relative/upload", UriKind.Relative),
            new Uri("ftp://origin-a.example/upload"),
            new Uri("file:///upload"),
            new Uri("https://origin-a.example:0/upload"),
            new Uri("https://user:pass@origin-a.example/upload?tok=q1"),
        };

        foreach (var badUri in invalidCreationUris)
        {
            using var badContent = new MemoryStream(CreatePayload(128));
            var ex = Assert.Throws<ArgumentException>(() =>
                ResumableUpload.CreateFromUploadUri(badUri, badContent));
            Assert.DoesNotContain("user:pass", ex.Message);
            Assert.DoesNotContain("tok=q1", ex.Message);
        }

        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.Headers.TryGetValue("Content-Range", out var cr) && cr.StartsWith("bytes */", StringComparison.Ordinal))
            {
                return RecordingHttpMessageHandler.CreateResponse((HttpStatusCode)308);
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });
        using var inner = new ConfigurableHttpClient(new ConfigurableMessageHandler(handler));
        var options = new ResumableUploadOptions { HttpClient = inner };

        using var content = new MemoryStream(CreatePayload(512));
        var uploader = ResumableUpload.CreateFromUploadUri(
            new Uri("https://origin-a.example/upload?id=1"),
            content,
            options);

        var progress = await uploader.ResumeAsync(new Uri("https://other-origin.example/upload/session"));
        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Equal(2, handler.Requests.Count);
        Assert.All(handler.Requests, r => Assert.Equal("https://other-origin.example/upload/session", r.RequestUri.AbsoluteUri));
    }

    [Fact]
    public async Task ResumeAsyncWithUri_RejectsInvalidAndUserInfoUriBeforeNetworkCallsAndPreservesState()
    {
        int calls = 0;
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            calls++;
            if (req.Method == HttpMethod.Post)
            {
                return CreateOkWithLocation("https://origin-a.example/upload");
            }
            if (calls == 2)
            {
                return RecordingHttpMessageHandler.CreateResponse(HttpStatusCode.NotFound);
            }
            if (req.Headers.TryGetValue("Content-Range", out var cr) && cr.StartsWith("bytes */", StringComparison.Ordinal))
            {
                return RecordingHttpMessageHandler.CreateResponse((HttpStatusCode)308);
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var initialProgress = await uploader.UploadAsync();
        Assert.Equal(UploadStatus.Failed, initialProgress.Status);
        Assert.Equal(2, handler.Requests.Count);

        var invalidUris = new[]
        {
            new Uri("/relative/upload", UriKind.Relative),
            new Uri("ftp://origin-a.example/upload"),
            new Uri("file:///upload"),
            new Uri("https://origin-a.example:0/upload"),
            new Uri("https://user:pass@origin-a.example/upload?tok=q"),
        };

        foreach (var badUri in invalidUris)
        {
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => uploader.ResumeAsync(badUri));
            Assert.DoesNotContain("user:pass", ex.Message);
            Assert.DoesNotContain("tok=q", ex.Message);
        }

        Assert.Equal(2, handler.Requests.Count);

        var resumed = await uploader.ResumeAsync();
        Assert.Equal(UploadStatus.Completed, resumed.Status);
        Assert.Equal(4, handler.Requests.Count);
        Assert.All(handler.Requests, r => Assert.Equal("origin-a.example", r.RequestUri.Host));
    }

    [Fact]
    public async Task ResumeAsyncWithUri_ValidOtherOriginUri_SucceedsWithoutPinningToServiceBaseUri()
    {
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.Headers.TryGetValue("Content-Range", out var cr) && cr.StartsWith("bytes */", StringComparison.Ordinal))
            {
                return RecordingHttpMessageHandler.CreateResponse((HttpStatusCode)308);
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var resumed = await uploader.ResumeAsync(new Uri("https://other-origin.example/upload/session"));

        Assert.Null(resumed.Exception);
        Assert.Equal(UploadStatus.Completed, resumed.Status);
        Assert.Equal(2, handler.Requests.Count);
        Assert.All(handler.Requests, r => Assert.Equal("https://other-origin.example/upload/session", r.RequestUri.AbsoluteUri));
    }

    [Fact]
    public async Task ResumeAsyncWithUri_NonSeekableStream_PreservesNotImplementedException()
    {
        using var handler = new RecordingHttpMessageHandler(_ => RecordingHttpMessageHandler.CreateOkJson());
        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new NonSeekableMemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        await Assert.ThrowsAsync<NotImplementedException>(() =>
            uploader.ResumeAsync(new Uri("https://other-origin.example/upload/session")));
        await Assert.ThrowsAsync<NotImplementedException>(() =>
            uploader.ResumeAsync(new Uri("ftp://origin-a.example/upload")));
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("https://origin-b.example/upload?upload_id=private123", typeof(InvalidOperationException))]
    [InlineData("http://origin-a.example/upload?upload_id=private123", typeof(InvalidOperationException))]
#if NETFRAMEWORK
    // On .NET Framework, HttpRequestMessage.RequestUri rejects non-HTTP(S) absolute URIs with ArgumentException
    // inside the LastRequestExecuting callback before ValidateUploadUri is reached.
    [InlineData("ftp://origin-a.example/upload?upload_id=private123", typeof(ArgumentException))]
#else
    [InlineData("ftp://origin-a.example/upload?upload_id=private123", typeof(InvalidOperationException))]
#endif
    [InlineData("https://user:pass@origin-a.example/upload?upload_id=private123", typeof(InvalidOperationException))]
    [InlineData("/relative/upload?upload_id=private123", typeof(InvalidOperationException))]
    [InlineData(null, typeof(InvalidOperationException))]
    public async Task LastRequestExecuting_MutatingRequestUriToInvalidValue_FailsWithoutPut(string mutatedUri, Type expectedExceptionType)
    {
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                return CreateOkWithLocation("https://origin-a.example/upload");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);
        uploader.LastRequestExecuting += req =>
            req.RequestUri = mutatedUri == null ? null : new Uri(mutatedUri, UriKind.RelativeOrAbsolute);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        Assert.IsType(expectedExceptionType, progress.Exception);
        Assert.DoesNotContain("user:pass", progress.Exception.Message);
        Assert.DoesNotContain("upload_id=private123", progress.Exception.Message);
        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
    }

    [Fact]
    public async Task LastRequestExecuting_HeaderOnly_CompletesWithExpectedHeader()
    {
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                return CreateOkWithLocation("https://origin-a.example/upload");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);
        uploader.LastRequestExecuting += req => req.Headers.TryAddWithoutValidation("x-goog-hash", "crc32c=testval");

        var progress = await uploader.UploadAsync();

        Assert.Null(progress.Exception);
        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(HttpMethod.Put, handler.Requests[1].Method);
        Assert.Equal("https://origin-a.example/upload", handler.Requests[1].RequestUri.AbsoluteUri);
        Assert.Equal("crc32c=testval", handler.Requests[1].Headers["x-goog-hash"]);
    }

    [Fact]
    public async Task LastRequestExecuting_SameOriginPathAndQuery_CompletesWithUpdatedUri()
    {
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                return CreateOkWithLocation("https://origin-a.example/upload");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new MemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);
        uploader.LastRequestExecuting += req => req.RequestUri = new Uri("https://origin-a.example/upload/final?part=1");

        var progress = await uploader.UploadAsync();

        Assert.Null(progress.Exception);
        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(HttpMethod.Put, handler.Requests[1].Method);
        Assert.Equal("https://origin-a.example/upload/final?part=1", handler.Requests[1].RequestUri.AbsoluteUri);
    }

    [Fact]
    public async Task LastRequestExecuting_UnknownSizeStream_CrossOriginMutation_FailsWithoutPut()
    {
        using var handler = new RecordingHttpMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                return CreateOkWithLocation("https://origin-a.example/upload");
            }
            return RecordingHttpMessageHandler.CreateOkJson();
        });

        using var service = new MockClientService(
            new BaseClientService.Initializer { HttpClientFactory = new MockHttpClientFactory(handler) },
            "https://origin-a.example/");
        using var content = new NonSeekableMemoryStream(CreatePayload(512));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);
        uploader.LastRequestExecuting += req => req.RequestUri = new Uri("https://origin-b.example/upload?upload_id=private123");

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.DoesNotContain("upload_id=private123", ex.Message);
        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
    }

    private static HttpResponseMessage CreateOkWithLocation(string location)
    {
        var resp = RecordingHttpMessageHandler.CreateOkJson();
        resp.Headers.TryAddWithoutValidation("Location", location);
        return resp;
    }

    private sealed class TestUpload : ResumableUpload<object>
    {
        public TestUpload(IClientService service, string path, string httpMethod, Stream contentStream, string contentType, int chunkSize)
            : base(service, path, httpMethod, contentStream, contentType)
        {
            this.chunkSize = chunkSize;
        }
    }

    private sealed class CustomSessionUriUpload : ResumableUpload<object>
    {
        private readonly Uri _sessionUri;

        public CustomSessionUriUpload(
            IClientService service, string path, string httpMethod, Stream contentStream, string contentType, int chunkSize, Uri sessionUri)
            : base(service, path, httpMethod, contentStream, contentType)
        {
            this.chunkSize = chunkSize;
            _sessionUri = sessionUri;
        }

        public override Task<Uri> InitiateSessionAsync(CancellationToken cancellationToken = default(CancellationToken)) =>
            Task.FromResult(_sessionUri);
    }

    private sealed class NonSeekableMemoryStream : MemoryStream
    {
        public NonSeekableMemoryStream(byte[] buffer) : base(buffer) { }
        public override bool CanSeek => false;
        public override long Seek(long offset, SeekOrigin loc) => throw new NotSupportedException();
    }
}
