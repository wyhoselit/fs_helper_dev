// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SCOMHealthState.cs" company="">
//   
// </copyright>
// <summary>
//   The scom health state.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model.SCOM
{
    #region

    using System;
    using System.Xml.Serialization;

    #endregion

    /// <summary>
    ///     The scom health state.
    /// </summary>
    [Serializable]
    public enum SCOMHealthState
    {
        /// <summary>
        ///     The uninitialized.
        /// </summary>
        [XmlEnum(Name = "Uninitialized")]
        Uninitialized = 0, 

        /// <summary>
        ///     The success.
        /// </summary>
        [XmlEnum(Name = "Success")]
        Success = 1, 

        /// <summary>
        ///     The warning.
        /// </summary>
        [XmlEnum(Name = "Warning")]
        Warning = 2, 

        /// <summary>
        ///     The error.
        /// </summary>
        [XmlEnum(Name = "Error")]
        Error = 3, 
    }
}