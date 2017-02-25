using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    /// <summary>
    /// The Blink Data Item, changes tru/false every delta seconds
    /// </summary>
    public class BlinkDataItem : SimulatedItem
    {
        public BlinkDataItem(string displayName, string id, int delta) :  
                    base(displayName, id)
        {
			_delta = delta;
            _value = false;
		}

		int _delta = 0;
        int _counter = 0;
        

		public override void UpdateData()
		{
            base.UpdateData();

            _counter++;

            if (_value == null)
            {
                _value = false;
            }

            if (_counter == _delta)
            {
                _counter = 0;
               
                Value = !((bool)Value);
            }

		}

        
	}

    

}
