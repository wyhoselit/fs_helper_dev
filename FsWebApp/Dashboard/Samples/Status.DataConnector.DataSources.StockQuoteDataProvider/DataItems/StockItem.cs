using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Status.DataConnector.Common;

namespace Status.DataConnector.DataSources.StockQuoteProvider.DataItems
{
    /// <summary>
    /// The Data Item base class
    /// </summary>
    public class StockItem : DataItem
    {

        public StockItem(string displayName, string id)
            : base(displayName, id)
        {
            Quality = 0;
        }

        

        /// <summary>
        /// Updates the random number, keeping it in a specified range. Checks to see if we need to send a notification to the client
        /// </summary>
        public virtual void UpdateData() 
        {
            try
            {
                string[] split = this.Id.Split('/');

                // pass in just the stock symbol
                StockEngine engine = StockEngine.Execute(split[1]);
                this.TimeStamp = engine.LastUpdated;
                this.Value = engine.Value;
            }
            catch (Exception ex)
            {
                this.Value = double.NaN;
            }
        }
    }
}
