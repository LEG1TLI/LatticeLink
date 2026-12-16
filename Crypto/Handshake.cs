using System.Security.Cryptography;
using school.Networking;

namespace school.Crypto;

public static class Handshake
{
    public static bool IsSupported(KeyExchangeAlgorithm algorithm)
        => algorithm != KeyExchangeAlgorithm.MlKem768 || MLKem.IsSupported;

    public static async Task<IMessageProtector> InitiateAsync(
        Stream stream, KeyExchangeAlgorithm algorithm, CancellationToken ct)
    {
        await FrameIO.WriteAsync(stream, [(byte)algorithm], ct);
        if (algorithm == KeyExchangeAlgorithm.None)
        {
            return new NullProtector();
        }
        byte[] secret = await Create(algorithm).InitiateAsync(stream, ct);
        return new AesGcmProtector(secret, $"{algorithm} + AES-256-GCM");
    }

    public static async Task<IMessageProtector> RespondAsync(Stream stream, CancellationToken ct)
    {
        byte[] hello = await FrameIO.ReadAsync(stream, ct)
            ?? throw new EndOfStreamException("Peer closed before sending hello.");
    }
    
}