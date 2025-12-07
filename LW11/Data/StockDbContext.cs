using Microsoft.EntityFrameworkCore;

namespace TcpStockServer.Data
{
    /// <summary>
    /// контекст базы данных цен акций
    /// </summary>
    public class StockDbContext : DbContext
    {
        /// <summary>набор тикеров</summary>
        public DbSet<Ticker> Tickers { get; set; } = null!;

        /// <summary>набор цен</summary>
        public DbSet<Price> Prices { get; set; } = null!;

        /// <summary>
        /// конфигурирует подключение к базе данных
        /// </summary>
        /// <param name="optionsBuilder">строитель параметров</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=user\\MSSQLSERVER01;Database=StockDB;Trusted_Connection=True;Encrypt=False;");
        }
    }
}
