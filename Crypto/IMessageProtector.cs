namespace school.Crypto;

public interface IMessageProtector
{
    string Name { get; }
    byte[] Protect(byte[] plaintext);
    byte[] Unprotect(byte[] frame);
}

public sealed class NullProtector : IMessageProtector
{
    public string Name => "None (plaintext)";
    public byte[] Protect(byte[] plaintext) => plaintext;
    public byte[] Unprotect(byte[] frame) => frame;
}