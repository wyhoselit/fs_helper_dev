// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDbPerformance.cs" company="">
//   
// </copyright>
// <summary>
//   The fs db performance.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models
{
    #region

    using System;

    #endregion

    /// <summary>
    ///     The fs db performance.
    /// </summary>
    [Serializable]
    public class FsDbPerformance : DashboardData
    {
        public string ObjectName { get; set; }

        /// <summary>
        ///     Gets or sets the unit.
        /// </summary>
        public string Unit { get; set; }
    }
}