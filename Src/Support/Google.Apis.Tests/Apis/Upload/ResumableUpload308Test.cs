/*
Copyright 2026 Google LLC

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

using Google.Apis.Services;
using Google.Apis.Tests.Mocks;
using Google.Apis.Upload;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Tests.Apis.Upload;

public class ResumableUpload308Test
{
    private const int ChunkSize = ResumableUpload.MinimumChunkSize;

    [Theory]
    [CombinatorialData]
    public async Task DirectChunkPut_InvalidOrNonAdvancing308_FailsFast(
        [CombinatorialValues("RangeLess", "ZeroProgress", "Regressed", "OutOfRange", "Finalizing308", "Malformed")] string mode,
        [CombinatorialValues(true, false)] bool knownSize)
    {
        int totalSize = ChunkSize * 2;
        int putCount = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            putCount++;
            var resp = new HttpResponseMessage((HttpStatusCode)308);
            switch (mode)
            {
                case "RangeLess":
                    break;
                case "ZeroProgress":
                    resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 1}");
                    break;
                case "Regressed":
                    int end = putCount == 1 ? ChunkSize - 1 : ChunkSize - 10;
                    resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{end}");
                    break;
                case "OutOfRange":
                    resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize + 50}");
                    break;
                case "Finalizing308":
                    int finalEnd = putCount == 1 ? ChunkSize - 1 : totalSize - 1;
                    resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{finalEnd}");
                    break;
                case "Malformed":
                    resp.Headers.TryAddWithoutValidation("Range", "bytes=invalid-range");
                    break;
            }
            return resp;
        });

        byte[] payload = CreatePayload(totalSize);
        using Stream content = knownSize ? new MemoryStream(payload) : new UnknownSizeMemoryStream(payload);
        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        Assert.IsType<InvalidOperationException>(progress.Exception);
        int expectedPuts = (mode == "ZeroProgress" || mode == "Regressed" || mode == "Finalizing308") ? 2 : 1;
        Assert.Equal(expectedPuts, putCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ZeroByteUpload_Any308_FailsFast(bool includeRangeHeader)
    {
        int putCount = 0;
        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            putCount++;
            var resp = new HttpResponseMessage((HttpStatusCode)308);
            if (includeRangeHeader)
            {
                resp.Headers.TryAddWithoutValidation("Range", "bytes=0-0");
            }
            return resp;
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        using var content = new MemoryStream(Array.Empty<byte>());
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.Contains("zero-byte", ex.Message);
        Assert.Equal(1, putCount);
    }

    [Fact]
    public async Task ServiceUnavailable503_ThenStatusQueryRangeLess308_RecoversCleanly()
    {
        int chunkPutAttempts = 0;
        int statusQueries = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            if (IsStatusQuery(req))
            {
                statusQueries++;
                return new HttpResponseMessage((HttpStatusCode)308);
            }

            chunkPutAttempts++;
            if (chunkPutAttempts == 1)
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            }
            if (chunkPutAttempts == 2)
            {
                var resp = new HttpResponseMessage((HttpStatusCode)308);
                resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 1}");
                return resp;
            }
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        int totalSize = ChunkSize + 100;
        using var content = new MemoryStream(CreatePayload(totalSize));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Null(progress.Exception);
        Assert.Equal(totalSize, progress.BytesSent);
        Assert.Equal(1, statusQueries);
        Assert.Equal(3, chunkPutAttempts);
    }

    [Fact]
    public async Task TransportException_ThenStatusQueryRangeLess308_RecoversCleanly()
    {
        int chunkPutAttempts = 0;
        int statusQueries = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return Task.FromResult(initResp);
            }

            if (IsStatusQuery(req))
            {
                statusQueries++;
                return Task.FromResult(new HttpResponseMessage((HttpStatusCode)308));
            }

            chunkPutAttempts++;
            if (chunkPutAttempts == 1)
            {
                return Task.FromException<HttpResponseMessage>(new HttpRequestException("Simulated transient transport failure"));
            }
            if (chunkPutAttempts == 2)
            {
                var resp = new HttpResponseMessage((HttpStatusCode)308);
                resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 1}");
                return Task.FromResult(resp);
            }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        int totalSize = ChunkSize + 100;
        using var content = new MemoryStream(CreatePayload(totalSize));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Null(progress.Exception);
        Assert.Equal(totalSize, progress.BytesSent);
        Assert.Equal(1, statusQueries);
        Assert.Equal(3, chunkPutAttempts);
    }

    [Fact]
    public async Task RepeatedZeroProgress503StatusQueryLoop_ExceedingCap_FailsFast()
    {
        int chunkPutAttempts = 0;
        int statusQueries = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            if (IsStatusQuery(req))
            {
                statusQueries++;
                return new HttpResponseMessage((HttpStatusCode)308);
            }

            chunkPutAttempts++;
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        using var content = new MemoryStream(CreatePayload(ChunkSize * 2));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.Contains("non-advancing", ex.Message);
        Assert.Equal(ResumableUpload.MaxConsecutiveNonAdvancingResponses + 1, statusQueries);
        Assert.Equal(ResumableUpload.MaxConsecutiveNonAdvancingResponses + 1, chunkPutAttempts);
    }

    [Fact]
    public async Task TransientZeroProgress503StatusQueryCycles_WithinCapThenAdvancing_Completes()
    {
        int chunkPutAttempts = 0;
        int statusQueries = 0;
        int maxConsecutive = ResumableUpload.MaxConsecutiveNonAdvancingResponses;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            if (IsStatusQuery(req))
            {
                statusQueries++;
                var statusResp = new HttpResponseMessage((HttpStatusCode)308);
                if (statusQueries > maxConsecutive)
                {
                    statusResp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 1}");
                }
                return statusResp;
            }

            chunkPutAttempts++;
            if (chunkPutAttempts <= maxConsecutive)
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            }
            if (chunkPutAttempts == maxConsecutive + 1)
            {
                var resp = new HttpResponseMessage((HttpStatusCode)308);
                resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 1}");
                return resp;
            }
            if (chunkPutAttempts == maxConsecutive + 2)
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            }
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        int totalSize = ChunkSize + 100;
        using var content = new MemoryStream(CreatePayload(totalSize));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Null(progress.Exception);
        Assert.Equal(totalSize, progress.BytesSent);
        Assert.Equal(maxConsecutive + 1, statusQueries);
        Assert.Equal(maxConsecutive + 3, chunkPutAttempts);
    }

    [Fact]
    public async Task ResumeAsync_StatusQueryRangeLess308_RecoversCleanly()
    {
        int statusQueries = 0;
        int chunkPutAttempts = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (IsStatusQuery(req))
            {
                statusQueries++;
                return new HttpResponseMessage((HttpStatusCode)308);
            }

            chunkPutAttempts++;
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        byte[] payload = CreatePayload(100);
        using var content = new MemoryStream(payload);
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.ResumeAsync(new Uri("https://testexample.google.com/upload"));

        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Null(progress.Exception);
        Assert.Equal(100, progress.BytesSent);
        Assert.Equal(1, statusQueries);
        Assert.Equal(1, chunkPutAttempts);
    }

    [Fact]
    public async Task InProcessResumeAsync_UnknownSize_308ExceedingBytesClientSent_FailsFast()
    {
        int totalSize = ChunkSize * 2;
        int putCount = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            if (IsStatusQuery(req))
            {
                var statusResp = new HttpResponseMessage((HttpStatusCode)308);
                statusResp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize + 50}");
                return statusResp;
            }

            putCount++;
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        using var content = new UnknownSizeMemoryStream(CreatePayload(totalSize));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var initialProgress = await uploader.UploadAsync();
        Assert.Equal(UploadStatus.Failed, initialProgress.Status);
        Assert.Equal(1, putCount);

        var resumedProgress = await uploader.ResumeAsync();
        Assert.Equal(UploadStatus.Failed, resumedProgress.Status);
        var ex = Assert.IsType<InvalidOperationException>(resumedProgress.Exception);
        Assert.Contains("exceeds bytes sent", ex.Message);
    }

    [Fact]
    public async Task StatusQuery308_RegressingRange_FailsFast()
    {
        int chunkPutAttempts = 0;
        int statusQueries = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            if (IsStatusQuery(req))
            {
                statusQueries++;
                var resp = new HttpResponseMessage((HttpStatusCode)308);
                resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 10}");
                return resp;
            }

            chunkPutAttempts++;
            if (chunkPutAttempts == 1)
            {
                var resp = new HttpResponseMessage((HttpStatusCode)308);
                resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 1}");
                return resp;
            }
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        using var content = new MemoryStream(CreatePayload(ChunkSize * 2));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.Contains("regressed", ex.Message);
        Assert.Equal(1, statusQueries);
        Assert.Equal(2, chunkPutAttempts);
    }

    [Fact]
    public async Task ResumeAsync_StatusQuery308_CompletedStreamLength_FailsFast()
    {
        int totalSize = ChunkSize + 100;
        using var handler = new StubMessageHandler(_ =>
        {
            var resp = new HttpResponseMessage((HttpStatusCode)308);
            resp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{totalSize - 1}");
            return resp;
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        using var content = new MemoryStream(CreatePayload(totalSize));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.ResumeAsync(new Uri("https://testexample.google.com/upload"));

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.Contains("completed upload", ex.Message);
    }

    [Fact]
    public async Task CrossProcessResume_ThenFailureBeforeSend_InProcessResumeAcceptsServerReceivedRange()
    {
        int totalSize = ChunkSize * 2;
        int statusQueries = 0;
        int chunkPutAttempts = 0;

        using var content = new FailOnDemandMemoryStream(CreatePayload(totalSize));
        using var handler = new StubMessageHandler(req =>
        {
            if (IsStatusQuery(req))
            {
                statusQueries++;
                if (statusQueries == 1)
                {
                    content.FailReads = true;
                }
                var statusResp = new HttpResponseMessage((HttpStatusCode)308);
                statusResp.Headers.TryAddWithoutValidation("Range", $"bytes=0-{ChunkSize - 1}");
                return statusResp;
            }

            chunkPutAttempts++;
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var initialResume = await uploader.ResumeAsync(new Uri("https://testexample.google.com/upload"));
        Assert.Equal(UploadStatus.Failed, initialResume.Status);
        Assert.IsType<IOException>(initialResume.Exception);
        Assert.Equal(1, statusQueries);
        Assert.Equal(0, chunkPutAttempts);

        content.FailReads = false;
        var resumed = await uploader.ResumeAsync();
        Assert.Equal(UploadStatus.Completed, resumed.Status);
        Assert.Null(resumed.Exception);
        Assert.Equal(totalSize, resumed.BytesSent);
        Assert.Equal(2, statusQueries);
        Assert.Equal(1, chunkPutAttempts);
    }

    [Fact]
    public async Task UploadAsync_SecondSessionFailureBeforeSend_ResetsBytesClientSentUpperBound()
    {
        int totalSize = ChunkSize * 2;
        int postCount = 0;
        int chunkPutAttempts = 0;
        int statusQueries = 0;

        using var content = new FailOnDemandMemoryStream(CreatePayload(totalSize));
        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                postCount++;
                if (postCount == 2)
                {
                    content.FailReads = true;
                }
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri($"https://testexample.google.com/upload{postCount}");
                return initResp;
            }

            if (IsStatusQuery(req))
            {
                statusQueries++;
                var statusResp = new HttpResponseMessage((HttpStatusCode)308);
                statusResp.Headers.TryAddWithoutValidation("Range", "bytes=0-99");
                return statusResp;
            }

            chunkPutAttempts++;
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var firstSession = await uploader.UploadAsync();
        Assert.Equal(UploadStatus.Failed, firstSession.Status);
        Assert.Equal(1, chunkPutAttempts);

        var secondSession = await uploader.UploadAsync();
        Assert.Equal(UploadStatus.Failed, secondSession.Status);
        Assert.IsType<IOException>(secondSession.Exception);
        Assert.Equal(1, chunkPutAttempts);

        var resumed = await uploader.ResumeAsync();
        Assert.Equal(UploadStatus.Failed, resumed.Status);
        var ex = Assert.IsType<InvalidOperationException>(resumed.Exception);
        Assert.Contains("exceeds bytes sent", ex.Message);
        Assert.Equal(1, statusQueries);
    }

    [Theory]
    [InlineData("bytes=0-")]
    [InlineData("bytes 0-")]
    public async Task AdvancingChunks_AcceptsEqualsAndSpaceRangeFormats(string rangePrefix)
    {
        int totalSize = ChunkSize + 100;
        int putCount = 0;

        using var handler = new StubMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Post)
            {
                var initResp = new HttpResponseMessage(HttpStatusCode.OK);
                initResp.Headers.Location = new Uri("https://testexample.google.com/upload");
                return initResp;
            }

            putCount++;
            if (putCount == 1)
            {
                var resp = new HttpResponseMessage((HttpStatusCode)308);
                resp.Headers.TryAddWithoutValidation("Range", $"{rangePrefix}{ChunkSize - 1}");
                return resp;
            }
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var service = new MockClientService(new BaseClientService.Initializer
        {
            HttpClientFactory = new MockHttpClientFactory(handler)
        });
        using var content = new MemoryStream(CreatePayload(totalSize));
        var uploader = new TestUpload(service, "files", "POST", content, "application/octet-stream", ChunkSize);

        var progress = await uploader.UploadAsync();

        Assert.Null(progress.Exception);
        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Equal(2, putCount);
    }

    private static bool IsStatusQuery(HttpRequestMessage request) =>
        request.Content?.Headers.TryGetValues("Content-Range", out var crValues) == true &&
        crValues.Any(v => v.StartsWith("bytes */", StringComparison.Ordinal));

    private static byte[] CreatePayload(int length)
    {
        byte[] bytes = new byte[length];
        for (int i = 0; i < length; i++)
        {
            bytes[i] = (byte)(i & 0xFF);
        }
        return bytes;
    }

    private sealed class TestUpload : ResumableUpload<object>
    {
        public TestUpload(IClientService service, string path, string httpMethod, Stream contentStream, string contentType, int chunkSize)
            : base(service, path, httpMethod, contentStream, contentType)
        {
            this.chunkSize = chunkSize;
        }
    }

    private sealed class UnknownSizeMemoryStream : MemoryStream
    {
        public UnknownSizeMemoryStream(byte[] buffer) : base(buffer) { }
        public override bool CanSeek => false;
        public override long Seek(long offset, SeekOrigin loc) => throw new NotSupportedException();
        public override long Position
        {
            get => base.Position;
            set => throw new NotSupportedException();
        }
    }

    private sealed class FailOnDemandMemoryStream : MemoryStream
    {
        public FailOnDemandMemoryStream(byte[] buffer) : base(buffer) { }

        public bool FailReads { get; set; }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (FailReads)
            {
                throw new IOException("Simulated stream read failure.");
            }
            return base.Read(buffer, offset, count);
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            if (FailReads)
            {
                return Task.FromException<int>(new IOException("Simulated stream read failure."));
            }
            return base.ReadAsync(buffer, offset, count, cancellationToken);
        }
    }
}
