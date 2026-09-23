using school.Networking;

class TCP_Socket_Relay
{
    static async Task Main(string[] args)
    {
        RelayConfig Config = RelayConfig.PromptFromConsole();
        using var cts = new CancellationTokenSource();

        var receiver = new TcpReceiver(Config.LocalPort);
        receiver.MessageReceived += msg => Console.WriteLine($"[{msg.Sender} @ {msg.Timestamp:T}] {msg.Text}");
        _ = receiver.StartAsync(cts.Token);

        using var sender = new TcpSender(Config.RemoteAddress, Config.RemotePort);
        await sender.ConnectAsync(cts.Token);

        Console.WriteLine("Connected. Type a message and press Enter to send (Ctrl + C to quit.)");
        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null) break;

            var message= new Message { Sender = Environment.MachineName, Text = line };
            await sender.SendAsync(message, cts.Token);
        }

        cts.Cancel();
    }
}