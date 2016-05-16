using System;

namespace FSHelper.Scom.Model
{
    public class ScomPerformanceDataFilter //: ScomPerformanceDataView
    {

        public Guid? PerformanceDataId { get; set; }

        public Guid? ManagedEntityId { get; set; }

        public Guid? RuleId { get; set; }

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

        //public Guid EntityBaseManagedEntityId { get; set; }

        public string RuleName { get; set; }

        public string RuleCategory { get; set; }

        public int? RuleEnabled { get; set; }

        public string RuleDisplayName { get; set; }

        public string RuleDescription { get; set; }

        public int? PerformanceSourceInternalId { get; set; }

        public string InstanceName { get; set; }

        public string ObjectName { get; set; }

        public string CounterName { get; set; }

        public double? LastSampledValue { get; set; }

        public double? ScaleFactor { get; set; }

        public string ScaleLegend { get; set; }

        public DateTime? LastModified { get; set; }

        public Guid? TopLevelHostEntityId { get; set; }

        public string TopLevelHostFullName { get; set; }

        //public string TopLevelHostPath { get; set; }

        public string TopLevelHostDisplayName { get; set; }

        //public bool TopLevelHostIsDeleted { get; set; }

        public string GroupFullNames { get; set; }

        public string GroupDisplayNames { get; set; }

        public string GroupIds { get; set; }

        public ScomPerformanceDataFilter()
        {
            SplitBy = " ";
        }

        public string Age { get; set; }
        public string SplitBy { get; set; }
    }
}