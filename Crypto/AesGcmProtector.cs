using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace school.Crypto;

public sealed class AesGcmProtector : IMessageProtector, IDisposable
{
    private const int NonceSize = 12;
    private const int TagSize = 16;

    private readonly AesGcm _aes;
    private ulong _sendCounter;
    private ulong _receiveCounter;

    public string Name { get; }

    public AesGcmProtector(byte[] sharedSecret, string name)
    {
        Name = name;
        byte[] key = HKDF.DeriveKey(HashAlgorithmName.SHA256, sharedSecret, 32, 
            info: Encoding.UTF8.GetBytes("school/relay-v1/" + name));
        _aes = new AesGcm(key, TagSize);
    }

    public byte[] Protect(byte[] plaintext)
    {
        byte[] frame = new byte[NonceSize + TagSize + plaintext.Length];
        Span<byte> nonce = frame.AsSpan(0, NonceSize);
        BinaryPrimitives.WriteUInt64BigEndian(nonce[4..], _sendCounter++);

        _aes.Encrypt(nonce, plaintext,
            frame.AsSpan(NonceSize + TagSize),
            frame.AsSpan(NonceSize, TagSize));
        return frame;
    }

    public byte[] Unprotect(byte[] frame)
    {
        if (frame.Length < NonceSize + TagSize)
            throw new CryptographicException("Encrypted frame is too short.");

        ReadOnlySpan<byte> nonce = frame.AsSpan(0, NonceSize);
        //rejecting the out of order frames will block the replayed frames
        if (BinaryPrimitives.ReadUInt64BigEndian(nonce[4..]) != _receiveCounter)
            throw new CryptographicException("Unexpected nonce (replayed or reordered frame).");
            
        ReadOnlySpan<byte> ciphertext = frame.AsSpan(NonceSize + TagSize);
        byte[] plaintext = new byte[ciphertext.Length];
        _aes.Decrypt(nonce, ciphertext, frame.AsSpan(NonceSize, TagSize), plaintext);
        _receiveCounter++;
        return plaintext;
    }

    public void Dispose() => _aes.Dispose();
}