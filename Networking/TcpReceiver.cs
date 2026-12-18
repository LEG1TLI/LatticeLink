using System.Net.Sockets;
using System.Security.Cryptography;
using school.Crypto;

namespace school.Networking;

public sealed class TcpReceiver
{
    private readonly int _port;
    public event Action<Message>? MessageReceived;

    public TcpReceiver(int port) => _port = port;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var listener = new TcpListener(System.Net.IPAddress.Any, _port);
        listener.Start();
        cancellationToken.Register(listener.Stop);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient client = await listener.AcceptTcpClientAsync(cancellationToken);
                _ = HandleClientAsync(client, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
    {
        using (client)
        using (NetworkStream stream = client.GetStream())
        {
            //try-catch block in order to avoid a silent frame killing the connection
            try
            {
                IMessageProtector protector = await Handshake.RespondAsync(stream, cancellationToken);
                Console.WriteLine($"[incoming connection: {protector.Name}]");

                while (!cancellationToken.IsCancellationRequested)
                {
                    byte[]? frame = await FrameIO.ReadAsync(stream, cancellationToken);
                    if (frame is null) break;
                    MessageReceived?.Invoke(Message.Deserialize(protector.Unprotect(frame)));
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("cancelled.");
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException
                                           or CryptographicException or NotSupportedException)
            {
                Console.WriteLine($"[connection dropped: {ex.Message}]");
            }
        }
    }

    private static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buffer, CancellationToken cancellationToken)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(offset, buffer.Length - offset), cancellationToken);
            if (read == 0) return false;
            offset += read;
        }
        return true;
    }
}