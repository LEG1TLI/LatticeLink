using System.Net.Sockets;
using System.Diagnostics;
using school.Crypto;

namespace school.Networking;

public sealed class TcpSender : IDisposable
{
    private readonly string _remoteIP;
    private readonly int _remotePort;
    private TcpClient? _client;
    private NetworkStream? _stream;
    private readonly KeyExchangeAlgorithm _algorithm;
    private IMessageProtector? _protector;

    public string ProtectionName => _protector?.Name ?? "not connected";
    public TimeSpan HandshakeDuration { get; private set; }


    public TcpSender(string remoteIp, int remotePort, KeyExchangeAlgorithm algorithm)
    {
        _remoteIP = remoteIp;
        _remotePort = remotePort;
        _algorithm = algorithm;
    }

    public async Task ConnectAsync(CancellationToken ct)
    {
        Dispose(); //cleans up any half open attempts from previous connections
        _client = new TcpClient();
        await _client.ConnectAsync(_remoteIP, _remotePort, ct);
        _stream = _client.GetStream();

        var sw = Stopwatch.StartNew();
        _protector = await Handshake.InitiateAsync(_stream, _algorithm, ct);
        HandshakeDuration = sw.Elapsed;
    }

    public async Task SendAsync(Message message, CancellationToken ct)
    {
        if (_stream is null || _protector is null)
            throw new InvalidOperationException("Not connected");
        await FrameIO.WriteAsync(_stream, _protector.Protect(message.Serialize()), ct);
    }

    public void Dispose()
    {
        _stream?.Dispose();
        _client?.Dispose();
    }
}