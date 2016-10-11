using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Netiq.Model;
using log4net;

namespace FsHelper.Netiq.Repository.HealthState
{
    public static class HealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static NetiqHealthStateDataViews ToPingNetiqHealthStateDataViews(this NetiqPerformanceDataViews perfViews)
        {
            return new NetiqHealthStateDataViews(perfViews.Select(s =>
            {
                var machineName = s.ModLegend.MultipleReplace(@"PingMachine:\(:\)").Trim();
                return new NetiqHealthStateDataView
                {
                    DataID = s.DataID,
                    JobID = s.JobID,
                    JobStatus = s.JobStatus,
                    JobStatusView = s.JobStatusView,
                    JobLastRunTime = s.JobLastRunTime,
                    RawKSName = s.RawKSName,
                    ModKSName = s.ModKSName,
                    ModLegend = s.ModLegend,
                    KSLegend = s.KSLegend,
                    MachineName = machineName,
                    ServerName = s.ServerName,
                    ObjectName = s.ModLegend,
                    InMaintenanceMode = s.InMaintenanceMode,
                    MachineObjID = s.MachineObjID,
                    ObjID = s.ObjID,
                    ModificationTime = s.ModificationTime,
                    StreamName = s.StreamName,
                    LastVal = s.LastVal,
                    Interval = s.Interval,
                    PtCount = s.PtCount,
                    Status = s.Status,
                    StatAvgVal = s.StatAvgVal,
                    StatMaxVal = s.StatMaxVal,
                    StatMinVal = s.StatMinVal,
                    ReservedInteger1 = s.ReservedInteger1,
                    ReservedInteger2 = s.ReservedInteger2,
                    ReservedVarchar1 = s.ReservedVarchar1,
                    HealthState = (s.LastVal == 0) ? NetiqState.OffLine : NetiqState.OnLine
                };
            }
                ));
        }

        public static NetiqHealthStateDataViews ToAvailableForUrlNetiqHealthStateDataViews(this NetiqPerformanceDataViews perfViews)
        {
            return new NetiqHealthStateDataViews(perfViews.Select(s =>
            {
                var legend = s.ModLegend.MultipleReplace(
                    @".*Availability for URL.*:").Trim();
                return new NetiqHealthStateDataView
                {
                    DataID = s.DataID,
                    JobID = s.JobID,
                    JobStatus = s.JobStatus,
                    JobStatusView = s.JobStatusView,
                    JobLastRunTime = s.JobLastRunTime,
                    RawKSName = s.RawKSName,
                    ModKSName = s.ModKSName,
                    ModLegend = s.ModLegend,
                    KSLegend = s.KSLegend,
                    MachineName = s.MachineName,
                    ServerName = s.ServerName,
                    ObjectName = s.ModLegend,
                    InMaintenanceMode = s.InMaintenanceMode,
                    MachineObjID = s.MachineObjID,
                    ObjID = s.ObjID,
                    ModificationTime = s.ModificationTime,
                    StreamName = s.StreamName,
                    LastVal = s.LastVal,
                    Interval = s.Interval,
                    PtCount = s.PtCount,
                    Status = s.Status,
                    StatAvgVal = s.StatAvgVal,
                    StatMaxVal = s.StatMaxVal,
                    StatMinVal = s.StatMinVal,
                    ReservedInteger1 = s.ReservedInteger1,
                    ReservedInteger2 = s.ReservedInteger2,
                    ReservedVarchar1 = s.ReservedVarchar1,
                    HealthState = (s.LastVal == 0) ? NetiqState.OffLine : NetiqState.OnLine
                };
            }
                ));
        }

