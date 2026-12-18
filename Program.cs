using school.Networking;

class TCP_Socket_Relay
{
    static async Task Main(string[] args)
    {
        RelayConfig Config = RelayConfig.PromptFromConsole();
        using var cts = new CancellationTokenSource();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        var receiver = new TcpReceiver(Config.LocalPort);
        receiver.MessageReceived += msg => Console.WriteLine($"[{msg.Sender} @ {msg.Timestamp:T}] {msg.Text}");
        Task receiverTask = receiver.StartAsync(cts.Token);

        using var sender = new TcpSender(Config.RemoteAddress, Config.RemotePort, Config.Algorithm);
        await ConnectWithRetryAsync(sender, cts.Token);

        Console.WriteLine($"Connected via {sender.ProtectionName} (handshake {sender.HandshakeDuration.TotalMilliseconds:F1} ms), Type a message and press Enter to send (Ctrl + c to quit.)");
        try
        {
            while (!cts.IsCancellationRequested)
            {
                string? line = await ReadLineAsync(cts.Token);
                if (line is null) break;

                var message = new Message { Sender = Environment.MachineName, Text = line};
                await sender.SendAsync(message, cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
            //this part is triggered by a ctrl = c keypress
        }

        Console.WriteLine("Cancelled. Exiting...");
        cts.Cancel();

        try
        {
            await receiverTask.WaitAsync(TimeSpan.FromSeconds(2));
        }
        catch (Exception ex) when (ex is TimeoutException or OperationCanceledException)
        {
            Console.WriteLine("Cancelled before connection completed. Exiting...");
            return;
        }
    }

    private static async Task ConnectWithRetryAsync(TcpSender sender, CancellationToken ct)
    {
        int attempt = 0;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await sender.ConnectAsync(ct);
                return;
            }
            catch (Exception ex) when (ex is System.Net.Sockets.SocketException or OperationCanceledException or IOException)
            {
                attempt++;
                Console.WriteLine($"Connection attempt {attempt} failed ({ex.Message}). Retrying in 2s...");
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
            }
        }
        ct.ThrowIfCancellationRequested();
    }

    /* Console.ReadLine() does not support cancellation,
    run on backhround thread and race against cancellation
    token. */

    private static async Task<string?> ReadLineAsync(CancellationToken ct)
    {
        Task<string?> readTask = Task.Run(Console.ReadLine, ct);
        Task completed = await Task.WhenAny(readTask, Task.Delay(Timeout.Infinite, ct));
        if (completed != readTask)
        {
            ct.ThrowIfCancellationRequested();
        }
        return await readTask;
    }
}