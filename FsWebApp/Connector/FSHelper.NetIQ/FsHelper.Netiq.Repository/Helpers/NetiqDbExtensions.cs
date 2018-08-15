using System.Reflection;
using log4net;

namespace FsHelper.Netiq.Repository.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    using FsHelper.Netiq.Model;
    using FsHelper.Netiq.Model.NetiqDb;

    #endregion

    public static class NetiqDbExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static bool InMaintainanceMode(this int objStatus)
        {
            return (objStatus & 0x00004000) > 0 || (objStatus & 0x00000100) > 0;
            //http://www.tutorialspoint.com/csharp/csharp_bitwise_operators.htm
            //        'TODO: need to handle sched_maintmode ks as well
            //        elseif nStatus and &H80000000 Then
            //    szImage = "unix"
            //    szObjectLink = "ComputerDetailsFrame.asp?ObjID="&nObjID& "&RootSrvObjID=" & nObjID
            //else
            //    szImage = "ic_comp"        
            //    szObjectLink = "ComputerDetailsFrame.asp?ObjID="&nObjID& "&RootSrvObjID=" & nObjID
            //End if
            //http://www.jdejong.net/tools/hexbindec.php
            //MC_MACHINE_BLACKOUT = &H00004000  100000000000000 16384
            //MC_MACHINE_SCHED_MACHINE_MAINT = &H00000100 100000000 256
            //MC_MACHINE_SCHED_SERVER_MAINT = &H00000200  1000000000 512

            //if (nStatus and MC_MACHINE_BLACKOUT) or (nStatus and MC_MACHINE_SCHED_MACHINE_MAINT) Then
            //    szImage = "ic_comp_maintenance"
            //else
            //    if (nStatus and MC_MACHINE_SCHED_SERVER_MAINT) 	Then
            //        szImage = "ic_comp_clock"
            //    End if
            //End if
        }

        public static string GetEventStatus(this int eStatus)
        {
            return null;
            //            if Session("eventlist_open") Then
            //    szCondition = szCondition & " or e.Status&0xFF=0" 255
            //End if
            //if Session("eventlist_acknowledged") Then
            //    szCondition = szCondition & " or e.Status&0xFF=1"
            //End if
            //if Session("eventlist_closed") Then
            //    szCondition = szCondition & " or e.Status&0xFF=2"
        }

        public static string GetJobStatus(this int? jobstatus)
        {
            if (!jobstatus.HasValue)
            {
                return "NA";
            }

            if ((jobstatus & 0x1) > 0)
            {
                return "Running"; //1
            }
            if ((jobstatus & 0x2) > 0 || (jobstatus & 0x8) > 0 || (jobstatus & 0x20) > 0 || (jobstatus & 0x100) > 0
                //0x100 04
                )
            {
                return "Pending";
            }

            if ((jobstatus & 0x4) > 0 || (jobstatus & 0x40) > 0)
            {
                return "Stopped";
            }
            if ((jobstatus & 0x10) > 0)
            {
                return "Closed";
            }
            if ((jobstatus & 0x80) > 0)
            {
                return "Error";
            }

            return "NA";
            //            if (Session("joblist_running")) Then		
            //    szStatusFilter = szStatusFilter & "OR (j.Status & 0x1 > 0) "
            //End if 
            //if (Session("joblist_pending")) Then		
            //    szStatusFilter = szStatusFilter & "OR (j.Status & 0x2 > 0 OR j.Status & 0x8 > 0 OR j.Status & 0x20 > 0 OR j.Status & 0x100 > 0) "
            //End if
            //if (Session("joblist_stopped")) Then	
            //    szStatusFilter = szStatusFilter & "OR (j.Status & 0x4 > 0 OR j.Status & 0x40 > 0) "
            //End if
            //if (Session("joblist_closed")) Then		
            //    szStatusFilter = szStatusFilter & "OR (j.Status & 0x10 > 0) "
            //End if	
            //if (Session("joblist_error")) Then		
            //    szStatusFilter = szStatusFilter & "OR (j.Status & 0x80 > 0) "
            //End if
            //szStatusFilter = szStatusFilter & ")"
        }

        public static NetiqPerformanceDataViews ToNetiqPerformanceDataViews(
            this IEnumerable<NetiqDbPerformanceView> dbPerfList)
        {
            return new NetiqPerformanceDataViews(dbPerfList.Select(s => s.ToNetiqPerformanceDataView()));
        }

        public static DateTime GetNetiqLocalTime(this int unixTime, int? activebias)
        {
            activebias = (activebias.IsNull()) ? 0 : activebias;
            if (unixTime.IsNull())
            {
                return new DateTime();
            }
            double localUnixTime = (double)(unixTime - activebias);
            return localUnixTime.UnixTimestampToDateTime();
        }

        public static NetiqPerformanceDataView ToNetiqPerformanceDataView(this NetiqDbPerformanceView dbPerfView)
        {
            try
            {
                return new NetiqPerformanceDataView
                {
                    DataID = dbPerfView.DataHeader.DataID,
                    JobID = dbPerfView.DataHeader.JobID,
                    JobStatus = dbPerfView.Job.Status,
                    JobStatusView = dbPerfView.Job.Status.GetJobStatus(),
                    JobLastRunTime =
                               dbPerfView.Job.LastRunTime.Value.GetNetiqLocalTime(
                                   dbPerfView.Timezone.activebias),
                    RawKSName = dbPerfView.DataHeader.KPName,
                    //RawKSName    ModKSName
                    //2358:FS_PortHealth - UDP - 138  FS_PortHealth - UDP - 138
                    //dbo.fnGetModKSNames(A.KPName) 
                    ModKSName = dbPerfView.DataHeader.KPName.FnGetModKsNames(),
                    //dbo.fnGetRawLegend(A.Legend)
                    ModLegend = dbPerfView.DataHeader.Legend.FnGetRawLegend(),
                    ////dbo.fnGetModKSNames(A.KPName) + ' <' + dbo.fnGetRawLegend(A.Legend) + '>' 
                    KSLegend = $"{dbPerfView.DataHeader.KPName.FnGetModKsNames()} <{dbPerfView.DataHeader.Legend.FnGetRawLegend()}>",
                    ////dbo.fnGetUnitsFromLegend(A.Legend) 
                    Units = dbPerfView.DataHeader.Legend.FnGetUnitsFromLegend(),
                    MachineName = dbPerfView.DataHeader.MachineName,
                    ServerName = dbPerfView.ServerObject.Name,

                    ObjectName = dbPerfView.Object?.Name,
                    InMaintenanceMode = dbPerfView.MachineObject.Status.InMaintainanceMode(),
                    MachineObjID = dbPerfView.DataHeader.MCMachineObjID,
                    ObjID = dbPerfView.DataHeader.ObjID,
                    ModificationTime =
                               dbPerfView.DataHeader.ModificationTime.GetNetiqLocalTime(
                                   dbPerfView.Timezone.activebias),
                    StreamName = dbPerfView.DataHeader.StreamName,
                    LastVal = dbPerfView.DataHeader.LastVal,
                    Interval = dbPerfView.DataHeader.Interval,
                    PtCount = dbPerfView.DataHeader.PtCount,
                    Status = dbPerfView.DataHeader.Status,
                    StatAvgVal = dbPerfView.DataHeader.StatAvgVal,
                    StatMaxVal = dbPerfView.DataHeader.StatMaxVal,
                    StatMinVal = dbPerfView.DataHeader.StatMinVal,
                    ReservedInteger1 = dbPerfView.DataHeader.ReservedInteger1,
                    ReservedInteger2 = dbPerfView.DataHeader.ReservedInteger2,
                    ReservedVarchar1 = dbPerfView.DataHeader.ReservedVarchar1
                };
            }
            catch (Exception exp)
            {
                Logger.Warn("ToNetiqPerformanceDataView Error ", exp);
                Logger.Debug(dbPerfView.ToJson());
                return new NetiqPerformanceDataView();
            }
            
        }
    }
}