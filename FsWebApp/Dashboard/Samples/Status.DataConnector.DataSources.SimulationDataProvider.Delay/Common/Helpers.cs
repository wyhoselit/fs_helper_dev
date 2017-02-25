using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Status.DataConnector.DataSources.SimulationDataProvider.Common
{
    public class ConfigurablePropertyAttr : Attribute
    {
        // A flag to skip particular properties
    }

    public static class Extensions
    {
        public static List<string> GetFilteredProperties(this Type type)
        {
            // PropertyInfo has issues with serialization.  Returning just the property names.
            List<PropertyInfo> properties = type.GetProperties().Where(propInfo => Attribute.IsDefined(propInfo, typeof(ConfigurablePropertyAttr))).ToList();
            List<string> propertyNames = new List<string>();

            for(int i = 0; i < properties.Count; ++i)
            {
                propertyNames.Add(properties[i].Name);
            }

            return propertyNames;
        }
    }

    public enum DataItemKinds
    {
        Null,
        RampDataItem,
        RandomDoubleDataItem,
        RandomIntRanged,
        RandomIntArrayDataItem,            
    };
}
