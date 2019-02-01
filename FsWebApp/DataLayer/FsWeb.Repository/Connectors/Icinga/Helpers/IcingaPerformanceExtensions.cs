using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Repository.FsDashboard.Performance;
using FSHelper.Icinga.Model;
using log4net;

namespace FsWeb.Repository.Connectors.Icinga.Helpers
{

    #region

    #endregion

    public static class IcingaPerformanceExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static void ApplyHealthState(this IEnumerable<FsDbPerformance> perf)
        {
            var perfData = perf.ToList();

            if (perf == null) return;

            //use same hostPath in 
            //update Same hostPath
            foreach (var h in perf
                .Where(w => w.ObjectName.Match("@v1")
                            && w.MonitorName.Match("MSSQL_ServerStatus")
                )
                .GroupBy(g => g.HostPath)
                .Select(s =>
                    s
                        .OrderByDescending(o => o.ModificationTime)
                        .First())
                )
            {
                //Logger.Debug($"ApplyHealthState: {h.key}: {h.health}");

                perfData.Where(w => w.HostPath == h.HostPath)
                    .Select(
                        p =>
                        {
                            p.HealthState = h.HealthState;
                            return p;
                        }
                    ).ToList()
                    .ToFsDbPerformanceList();
            }
        }

        public static FsDbPerformanceList ToFsDbPerformanceList(
            this List<IcingaServicePerformanceRawView> icingaPerfRaw,
            IcingaConfiguration config)
        {
            if (icingaPerfRaw.IsNull())
            {
                return null;
            }
            var fsPerfList = new FsDbPerformanceList();
            if (icingaPerfRaw.Any())
            {
                var perfViews = icingaPerfRaw.Select(s => s.ToFsDbPerformance(config))
                    .ToList();
                perfViews.ApplyHealthState();
                fsPerfList.AddRange(perfViews);
            }

            return fsPerfList;
        }

        public static FsDbPerformance ToFsDbPerformance(
            this IcingaServicePerformanceRawView view,
            IcingaConfiguration config)
        {
            var isAvail = !(view.ServiceCurrentState != 0 && view.ServicePerfData.Trim().Length == 0);

            var alertState = (view.ServiceCurrentState == 0)
                ? AlertState.OnLine
                : AlertState.Critical;

            var healthState = (view.ServiceCurrentState == 0)
                ? AlertState.OnLine
                : AlertState.Critical;
            if (view.ServiceOutput
                .StringFilter(
                    "No output" +
                    "|Connection refused" +
                    "|timeout" +
                    "|timed out", "|") ||
                view.ServiceCurrentState == 3
                )
            {
                healthState = AlertState.Unknown;
                alertState = AlertState.Unknown;
            }
            if (view.ServiceOutput.StringFilter("Warning"
                , "|"))
            {
                alertState = AlertState.Warning;
            }
            var pathGroup = view.ServiceDisplayName
                .RegReplace(@"(.*?)_.*", "$1");
            var hostPath = $"{view.HostAlias};{view.HostAddress}:{pathGroup}";
            //update performanceView.html
            return new FsDbPerformance
            {
                TopGroup = view.HostGroup,
                Group = view.ServiceGroup,
                DisplayName =
                    $"{view.PerfValue.Description} {view.PerfValue.Unit}",
                HealthState = healthState,
                AlertState = alertState,
                HostAlias = view.HostAlias,
                MonitorName = view.ServiceDisplayName,
                //Description = view.ServicePerfData + " " + view.ServiceOutput,
                Description = view.ServiceOutput,
                Host = view.HostDisplayName,
                HostPath = hostPath,
                FullName =
                    $"{view.HostDisplayName};{view.HostAddress};{view.PerfValue.Description};{view.PerfValue.Unit}",
                Value = view.PerfValue.Amount,
                ObjectName = view.PerfValue.Description,
                Unit = view.PerfValue.Unit,
                RawData = view.RawData,
                ModificationTime = view.StatusUpdateTime,
                FsKey =
                    $"{view.HostDisplayName};{view.ServiceDisplayName};{view.PerfValue.Description};{view.PerfValue.Unit}@{config.GetConfigId()}",
                UpdateTime = DateTime.Now,
                SourceConnector = $"IcingaRepo.{config.GetConfigId()}"
                ,
                IsAvailable = isAvail
            };
        }
    }
}