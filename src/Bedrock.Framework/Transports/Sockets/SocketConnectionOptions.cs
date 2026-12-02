using System;

namespace Bedrock.Framework;

/// <summary>
/// Options for client Socket connections created by <see cref="SocketConnectionFactory"/>.
/// </summary>
public sealed class SocketConnectionOptions
{
    /// <summary>
    /// Gets or sets whether to disable Nagle's algorithm. The default is false, preserving the platform Socket default.
    /// </summary>
    public bool NoDelay { get; set; }

    /// <summary>
    /// Gets or sets the maximum time to wait for a socket connection. A null or infinite value disables this timeout.
    /// The caller's cancellation token can still cancel the connection attempt.
    /// </summary>
    public TimeSpan? ConnectTimeout { get; set; }
}
