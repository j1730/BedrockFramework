using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Bedrock.Framework;
using Xunit;

namespace Bedrock.Framework.Tests.Transports;

public class SocketConnectionTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task CompletingClientOutputKeepsReceiveSideOpenForPeerResponse()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var endpoint = (IPEndPoint)listener.LocalEndpoint;

        var echoTask = Task.Run(async () =>
        {
            using var socket = await listener.AcceptSocketAsync().WaitAsync(Timeout);
            using var stream = new NetworkStream(socket, ownsSocket: false);
            var buffer = new byte[256];
            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(buffer.AsMemory()).AsTask().WaitAsync(Timeout)) > 0)
            {
                await stream.WriteAsync(buffer.AsMemory(0, bytesRead)).AsTask().WaitAsync(Timeout);
            }

            socket.Shutdown(SocketShutdown.Send);
        });

        var client = new ClientBuilder().UseSockets().Build();
        await using var connection = await client.ConnectAsync(endpoint).AsTask().WaitAsync(Timeout);

        foreach (var part in new[] { "Hello", " ", "world", " from", " Bedrock" })
        {
            await connection.Transport.Output.WriteAsync(Encoding.ASCII.GetBytes(part)).AsTask().WaitAsync(Timeout);
        }

        await connection.Transport.Output.CompleteAsync().AsTask().WaitAsync(Timeout);

        using var received = new MemoryStream();
        while (true)
        {
            var result = await connection.Transport.Input.ReadAsync().AsTask().WaitAsync(Timeout);
            foreach (var segment in result.Buffer)
            {
                received.Write(segment.Span);
            }

            connection.Transport.Input.AdvanceTo(result.Buffer.End);
            if (result.IsCompleted)
            {
                break;
            }
        }

        await echoTask.WaitAsync(Timeout);
        Assert.Equal("Hello world from Bedrock", Encoding.ASCII.GetString(received.ToArray()));
    }
}
