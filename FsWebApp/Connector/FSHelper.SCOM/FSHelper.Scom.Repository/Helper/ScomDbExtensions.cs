using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository
{
    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    public static class ScomDbExtensions
    {

        public static ScomPerformanceDataViews ToScomPerformanceDataViews(
            this IEnumerable<ScomDbPerformanceDataLastDataView> scomPerfLastDataViews)
        {
            return new ScomPerformanceDataViews(
                scomPerfLastDataViews.Select(s => s.ToScomPerformanceDataView())
                ); 
        }

        public static IEnumerable<ScomPerformanceDataView> ToScomPerformanceDataViewLists(
            this IEnumerable<ScomDbPerformanceDataLastDataView> scomPerfLastDataViews)
        {
            return scomPerfLastDataViews.Select(s => s.ToScomPerformanceDataView());
        }

        public static IEnumerable<ScomDbRuleView> ToRuleView(this IEnumerable<ScomDbFnRuleView> fnRuleViews)
        {
            return fnRuleViews.Select(r => new ScomDbRuleView
                                               {
                                                   Id = r.Id,
                                                   Name = r.Name,
                                                   //ManagementPackId = r.ManagementPackId,
                                                   //TargetMonitoringClassId = r.Target,
                                                   Category = r.Category,
                                                   Enabled = r.Enabled,
                                                   //Priority = r.Priority,
                                                   //Remotable = r.Remotable,
                                                   //DiscardLevel = r.DiscardLevel,
                                                   //TimeAdded = r.TimeAdded,
                                                   //LastModified = r.LastModified,
                                                   //ContentReadable = r.ContentReadable,
                                                   DisplayName = r.DisplayName,
                                                   Description = r.Description,
                                                   //LanguageCode = r.LanguageCode,
                                               });
        }

        public static ScomPerformanceDataView ToScomPerformanceDataView(
            this ScomDbPerformanceDataLastDataView dbLastDataView)
        {
             return new ScomPerformanceDataView()
                       {
                           PerformanceDataId = dbLastDataView.PerformanceCounterView.Id,
                           PerformanceSourceInternalId = dbLastDataView.PerformanceCounterView.PerformanceSourceInternalId,
                           CounterName = dbLastDataView.PerformanceCounterView.CounterName,
                           ObjectName = dbLastDataView.PerformanceCounterView.ObjectName,
                           InstanceName = dbLastDataView.PerformanceCounterView.InstanceName,
                           LastSampledValue =
                               dbLastDataView.PerformanceDataInsertView.SampleValue,
                           LastModified = DateTime.SpecifyKind(dbLastDataView.PerformanceDataInsertView.TimeSampled, DateTimeKind.Utc).ToLocalTime(),
                           ScaleFactor = dbLastDataView.PerformanceCounterView.ScaleFactor,
                           ScaleLegend = dbLastDataView.PerformanceCounterView.ScaleLegend,
                           
                           RuleId = dbLastDataView.RuleView.Id,
                           RuleDisplayName = dbLastDataView.RuleView.DisplayName,
                           RuleDescription = dbLastDataView.RuleView.Description,
                           RuleName = dbLastDataView.RuleView.Name,
                           RuleCategory = dbLastDataView.RuleView.Category,
                           RuleEnabled = dbLastDataView.RuleView.Enabled,
                           
                           EntityFullName = dbLastDataView.EntityGenericView.FullName,
                           EntityDisplayName = dbLastDataView.EntityGenericView.DisplayName,
                           EntityAvailabilityLastModified =
                           (dbLastDataView.EntityGenericView.AvailabilityLastModified.HasValue) ?
                           DateTime.SpecifyKind(dbLastDataView.EntityGenericView.AvailabilityLastModified.Value, DateTimeKind.Utc).ToLocalTime()
                            : new DateTime(),
                           EntityHealthState =
                               dbLastDataView.EntityGenericView.HealthState ?? -1,
                           EntityName = dbLastDataView.EntityGenericView.Name,
                           EntityPath = dbLastDataView.EntityGenericView.Path,
                           EntityIsAvailable =
                               dbLastDataView.EntityGenericView.IsAvailable ?? false,
                           EntityInMaintenanceMode =
                               dbLastDataView.EntityGenericView.InMaintenanceMode ?? false,
                           EntityStateLastModified = DateTime.SpecifyKind(dbLastDataView.EntityGenericView.LastModified, DateTimeKind.Utc).ToLocalTime()
                               ,
                           EntityMaintenanceModeLastModified =
                           (dbLastDataView.EntityGenericView.MaintenanceModeLastModified.HasValue ) ? 
                               DateTime.SpecifyKind(dbLastDataView.EntityGenericView.MaintenanceModeLastModified.Value, DateTimeKind.Utc).ToLocalTime()
                               : new DateTime(),
                           ManagedEntityId = dbLastDataView.EntityGenericView.Id,
                           
                           //EntityBaseManagedEntityId =
                           //    dbLastDataView.BasemanagedEntity.BaseManagedEntityId,
                           TopLevelHostEntityId = dbLastDataView.BasemanagedEntity.TopLevelHostEntityId,
                           
                           TopLevelHostDisplayName = dbLastDataView.TopLevelHostEntity.DisplayName,
                            TopLevelHostFullName = dbLastDataView.TopLevelHostEntity.FullName,
                            //TopLevelHostPath = dbLastDataView.TopLevelHostEntity.Path,
                            //TopLevelHostIsDeleted = dbLastDataView.TopLevelHostEntity.IsDeleted,
                            };
        }
    }
}
