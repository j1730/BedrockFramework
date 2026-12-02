using System;
using System.Buffers;
using System.IO;
using Bedrock.Framework.Protocols;

namespace Bedrock.Framework.Experimental.Protocols.Framing.VariableSized.LengthFielded;

/// <summary>
/// Reads and writes frames whose fixed-size header contains a variable payload length.
/// </summary>
public sealed class LengthFieldedProtocol : IMessageReader<Frame>, IMessageWriter<Frame>
{
    public const int DefaultMaximumPayloadLength = 1024 * 1024;

    private readonly int _headerLength;
    private readonly int _maximumPayloadLength;
    private readonly Func<ReadOnlySequence<byte>, IHeader> _createHeader;
    private IHeader _header;

    public LengthFieldedProtocol(
        int headerLength,
        Func<ReadOnlySequence<byte>, IHeader> createHeader,
        int maximumPayloadLength = DefaultMaximumPayloadLength)
    {
        if (headerLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(headerLength), "Header length must be greater than zero.");
        }

        if (maximumPayloadLength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumPayloadLength), "Maximum payload length cannot be negative.");
        }

        _headerLength = headerLength;
        _maximumPayloadLength = maximumPayloadLength;
        _createHeader = createHeader ?? throw new ArgumentNullException(nameof(createHeader));
    }

    public bool TryParseMessage(
        in ReadOnlySequence<byte> input,
        ref SequencePosition consumed,
        ref SequencePosition examined,
        out Frame message)
    {
        if (_header is null)
        {
            if (input.Length < _headerLength)
            {
                message = default;
                return false;
            }

            _header = _createHeader(input.Slice(0, _headerLength))
                ?? throw new InvalidDataException("The header factory returned null.");

            if (_header.PayloadLength < 0)
            {
                _header = null;
                throw new InvalidDataException("The payload length cannot be negative.");
            }

            if (_header.PayloadLength > _maximumPayloadLength)
            {
                _header = null;
                throw new InvalidDataException($"The payload length exceeds the configured maximum of {_maximumPayloadLength} bytes.");
            }
        }

        var frameLength = (long)_headerLength + _header.PayloadLength;
        if (input.Length < frameLength)
        {
            message = default;
            return false;
        }

        var header = _header;
        var payload = input.Slice(_headerLength, _header.PayloadLength);
        consumed = payload.End;
        examined = consumed;
        message = new Frame(header, payload);
        _header = null;
        return true;
    }

    public void WriteMessage(Frame message, IBufferWriter<byte> output)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(message.Header);

        if (message.Header.PayloadLength < 0 || message.Header.PayloadLength > _maximumPayloadLength)
        {
            throw new InvalidDataException($"The payload length must be between zero and {_maximumPayloadLength} bytes.");
        }

        if (message.Payload.Length != message.Header.PayloadLength)
        {
            throw new InvalidDataException("The header payload length does not match the payload size.");
        }

        var header = message.Header.AsSpan();
        if (header.Length != _headerLength)
        {
            throw new InvalidDataException($"The header must be exactly {_headerLength} bytes long.");
        }

        output.Write(header);
        foreach (var segment in message.Payload)
        {
            output.Write(segment.Span);
        }
    }
}
