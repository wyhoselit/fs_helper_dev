using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Model
{
    public class ScomHealthStateDataFilter // : ScomHealthStateDataView
    {

        public Guid? MonitorId { get; set; }

        public string MonitorName { get; set; }

        public string MonitorDisplayName { get; set; }

        public Guid? TargetManagedEntityType { get; set; }

        public Guid? ManagementPackId { get; set; }

        public byte? MonitorEnabled { get; set; }

        public Guid? ManagedEntityId { get; set; }

        public string EntityFullName { get; set; }

        public string EntityName { get; set; }

        public string EntityPath { get; set; }

        public string EntityDisplayName { get; set; }

        public int? EntityHealthState { get; set; }

        public DateTime? EntityStateLastModified { get; set; }

        public bool? EntityIsAvailable { get; set; }

        public DateTime? EntityAvailabilityLastModified { get; set; }

        public bool? EntityInMaintenanceMode { get; set; }

        public DateTime? EntityMaintenanceModeLastModified { get; set; }

        public DateTime? LastModified { get; set; }

        public Guid? TopLevelHostEntityId { get; set; }

        public string TopLevelHostFullName { get; set; }

        //public string TopLevelHostPath { get; set; }

        public string TopLevelHostDisplayName { get; set; }

        //public bool TopLevelHostIsDeleted { get; set; }

        public string GroupFullNames { get; set; }

        public string GroupDisplayNames { get; set; }

        public string GroupIds { get; set; }

        public ScomHealthStateDataFilter()
        {
            SplitBy = " ";
        }
        public string Age { get; set; }
        public string SplitBy { get; set; }
    }
}
