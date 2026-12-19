using System.Net;
using System.Net.Sockets;
using System.Text;

namespace AdvancedOtusHome.Tests;

public sealed class TcpServerFixture : IAsyncLifetime
{
    private const int Port = 18080;
    private readonly SimpleStore _store = new();
    private readonly CancellationTokenSource _stop = new();
    private Task _serverTask = Task.CompletedTask;

    public async Task InitializeAsync()
    {
        _serverTask = new TcpServer(_store, "127.0.0.1", Port).StartAsync(_stop.Token);
        if (_serverTask.IsCompleted)
            await _serverTask;
    }

    public async Task<TcpClient> ConnectAsync()
    {
        var client = new TcpClient();
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await client.ConnectAsync(IPAddress.Loopback, Port, timeout.Token);
            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    public async Task SendAsync(TcpClient client, string text)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await client.GetStream().WriteAsync(Encoding.UTF8.GetBytes(text), timeout.Token);
    }

    public async Task AssertResponseAsync(TcpClient client, string response)
    {
        var expected = Encoding.UTF8.GetBytes(response);
        var actual = new byte[expected.Length];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await client.GetStream().ReadExactlyAsync(actual, timeout.Token);
        Assert.Equal(expected, actual);
    }

    public async Task DisconnectAsync(TcpClient client)
    {
        var stream = client.GetStream();
        client.Client.Shutdown(SocketShutdown.Send);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        Assert.Equal(0, await stream.ReadAsync(new byte[1], timeout.Token));
    }

    public async Task DisposeAsync()
    {
        try
        {
            _stop.Cancel();
            await _serverTask.WaitAsync(TimeSpan.FromSeconds(5));
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
        finally
        {
            _stop.Dispose();
            _store.Dispose();
        }
    }
}
