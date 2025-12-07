using System;
using System.Net.Sockets;
using System.Text;

namespace TcpStockClient
{
    /// <summary>
    /// клиент для получения цены акции с TCP сервера
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// точка входа клиента
        /// </summary>
        public static void Main()
        {
            Console.Write("Введите тикер: ");
            string ticker = Console.ReadLine() ?? string.Empty;

            using var client = new TcpClient("127.0.0.1", 5000);
            using var stream = client.GetStream();

            byte[] data = Encoding.UTF8.GetBytes(ticker);
            stream.Write(data, 0, data.Length);

            var buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);

            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("Ответ сервера: " + response);
        }
    }
}
