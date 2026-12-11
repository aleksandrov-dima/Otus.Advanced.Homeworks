using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace AdvancedOtusHome;

public class TcpServer(string address = "127.0.0.1", int port = 8080)
{
    private readonly IPEndPoint _endPoint = new(IPAddress.Parse(address), port);

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        using var socket = new Socket(_endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        socket.Bind(_endPoint);
        socket.Listen(1000);

        while (!cancellationToken.IsCancellationRequested)
        {
            var clientSocket = await socket.AcceptAsync(cancellationToken);
            _ = ProcessClientAsync(clientSocket);
        }
    }

    private static async Task ProcessClientAsync(Socket clientSocket)
    {
        using var ownedSocket = clientSocket;

        var sizeBuffer = 1024;
        var bytes = 0;

        var buffer = ArrayPool<byte>.Shared.Rent(sizeBuffer);

        try
        {
            do
            {
                bytes = await ownedSocket.ReceiveAsync(buffer.AsMemory(0, sizeBuffer));
                if (bytes == 0)
                {
                    break;
                }

                var processCommand = CommandParser.Parse(buffer.AsSpan(0, bytes));

                Console.WriteLine(
                    $"{Encoding.UTF8.GetString(processCommand.Command)} {Encoding.UTF8.GetString(processCommand.Key)} {Encoding.UTF8.GetString(processCommand.Value)}");
            } while (bytes > 0);

            ownedSocket.Shutdown(SocketShutdown.Both);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}
