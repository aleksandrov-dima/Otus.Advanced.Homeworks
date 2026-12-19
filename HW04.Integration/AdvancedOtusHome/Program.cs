using AdvancedOtusHome;

var tcpServer = new TcpServer(new SimpleStore());
await tcpServer.StartAsync(CancellationToken.None);