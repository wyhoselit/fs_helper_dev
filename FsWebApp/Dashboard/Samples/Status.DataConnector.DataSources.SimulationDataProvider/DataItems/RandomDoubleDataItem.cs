using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Status.DataConnector.Common;

using Status.DataConnector.DataSources.SimulationDataProvider.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    /// <summary>
    /// The Random Double Data Item
    /// </summary>
    public class RandomDoubleDataItem : SimulatedItem
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemID">The item id</param>
        /// <param name="baseNumber">The base number to start from</param>
        /// <param name="maxDeviation">The maximum amount we are allowed to deviate from baseNumber</param>
        public RandomDoubleDataItem(string displayName, string browseName, double baseNumber, double maxDeviation)
            : base(displayName, browseName)
        {
            _maxDeviation = maxDeviation;
            _baseNumber = baseNumber;            
            _random = new Random(System.Environment.TickCount);

            Properties = typeof(RandomDoubleDataItem).GetFilteredProperties().ToArray();
        }

        public RandomDoubleDataItem()
        {
            _random = new Random(System.Environment.TickCount);
        }

        double _baseNumber = 0;
        double _maxDeviation = 0;
        Random _random = null;

        [ConfigurablePropertyAttr]
        public double BaseNumber { get { return _baseNumber; } set { _baseNumber = value; } }
        [ConfigurablePropertyAttr]
        public double MaxDeviation { get { return _maxDeviation; } set { _maxDeviation = value; } }

        /// <summary>
        /// Updates the random number, keeping it in a specified range
        /// </summary>
        public override void UpdateData()
        {
            base.UpdateData();

            double value = 0;

            if (Value == null)
            {
                value = _baseNumber;
            }
            else
            {
                value = Convert.ToDouble(Value);
            }
            
            double delta = _random.NextDouble() * _maxDeviation;
            delta = delta - _maxDeviation / 2;

            double newValue = value + delta;

            if (newValue > _baseNumber + _maxDeviation)
                newValue = newValue - _maxDeviation;
            else if (newValue < _baseNumber - _maxDeviation)
                newValue = newValue + _maxDeviation;
            
            Value = newValue;
            
        }

       

    }
}
