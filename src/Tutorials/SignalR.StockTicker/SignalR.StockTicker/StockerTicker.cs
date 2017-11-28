using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;

namespace SignalR.StockTicker.SignalR.StockTicker
{
    public class StockTicker
    {
        //Since multiple threads will be running the same instance of StockTicker code, the StockTicker class has to be threadsafe.

        // Singleton instance
        //Storing the singleton instance in a static field
        private static readonly Lazy<StockTicker> _instance = new Lazy<StockTicker>(
            () => new StockTicker(GlobalHost.ConnectionManager.GetHubContext<StockTickerHub>().Clients));
        //Storing stock data in a ConcurrentDictionary
        //The stocks collection is defined as a ConcurrentDictionary type for thread safety.
        private readonly ConcurrentDictionary<string, Stock> _stocks = new ConcurrentDictionary<string, Stock>();
        private volatile MarketState _marketState;
        private readonly object _marketStateLock = new object();
        private Timer _timer;
        private readonly TimeSpan _updateInterval = TimeSpan.FromMilliseconds(250);

        private readonly object _updateStockPricesLock = new object();
        private volatile bool _updatingStockPrices;

        private readonly Random _updateOrNotRandom = new Random();

        // Stock can go up or down by a percentage of this factor on each change
        private readonly double _rangePercent = 0.002;

        private StockTicker(IHubConnectionContext<dynamic> clients)
        {
            //The code gets a reference to the SignalR context when it creates the singleton class instance, passes that reference to the constructor, and the constructor puts it in the Clients property.
            Clients = clients;
            LoadDefaultStocks();
        }

        private IHubConnectionContext<dynamic> Clients { get; set; }

        //because the constructor is marked as private. Lazy initialization is used for the _instance field, not for performance reasons but to ensure that the instance creation is threadsafe.
        //There are two reasons why you want to get the context just once: getting the context is an expensive operation, and getting it once ensures that the intended order of messages sent to clients is preserved.
        public static StockTicker Instance => _instance.Value;

        public MarketState MarketState
        {
            get { return _marketState; }
            private set { _marketState = value; }
        }

        private void LoadDefaultStocks()
        {
            _stocks.Clear();

            var stocks = new List<Stock>
            {
                new Stock {Symbol = "MSFT", Price = 41.68m},
                new Stock {Symbol = "AAPL", Price = 92.08m},
                new Stock {Symbol = "GOOG", Price = 543.01m}
            };
            //use a Dictionary object and explicitly lock the dictionary when you make changes to it.
           stocks.ForEach(stock => _stocks.TryAdd(stock.Symbol, stock));
        }

        internal IEnumerable<Stock> GetAllStocks()
        {
            return _stocks.Values;
        }

        public void OpenMarket()
        {
            lock (_marketStateLock)
            {
                if (MarketState != MarketState.Open)
                {
                    //The constructor starts up a Timer object that periodically calls methods that update stock prices on a random basis.
                    _timer = new Timer(UpdateStockPrices, null, _updateInterval, _updateInterval);

                    MarketState = MarketState.Open;

                    BroadcastMarketStateChange(MarketState.Open);
                }
            }
        }

        private void BroadcastMarketStateChange(MarketState marketState)
        {
            switch (marketState)
            {
                case MarketState.Open:
                    Clients.All.marketOpened();
                    break;
                case MarketState.Closed:
                    Clients.All.marketClosed();
                    break;
                default:
                    break;
            }
        }

        private void UpdateStockPrices(object state)
        {
            // This function must be re-entrant as it's running as a timer interval handler
            //UpdateStockPrices is called by the Timer, which passes in null in the state parameter.Before updating prices, a lock is taken on the _updateStockPricesLock object.The code checks if another thread is already updating prices, and then it calls TryUpdateStockPrice on each stock in the list.
            lock (_updateStockPricesLock)
            {
                //The _updatingStockPrices flag is marked as volatile to ensure that access to it is threadsafe.
                if (!_updatingStockPrices)
                {
                    _updatingStockPrices = true;

                    foreach (var stock in _stocks.Values)
                    {
                        if (TryUpdateStockPrice(stock))
                        {
                            BroadcastStockPrice(stock);
                        }
                    }

                    _updatingStockPrices = false;
                }
            }
        }
        //BroadcastStockPrice is called to broadcast the stock price change to all connected clients.
        private void BroadcastStockPrice(Stock stock)
        {
            //Getting the Clients property of the context and putting it in the StockTickerClient property lets you write code to call client methods that looks the same as it would in a Hub class. For instance, to broadcast to all clients you can write Clients.All.updateStockPrice(stock).
            //The updateStockPrice method that you are calling in BroadcastStockPrice doesn't exist yet; you'll add it later when you write code that runs on the client.You can refer to updateStockPrice here because Clients.All is dynamic, which means the expression will be evaluated at runtime.
            //When this method call executes, SignalR will send the method name and the parameter value to the client, and if the client has a method named updateStockPrice, that method will be called and the parameter value will be passed to it.
            //Clients.All means send to all clients. SignalR gives you other options to specify which clients or groups of clients to send to. For more information, see HubConnectionContext.
            //https://msdn.microsoft.com/en-us/library/microsoft.aspnet.signalr.hubs.hubconnectioncontext(v=vs.111).aspx
            //When the server changes a stock's price, it calls the updateStockPrice on connected clients. The function is added to the client property of the stockTicker proxy in order to make it available to calls from the server.
            //ticker.client.updateStockPrice = function(stock) {
            Clients.All.updateStockPrice(stock);
        }
        //The TryUpdateStockPrice method decides whether to change the stock price, and how much to change it.If the stock price is changed
        //In a real application, the TryUpdateStockPrice method would call a web service to look up the price; in this code it uses a random number generator to make changes randomly.
        private bool TryUpdateStockPrice(Stock stock)
        {
            // Randomly choose whether to udpate this stock or not
            var r = _updateOrNotRandom.NextDouble();
            if (r > 0.1)
            {
                return false;
            }

            // Update the stock price by a random factor of the range percent
            var random = new Random((int)Math.Floor(stock.Price));
            var percentChange = random.NextDouble() * _rangePercent;
            var pos = random.NextDouble() > 0.51;
            var change = Math.Round(stock.Price * (decimal)percentChange, 2);
            change = pos ? change : -change;

            stock.Price += change;
            return true;
        }

        public void CloseMarket()
        {
            lock (_marketStateLock)
            {
                if (MarketState == MarketState.Open)
                {
                    if (_timer != null)
                    {
                        _timer.Dispose();
                    }

                    MarketState = MarketState.Closed;

                    BroadcastMarketStateChange(MarketState.Closed);
                }
            }
        }

        public void Reset()
        {
            lock (_marketStateLock)
            {
                if (MarketState != MarketState.Closed)
                {
                    throw new InvalidOperationException("Market must be closed before it can be reset.");
                }

                LoadDefaultStocks();
                BroadcastMarketReset();
            }
        }

        private void BroadcastMarketReset()
        {
            Clients.All.marketReset();
        }
    }

    public enum MarketState
    {
        Closed,
        Open
    }
}