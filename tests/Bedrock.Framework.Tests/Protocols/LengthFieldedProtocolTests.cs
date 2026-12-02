using System;
using System.Buffers;
using System.Buffers.Binary;
using System.IO;
using Bedrock.Framework.Experimental.Protocols.Framing.VariableSized.LengthFielded;
using Xunit;

namespace Bedrock.Framework.Tests.Protocols;

public class LengthFieldedProtocolTests
{
    [Fact]
    public void ParsesHeaderAndPayload()
    {
        var protocol = CreateProtocol(maximumPayloadLength: 16);
        var input = new ReadOnlySequence<byte>(new byte[] { 3, 0, 0, 0, 10, 11, 12 });
        var consumed = input.Start;
        var examined = input.Start;

        Assert.True(protocol.TryParseMessage(input, ref consumed, ref examined, out var frame));
        Assert.Equal(3, frame.Header.PayloadLength);
        Assert.Equal(new byte[] { 10, 11, 12 }, frame.Payload.ToArray());
        Assert.Equal(input.End, consumed);
        Assert.Equal(consumed, examined);
    }

    [Fact]
    public void ParsesHeaderAndPayloadAcrossSequenceSegments()
    {
        var protocol = CreateProtocol(maximumPayloadLength: 16);
        var first = new SequenceSegment(new byte[] { 3, 0 });
        var last = first.Append(new byte[] { 0, 0, 10, 11, 12 });
        var input = new ReadOnlySequence<byte>(first, 0, last, last.Memory.Length);
        var consumed = input.Start;
        var examined = input.Start;

        Assert.True(protocol.TryParseMessage(input, ref consumed, ref examined, out var frame));
        Assert.Equal(new byte[] { 10, 11, 12 }, frame.Payload.ToArray());
    }

    [Fact]
    public void RetainsHeaderWhenPayloadIsIncomplete()
    {
        var protocol = CreateProtocol(maximumPayloadLength: 16);
        var input = new ReadOnlySequence<byte>(new byte[] { 3, 0, 0, 0, 10 });
        var consumed = input.Start;
        var examined = input.Start;

        Assert.False(protocol.TryParseMessage(input, ref consumed, ref examined, out _));

        var completedInput = new ReadOnlySequence<byte>(new byte[] { 3, 0, 0, 0, 10, 11, 12 });
        consumed = completedInput.Start;
        examined = completedInput.Start;

        Assert.True(protocol.TryParseMessage(completedInput, ref consumed, ref examined, out var frame));
        Assert.Equal(new byte[] { 10, 11, 12 }, frame.Payload.ToArray());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(17)]
    public void RejectsInvalidPeerPayloadLength(int payloadLength)
    {
        var protocol = CreateProtocol(maximumPayloadLength: 16);
        var input = new ReadOnlySequence<byte>(CreateHeader(payloadLength));
        var consumed = input.Start;
        var examined = input.Start;

        Assert.Throws<InvalidDataException>(() => protocol.TryParseMessage(input, ref consumed, ref examined, out _));
    }

    [Fact]
    public void WriterRejectsHeaderPayloadLengthMismatch()
    {
        var protocol = CreateProtocol(maximumPayloadLength: 16);
        var frame = new Frame(new TestHeader(2), new byte[] { 1 });

        Assert.Throws<InvalidDataException>(() => protocol.WriteMessage(frame, new ArrayBufferWriter<byte>()));
    }

    private static LengthFieldedProtocol CreateProtocol(int maximumPayloadLength)
    {
        return new LengthFieldedProtocol(
            headerLength: sizeof(int),
            createHeader: header => new TestHeader(ReadPayloadLength(header)),
            maximumPayloadLength: maximumPayloadLength);
    }

    private static int ReadPayloadLength(in ReadOnlySequence<byte> header)
    {
        ReadOnlySpan<byte> bytes = header.IsSingleSegment ? header.FirstSpan : header.ToArray();
        return BinaryPrimitives.ReadInt32LittleEndian(bytes);
    }

    private static byte[] CreateHeader(int payloadLength)
    {
        var header = new byte[sizeof(int)];
        BinaryPrimitives.WriteInt32LittleEndian(header, payloadLength);
        return header;
    }

    private sealed class TestHeader(int payloadLength) : IHeader
    {
        public int PayloadLength { get; } = payloadLength;

        public ReadOnlySpan<byte> AsSpan() => CreateHeader(PayloadLength);
    }

    private sealed class SequenceSegment : ReadOnlySequenceSegment<byte>
    {
        public SequenceSegment(ReadOnlyMemory<byte> memory)
        {
            Memory = memory;
        }

        public SequenceSegment Append(ReadOnlyMemory<byte> nextMemory)
        {
            var next = new SequenceSegment(nextMemory)
            {
                RunningIndex = RunningIndex + Memory.Length
            };
            Next = next;
            return next;
        }
    }
}
