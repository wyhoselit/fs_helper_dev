// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ProfileDefinition.cs" company="">
//   
// </copyright>
// <summary>
//   The profile definition.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    #endregion

    /// <summary>
    /// The profile definition.
    /// </summary>
    [Serializable]
    public class ProfileDefinition
    {
        // http://stackoverflow.com/questions/364253/how-to-deserialize-xml-document
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [XmlElement("Name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the update rate.
        /// </summary>
        [XmlElement("UpdateRate")]
        public int UpdateRate { get; set; }

        /// <summary>
        /// Gets or sets the data items.
        /// </summary>
        [XmlArray("DataItems")]
        [XmlArrayItem("DataItemInfo", typeof(DataItemInfo))]
        public List<DataItemInfo> DataItems { get; set; }
    }
}