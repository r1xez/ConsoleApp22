using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static Dictionary<string, double> prices = new Dictionary<string, double>
    {
        { "CPU", 250.0 },
        { "GPU", 600.0 },
        { "RAM", 80.0 },
        { "SSD", 120.0 },
        { "Motherboard", 150.0 },
        { "PowerSupply", 90.0 },
        { "Cooler", 40.0 }
    };

    static async Task Main()
    {
        Console.WriteLine("Choose mode:");
        Console.WriteLine("1 - Run Server");
        Console.WriteLine("2 - Run Client");
        Console.Write("Enter choice: ");
        string choice = Console.ReadLine();

        if (choice == "1")
            await RunServerAsync();
        else if (choice == "2")
            await RunClientAsync();
        else
            Console.WriteLine("Invalid choice.");
    }

  
    static async Task RunServerAsync()
    {
        Console.Write("Enter server IP: ");
        string ipInput = Console.ReadLine();
        if (!IPAddress.TryParse(ipInput, out IPAddress ip))
        {
            Console.WriteLine("Invalid IP address!");
            return;
        }

        Console.Write("Enter server port: ");
        if (!int.TryParse(Console.ReadLine(), out int port))
        {
            Console.WriteLine("Invalid port!");
            return;
        }

        using UdpClient server = new UdpClient(new IPEndPoint(ip, port));
        Console.WriteLine($"UDP Server started on {ip}:{port}...");

        while (true)
        {
            var result = await server.ReceiveAsync();
            string request = Encoding.UTF8.GetString(result.Buffer).Trim();
            Console.WriteLine($"Request from {result.RemoteEndPoint}: {request}");

            string response;
            if (prices.ContainsKey(request))
                response = $"{request} price: ${prices[request]:F2}";
            else
                response = "Component not found";

            byte[] responseData = Encoding.UTF8.GetBytes(response);
            await server.SendAsync(responseData, responseData.Length, result.RemoteEndPoint);
        }
    }

    
    static async Task RunClientAsync()
    {
        Console.Write("Enter server IP: ");
        string ip = Console.ReadLine();

        Console.Write("Enter server port: ");
        if (!int.TryParse(Console.ReadLine(), out int port))
        {
            Console.WriteLine("Invalid port!");
            return;
        }

        using UdpClient client = new UdpClient();
        IPEndPoint serverEP = new IPEndPoint(IPAddress.Parse(ip), port);

        while (true)
        {
            Console.Write("Enter component name (or 'exit' to quit): ");
            string request = Console.ReadLine().Trim();
            if (request.ToLower() == "exit") break;

            byte[] data = Encoding.UTF8.GetBytes(request);
            await client.SendAsync(data, data.Length, serverEP);

            var result = await client.ReceiveAsync();
            string response = Encoding.UTF8.GetString(result.Buffer);
            Console.WriteLine($"Server response: {response}");
        }
    }
}
