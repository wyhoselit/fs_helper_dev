using System;
using System.ComponentModel.DataAnnotations;

namespace Foreshow.Helper.Model.SCOM
{
    public class SCOMMonitoringObject
    {
        //Microsoft.EnterpriseManagement.Core.dll
        //http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid_members.aspx

        [Key]
        public Guid Id { get; set; } //MonitoringBaseWithId.Id

        //http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid.id.aspx
        //BaseManagedEntityId

        public string DisplayName { get; set; }

        public string FullName { get; set; }

        public string Name { get; set; }

        public string Path { get; set; }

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