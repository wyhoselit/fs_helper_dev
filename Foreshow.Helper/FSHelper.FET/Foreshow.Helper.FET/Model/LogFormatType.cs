// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogFormatType.cs" company="">
//   
// </copyright>
// <summary>
//   The log format type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Xml.Serialization;

    #endregion

    /// <summary>
    /// The log format type.
    /// </summary>
    [Serializable]
    public enum LogFormatType
    {
        /// <summary>
        /// The normal.
        /// </summary>
        [XmlEnum(Name = "Normal")]
        Normal = 0, 

        /// <summary>
        /// The append.
        /// </summary>
        [XmlEnum(Name = "Append")]
        Append = 1, 

        /// <summary>
        /// The overwrite.
        /// </summary>
        [XmlEnum(Name = "Overwrite")]
        Overwrite = 2, 
    }
}