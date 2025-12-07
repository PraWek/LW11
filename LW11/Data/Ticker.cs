using System.Collections.Generic;

namespace TcpStockServer.Data
{
    /// <summary>
    /// представляет биржевой тикер
    /// </summary>
    public class Ticker
    {
        /// <summary>идентификатор тикера</summary>
        public int Id { get; set; }

        /// <summary>символьное обозначение тикера</summary>
        public string Symbol { get; set; } = string.Empty;

        /// <summary>список связанных цен</summary>
        public List<Price> Prices { get; set; } = new();
    }
}
