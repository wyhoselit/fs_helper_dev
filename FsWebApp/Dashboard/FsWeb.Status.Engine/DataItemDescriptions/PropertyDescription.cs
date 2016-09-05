using System;
using Status.DataConnector.Common;
using Status.StatusServer.Common.Classes;

namespace FsWeb.Status.Engine.DataItemDescriptions
{
    public class PropertyDescription : DataItemPropertyDescription
    {
        public PropertyDescription(
            string displayName,
            string description, 
            string browsePath,
            string attrbute,
            CommonDataType dataType = CommonDataType.String
            ) : base(displayName)
        {
            Description = description;

            // could be value, quality or timestamp
            Attributes.Add(new DataItemAttributeDescription(attrbute, browsePath + "@@"+attrbute,
                (uint)dataType));
        }

        public PropertyDescription(
            string displayName,
            string description,
            string browsePath,
            string[] attrbute,
            CommonDataType dataType = CommonDataType.String
            ) : base(displayName)
        {
            Description = description;

            foreach (var s in attrbute)
            {
                // could be value, quality or timestamp
                Attributes.Add(new DataItemAttributeDescription(s, browsePath + "@@" + displayName +"."+ s,
                    (uint)dataType));
            }
            
        }

    }
}