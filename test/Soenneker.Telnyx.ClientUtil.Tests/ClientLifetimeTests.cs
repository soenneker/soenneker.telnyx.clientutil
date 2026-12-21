using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Telnyx.ClientUtil.Tests;

public sealed class ClientLifetimeTests
{
    [Test]
    public async Task Concurrent_calls_share_one_adapter_and_leave_the_transport_open(CancellationToken cancellationToken)
    {
        using var http = new LocalHttpProvider();
        await using (var provider = new TelnyxClientUtil(http))
        {
            var clients = new object[32];
            await Parallel.ForAsync(0, clients.Length, cancellationToken, async (index, token) =>
            {
                clients[index] = await provider.Get(token);
            });

            if (http.Calls != 1 || Array.Exists(clients, client => !ReferenceEquals(client, clients[0])))
                throw new InvalidOperationException("Concurrent callers created multiple clients.");
        }

        http.Client.CancelPendingRequests();
    }
}
