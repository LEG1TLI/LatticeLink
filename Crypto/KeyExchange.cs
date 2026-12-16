using System.Security.Cryptography;
using school.Networking;

namespace school.Crypto;

public interface IKeyExchange
{
    Task<byte[]> InitiateAsync(Stream stream, CancellationToken ct); //sender size
    Task<byte[]> RespondAsync(Stream stream, CancellationToken ct); //receiver size
}

internal static class HandshakeIO
{
    public static async Task<byte[]> ReadAsync(Stream s, CancellationToken ct)
        => await FrameIO.ReadAsync(s, ct)
            ?? throw new EndOfStreamException("Peer closed the connection during handshake.");
}

public sealed class EcdhP256KeyExchange :  IKeyExchange
{
    public async Task<byte[]> InitiateAsync(Stream stream, CancellationToken ct)
    {
        using var local = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        await FrameIO.WriteAsync(stream, local.ExportSubjectPublicKeyInfo(), ct);
        return Derive(local, await HandshakeIO.ReadAsync(stream, ct));
    }

    public async Task<byte[]> RespondAsync(Stream stream, CancellationToken ct)
    {
        using var local = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        byte[] peerKey = await HandshakeIO.ReadAsync(stream, ct);
        await FrameIO.WriteAsync(stream, local.ExportSubjectPublicKeyInfo(), ct);
        return Derive(local, peerKey);
    }

    private static byte[] Derive(ECDiffieHellman local, byte[] peerSpki)
    {
        using var peer = ECDiffieHellman.Create();
        peer.ImportSubjectPublicKeyInfo(peerSpki, out _);
        return local.DeriveRawSecretAgreement(peer.PublicKey);
    }
}

public sealed class MlKem768KeyExchange : IKeyExchange
{
    private static readonly MLKemAlgorithm Parameters = MLKemAlgorithm.MLKem768;

    /*receiver published the encapsulationkey, sender encapsulates
    a secret to it*/
    public async Task<byte[]> InitiateAsync(Stream stream, CancellationToken ct)
    {
        byte[] encapsulationKey = await HandshakeIO.ReadAsync(stream, ct);
        using var peer = MLKem.ImportEncapsulationKey(Parameters, encapsulationKey);
        peer.Encapsulate(out byte[] ciphertext, out byte[] sharedSecret);
        await FrameIO.WriteAsync(stream, ciphertext, ct);
        return sharedSecret;
    }

    public async Task<byte[]> RespondAsync(Stream stream, CancellationToken ct)
    {
        using var key = MLKem.GenerateKey(Parameters);
        await FrameIO.WriteAsync(stream, key.ExportEncapsulationKey(), ct);
        byte[] cipherText = await HandshakeIO.ReadAsync(stream, ct);
        return key.Decapsulate(cipherText);
    }
}