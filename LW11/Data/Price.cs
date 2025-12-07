using System;

namespace TcpStockServer.Data
{
    /// <summary>
    /// представляет цену акции
    /// </summary>
    public class Price
    {
        /// <summary>идентификатор записи цены</summary>
        public int Id { get; set; }

        /// <summary>идентификатор тикера</summary>
        public int TickerId { get; set; }

        /// <summary>значение цены</summary>
        public double PriceValue { get; set; }

        /// <summary>дата получения цены</summary>
        public DateTime Date { get; set; }

        /// <summary>ссылка на тикер</summary>
        public Ticker Ticker { get; set; } = null!;
    }
}
