using System;
using System.Collections.Generic;

namespace Foreshow.Helper.Model.SCOM
{
    public class HealthStateView : SCOMMonitoringObject
    {

        #region Assembly Microsoft.EnterpriseManagement.Core.dll, v7.0.5000.0

        // Microsoft.EnterpriseManagement.Core.dll
        //http://msdn.microsoft.com/en-us/library/hh326674.aspx

        #endregion Assembly Microsoft.EnterpriseManagement.Core.dll, v7.0.5000.0

        // PartialMonitoringObject
        public bool IsAvailable { get; set; }

        public DateTime? AvailabilityLastModified { get; set; }

        public SCOMHealthState SCOMHealthState { get; set; }

        public DateTime? StateLastModified { get; set; }

        public bool InMaintenanceMode { get; set; }

        public DateTime? MaintenanceModeLastModified { get; set; }

        public bool IsManaged { get; set; }

        public List<HealthStateView> HierarchyList { get; set; } 

        //http://msdn.microsoft.com/en-us/library/hh327681.aspx
        //  The following are valid property names that you can use in the criteria expression, whether for a regular or partial monitoring object:
        //Id
        //Name
        //Path
        //FullName
        //DisplayName
        //IsManaged
        //LastModified
        //HealthState
        //StateLastModified
        //IsAvailable
        //AvailabilityLastModified
        //InMaintenanceMode
        //MaintenanceModeLastModified
    }
}