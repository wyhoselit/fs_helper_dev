#region

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Serializable]
    public class DataItemInfo
    {
        [XmlElement("ItemName")]
        public string ItemName { get; set; }
        [XmlElement("AssemblyName")]
        public string AssemblyName { get; set; }
        [XmlElement("ClassName")]
        public string ClassName { get; set; }
        [XmlElement("MethodName")]
        public string MethodName { get; set; }
        [XmlArray("ParameterInfo")]
        [XmlArrayItem("ParameterInfo", typeof(ParameterInfo))]
        public List<ParameterInfo> ParameterInfo { get; set; }
    }
}