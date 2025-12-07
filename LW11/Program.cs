using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TcpStockServer.Services;

namespace TcpStockServer
{
    /// <summary>
    /// запускает TCP сервер для получения цен акций
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// точка входа сервера
        /// </summary>
        public static void Main()
        {
            var server = new TcpListener(IPAddress.Loopback, 5000);
            server.Start();

            Console.WriteLine("TCP сервер запущен на порту 5000...");

            var priceService = new StockPriceService();

            while (true)
            {
                var client = server.AcceptTcpClient();
                using var stream = client.GetStream();

                var buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                string ticker = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                double? price = priceService.GetLastPrice(ticker);

                string response = price is null
                    ? $"тикер {ticker} не найден"
                    : $"{ticker}: {price}";

                byte[] data = Encoding.UTF8.GetBytes(response);
                stream.Write(data, 0, data.Length);

                client.Close();
            }
        }
    }
}
