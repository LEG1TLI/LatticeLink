using school.Crypto;

namespace school.Networking;

public sealed class RelayConfig
{
    public int LocalPort{get; init;}
    public int RemotePort{get;init;}
    public string RemoteAddress{get; init;} = "localhost";
    public KeyExchangeAlgorithm Algorithm { get; init; }

    public static RelayConfig PromptFromConsole()
    {
        Console.Write("Enter the port to send outbound connections on(default 5000): ");
        string? localinput = Console.ReadLine();

        Console.Write("Enter the port to listen for inbound connections on(default 9443): ");
        string? remoteinput = Console.ReadLine();

        Console.Write("Enter the remote address to connect to (default localhost): ");
        string? remoteaddressinput = Console.ReadLine();

        return new RelayConfig
        {
            LocalPort = string.IsNullOrEmpty(localinput) ? 5000 : int.Parse(localinput),
            RemotePort = string.IsNullOrEmpty(remoteinput) ? 9443 : int.Parse(remoteinput),
            RemoteAddress = string.IsNullOrEmpty(remoteaddressinput) ? "localhost" : remoteaddressinput
        };
    }

    private static KeyExchangeAlgorithm PromptAlgorithm()
    {
        while (true)
        {
            Console.WriteLine("Select encryption:");
            Console.WriteLine(" 1) None (plaintext)");
            Console.WriteLine(" 2) ECDH P-256 + AES-256-GCM");
            Console.WriteLine(Handshake.IsSupported(KeyExchangeAlgorithm.MlKem768)
                ? " 3) ML-KEM-768 + AES-256-GCM (post-quantum)"
                : " 3) ML-KEM-768 (NOT SUPPORTED ON THIS MACHINE)");
            Console.Write("Choice: ");

            var choice = Console.ReadLine()?.Trim() switch
            {
                "1" => KeyExchangeAlgorithm.None,
                "2" => KeyExchangeAlgorithm.EcdhP256,
                "3" => KeyExchangeAlgorithm.MlKem768,
                _ => (KeyExchangeAlgorithm?)null
            };
            if (choice is { } algorithm && Handshake.IsSupported(algorithm))
            Console.WriteLine("Invalid or unsupported choice.");
        }
    }

}