        public static NetiqHealthStateDataViews ToNetiqHealthStateDataViews(this NetiqPerformanceDataViews perfViews)
        {
            return new NetiqHealthStateDataViews(perfViews.Select(perfView =>
            {
                var machineName = perfView.MachineName;
                if (perfView.ModLegend.Match("PingMachine"))
                {
                    //PingMachine (www.netiq.com.tw)
                    //PingMachine www.yahoo.com
                    machineName = perfView.ModLegend
                                .MultipleReplace(@"PingMachine:\(:\)") //PingMachine:(:) 
                                .Trim();
                }
                if(perfView.ModLegend.Match("urlcheck:"))
                {
                    //urlcheck: http://172.16.88.89/netiq/login.asp
                    machineName = perfView.ModLegend
                                    .RegReplace(@"urlcheck:(.*)", "$1")
                            .Trim();
                }
                if(perfView.ModLegend.Match(".*Port Check.*Health"))
                {
                    //FS Port Check VM88N210:9998 Health
                    machineName = perfView.ModLegend
                            .RegReplace(".*Port Check(.*)Health", "$1")
                            .Trim();
                }
                return new NetiqHealthStateDataView
                {
                    DataID = perfView.DataID,
                    JobID = perfView.JobID,
                    JobStatus = perfView.JobStatus,
                    JobStatusView = perfView.JobStatusView,
                    JobLastRunTime = perfView.JobLastRunTime,
                    RawKSName = perfView.RawKSName,
                    ModKSName = perfView.ModKSName,
                    ModLegend = perfView.ModLegend,
                    KSLegend = perfView.KSLegend,
                    MachineName = machineName,
                    ServerName = perfView.ServerName,
                    ObjectName = perfView.ModLegend,
                    InMaintenanceMode = perfView.InMaintenanceMode,
                    MachineObjID = perfView.MachineObjID,
                    ObjID = perfView.ObjID,
                    ModificationTime = perfView.ModificationTime,
                    StreamName = perfView.StreamName,
                    LastVal = perfView.LastVal,
                    Interval = perfView.Interval,
                    PtCount = perfView.PtCount,
                    Status = perfView.Status,
                    StatAvgVal = perfView.StatAvgVal,
                    StatMaxVal = perfView.StatMaxVal,
                    StatMinVal = perfView.StatMinVal,
                    ReservedInteger1 = perfView.ReservedInteger1,
                    ReservedInteger2 = perfView.ReservedInteger2,
                    ReservedVarchar1 = perfView.ReservedVarchar1,
                    HealthState = (perfView.LastVal == 0) ? NetiqState.OffLine : NetiqState.OnLine
                };
                
            }));
        }

        public static NetiqHealthStateDataViews Except(
            this NetiqHealthStateDataViews stateViews,
            NetiqHealthStateDataFilter filter)
        {
            try
            {
                if (filter.IsNull())
                {
                    return stateViews;
                }

                return new NetiqHealthStateDataViews(stateViews.Except(stateViews.Filter(filter)));
            }
            catch (Exception exp)
            {
                Logger.Error("Netiq Healthstate Except Error: ".Add(exp.Message), exp);
                return stateViews;
            }
        }

        public static NetiqHealthStateDataViews Filter(
            this NetiqHealthStateDataViews stateViews,
            NetiqHealthStateDataFilter filter)
        {
            try
            {
                if (filter.IsNull())
                {
                    return stateViews;
                }
                var filterState =
                    stateViews.Where(
                        p =>
                            ((filter.DataID.IsNull()) || filter.DataID == 0 || filter.DataID == p.DataID)
                            && (filter.JobID.IsNull() || filter.JobID == 0 || filter.JobID == p.JobID)
                            && (filter.JobStatus.IsNull() || filter.JobStatus == p.JobStatus)
                            && p.JobStatusView.StringFilter(filter.JobStatusView, filter.SplitBy)
                            && p.RawKSName.StringFilter(filter.RawKSName, filter.SplitBy)
                            && p.ModKSName.StringFilter(filter.ModKSName, filter.SplitBy)
                            && p.ModLegend.StringFilter(filter.ModLegend, filter.SplitBy)
                            && p.KSLegend.StringFilter(filter.KSLegend, filter.SplitBy)
                            && p.MachineName.StringFilter(filter.MachineName, filter.SplitBy)
                            && p.ServerName.StringFilter(filter.ServerName, filter.SplitBy)
                            && p.ObjectName.StringFilter(filter.ObjectName, filter.SplitBy)
                            &&
                            (filter.MachineObjID.IsNull() || filter.MachineObjID == 0 ||
                             filter.MachineObjID == p.MachineObjID)
                            && (filter.ServerObjID.IsNull() || filter.ServerObjID == p.ServerObjID)
                            && (filter.ObjID.IsNull() || filter.ObjID == p.ObjID)
                            && filter.StreamName.StringFilter(filter.StreamName, filter.SplitBy)
                            && (filter.LastVal.IsNull() || filter.LastVal == p.LastVal)
                                //todo: Age val range..
                            && (filter.HealthState.IsNull() || filter.HealthState == p.HealthState)
                            && (filter.InMaintenanceMode.IsNull() || filter.InMaintenanceMode == p.InMaintenanceMode)
                            && p.Views.StringFilter(filter.Views, filter.SplitBy));
                return new NetiqHealthStateDataViews(filterState);
            }
            catch (Exception exp)
            {
                
                Logger.Error("NetIQ HealthState Filter Error: ".Add(exp.Message), exp);
                return stateViews;
            }
        }
    }
}