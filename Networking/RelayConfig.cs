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

}