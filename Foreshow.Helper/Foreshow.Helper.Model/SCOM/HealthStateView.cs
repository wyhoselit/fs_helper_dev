// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HealthStateView.cs" company="">
//   
// </copyright>
// <summary>
//   The health state view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model.SCOM
{
    #region

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The health state view.
    /// </summary>
    public class HealthStateView : SCOMMonitoringObject
    {
        // PartialMonitoringObject
        /// <summary>
        ///     Gets or sets a value indicating whether is available.
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        ///     Gets or sets the availability last modified.
        /// </summary>
        public DateTime? AvailabilityLastModified { get; set; }

        /// <summary>
        ///     Gets or sets the scom health state.
        /// </summary>
        public SCOMHealthState SCOMHealthState { get; set; }

        /// <summary>
        ///     Gets or sets the state last modified.
        /// </summary>
        public DateTime? StateLastModified { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether in maintenance mode.
        /// </summary>
        public bool InMaintenanceMode { get; set; }

        /// <summary>
        ///     Gets or sets the maintenance mode last modified.
        /// </summary>
        public DateTime? MaintenanceModeLastModified { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is managed.
        /// </summary>
        public bool IsManaged { get; set; }

        /// <summary>
        ///     Gets or sets the hierarchy list.
        /// </summary>
        public List<HealthStateView> HierarchyList { get; set; }

        #region Assembly Microsoft.EnterpriseManagement.Core.dll, v7.0.5000.0

        // Microsoft.EnterpriseManagement.Core.dll
        // http://msdn.microsoft.com/en-us/library/hh326674.aspx
        #endregion Assembly Microsoft.EnterpriseManagement.Core.dll, v7.0.5000.0
    }
}