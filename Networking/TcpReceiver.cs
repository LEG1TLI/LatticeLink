using System.Net.Sockets;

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
            byte[] lengthBuffer = new byte[4];
            while (!cancellationToken.IsCancellationRequested)
            {
                if (!await ReadExactAsync(stream, lengthBuffer, cancellationToken)) break;
                int length = BitConverter.ToInt32(lengthBuffer);

                byte[] payload = new byte[length];
                if (!await ReadExactAsync(stream, payload, cancellationToken)) break;

                MessageReceived?.Invoke(Message.Deserialize(payload));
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