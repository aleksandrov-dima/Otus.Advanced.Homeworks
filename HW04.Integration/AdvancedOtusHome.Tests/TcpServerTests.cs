namespace AdvancedOtusHome.Tests;

public sealed class TcpServerTests(TcpServerFixture fixture) : IClassFixture<TcpServerFixture>
{
    [Theory]
    [InlineData("user:1", "data", "\r\n")]
    [InlineData("ключ", "значение", "\n")]
    public async Task SetGetDelete_RoundTrip(string key, string value, string lineEnding)
    {
        using var client = await fixture.ConnectAsync();

        await fixture.SendAsync(client, $"  SET   {key}   {value}  {lineEnding}");
        await fixture.AssertResponseAsync(client, "OK\r\n");

        await fixture.SendAsync(client, $"GET {key}{lineEnding}");
        await fixture.AssertResponseAsync(client, value);

        await fixture.SendAsync(client, $"DELETE {key}{lineEnding}");
        await fixture.AssertResponseAsync(client, "OK\r\n");

        await fixture.SendAsync(client, $"GET {key}{lineEnding}");
        await fixture.AssertResponseAsync(client, "(nil)\r\n");
        await fixture.DisconnectAsync(client);
    }

    [Fact]
    public async Task SecondClient_CanReadValueWhileFirstConnectionIsOpen()
    {
        using var first = await fixture.ConnectAsync();
        using var second = await fixture.ConnectAsync();

        await fixture.SendAsync(first, "SET shared value\r\n");
        await fixture.AssertResponseAsync(first, "OK\r\n");

        await fixture.SendAsync(second, "GET shared\r\n");
        await fixture.AssertResponseAsync(second, "value");

        await fixture.SendAsync(first, "GET shared\r\n");
        await fixture.AssertResponseAsync(first, "value");
        await fixture.DisconnectAsync(second);
        await fixture.DisconnectAsync(first);
    }

    [Fact]
    public async Task DisconnectWithIncompleteCommand_DiscardsItAndServerAcceptsNextClient()
    {
        using var disconnected = await fixture.ConnectAsync();
        await fixture.SendAsync(disconnected, "SET incomplete value");
        await fixture.DisconnectAsync(disconnected);

        using var next = await fixture.ConnectAsync();
        await fixture.SendAsync(next, "GET incomplete\r\n");
        await fixture.AssertResponseAsync(next, "(nil)\r\n");
        await fixture.DisconnectAsync(next);
    }

    [Fact]
    public async Task CommandsInOneWrite_ReturnResponsesInOrder()
    {
        using var client = await fixture.ConnectAsync();

        await fixture.SendAsync(client, "SET batch payload\r\nGET batch\r\n");
        await fixture.AssertResponseAsync(client, "OK\r\npayload");
        await fixture.DisconnectAsync(client);
    }

    [Fact]
    public async Task CommandSplitAcrossWrites_IsProcessedAsOneLine()
    {
        using var client = await fixture.ConnectAsync();

        await fixture.SendAsync(client, "GET split\r\nSET split");
        await fixture.AssertResponseAsync(client, "(nil)\r\n");

        await fixture.SendAsync(client, " value\r");
        await fixture.SendAsync(client, "\nGET split\r\n");
        await fixture.AssertResponseAsync(client, "OK\r\nvalue");
        await fixture.DisconnectAsync(client);
    }

    [Theory]
    [InlineData("BOGUS key")]
    [InlineData("GET")]
    public async Task InvalidCommand_ReturnsErrorAndConnectionStaysOpen(string command)
    {
        using var client = await fixture.ConnectAsync();

        await fixture.SendAsync(client, $"{command}\r\n");
        await fixture.AssertResponseAsync(client, "-ERR Unknown command\r\n");

        await fixture.SendAsync(client, "GET missing\r\n");
        await fixture.AssertResponseAsync(client, "(nil)\r\n");
        await fixture.DisconnectAsync(client);
    }
}
