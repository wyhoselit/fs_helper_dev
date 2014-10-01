using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Foreshow.Helper.Model.SCOM
{
    public class HealthStateView : MonitoringObject
    {
        #region Assembly Microsoft.EnterpriseManagement.Core.dll, v7.0.5000.0
        // Microsoft.EnterpriseManagement.Core.dll
        //http://msdn.microsoft.com/en-us/library/hh326674.aspx
        #endregion
        // PartialMonitoringObject
        public bool IsAvailable { get; set; }
        public DateTime? AvailabilityLastModified { get; set; }

        public HealthState HealthState { get; set; }
        public DateTime? StateLastModified { get; set; }
        
        public bool InMaintenanceMode { get; set; }
        public DateTime? MaintenanceModeLastModified { get; set; }

        

        public bool IsManaged { get; set; }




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
