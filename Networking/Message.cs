using System.Text;
using System.Text.Json;

namespace school.Networking;

public sealed class Message
{
    public required string Sender {get; init;} = "";
    public required string Text {get; init;} = "";
    public DateTime Timestamp {get; init;} = DateTime.UtcNow;

    public byte[] Serialize()
    {
        byte[] payload = JsonSerializer.SerializeToUtf8Bytes(this);
        byte[] framed = new byte [4 + payload.Length];
        BitConverter.GetBytes(payload.Length).CopyTo(framed, 0);
        payload.CopyTo(framed, 4);
        return framed;
    }

    public static Message Deserialize(byte[] payload)
        => JsonSerializer.Deserialize<Message>(payload)
            ?? throw new InvalidDataException("Failed to deserialize Message from payload.");
}