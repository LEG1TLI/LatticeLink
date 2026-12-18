using System.Text;
using System.Text.Json;

namespace school.Networking;

public sealed class Message
{
    public required string Sender {get; init;} = "";
    public required string Text {get; init;} = "";
    public DateTime Timestamp {get; init;} = DateTime.UtcNow;

    public byte[] Serialize() => JsonSerializer.SerializeToUtf8Bytes(this);

    public static Message Deserialize(byte[] payload)
        => JsonSerializer.Deserialize<Message>(payload)
            ?? throw new InvalidDataException("Failed to deserialize Message from payload.");
}