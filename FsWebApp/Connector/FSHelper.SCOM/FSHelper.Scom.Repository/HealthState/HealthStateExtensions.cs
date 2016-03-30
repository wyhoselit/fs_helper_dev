namespace FSHelper.Scom.Repository.HealthState
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    using log4net;

    #endregion

    public static class HealthStateExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static ScomHealthStateDataViews Except(
            this ScomHealthStateDataViews stateData,
            ScomHealthStateDataFilter filter)
        {
            try
            {
                if (filter.IsNull())
                {
                    return stateData;
                }

                return new ScomHealthStateDataViews(stateData.Except(stateData.Filter(filter)));
            }
            catch (Exception exp)
            {
                Logger.Error("ScomHealthState Except Error: ".Add(exp.Message), exp);
                return stateData;
            }
        }

        public static ScomHealthStateDataViews Filter(
            this ScomHealthStateDataViews stateData,
            ScomHealthStateDataFilter filter)
        {
            try
            {
                if (filter.IsNull())
                {
                    return stateData;
                }
                var filterState =
                    stateData.Where(
                        p =>
                        ((filter.TopLevelHostEntityId.IsNull() || !filter.TopLevelHostEntityId.HasValue)
                         || filter.TopLevelHostEntityId.Value == p.TopLevelHostEntityId)
                        && ((filter.MonitorId.IsNull()) || filter.MonitorId == p.MonitorId)
                        && ((filter.TargetManagedEntityType.IsNull())
                            || filter.TargetManagedEntityType == p.TargetManagedEntityType)
                        && ((filter.ManagementPackId.IsNull()) || filter.ManagementPackId == p.ManagementPackId)
                        && ((filter.ManagedEntityId.IsNull()) || filter.ManagedEntityId == p.ManagedEntityId)
                        && ((filter.MonitorEnabled.IsNull()) || filter.MonitorEnabled == p.MonitorEnabled)
                        && ((filter.EntityInMaintenanceMode.IsNull()
                             || filter.EntityInMaintenanceMode == p.EntityInMaintenanceMode))
                        && p.MonitorName.StringFilter(filter.MonitorName, filter.SplitBy)
                        && p.MonitorDisplayName.StringFilter(filter.MonitorDisplayName, filter.SplitBy)
                        && p.EntityDisplayName.StringFilter(filter.EntityDisplayName, filter.SplitBy)
                        && p.EntityFullName.StringFilter(filter.EntityFullName, filter.SplitBy)
                        && p.EntityName.StringFilter(filter.EntityName, filter.SplitBy)
                        && p.EntityPath.StringFilter(filter.EntityPath, filter.SplitBy)
                        && ((filter.EntityHealthState.IsNull() || filter.EntityHealthState == p.EntityHealthState))
                        //&& ((filter.EntityIsAvailable.IsNull()
                        //     || filter.EntityIsAvailable == p.EntityIsAvailable))
                        && p.TopLevelHostDisplayName.StringFilter(filter.TopLevelHostDisplayName, filter.SplitBy)
                        && p.GroupDisplayNames.StringFilter(filter.GroupDisplayNames, filter.SplitBy));
                return new ScomHealthStateDataViews(filterState);
            }
            catch (Exception exp)
            {
                Logger.Error("ScomHealthState Filter Error: ".Add(exp.Message), exp);
                return stateData;
            }
        }
    }
}