namespace school.Networking;

public sealed class RelayConfig
{
    public int Localport{get; init;}
    public int RemotePort{get;init;}
    public string RemoteAddress{get; init;} = "localhost";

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
            Localport = string.IsNullOrEmpty(localinput) ? 5000
        }
    }

}