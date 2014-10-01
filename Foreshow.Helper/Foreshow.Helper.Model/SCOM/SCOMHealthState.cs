using System;
using System.Xml.Serialization;

namespace Foreshow.Helper.Model.SCOM
{
    [Serializable]
    public enum SCOMHealthState
    {
        [XmlEnum(Name = "Uninitialized")]
        Uninitialized = 0,

        [XmlEnum(Name = "Success")]
        Success = 1,

        [XmlEnum(Name = "Warning")]
        Warning = 2,

        [XmlEnum(Name = "Error")]
        Error = 3,
    }

}