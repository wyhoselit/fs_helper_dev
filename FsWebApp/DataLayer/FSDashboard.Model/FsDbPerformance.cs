// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDbPerformance.cs" company="">
//   
// </copyright>
// <summary>
//   The fs db performance.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using Foreshow.Helper;

namespace FsDashboard.Model
{
    #region

    

    #endregion

    /// <summary>
    ///     The fs db performance.
    /// </summary>
    [Serializable]
    public class FsDbPerformance : DashboardData
    {
        private string _objectName;
        private string _unit;

        public string ObjectName
        {
            get { return _objectName; }
            set { _objectName = value.UrlUnescape(); }
        }

        /// <summary>
        ///     Gets or sets the unit.
        /// </summary>
        public string Unit
        {
            get { return _unit; }
            set { _unit = value.UrlUnescape(); }
        }
    }
}