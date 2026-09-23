using System.Net.Sockets;

namespace school.Networking;

public sealed class TcpSender : IDisposable
{
    private readonly string _remoteIP;
    private readonly int _remotePort;
    private TcpClient? _client;
    private NetworkStream? _stream;

    public TcpSender(string remoteIp, int remotePort)
    {
        _remoteIP = remoteIp;
        _remotePort = remotePort;
    }

    public async Task ConnectAsync(CancellationToken ct)
    {
        _client = new TcpClient();
        await _client.ConnectAsync(_remoteIP, _remotePort, ct);
        _stream = _client.GetStream();
    }

    public async Task SendAsync(Message message, CancellationToken ct)
    {
        if (_stream is null) throw new InvalidOperationException("Not connected");
        byte[] framed = message.Serialize();
        await _stream.WriteAsync(framed, ct);
    }

    public void Dispose()
    {
        _stream?.Dispose();
        _client?.Dispose();
    }
}