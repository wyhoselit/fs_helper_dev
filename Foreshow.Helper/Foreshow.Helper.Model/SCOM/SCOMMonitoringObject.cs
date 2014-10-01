using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace Foreshow.Helper.Model.SCOM
{
    public class SCOMMonitoringObject
    {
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
                sb.Append((this.DisplayName != null && this.DisplayName != string.Empty && this.DisplayName != this.Path) ? this.DisplayName : "");
                sb.Append((this.Name != null && this.Name != string.Empty && this.Name != this.DisplayName) ? "[" + this.Name + "]" : "");

                return sb.ToString();
            }
        }

        public string DisplayNameShortFormat
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                var replaceDomain = new Regex(@"(.*?)\..*");
                sb.Append((this.Path != null && this.Path != string.Empty) ? replaceDomain.Replace(this.Path, @"$1") + ";" : "");
                sb.Append((this.DisplayName != null && this.DisplayName != string.Empty && this.DisplayName != this.Path) ? replaceDomain.Replace(this.DisplayName, @"$1") : "");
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
    }
}