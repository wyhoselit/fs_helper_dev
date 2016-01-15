// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlertState.cs" company="">
//   
// </copyright>
// <summary>
//   The alert state.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models
{
    #region

    using System;
    using System.Xml.Serialization;

    #endregion

    /// <summary>
    ///     The alert state.
    /// </summary>
    [Serializable]
    public enum AlertState
    {
        [XmlEnum(Name = "OffLine")]
        OffLine = 10,

        /// <summary>
        ///     Critical.
        /// </summary>
        [XmlEnum(Name = "Critical")]
        Critical = 20,

        /// <summary>
        ///     Warning.
        /// </summary>
        [XmlEnum(Name = "Warning")]
        Warning = 30,

        /// <summary>
        ///     Information.
        /// </summary>
        [XmlEnum(Name = "Information")]
        Information = 40,

        /// <summary>
        ///     The good.
        /// </summary>
        [XmlEnum(Name = "OnLine")]
        OnLine = 50,

        /// <summary>
        ///     The unknown.
        /// </summary>
        [XmlEnum(Name = "Unknown")]
        Unknown = 100

        // foreach (AlertState iColor in Enum.GetValues(typeof(AlertState))
    }
}