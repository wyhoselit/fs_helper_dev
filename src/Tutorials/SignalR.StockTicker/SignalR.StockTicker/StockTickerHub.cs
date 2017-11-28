using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;

namespace SignalR.StockTicker.SignalR.StockTicker
{
    //https://docs.microsoft.com/en-us/aspnet/signalr/overview/getting-started/tutorial-server-broadcast-with-signalr
    //you'll create a stock ticker application that is representative of real-time applications in which you want to periodically "push," or broadcast, notifications from the server to all connected clients.
    //A StockTickerHub class that derives from the SignalR Hub class will handle receiving connections and method calls from clients.
    //var ticker = $.connection.stockTicker
    [HubName("stockTicker")]
    public class StockTickerHub : Hub
    {
        //You only want one instance of the StockTicker class to run on the server, so you'll need to set up a reference from each StockTickerHub instance to the singleton StockTicker instance. 
        private readonly StockTicker _stockTicker;
        public StockTickerHub() :
            this(StockTicker.Instance)
        {

        }

        public StockTickerHub(StockTicker stockTicker)
        {
            _stockTicker = stockTicker;
        }

        //When a client initially connects to the server, it will call this method to get a list of all of the stocks with their current prices.The method can execute synchronously and return IEnumerable<Stock> because it is returning data from memory. 
        //If the method had to get the data by doing something that would involve waiting, such as a database lookup or a web service call, you would specify Task<IEnumerable<Stock>> as the return value to enable asynchronous processing.
        //ticker.server.getAllStocks().done(function (stocks) {
            //    $stockTableBody.empty();
            //    $.each(stocks, function ()
            //    {
            //        var stock = formatStock(this);
            //        $stockTableBody.append(rowTemplate.supplant(stock));
            //    });
            //});
        public IEnumerable<Stock> GetAllStocks()
        {
            return _stockTicker.GetAllStocks();
        }
        ////https://docs.microsoft.com/en-us/aspnet/signalr/overview/guide-to-the-api/hubs-api-guide-server#asyncmethods
        //public async Task<IEnumerable<Stock>> GetAllStocksAsync()
        //{
        //    // Returns data from a web service.
        //    var uri = Util.getServiceUri("Stocks");
        //    using (HttpClient httpClient = new HttpClient())
        //    {
        //        var response = await httpClient.GetAsync(uri);
        //        return (await response.Content.ReadAsAsync<IEnumerable<Stock>>());
        //    }
        //}
        public string GetMarketState()
        {
            return _stockTicker.MarketState.ToString();
        }

        public void OpenMarket()
        {
            _stockTicker.OpenMarket();
        }

        public void CloseMarket()
        {
            _stockTicker.CloseMarket();
        }

        public void Reset()
        {
            _stockTicker.Reset();
        }
    }
}