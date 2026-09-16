using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

class TCP_Socket_Relay
{
    static void Main(string[] args)
    {
        int buffer_size = 1024;

        Console.Write("Enter the port to send outgoing connections on (default:5000)");
        string? localport_input = Console.ReadLine();
        int local_port = string.IsNullOrEmpty(localport_input) ? 5000 : int.Parse(localport_input);

        Console.Write("Enter the port to listen on for incoming connections (default 9443) ");
        string? remoteport_input = Console.ReadLine();
        int remote_port = string.IsNullOrEmpty(remoteport_input) ? 9443 : int.Parse(remoteport_input);

        Console.Write("Enter the IP address of the remote machine to listen to (Default localhost) ");
        string? remote_ip_input = Console.ReadLine();
        string remote_ip = string.IsNullOrEmpty(remote_ip_input) ? "localhost" : remote_ip_input;
    }
}