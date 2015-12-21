using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository
{
    using FSHelper.Scom.Repository.Model;

    public static class ScomDbExtensions
    {

        public static ScomPerformanceDataViews ToScomPerformanceDataViews(
            this IEnumerable<ScomDbPerformanceDataLastDataView> scomPerfLastDataViews)
        {
            return new ScomPerformanceDataViews(
                scomPerfLastDataViews.Select(s => s.ToScomPerformanceDataView())
                ); 
        }

        public static ScomPerformanceDataView ToScomPerformanceDataView(
            this ScomDbPerformanceDataLastDataView dbLastDataView)
        {
            return new ScomPerformanceDataView()
                       {
                           PerformanceDataId = dbLastDataView.PerformanceCounterView.Id,
                           CounterName = dbLastDataView.PerformanceCounterView.CounterName,
                           ObjectName = dbLastDataView.PerformanceCounterView.ObjectName,
                           InstanceName = dbLastDataView.PerformanceCounterView.InstanceName,
                           LastSampledValue =
                               dbLastDataView.PerformanceDataInsertView.SampleValue,
                           LastModified = dbLastDataView.PerformanceDataInsertView.TimeSampled,
                           RuleId = dbLastDataView.RuleView.Id,
                           RuleDisplayName = dbLastDataView.RuleView.DisplayName,
                           RuleEnabled = dbLastDataView.RuleView.Enabled,
                           EntityFullName = dbLastDataView.EntityGenericView.FullName,
                           EntityDisplayName = dbLastDataView.EntityGenericView.DisplayName,
                           EntityAvailabilityLastModified =
                               dbLastDataView.EntityGenericView.AvailabilityLastModified
                               ?? new DateTime(),
                           EntityHealthState =
                               dbLastDataView.EntityGenericView.HealthState ?? -1,
                           EntityName = dbLastDataView.EntityGenericView.Name,
                           EntityPath = dbLastDataView.EntityGenericView.Path,
                           EntityIsAvailable =
                               dbLastDataView.EntityGenericView.IsAvailable ?? false,
                           EntityInMaintenanceMode =
                               dbLastDataView.EntityGenericView.InMaintenanceMode ?? false,
                           EntityStateLastModified =
                               dbLastDataView.EntityGenericView.LastModified,
                           EntityMaintenanceModeLastModified =
                               dbLastDataView.EntityGenericView.MaintenanceModeLastModified
                               ?? new DateTime(),
                           ManagedEntityId = dbLastDataView.EntityGenericView.Id,
                           EntityBaseManagedEntityId =
                               dbLastDataView.EntityGenericView.BaseManagedEntityId,
                       };
        }
    }
}
