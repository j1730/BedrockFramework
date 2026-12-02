using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Connections;

namespace Bedrock.Framework;

public class SocketConnectionFactory : IConnectionFactory
{
    private readonly bool _noDelay;
    private readonly TimeSpan? _connectTimeout;

    public SocketConnectionFactory() : this(new SocketConnectionOptions())
    {
    }

    public SocketConnectionFactory(SocketConnectionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (options.ConnectTimeout is { } timeout && timeout != Timeout.InfiniteTimeSpan && timeout <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "ConnectTimeout must be positive or infinite.");
        }

        _noDelay = options.NoDelay;
        _connectTimeout = options.ConnectTimeout;
    }

    public ValueTask<ConnectionContext> ConnectAsync(EndPoint endpoint, CancellationToken cancellationToken = default)
    {
        return ConnectCoreAsync(endpoint, cancellationToken);
    }

    private async ValueTask<ConnectionContext> ConnectCoreAsync(EndPoint endpoint, CancellationToken cancellationToken)
    {
        if (_connectTimeout is null || _connectTimeout == Timeout.InfiniteTimeSpan)
        {
            return await new SocketConnection(endpoint, _noDelay).StartAsync(cancellationToken).ConfigureAwait(false);
        }

        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutSource.CancelAfter(_connectTimeout.Value);

        return await new SocketConnection(endpoint, _noDelay).StartAsync(timeoutSource.Token).ConfigureAwait(false);
    }
}
