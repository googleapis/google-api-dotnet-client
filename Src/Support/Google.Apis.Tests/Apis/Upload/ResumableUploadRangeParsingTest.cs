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

using Google.Apis.Http;
using Google.Apis.Upload;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Google.Apis.Tests.Apis.Upload;

public class ResumableUploadRangeParsingTest
{
    [Theory]
    [InlineData("bytes=0-0", 100, 1)]
    [InlineData("bytes=0-99", 100, 100)]
    [InlineData("bytes 0-99", 100, 100)]
    [InlineData("BYTES=0-49", 100, 50)]
    [InlineData("ByTeS 0-49", 100, 50)]
    [InlineData("  bytes=0-10  ", 100, 11)]
    [InlineData("  bytes 0-10  ", 100, 11)]
    [InlineData("bytes=0-999", -1, 1000)]
    [InlineData("bytes 0-0", -1, 1)]
    public void TryParseRangeNextByte_ValidInputs_ReturnsTrue(string range, long streamLength, long expectedNextByte)
    {
        bool parsed = ResumableUpload.TryParseRangeNextByte(range, streamLength, out long nextByte);

        Assert.True(parsed);
        Assert.Equal(expectedNextByte, nextByte);
    }

    [Fact]
    public void TryParseRangeNextByte_MaxMinusOneUnknownLength_ReturnsTrue()
    {
        bool parsed = ResumableUpload.TryParseRangeNextByte($"bytes=0-{long.MaxValue - 1}", -1, out long nextByte);

        Assert.True(parsed);
        Assert.Equal(long.MaxValue, nextByte);
    }

    [Theory]
    [InlineData(null, 100)]
    [InlineData("", 100)]
    [InlineData("   ", 100)]
    [InlineData("items=0-10", 100)]
    [InlineData("bytes:0-10", 100)]
    [InlineData("bytes0-10", 100)]
    [InlineData("0-10", 100)]
    [InlineData("bytes=1-10", 100)]
    [InlineData("bytes 1-10", 100)]
    [InlineData("bytes=-10", 100)]
    [InlineData("bytes=0-", 100)]
    [InlineData("bytes=0", 100)]
    [InlineData("bytes=0-1-2", 100)]
    [InlineData("bytes=+0-10", 100)]
    [InlineData("bytes=0-+10", 100)]
    [InlineData("bytes=-0-10", 100)]
    [InlineData("bytes=0--10", 100)]
    [InlineData("bytes=0- 10", 100)]
    [InlineData("bytes= 0-10", 100)]
    [InlineData("bytes=0-abc", 100)]
    [InlineData("bytes=abc-10", 100)]
    [InlineData("bytes=0-99999999999999999999999", -1)]
    [InlineData("bytes=0-10", 10)]
    [InlineData("bytes 0-10", 10)]
    [InlineData("bytes=0-0", 0)]
    public void TryParseRangeNextByte_InvalidOrOutOfBoundsInputs_ReturnsFalse(string range, long streamLength)
    {
        bool parsed = ResumableUpload.TryParseRangeNextByte(range, streamLength, out long nextByte);

        Assert.False(parsed);
        Assert.Equal(0, nextByte);
    }

    [Fact]
    public void TryParseRangeNextByte_LongMaxValueEnd_ReturnsFalse()
    {
        bool parsed = ResumableUpload.TryParseRangeNextByte($"bytes=0-{long.MaxValue}", -1, out long nextByte);

        Assert.False(parsed);
        Assert.Equal(0, nextByte);
    }

    [Fact]
    public async Task UploadAsync_308WithSpaceSeparatedRange_AdvancesAndCompletes()
    {
        int chunkSize = ResumableUpload.MinimumChunkSize;
        int totalLength = chunkSize + 128;
        byte[] data = new byte[totalLength];
        int calls = 0;

        using var handler = new StubMessageHandler(_ =>
        {
            calls++;
            if (calls == 1)
            {
                var resp = new HttpResponseMessage((HttpStatusCode)308);
                resp.Headers.TryAddWithoutValidation("Range", $"bytes 0-{chunkSize - 1}");
                return resp;
            }
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var stream = new MemoryStream(data);
        using var httpClient = new ConfigurableHttpClient(new ConfigurableMessageHandler(handler));
        var upload = ResumableUpload.CreateFromUploadUri(
            new Uri("https://upload.example/session"),
            stream,
            new ResumableUploadOptions
            {
                HttpClient = httpClient
            });
        upload.ChunkSize = chunkSize;

        var progress = await upload.UploadAsync();

        Assert.Equal(UploadStatus.Completed, progress.Status);
        Assert.Null(progress.Exception);
        Assert.Equal(totalLength, progress.BytesSent);
        Assert.Equal(2, calls);
    }

    [Theory]
    [InlineData("bytes=invalid")]
    [InlineData("bytes=1-10")]
    [InlineData("")]
    public async Task UploadAsync_308WithMalformedRangeHeader_ThrowsInvalidOperationException(string rangeHeader)
    {
        int chunkSize = ResumableUpload.MinimumChunkSize;
        byte[] data = new byte[chunkSize * 2];

        using var handler = new StubMessageHandler(_ =>
        {
            var resp = new HttpResponseMessage((HttpStatusCode)308);
            resp.Headers.TryAddWithoutValidation("Range", rangeHeader);
            return resp;
        });

        using var stream = new MemoryStream(data);
        using var httpClient = new ConfigurableHttpClient(new ConfigurableMessageHandler(handler));
        var upload = ResumableUpload.CreateFromUploadUri(
            new Uri("https://upload.example/session"),
            stream,
            new ResumableUploadOptions
            {
                HttpClient = httpClient
            });
        upload.ChunkSize = chunkSize;

        var progress = await upload.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.Contains("Range", ex.Message);
    }

    [Fact]
    public async Task UploadAsync_308WithMultipleRangeHeaders_ThrowsInvalidOperationException()
    {
        int chunkSize = ResumableUpload.MinimumChunkSize;
        byte[] data = new byte[chunkSize * 2];

        using var handler = new StubMessageHandler(_ =>
        {
            var resp = new HttpResponseMessage((HttpStatusCode)308);
            resp.Headers.TryAddWithoutValidation("Range", "bytes=0-99");
            resp.Headers.TryAddWithoutValidation("Range", "bytes=0-199");
            return resp;
        });

        using var stream = new MemoryStream(data);
        using var httpClient = new ConfigurableHttpClient(new ConfigurableMessageHandler(handler));
        var upload = ResumableUpload.CreateFromUploadUri(
            new Uri("https://upload.example/session"),
            stream,
            new ResumableUploadOptions
            {
                HttpClient = httpClient
            });
        upload.ChunkSize = chunkSize;

        var progress = await upload.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var ex = Assert.IsType<InvalidOperationException>(progress.Exception);
        Assert.Contains("Range", ex.Message);
    }
}
