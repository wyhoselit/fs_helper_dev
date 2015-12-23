using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Helper
{
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Scom.Repository.Model;

    using log4net;

    public static class ScomExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public static ScomPerformanceDataViews Except(this ScomPerformanceDataViews perfDataViews, ScomPerformanceDataFilter filter)
        {
            try
            {
                if (filter.IsNull()) return perfDataViews;
                //var filterPerf = perfDataViews
                //                .Where(
                //                p =>  (
                //                        (filter.EntityInMaintenanceMode.IsNotNull() || filter.EntityInMaintenanceMode == p.EntityInMaintenanceMode)
                //                    )
                //                    && (
                //                        (filter.CounterName.IsNotNull() || filter.CounterName.Any())
                //                        || filter.CounterName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.CounterName.Match(f))
                //                    )
                //                    && (
                //                        (filter.ObjectName.IsNotNull() || filter.ObjectName.Any())
                //                        || filter.ObjectName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.ObjectName.Match(f))
                //                    )
                //                    && (
                //                        (filter.InstanceName.IsNotNull() || filter.InstanceName.Any())
                //                        || filter.InstanceName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.InstanceName.Match(f))
                //                    )
                //                    && (
                //                        (filter.EntityDisplayName.IsNotNull() || filter.EntityDisplayName.Any())
                //                        || filter.EntityDisplayName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.EntityDisplayName.Match(f))
                //                    )
                //                    && (
                //                        (filter.EntityFullName.IsNotNull() || filter.EntityFullName.Any())
                //                        || filter.EntityFullName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.EntityFullName.Match(f))
                //                    )
                //                    && (
                //                        (filter.EntityName.IsNotNull() || filter.EntityName.Any())
                //                        || filter.EntityName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.EntityName.Match(f))
                //                    )
                //                    && (
                //                        (filter.EntityPath.IsNotNull() || filter.EntityPath.Any())
                //                        || filter.EntityPath.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.EntityPath.Match(f))
                //                    )
                //                    && (
                //                        (filter.TopLevelHostDisplayName.IsNotNull() || filter.TopLevelHostDisplayName.Any())
                //                        || filter.TopLevelHostDisplayName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.TopLevelHostDisplayName.Match(f))
                //                    )
                //                    && (
                //                        (filter.GroupDisplayNames.IsNotNull() || filter.GroupDisplayNames.Any())
                //                        || filter.GroupDisplayNames.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.GroupDisplayNames.Match(f))
                //                    )
                //                    && (
                //                        (filter.RuleDisplayName.IsNotNull() || filter.RuleDisplayName.Any())
                //                        || filter.RuleDisplayName.Trim()
                //                        .Split(filter.SplitBy)
                //                        .Any(f => p.RuleDisplayName.Match(f))
                //                    )
                //                );
                return new ScomPerformanceDataViews(
                    perfDataViews.Except(
                    perfDataViews.Filter(filter))); 
            }
            catch (Exception exp)
            {
                Logger.Error("ScomPerformance Filter Error: ".Add(exp.Message),exp);
                return perfDataViews;
            }
        }

        public static ScomPerformanceDataViews Filter(this ScomPerformanceDataViews perfDataViews, ScomPerformanceDataFilter filter)
        {
            try
            {
                if (filter.IsNull()) return perfDataViews;
                var filterPerf = perfDataViews
                                .Where(
                                p => (
                                        (filter.TopLevelHostEntityId.IsNull() || !filter.TopLevelHostEntityId.HasValue)
                                        || filter.TopLevelHostEntityId.Value == p.TopLevelHostEntityId
                                        )
                                && (
                                        (filter.EntityInMaintenanceMode.IsNull() || filter.EntityInMaintenanceMode == p.EntityInMaintenanceMode)
                                    )
                                    &&(
                                        (filter.CounterName.IsNull() || !filter.CounterName.Any())
                                        || filter.CounterName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.CounterName.Match(f))
                                    )
                                    && (
                                        (filter.ObjectName.IsNull() || !filter.ObjectName.Any())
                                        || filter.ObjectName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.ObjectName.Match(f))
                                    )
                                    && (
                                        (filter.InstanceName.IsNull() || !filter.InstanceName.Any())
                                        || filter.InstanceName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.InstanceName.Match(f))
                                    )
                                    && (
                                        (filter.EntityDisplayName.IsNull() || !filter.EntityDisplayName.Any())
                                        || filter.EntityDisplayName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.EntityDisplayName.Match(f))
                                    )
                                    && (
                                        (filter.EntityFullName.IsNull() || !filter.EntityFullName.Any())
                                        || filter.EntityFullName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.EntityFullName.Match(f))
                                    )
                                    && (
                                        (filter.EntityName.IsNull() || !filter.EntityName.Any())
                                        || filter.EntityName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.EntityName.Match(f))
                                    )
                                    && (
                                        (filter.EntityPath.IsNull() || !filter.EntityPath.Any())
                                        || filter.EntityPath.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.EntityPath.Match(f))
                                    )
                                    && (
                                        (filter.TopLevelHostDisplayName.IsNull() || !filter.TopLevelHostDisplayName.Any())
                                        || filter.TopLevelHostDisplayName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.TopLevelHostDisplayName.Match(f))
                                    )
                                    && (
                                        (filter.GroupDisplayNames.IsNull() || !filter.GroupDisplayNames.Any())
                                        || filter.GroupDisplayNames.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.GroupDisplayNames.Match(f))
                                    )
                                    && (
                                        (filter.RuleDisplayName.IsNull() || !filter.RuleDisplayName.Any())
                                        || filter.RuleDisplayName.Trim()
                                        .Split(filter.SplitBy)
                                        .Any(f => p.RuleDisplayName.Match(f))
                                    )
                                );
                return new ScomPerformanceDataViews(filterPerf);
            }
            catch (Exception exp)
            {
                Logger.Error("ScomPerformance Filter Error: ".Add(exp.Message ),exp);
                return perfDataViews;
            }
        }
    }
}
