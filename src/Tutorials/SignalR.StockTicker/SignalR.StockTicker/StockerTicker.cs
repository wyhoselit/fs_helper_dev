using System;
using System.Collections.Generic;

namespace SignalR.StockTicker.SignalR.StockTicker
{
    public class StockTicker
    {
        public static StockTicker Instance { get; set; }

        internal IEnumerable<Stock> GetAllStocks()
        {
            throw new NotImplementedException();
        }
    }
}