using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Status.DataConnector.Common;
using Status.DataConnector.Interfaces.Structures;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    /// <summary>
    /// The Random Double Data Item
    /// </summary>
    public class StaticDataItem : SimulatedItem
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemID">The item id</param>
        /// <param name="baseNumber">The base number to start from</param>
        /// <param name="maxDeviation">The maximum amount we are allowed to deviate from baseNumber</param>
        public StaticDataItem(string displayName, string browseName, uint attributeDataType)
            : base(displayName, browseName)
        {

            _attributeDataType = attributeDataType;
        }

        uint _attributeDataType;

        /// <summary>
        /// The value of the data item
        /// </summary>
        public override object Value
        {
            get
            {
                switch (_attributeDataType)
                { 
                    case AttributeDataType.Double:
                        return Convert.ToDouble(_value);
                    case AttributeDataType.Int32:
                        return Convert.ToInt32(_value);
                    case AttributeDataType.String:
                        return Convert.ToString(_value);
                    case AttributeDataType.Boolean:
                        return Convert.ToBoolean(_value);

                }

                return _value;
            }
            set
            {
                _value = value;
                TimeStamp = DateTime.UtcNow;
            }
        }

        

    }
}
