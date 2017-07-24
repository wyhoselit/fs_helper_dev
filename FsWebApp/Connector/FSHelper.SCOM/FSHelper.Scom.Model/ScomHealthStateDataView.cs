namespace FSHelper.Scom.Model
{
    #region

    using System;

    using Foreshow.Helper;

    #endregion

    public class ScomHealthStateDataView
    {
        public Guid MonitorId { get; set; }
        
        public string MonitorName { get; set; }

        public string MonitorDisplayName { get; set; }

        public Guid TargetManagedEntityType { get; set; }
        
        public Guid ManagementPackId { get; set; }

        public byte MonitorEnabled { get; set; }

        public Guid ManagedEntityId { get; set; }

        //public string TargetTypeViewName { get; set; }

        public string EntityFullName { get; set; }

        public string EntityName { get; set; }

        public string EntityPath { get; set; }

        public string EntityDisplayName { get; set; }

        public int EntityHealthState { get; set; }

        public string EntityStateContext { get; set; }

        public DateTime EntityStateLastModified { get; set; }

        public bool EntityIsAvailable { get; set; }

        public DateTime EntityAvailabilityLastModified { get; set; }

        public bool EntityInMaintenanceMode { get; set; }

        public DateTime EntityMaintenanceModeLastModified { get; set; }

        public DateTime LastModified { get; set; }

        public Guid? TopLevelHostEntityId { get; set; }

        public string TopLevelHostFullName { get; set; }

        //public string TopLevelHostPath { get; set; }

        public string TopLevelHostDisplayName { get; set; }

        //public bool TopLevelHostIsDeleted { get; set; }

        public string GroupFullNames { get; set; }

        public string GroupDisplayNames { get; set; }

        public string TopGroupDisplayNames { get; set; }

        public string GroupIds { get; set; }

        //use for targettype
        public string RuleName { get; set; }
        //ManagedType.TypeName
        public string RuleCategory { get; set; }

        public int RuleEnabled { get; set; }
        //mtDisplay.LTValue,
        public string RuleDisplayName { get; set; }

        //target.TypeName 
        //                                                      +((target.IsAbstract) ? ":Abstract":
        //                                     "")
        //                                     + ((target.IsHosted) ? ":Hosted" :
        //                                     "")
        //                                     + ((target.IsSingleton) ? ":Singleton" :
        //                                     "")
        public string RuleDescription { get; set; }


        public override string ToString()
        {
            return this.ToJsonNullIgnore();
        }
    }
}