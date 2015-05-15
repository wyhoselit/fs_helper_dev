#region

using System;
using System.Xml.Serialization;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public enum LogFormatType
    {
        [XmlEnum(Name = "Normal")] Normal = 0,

        [XmlEnum(Name = "Append")] Append = 1,

        [XmlEnum(Name = "Overwrite")] Overwrite = 2,
    }
}