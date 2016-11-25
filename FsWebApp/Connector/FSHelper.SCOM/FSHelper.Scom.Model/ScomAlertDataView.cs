using System;

namespace FSHelper.Scom.Model
{
    public class ScomAlertDataView
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid MonitoringObjectId { get; set; }
        public Guid MonitoringClassId { get; set; }
        public string MonitoringObjectDisplayName { get; set; }
        public string MonitoringObjectName { get; set; }
        public string MonitoringObjectPath { get; set; }
        public string MonitoringObjectFullName { get; set; }
        public bool IsMonitorAlert { get; set; }
        public Guid ProblemId { get; set; }
        public Guid MonitoringRuleId { get; set; }
        public byte ResolutionState { get; set; }
        public byte Priority { get; set; }
        public int Severity { get; set; }
        public string Category { get; set; }
        public string Owner { get; set; }
        public string ResolvedBy { get; set; }
        public DateTime? TimeRaised { get; set; }
        public DateTime TimeAdded { get; set; }
        public DateTime LastModified { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? TimeResolved { get; set; }
        public DateTime TimeResolutionStateLastModified { get; set; }
        public DateTime ModificationTime { get; set; }
        public string CustomField { get; set; }
        //public string CustomField1 { get; set; }
        //public string CustomField2 { get; set; }
        //public string CustomField3 { get; set; }
        //public string CustomField4 { get; set; }
        //public string CustomField5 { get; set; }
        //public string CustomField6 { get; set; }
        //public string CustomField7 { get; set; }
        //public string CustomField8 { get; set; }
        //public string CustomField9 { get; set; }
        //public string CustomField10 { get; set; }
        public string TicketId { get; set; }
        public string Context { get; set; }
        public Guid? ConnectorId { get; set; }
        public DateTime LastModifiedByNonConnector { get; set; }
        public bool? MonitoringObjectInMaintenanceMode { get; set; }
        public DateTime? MaintenanceModeLastModified { get; set; }

        public bool EntityIsAvailable { get; set; }
        public DateTime EntityAvailabilityLastModified { get; set; }

        public int MonitoringObjectHealthState { get; set; }
        public DateTime? StateLastModified { get; set; }
        public int ConnectorStatus { get; set; }
        public Guid? TopLevelHostEntityId { get; set; }
        public int RepeatCount { get; set; }
        public Guid? AlertStringId { get; set; }
        public string AlertStringName { get; set; }
        public string LanguageCode { get; set; }
        public string AlertStringDescription { get; set; }
        public string AlertParams { get; set; }
        public string SiteName { get; set; }
        public string TopLevelHostFullName { get; set; }
        //public string TopLevelHostPath { get; set; }

        public string TopLevelHostDisplayName { get; set; }
        //public bool TopLevelHostIsDeleted { get; set; }

        public string GroupFullNames { get; set; }
        public string GroupDisplayNames { get; set; }
        public string RuleName { get; set; }
        public string RuleCategory { get; set; }
        public int RuleEnabled { get; set; }
        public string RuleDisplayName { get; set; }
        public string RuleDescription { get; set; }
        public string GroupIds { get; set; }
    }
}