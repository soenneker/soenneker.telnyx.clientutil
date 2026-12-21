using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Telnyx.Client.Abstract;

namespace Soenneker.Telnyx.ClientUtil.Tests;

internal sealed class LocalHttpProvider : ITelnyxHttpClient
{
    internal HttpClient Client { get; } = new() { BaseAddress = new Uri("https://example.invalid/") };
    private int _calls;

    internal int Calls => Volatile.Read(ref _calls);

    public async ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _calls);
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        return Client;
    }

    public void Dispose() => Client.Dispose();

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
