using System;
using System.Net;

namespace Bedrock.Framework.Transports.Memory;

public class MemoryEndPoint(string name) : EndPoint
{
    public static readonly MemoryEndPoint Default = new MemoryEndPoint("default");

    public string Name { get; } = name;

    public override bool Equals(object obj) =>
        obj is MemoryEndPoint other && string.Equals(Name, other.Name, StringComparison.Ordinal);

    public override string ToString() => Name;

    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Name);
}
