using System;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        Console.Write("Enter server IP (use 127.0.0.1 if running locally): ");
        string serverIP = Console.ReadLine();
        Console.Write("Enter message (e.g., SetA-Two): ");
        string message = Console.ReadLine();

        try
        {
            using (TcpClient client = new TcpClient(serverIP, 5000))
            using (NetworkStream stream = client.GetStream())
            {
                // ✅ Encrypt message before sending
                string encryptedMessage = EncryptionHelper.Encrypt(message);
                byte[] data = Encoding.UTF8.GetBytes(encryptedMessage);
                stream.Write(data, 0, data.Length);
                stream.Flush();

                Console.WriteLine("📩 Encrypted message sent to server.");
                Console.WriteLine("Server response:");

                byte[] buffer = new byte[1024];
                int bytesRead;

                // ✅ Continuously read data until server closes connection
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string encryptedResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    try
                    {
                        // ✅ Decrypt each message chunk
                        string decrypted = EncryptionHelper.Decrypt(encryptedResponse);
                        Console.WriteLine(decrypted);
                    }
                    catch
                    {
                        Console.WriteLine("⚠️ Received unreadable (partial) data...");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }
}
