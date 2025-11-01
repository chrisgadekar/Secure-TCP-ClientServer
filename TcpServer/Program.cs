using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    // Predefined data (SetA–SetE)
    static Dictionary<string, Dictionary<string, int>> data = new Dictionary<string, Dictionary<string, int>>()
    {
        {"SetA", new Dictionary<string, int>{{"One",1},{"Two",2}}},
        {"SetB", new Dictionary<string, int>{{"Three",3},{"Four",4}}}, 
        {"SetC", new Dictionary<string, int>{{"Five",5},{"Six",6}}},
        {"SetD", new Dictionary<string, int>{{"Seven",7},{"Eight",8}}},
        {"SetE", new Dictionary<string, int>{{"Nine",9},{"Ten",10}}}
    };

    static void HandleClient(object obj)
    {
        TcpClient client = (TcpClient)obj;
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);

        // 🔒 Decrypt incoming message
        string encryptedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        string message = EncryptionHelper.Decrypt(encryptedMessage);

        Console.WriteLine($"Received (decrypted): {message}");

        string[] parts = message.Split('-');
        string response = "";

        if (parts.Length == 2 && data.ContainsKey(parts[0]) && data[parts[0]].ContainsKey(parts[1]))
        {
            int n = data[parts[0]][parts[1]];
            for (int i = 0; i < n; i++)
            {
                response = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");

                // 🔒 Encrypt before sending
                string encryptedResponse = EncryptionHelper.Encrypt(response);
                byte[] timeBytes = Encoding.UTF8.GetBytes(encryptedResponse);
                stream.Write(timeBytes, 0, timeBytes.Length);

                Console.WriteLine($"Sent (encrypted): {response}");
                Thread.Sleep(1000);
            }
        }
        else
        {
            response = "EMPTY";

            // 🔒 Encrypt the "EMPTY" response too
            string encryptedResponse = EncryptionHelper.Encrypt(response);
            byte[] emptyBytes = Encoding.UTF8.GetBytes(encryptedResponse);
            stream.Write(emptyBytes, 0, emptyBytes.Length);

            Console.WriteLine("Sent (encrypted): EMPTY");
        }

        client.Close();
    }

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("🔐 Encrypted Server started. Waiting for clients...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected!");
            Thread t = new Thread(HandleClient);
            t.Start(client);
        }
    }
}
