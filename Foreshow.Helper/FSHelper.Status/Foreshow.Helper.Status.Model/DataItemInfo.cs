// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataItemInfo.cs" company="">
//   
// </copyright>
// <summary>
//   The data item info.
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
    /// The data item info.
    /// </summary>
    [Serializable]
    public class DataItemInfo
    {
        /// <summary>
        /// Gets or sets the item name.
        /// </summary>
        [XmlElement("ItemName")]
        public string ItemName { get; set; }

        /// <summary>
        /// Gets or sets the assembly name.
        /// </summary>
        [XmlElement("AssemblyName")]
        public string AssemblyName { get; set; }

        /// <summary>
        /// Gets or sets the class name.
        /// </summary>
        [XmlElement("ClassName")]
        public string ClassName { get; set; }

        /// <summary>
        /// Gets or sets the method name.
        /// </summary>
        [XmlElement("MethodName")]
        public string MethodName { get; set; }

        /// <summary>
        /// Gets or sets the parameter info.
        /// </summary>
        [XmlArray("ParameterInfo")]
        [XmlArrayItem("ParameterInfo", typeof(ParameterInfo))]
        public List<ParameterInfo> ParameterInfo { get; set; }
    }
}