using System;

namespace SignalR.StockTicker.SignalR.StockTicker
{
    public class Stock
    {
        //The two properties that you'll set when you create stocks are the Symbol (for example, MSFT for Microsoft) and the Price. The other properties depend on how and when you set Price. The first time you set Price, the value gets propagated to DayOpen. Subsequent times when you set Price, the Change and PercentChange property values are calculated based on the difference between Price and DayOpen.

        private decimal _price;
        public string Symbol { get; set; }
        public decimal DayOpen { get; private set; }
        public decimal DayLow { get; private set; }
        public decimal DayHigh { get; private set; }
        public decimal LastChange { get; private set; }

        //the Change and PercentChange property values are calculated based on the difference between Price and DayOpen.
        public decimal Change => Price - DayOpen;

        public double PercentChange => (double) Math.Round(Change/Price, 4);

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (_price == value)
                {
                    return;
                }

                LastChange = value - _price;
                _price = value;
                if (DayOpen == 0)
                {
                    //The first time you set Price, the value gets propagated to DayOpen
                    DayOpen = _price;
                }
                if (_price < DayLow || DayLow == 0)
                {
                    DayLow = _price;
                }
                if (_price > DayHigh)
                {
                    DayHigh = _price;
                }
            }
        }
    }
}