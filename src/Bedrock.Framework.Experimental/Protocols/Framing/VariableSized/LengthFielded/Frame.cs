using System;
using System.Buffers;

namespace Bedrock.Framework.Experimental.Protocols.Framing.VariableSized.LengthFielded;

/// <summary>
/// A header and its associated payload.
/// </summary>
public readonly struct Frame
{
    public Frame(IHeader header, ReadOnlySequence<byte> payload)
    {
        Header = header ?? throw new ArgumentNullException(nameof(header));
        Payload = payload;
    }

    public Frame(IHeader header, byte[] payload)
        : this(header, new ReadOnlySequence<byte>(payload ?? throw new ArgumentNullException(nameof(payload))))
    {
    }

    public IHeader Header { get; }

    public ReadOnlySequence<byte> Payload { get; }
}
