using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Opc.Ua;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    /// <summary>
    /// The Ramp Data Item
    /// </summary>
    public class BadQualityDataItem : SimulatedItem
    {
        public BadQualityDataItem(string displayName, string id, uint delta) :  
                    base(displayName, id)
        {
			_delta = delta;

            _value = (double) 0;
		}

		uint _delta = 0;
        int _counter = 0;


        public override void UpdateData()
        {
            base.UpdateData();

            _counter++;

            if (_counter == _delta)
            {
                _counter = 0;

                if (Quality == 0)
                {
                    Quality = StatusCodes.BadDeviceFailure;
                }
                else
                {
                    Quality = 0;
                }

                _value = ((double)_value) + 1;
            }

            

        }

        
	}

    

}
