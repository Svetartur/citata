using System.Net;
using System.Net.Sockets;
using System.Text;

class QuoteClient
{
    static async Task Main()
    {
        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        try
        {
            await socket.ConnectAsync(IPAddress.Loopback, 5000);
            Console.WriteLine("Connected!");

            while (true)
            {
                string input = Console.ReadLine();
                if (input?.ToLower() == "exit") break;

                await socket.SendAsync(Encoding.UTF8.GetBytes("GET_QUOTE"), SocketFlags.None);

                byte[] buffer = new byte[1024];
                int bytes = await socket.ReceiveAsync(buffer, SocketFlags.None);
                string quote = Encoding.UTF8.GetString(buffer, 0, bytes);

                Console.WriteLine($"\nQuote: {quote}\n");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            socket.Close();
        }
    }
}