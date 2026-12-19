using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace AdvancedOtusHome;

public class TcpServer
{
    private readonly SimpleStore _simpleStore;
    private readonly IPEndPoint _endPoint;

    public TcpServer(SimpleStore simpleStore, string address = "127.0.0.1", int port = 8080)
    {
        _simpleStore = simpleStore ?? throw new ArgumentNullException(nameof(simpleStore));
        _endPoint = new IPEndPoint(IPAddress.Parse(address), port);
    }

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

    private async Task ProcessClientAsync(Socket clientSocket)
    {
        using var ownedSocket = clientSocket;

        var sizeBuffer = 1024;
        var bytesRead = 0;

        var buffer = ArrayPool<byte>.Shared.Rent(sizeBuffer);
        var lineBuffer = ArrayPool<byte>.Shared.Rent(sizeBuffer);
        var lineLength = 0;

        try
        {
            do
            {
                bytesRead = await ownedSocket.ReceiveAsync(buffer.AsMemory(0, sizeBuffer));
                if (bytesRead == 0)
                {
                    break;
                }

                for (var i = 0; i < bytesRead; i++)
                {
                    var current = buffer[i];

                    if (current == (byte)'\n')
                    {
                        var commandLength = lineLength;
                        if (commandLength > 0 &&
                            lineBuffer[commandLength - 1] == (byte)'\r')
                        {
                            commandLength--;
                        }

                        await ProcessCommandAsync(lineBuffer.AsMemory(0, commandLength), ownedSocket);

                        lineLength = 0;
                        continue;
                    }

                    lineBuffer[lineLength++] = current;
                }
            } while (bytesRead > 0);

            ownedSocket.Shutdown(SocketShutdown.Both);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
            ArrayPool<byte>.Shared.Return(lineBuffer);
        }
    }

    private async Task ProcessCommandAsync(ReadOnlyMemory<byte> line, Socket ownedSocket)
    {
        var processCommand = CommandParser.Parse(line.Span);
        var command = Encoding.UTF8.GetString(processCommand.Command);
        var key = Encoding.UTF8.GetString(processCommand.Key);

        Console.WriteLine(
            $"{command} {key} {Encoding.UTF8.GetString(processCommand.Value)}");

        switch (command)
        {
            case "GET":
            {
                var value = _simpleStore.Get(key);
                if (value != null)
                {
                    await ownedSocket.SendAsync(value.AsMemory(), SocketFlags.None);
                }
                else
                {
                    await ownedSocket.SendAsync("(nil)\r\n"u8.ToArray(), SocketFlags.None);
                }
                break;
            }
            case "SET":
            {
                _simpleStore.Set(key, processCommand.Value.ToArray());
                await ownedSocket.SendAsync("OK\r\n"u8.ToArray(), SocketFlags.None);
                break;
            }
            case "DELETE":
            {
                _simpleStore.Delete(key);
                await ownedSocket.SendAsync("OK\r\n"u8.ToArray(), SocketFlags.None);
                break;
            }
            default:
            {
                await ownedSocket.SendAsync("-ERR Unknown command\r\n"u8.ToArray(), SocketFlags.None);
                break;
            }

        }
    }
}
