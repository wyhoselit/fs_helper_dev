using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;
using Status.DataConnector.Interfaces.Structures;
using Status.Resources.CommonResources;
using Status.Resources.StatusResources;

namespace Status.DataConnector.DataSources.StockQuoteProvider.DataItems
{

    /// <summary>
    /// The property description class with available attributes
    /// </summary>
    public class PropertyDescription : DataItemPropertyDescription
    {
        public PropertyDescription(string displayName, string browsePath, string description)
            : base(displayName)
        {
            base.Description = description;

            // could be value, quality or timestamp
            base.Attributes.Add(new DataItemAttributeDescription("Value", browsePath + "/Value", (uint) Status.StatusServer.Common.Classes.CommonDataType.RateDouble));
        }

    }

}
