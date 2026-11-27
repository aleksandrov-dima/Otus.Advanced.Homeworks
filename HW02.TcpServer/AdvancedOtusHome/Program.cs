using AdvancedOtusHome;

var tcpServer = new TcpServer();
await tcpServer.StartAsync(CancellationToken.None);