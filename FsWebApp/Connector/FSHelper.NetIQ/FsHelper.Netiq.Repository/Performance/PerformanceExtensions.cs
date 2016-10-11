using Foreshow.Helper.Model;

namespace FsHelper.Netiq.Repository.Performance
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsHelper.Netiq.Model;

    using log4net;

    #endregion

    public static class PerformanceExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static NetiqPerformanceDataViews Except(
            this NetiqPerformanceDataViews perfDataViews,
            NetiqPerformanceDataFilter filter)
        {
            try
            {
                if (filter.IsNull() || perfDataViews.IsNull())
                {
                    return perfDataViews;
                }

                return new NetiqPerformanceDataViews(perfDataViews.Except(perfDataViews.Filter(filter)));
            }
            catch (Exception exp)
            {
                //NetiqRepository.OperationStatus("Except Error", exp);
                Logger.Error("Netiq Except Error: ", exp);
                return perfDataViews;
            }
        }

        public static NetiqPerformanceDataViews Filter(
            this NetiqPerformanceDataViews perfDataViews,
            NetiqPerformanceDataFilter filter)
        {
            try
            {
                if (filter.IsNull() || perfDataViews.IsNull())
                {
                    return perfDataViews;
                }
                var filterPerf =
                    perfDataViews.Where(
                        p =>
                        ((filter.DataID.IsNull())  || filter.DataID == p.DataID)
                        && (filter.JobID.IsNull() || filter.JobID == p.JobID)
                        && (filter.JobStatus.IsNull() || filter.JobStatus == p.JobStatus)
                        && p.JobStatusView.StringFilter(filter.JobStatusView, filter.SplitBy)
                        && p.RawKSName.StringFilter(filter.RawKSName, filter.SplitBy)
                        && p.ModKSName.StringFilter(filter.ModKSName, filter.SplitBy)
                        && p.ModLegend.StringFilter(filter.ModLegend, filter.SplitBy)
                        && p.KSLegend.StringFilter(filter.KSLegend, filter.SplitBy)
                        && p.Units.StringFilter(filter.Units, filter.SplitBy)
                        && p.MachineName.StringFilter(filter.MachineName, filter.SplitBy)
                        && p.ServerName.StringFilter(filter.ServerName, filter.SplitBy)
                        && p.ObjectName.StringFilter(filter.ObjectName, filter.SplitBy)
                        && (filter.MachineObjID.IsNull()  || filter.MachineObjID == p.MachineObjID)
                        && (filter.ServerObjID.IsNull() || filter.ServerObjID == p.ServerObjID)
                        && (filter.ObjID.IsNull() || filter.ObjID == p.ObjID)
                        && filter.StreamName.StringFilter(filter.StreamName, filter.SplitBy)
                        && (filter.LastVal.IsNull() || filter.LastVal == p.LastVal)
                        //todo: Age val range..
                        && (filter.InMaintenanceMode.IsNull() || filter.InMaintenanceMode.Value == p.InMaintenanceMode.Value)
                        && p.Views.StringFilter(filter.Views, filter.SplitBy));
                return new NetiqPerformanceDataViews(filterPerf);
            }
            catch (Exception exp)
            {
                //NetiqRepository.OperationStatus("Performance Filter Error", exp);
                Logger.Error("NetIQ Performance Filter Error: ", exp);
                return perfDataViews;
            }
        }
    }
}