using System;

namespace Bedrock.Framework.Experimental.Protocols.Framing.VariableSized.LengthFielded;

/// <summary>
/// Describes a fixed-size header that contains the payload length.
/// </summary>
public interface IHeader
{
    int PayloadLength { get; }

    ReadOnlySpan<byte> AsSpan();
}
