using System.Buffers.Binary;

namespace school.Networking;

public static class FrameIO
{
    public const int MaxFrameSize = 1024 * 1024;

    public static async Task WriteAsync(Stream stream, byte[] payload, CancellationToken ct)
    {
        byte[] framed = new byte[4 + payload.Length];
        BinaryPrimitives.WriteInt32BigEndian(framed, payload.Length);
        payload.CopyTo(framed, 4);
        await stream.WriteAsync(framed, ct);
    }

    public static async Task<byte[]?> ReadAsync(Stream stream, CancellationToken ct)
    {
        byte[] header = new byte [4];
        if (!await ReadExactAsync(stream, header, ct)) 
        {
            return null;
        }
        int length = BinaryPrimitives.ReadInt32BigEndian(header);
        if (length < 0 || length > MaxFrameSize)
        {
            throw new InvalidDataException($"Invalid frame length {length}.");
        }
        byte[] payload = new byte[length];
        return await ReadExactAsync(stream, payload, ct) ? payload : null;
    }

    private static async Task<bool> ReadExactAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(offset), ct);
            if (read == 0)
            {
                return false;
            }
            offset += read;
        }
        return true;
    }
}