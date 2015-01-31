using System;
using System.Xml.Serialization;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public enum LogFormatType
    {
        [XmlEnum(Name = "Traffic")]
        Traffic = 0,

        [XmlEnum(Name = "LogStatus")]
        LogStatus = 1,

        [XmlEnum(Name = "Warning")]
        Warning = 2,
    }
}