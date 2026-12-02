using System;
using System.Buffers;
using System.Net;
using System.Net.Http;
using System.Text;
using Bedrock.Framework.Protocols;
using Xunit;

namespace Bedrock.Framework.Tests.Protocols;

public class Http1MessageReaderSegmentationTests
{
    [Fact]
    public void RequestReaderParsesStartLineAndHeadersAcrossSegments()
    {
        using var content = new ByteArrayContent(Array.Empty<byte>());
        var reader = new Http1RequestMessageReader(content);
        var input = CreateOneByteSegments("GET /resource HTTP/1.1\r\nHost: example.com\r\n\r\n");
        var consumed = input.Start;
        var examined = input.Start;

        Assert.True(reader.TryParseMessage(input, ref consumed, ref examined, out var request));
        using (request)
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/resource", request.RequestUri.ToString());
            Assert.Equal("example.com", request.Headers.Host);
        }
    }

    [Fact]
    public void ResponseReaderParsesStartLineAndHeadersAcrossSegments()
    {
        using var content = new ByteArrayContent(Array.Empty<byte>());
        var reader = new Http1ResponseMessageReader(content);
        var input = CreateOneByteSegments("HTTP/1.1 200 OK\r\nContent-Length: 0\r\n\r\n");
        var consumed = input.Start;
        var examined = input.Start;

        Assert.True(reader.TryParseMessage(input, ref consumed, ref examined, out var response));
        using (response)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("0", response.Content.Headers.ContentLength?.ToString());
        }
    }

    private static ReadOnlySequence<byte> CreateOneByteSegments(string text)
    {
        var bytes = Encoding.ASCII.GetBytes(text);
        var first = new SequenceSegment(new byte[] { bytes[0] });
        var last = first;

        for (var i = 1; i < bytes.Length; i++)
        {
            last = last.Append(new byte[] { bytes[i] });
        }

        return new ReadOnlySequence<byte>(first, 0, last, last.Memory.Length);
    }

    private sealed class SequenceSegment : ReadOnlySequenceSegment<byte>
    {
        public SequenceSegment(ReadOnlyMemory<byte> memory)
        {
            Memory = memory;
        }

        public SequenceSegment Append(ReadOnlyMemory<byte> memory)
        {
            var next = new SequenceSegment(memory)
            {
                RunningIndex = RunningIndex + Memory.Length
            };

            Next = next;
            return next;
        }
    }
}
