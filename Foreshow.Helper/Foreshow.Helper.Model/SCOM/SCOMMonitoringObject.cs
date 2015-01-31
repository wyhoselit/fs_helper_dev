using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace Foreshow.Helper.Model.SCOM
{
    /// <summary>
    ///  Monitoring Object to Helper MonitoringObject
    /// </summary>
    public class SCOMMonitoringObject
    {
        //http://technet.microsoft.com/en-us/library/hh531736.aspx

        //Microsoft.EnterpriseManagement.Core.dll
        //http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid_members.aspx

        [Key]
        public virtual Guid Id { get; set; } //MonitoringBaseWithId.Id

        //http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid.id.aspx
        //BaseManagedEntityId

        public virtual string DisplayName { get; set; }

        public virtual string FullName { get; set; }

        public virtual string Name { get; set; }

        public virtual string Path { get; set; }

        public string DisplayNameLongFormat
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                sb.Append((this.Path != null && this.Path != string.Empty) ? this.Path + ";" : "");
                sb.Append((this.DisplayName != null && this.DisplayName != string.Empty && this.DisplayName != this.Path)
                    ? this.DisplayName
                    : "");
                sb.Append((this.Name != null && this.Name != string.Empty && this.Name != this.DisplayName)
                    ? "[" + this.Name + "]"
                    : "");

                return sb.ToString();
            }
        }

        public string DisplayNameShortFormat
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                var replaceDomain = new Regex(@"(.*?)\..*");
                sb.Append((this.Path != null && this.Path != string.Empty)
                    ? replaceDomain.Replace(this.Path, @"$1") + ";"
                    : "");
                sb.Append((this.DisplayName != null && this.DisplayName != string.Empty && this.DisplayName != this.Path)
                    ? replaceDomain.Replace(this.DisplayName, @"$1")
                    : "");
                return sb.ToString();
            }
        }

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
        /*
                Element	Description
        AvailabilityLastModified
        The description of the last time that the availability of the monitor was changed
        Connection
        The connection string to the System Center Operations Manager server that you are using
        DisplayName
        The display name of the System Center Operations Manager monitoring object
        Domain
        The domain from which the alert came
        FullName
        The full name of the System Center Operations Manager monitoring object
        HealthState
        The current health state of the System Center Operations Manager monitoring object
        Id
        The unique ID of the System Center Operations Manager monitoring object
        InMaintenanceMode
        Indicates whether the System Center Operations Manager monitoring object is in maintenance mode
        IsAvailable
        Indicates whether the System Center Operations Manager monitoring object is available to perform a monitoring operation
        IsManaged
        Indicates whether the System Center Operations Manager monitoring object is managed
        LastModified
        The date that the System Center Operations Manager monitoring object was last modified
        LeastDerivedNonAbstractingMonitoringClassId
        The globally unique ID for the least derived non-abstract monitoring class
        MaintenanceModeLastModified
        The time that the monitor maintenance mode was last changed
        ManagementGroup
        The Management Group to which the System Center Operations Manager monitoring object belongs
        ManagementGroupId
        The unique ID of the Management Group
        MonitorCount
        The number of System Center Operations Manager monitoring objects that met the filter criteria
        Name
        The name of the System Center Operations Manager monitoring object
        Path
        The path to the System Center Operations Manager monitoring object
        Server
        The name of the System Center Operations Manager server
        StateLastModified
        The time that the alert state was last changed
        Username
        The user name that was used to access the System Center Operations Manager server
        */
    }
}