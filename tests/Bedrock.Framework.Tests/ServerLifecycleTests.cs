using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Connections;
using Xunit;

namespace Bedrock.Framework.Tests;

public class ServerLifecycleTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task ServerCanBeStoppedAndRestarted()
    {
        var server = new ServerBuilder()
            .UseSockets(sockets => sockets.Listen(IPAddress.Loopback, 0, builder =>
                builder.Run(async connection =>
                    await connection.Transport.Input.CopyToAsync(Stream.Null))))
            .Build();

        for (var iteration = 0; iteration < 2; iteration++)
        {
            await server.StartAsync().WaitAsync(Timeout);
            var endpoint = Assert.IsAssignableFrom<IPEndPoint>(Assert.Single(server.EndPoints));
            var client = new ClientBuilder().UseSockets().Build();

            await using (var connection = await client.ConnectAsync(endpoint).AsTask().WaitAsync(Timeout))
            {
                await connection.Transport.Output.WriteAsync(Encoding.ASCII.GetBytes("restart"))
                    .AsTask().WaitAsync(Timeout);
            }

            await server.StopAsync().WaitAsync(Timeout);
            await server.StopAsync().WaitAsync(Timeout);
        }
    }
}
