#region

using System;
using System.Xml.Serialization;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Serializable]
    public class ParameterInfo
    {
        [XmlElement("DataSource")]
        public string DataSource { get; set; }
        [XmlElement("IsParams")]
        public bool IsParams { get; set; }
        [XmlElement("Value")]
        public string Value { get; set; }
    }
}