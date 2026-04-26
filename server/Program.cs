using System.Net;
using System.Net.Sockets;
using System.Text;

class QuoteServer
{
    static string[] quotes = {
    "Быть или не быть, вот в чем вопрос.",
    "Я мыслю, следовательно, я существую.",
    "Единственное, что я знаю, это то, что я ничего не знаю.",
    "Пришел, увидел, победил.",
    "Краткость — сестра таланта.",
    "Счастье любит тишину.",
    "Не всё то золото, что блестит.",
    "Человек — это звучит гордо.",
    "Красота спасет мир.",
    "Всё течет, всё меняется."
};

    static Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

    static async Task Main()
    {
        listener.Bind(new IPEndPoint(IPAddress.Any, 5000));
        listener.Listen(10);
        Console.WriteLine($"{DateTime.Now} | Server started on port 5000...");

        while (true)
        {
            Socket client = await listener.AcceptAsync();
            _ = HandleClientAsync(client);
        }
    }

    static async Task HandleClientAsync(Socket client)
    {
        string clientIp = client.RemoteEndPoint.ToString();
        Console.WriteLine($"{DateTime.Now} | [CONNECT]: {clientIp}");

        byte[] buffer = new byte[1024];
        Random rand = new Random();

        try
        {
            while (true)
            {
                int bytes = await client.ReceiveAsync(buffer, SocketFlags.None);
                if (bytes == 0) break;

                string request = Encoding.UTF8.GetString(buffer, 0, bytes);

                if (request == "GET_QUOTE")
                {
                    string randomQuote = quotes[rand.Next(quotes.Length)];
                    byte[] response = Encoding.UTF8.GetBytes(randomQuote);

                    await client.SendAsync(response, SocketFlags.None);
                    Console.WriteLine($"{DateTime.Now} | [QUOTE]: {clientIp} -> {randomQuote}");
                }
            }
        }
        catch { }
        finally
        {
            Console.WriteLine($"{DateTime.Now} | [DISCONNECT]: {clientIp}");
            client.Close();
        }
    }
}