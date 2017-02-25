using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;
using System.Reflection;

using Status.DataConnector.DataSources.SimulationDataProvider.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    /// <summary>
    /// The Ramp Data Item
    /// </summary>
    public class RampDataItem : SimulatedItem
    {
        public RampDataItem(string displayName, string id, double min, double max, double delta, bool autoReverse) :  
                    base(displayName, id)
        {

            _minimum = min;
            _maximum = max;

			_delta = delta;
			Value = min;
			_autoReverse = autoReverse;

            Properties = typeof(RampDataItem).GetFilteredProperties().ToArray();
            PropertyCount = Properties.Length;
		}

        public RampDataItem(string displayName, string id)
            : base(displayName, id)
        {
            Properties = typeof(RampDataItem).GetFilteredProperties().ToArray();
            PropertyCount = Properties.Length;
        }

        public RampDataItem()
        {
            Value = Minimum;
        }

		double _delta = 0;
		bool _autoReverse = false;
		bool _bIsIncreasing = false;

        double _minimum = 0;
        double _maximum = 0;

        #region Public Properties

        [ConfigurablePropertyAttr]
        public double Minimum 
        {
            get { return _minimum; }
            set { _minimum = value; }
        }

        [ConfigurablePropertyAttr]
        public double Maximum 
        {
            get { return _maximum; }
            set { _maximum = value; }
        }

        [ConfigurablePropertyAttr]
        public double Delta 
        {
            get { return _delta; }
            set { _delta = value; }
        }

        [ConfigurablePropertyAttr]
        public bool AutoReverse
        {
            get { return _autoReverse; }
            set { _autoReverse = value; }
        }

        #endregion

        public override void UpdateData()
		{
            base.UpdateData();

            Thread.Sleep((int)TimeSpan.FromSeconds(30).TotalMilliseconds);

            double value = Convert.ToDouble(Value);

			if (double.IsNaN(value) || value < _minimum)
                value = _minimum;

			if (_bIsIncreasing)
			{
                if (value + _delta < _maximum)
				{
					Value = value + _delta;
				}
				else
				{
					if (_autoReverse)
					{
						_bIsIncreasing = false;
						Value = value - _delta;
					}
					else
					{
                        Value = _minimum;
					}
				}
			}
			else // decreasing
			{
                if (value - _delta < _minimum)
				{
					_bIsIncreasing = true;
					Value = value + _delta;
				}
				else
				{
					Value = value - _delta;
				}

			}            
		}

        
	}

    

}
