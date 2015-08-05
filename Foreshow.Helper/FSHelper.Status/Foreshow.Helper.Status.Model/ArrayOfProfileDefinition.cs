#region

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Serializable]
    [XmlRoot("ArrayOfProfileDefinition")]
    public class ArrayOfProfileDefinition
    {
        public ArrayOfProfileDefinition()
        {
//            ProfileDefinition = new List<ProfileDefinition>();
        }
//       [XmlArrayItem("ProfileDefinition", typeof(ProfileDefinition))]
        //http://stackoverflow.com/questions/364253/how-to-deserialize-xml-document
//            http://stackoverflow.com/questions/134224/generating-an-xml-serialization-assembly-as-part-of-my-build/8798289#8798289
        [XmlElement("ProfileDefinition")]
        public List<ProfileDefinition> ProfileDefinition { get; set; }
    }
}