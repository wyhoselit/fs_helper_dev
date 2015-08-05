#region

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Serializable]
    public class ProfileDefinition
    {
        //http://stackoverflow.com/questions/364253/how-to-deserialize-xml-document
        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("UpdateRate")]
        public int UpdateRate { get; set; }

        [XmlArray("DataItems")]
        [XmlArrayItem("DataItemInfo", typeof(DataItemInfo))]
        public List<DataItemInfo> DataItems { get; set; }
    }
}