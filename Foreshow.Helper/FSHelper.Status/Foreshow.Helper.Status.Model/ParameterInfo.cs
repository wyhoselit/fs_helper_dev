// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ParameterInfo.cs" company="">
//   
// </copyright>
// <summary>
//   The parameter info.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System;
    using System.Xml.Serialization;

    #endregion

    /// <summary>
    /// The parameter info.
    /// </summary>
    [Serializable]
    public class ParameterInfo
    {
        /// <summary>
        /// Gets or sets the data source.
        /// </summary>
        [XmlElement("DataSource")]
        public string DataSource { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is params.
        /// </summary>
        [XmlElement("IsParams")]
        public bool IsParams { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        [XmlElement("Value")]
        public string Value { get; set; }
    }
}