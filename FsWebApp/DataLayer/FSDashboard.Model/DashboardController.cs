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
    public enum DashboardController
    {
        /// <summary>
        ///     Critical.
        /// </summary>
        [XmlEnum(Name = "Performance")]
        Performance = 10,

        /// <summary>
        ///     Warning.
        /// </summary>
        [XmlEnum(Name = "HealthState")]
        HealthState = 20,

        /// <summary>
        ///     Warning.
        /// </summary>
        [XmlEnum(Name = "State")]
        State = 20,

        /// <summary>
        ///     Information.
        /// </summary>
        [XmlEnum(Name = "Alert")]
        Alert = 30,

        /// <summary>
        ///     The unknown.
        /// </summary>
        [XmlEnum(Name = "Unknown")]
        Unknown = 100

        // foreach (AlertState iColor in Enum.GetValues(typeof(AlertState))
    }
}