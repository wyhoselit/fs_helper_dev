using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Status.DataConnector.Common;
using System.Reflection;
using System.Threading;
using Status.DataConnector.DataSources.SimulationDataProvider.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    /// <summary>
    /// The Data Item base class
    /// </summary>
    public class SimulatedItem : DataItem
    {

        public SimulatedItem(string displayName, string id)
            : base(displayName, id)
        {
            Quality = 0;
        }

        public SimulatedItem()
        {

        }

        /// <summary>
        /// The desired update rate for this item
        /// </summary>
        internal int UpdateRate { get; set; }

        private List<string> _properties = new List<string>();
        public string[] Properties 
        {
            get { return _properties.ToArray(); }
            set 
            {
                _properties.Clear();

                if(value != null)
                {
                    _properties.AddRange(value);
                }
            } 
        }

        public int PropertyCount { get; set; }

        internal bool TimeElapsed 
        {
            get 
            {
                DateTime now = DateTime.Now;
                TimeSpan updateTimeSpan = new TimeSpan(0, 0, 0, 0, UpdateRate);
                TimeSpan deltaT = now - _lastWriteTime;

                if (deltaT > updateTimeSpan)
                {                    
                    _lastWriteTime = now;
                    return true;
                }
                else
                {
                    return false;
                }
            
            }
        }

        /// <summary>
        /// The last time the value was changed
        /// </summary>
        DateTime _lastWriteTime = DateTime.MinValue;

        /// <summary>
        /// Updates the random number, keeping it in a specified range. Checks to see if we need to send a notification to the client
        /// </summary>
        public virtual void UpdateData()
        {
            Random rnd = new Random();
            var delay = rnd.Next(30, 60);
            

            Thread.Sleep((int)TimeSpan.FromSeconds(delay).TotalMilliseconds);
        }
    }
}
