namespace FSHelper.Scom.Repository.Performance
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    using log4net;

    #endregion

    public static class PerformanceExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static ScomPerformanceDataViews Except(
            this ScomPerformanceDataViews perfDataViews,
            ScomPerformanceDataFilter filter)
        {
            try
            {
                if (filter.IsNull())
                {
                    return perfDataViews;
                }

                return new ScomPerformanceDataViews(perfDataViews.Except(perfDataViews.Filter(filter)));
            }
            catch (Exception exp)
            {
                Logger.Error("ScomPerformance Except Error: ".Add(exp.Message), exp);
                return perfDataViews;
            }
        }

        public static ScomPerformanceDataViews Filter(
            this ScomPerformanceDataViews perfDataViews,
            ScomPerformanceDataFilter filter)
        {
            try
            {
                if (filter.IsNull())
                {
                    return perfDataViews;
                }
                var filterPerf =
                    perfDataViews.Where(
                        p => 
                        ((filter.TopLevelHostEntityId.IsNull() || !filter.TopLevelHostEntityId.HasValue)
                         || filter.TopLevelHostEntityId.Value == p.TopLevelHostEntityId)
                        && ((filter.EntityInMaintenanceMode.IsNull()
                             || filter.EntityInMaintenanceMode == p.EntityInMaintenanceMode))
                        && p.CounterName.StringFilter(filter.CounterName,filter.SplitBy)
                        && p.ObjectName.StringFilter(filter.ObjectName, filter.SplitBy)
                        && p.InstanceName.StringFilter(filter.InstanceName, filter.SplitBy)
                        && p.EntityDisplayName.StringFilter(filter.EntityDisplayName, filter.SplitBy)
                        && p.EntityFullName.StringFilter(filter.EntityFullName, filter.SplitBy)
                        && p.EntityName.StringFilter(filter.EntityName, filter.SplitBy)
                        && p.EntityPath.StringFilter(filter.EntityPath, filter.SplitBy)
                        && p.TopLevelHostDisplayName.StringFilter(filter.TopLevelHostDisplayName, filter.SplitBy)
                        && p.GroupDisplayNames.StringFilter(filter.GroupDisplayNames, filter.SplitBy)
                        && p.RuleDisplayName.StringFilter(filter.RuleDisplayName, filter.SplitBy)
                        );
                return new ScomPerformanceDataViews(filterPerf);
            }
            catch (Exception exp)
            {
                Logger.Error("ScomPerformance Filter Error: ".Add(exp.Message), exp);
                return perfDataViews;
            }
        }
    }
}