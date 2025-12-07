using System.Linq;
using TcpStockServer.Data;

namespace TcpStockServer.Services
{
    /// <summary>
    /// сервис получения последней цены акции
    /// </summary>
    public class StockPriceService
    {
        /// <summary>
        /// возвращает последнюю цену для указанного тикера
        /// </summary>
        /// <param name="ticker">символьный тикер</param>
        /// <returns>значение цены или null, если тикер не найден</returns>
        public double? GetLastPrice(string ticker)
        {
            using var db = new StockDbContext();

            return db.Prices
                .Where(p => p.Ticker.Symbol == ticker)
                .OrderByDescending(p => p.Date)
                .Select(p => (double?)p.PriceValue)
                .FirstOrDefault();
        }
    }
}
