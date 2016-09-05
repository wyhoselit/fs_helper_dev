using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Status.DataConnector.DataSources.SimulationDataProvider.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    public class RandomIntRangedDataItem : SimulatedItem
    {
        int _minimum = 0;
        int _maximum = 0;
        Random _rand = null;

        [ConfigurablePropertyAttr]
        public int Minimum { get; set; }
        [ConfigurablePropertyAttr]
        public int Maximum { get; set; }

        public RandomIntRangedDataItem(string displayName, string browseName, int minVal, int maxVal)
            : base(displayName, browseName)
        {
            _minimum = minVal;
            _maximum = maxVal;
            _rand = new Random(System.Environment.TickCount);

            Properties = typeof(RandomIntRangedDataItem).GetFilteredProperties().ToArray();
        }

        public RandomIntRangedDataItem()
        {
            _rand = new Random(System.Environment.TickCount);
        }

        public override void UpdateData()
        {
            base.UpdateData();
            int value = _rand.Next(Minimum, Maximum);

            Value = value;
        }
    }
}
