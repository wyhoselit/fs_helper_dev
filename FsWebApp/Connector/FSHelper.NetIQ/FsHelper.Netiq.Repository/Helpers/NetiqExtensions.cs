namespace FsHelper.Netiq.Repository.Helpers
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsHelper.Netiq.Model;

    using log4net;

    #endregion

    public static class NetiqExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static NetiqPerformanceDataViews Except(
            this NetiqPerformanceDataViews perfDataViews,
            NetiqPerformanceDataFilter filter)
        {
            try
            {
                if (filter.IsNull())
                {
                    return perfDataViews;
                }

                return new NetiqPerformanceDataViews(perfDataViews.Except(perfDataViews.Filter(filter)));
            }
            catch (Exception exp)
            {
                Logger.Error("Netiq Except Error: ".Add(exp.Message), exp);
                return perfDataViews;
            }
        }

        public static NetiqPerformanceDataViews Filter(
            this NetiqPerformanceDataViews perfDataViews,
            NetiqPerformanceDataFilter filter)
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
                        ((filter.DataID.IsNull()) || filter.DataID == p.DataID)
                        && (filter.JobID.IsNull() || filter.JobID == p.JobID)
                        && (filter.JobStatus.IsNull() || filter.JobStatus == p.JobStatus)

                        && ((filter.JobStatusView.IsNull() || !filter.JobStatusView.Any())
                            || filter.JobStatusView.Trim().Split(filter.SplitBy).Any(f => p.JobStatusView.Match(f)))

                        && ((filter.RawKSName.IsNull() || !filter.RawKSName.Any())
                            || filter.RawKSName.Trim().Split(filter.SplitBy).Any(f => p.RawKSName.Match(f)))
                        && ((filter.ModKSName.IsNull() || !filter.ModKSName.Any())
                            || filter.ModKSName.Trim().Split(filter.SplitBy).Any(f => p.ModKSName.Match(f)))
                        && ((filter.ModLegend.IsNull() || !filter.ModLegend.Any())
                            || filter.ModLegend.Trim().Split(filter.SplitBy).Any(f => p.ModLegend.Match(f)))
                        && ((filter.KSLegend.IsNull() || !filter.KSLegend.Any())
                            || filter.KSLegend.Trim().Split(filter.SplitBy).Any(f => p.KSLegend.Match(f)))
                        && ((filter.Units.IsNull() || !filter.Units.Any())
                            || filter.Units.Trim().Split(filter.SplitBy).Any(f => p.Units.Match(f)))
                        && ((filter.MachineName.IsNull() || !filter.MachineName.Any())
                            || filter.MachineName.Trim().Split(filter.SplitBy).Any(f => p.MachineName.Match(f)))
                        && ((filter.ServerName.IsNull() || !filter.ServerName.Any())
                            || filter.ServerName.Trim().Split(filter.SplitBy).Any(f => p.ServerName.Match(f)))
                        && ((filter.ObjectName.IsNull() || !filter.ObjectName.Any())
                            || filter.ObjectName.Trim().Split(filter.SplitBy).Any(f => p.ObjectName.Match(f)))
                        && (filter.MachineObjID.IsNull() || filter.MachineObjID == p.MachineObjID)
                        && (filter.ServerObjID.IsNull() || filter.ServerObjID == p.ServerObjID)
                        && (filter.ObjID.IsNull() || filter.ServerObjID == p.ObjID)
                        && ((filter.StreamName.IsNull() || !filter.StreamName.Any())
                            || filter.StreamName.Trim().Split(filter.SplitBy).Any(f => p.StreamName.Match(f)))
                        && (filter.LastVal.IsNull() || filter.LastVal == p.LastVal)
                        //todo: Age val range..
                        && (filter.InMaintenanceMode.IsNull() || 
                            filter.InMaintenanceMode == p.InMaintenanceMode
                        )
                        && ((filter.Views.IsNull() || !filter.Views.Any())
                            || filter.Views.Trim().Split(filter.SplitBy).Any(f => p.Views.Match(f))));
                return new NetiqPerformanceDataViews(filterPerf);
            }
            catch (Exception exp)
            {
                Logger.Error("NetIQ Performance Filter Error: ".Add(exp.Message), exp);
                return perfDataViews;
            }
        }
    }
}