using System;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Repository.Connectors.Scom.Helpers;
using FsWeb.Repository.Helpers.FsDashboard;
using FSHelper.Scom.Model;
using log4net;

namespace FsWeb.Repository.Scom.Helpers
{
    public static class ScomPerformanceExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //public static FsDbPerformanceList GetDbPerformanceList(
        //    this ScomConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    return AsyncHelper.RunSync(() => GetDbPerformanceListAsync(config, webAppRepo));
        //}

        //public static async Task<FsDbPerformanceList> GetDbPerformanceListAsync(
        //    this ScomConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    try
        //    {
        //        var perfList = new FsDbPerformanceList();
        //        if (config.IsComplete)
        //        {
        //            var scomConfig = config.ToScomConfiguration();
        //            var scomEngine = new ScomEngine(scomConfig);
        //            //Todo: get filter from webappRepo.

        //            var filters = new List<ScomPerformanceDataFilter>();
        //            //for fpg 
        //            //filters.Add(new ScomPerformanceDataFilter()
        //            //                {
        //            //                   ObjectName  = "Processor Memory LogicalDisk"
        //            //                });
        //            var perfData = await scomEngine.GetAllScomPerformanceAsync(filters);

        //            config.LastUpdateTime = DateTime.UtcNow;

        //            if (perfData.IsNotNull() && perfData.Any())
        //            {
        //                config.NumberOfPerformance = perfData.Count;
        //                config.LastPerformanceTime = perfData.Max(m => m.ModificationTime);
        //                config.CanConnect = true;
        //                config.NumberOfRetry = 0;
        //                config.Message = "";
        //                config.ExceptionMessage = "";
        //                perfList.AddRange(perfData);
        //                webAppRepo.UpdateAllConfigurationInMemory(config);
        //                return perfList;
        //            }
        //            else
        //            {
        //                config.NumberOfPerformance = 0;

        //                Logger.Warn("Scom GetDbPerformanceListAsync no data:" + config.ConfigId());
        //                config.Message = "No Data Return.";
        //                config.NumberOfRetry++;
        //            }
        //        }
        //        else
        //        {
        //            Logger.Info("Scom GetDbPerformanceListAsync Config not Complete:" + config.ConfigId());
        //            config.NumberOfPerformance = 0;
        //            config.CanConnect = false;
        //            config.NumberOfRetry++;
        //        }


        //    }
        //    catch (Exception exp)
        //    {
        //        config.LastUpdateTime = DateTime.UtcNow;
        //        config.NumberOfPerformance = 0;
        //        config.CanConnect = false;
        //        config.NumberOfRetry++;
        //        config.Message = "Exception: " + exp.Message;
        //        config.ExceptionMessage = exp.Message;
        //        Logger.Error("GetDbPerformanceListAsync Error." + config.ConfigId(), exp);
        //    }
        //    webAppRepo.UpdateAllConfigurationInMemory(config);
        //    return null;
        //}

        public static FsDbPerformanceList ToFsDbPerformanceList(
            this ScomPerformanceDataViews scomPerfViews,
            ScomConfiguration config)
        {
            if (scomPerfViews.IsNull())
            {
                return null;
            }
            var perfList = new FsDbPerformanceList();
            if (scomPerfViews.Any())
            {
                perfList.AddRange(scomPerfViews.Select(s => s.ToFsDbPerformance(config)));
            }
            return perfList;
        }

        public static FsDbPerformance ToFsDbPerformance(
            this ScomPerformanceDataView scomView,
            ScomConfiguration config)
        {
            var mPerfUrl = "";
            if (!config.ScomWebUrl.IsEmpty())
                mPerfUrl = config.ScomWebUrl + "?DisplayMode=Pivot&ViewType=PerformanceView&PmoID=" +
                           scomView.ManagedEntityId;

            //update performanceView.html
            return new FsDbPerformance
            {
                FsKey = $"{scomView.ManagedEntityId}:{config.ScomDb.GetConfigId()}",
                Guid = scomView.ManagedEntityId,
                HostAlias = (scomView.TopLevelHostDisplayName.Match(@":\/\/")
                    || scomView.TopLevelHostDisplayName.Match(@"\d+\.\d+\.\d+") // is ip ??
                    )
                        ? scomView.TopLevelHostDisplayName
                        : scomView.TopLevelHostDisplayName.RegReplace(@"\..*", ""),
                DisplayName = 
                $"{scomView.ObjectName};{scomView.CounterName};{scomView.InstanceName}@{scomView.EntityDisplayName}".Replace(scomView.TopLevelHostDisplayName, "")
                .Trim('@'), 
                HealthState = scomView.EntityHealthState.ToHealthState(),
                Description = scomView.RuleName.Match(@"^System\.") ?
                                scomView.EntityFullName.RegReplace(":.*", "") + $":{scomView.RuleDisplayName}"
                                : scomView.RuleDisplayName,
                IsAvailable = scomView.EntityIsAvailable,
                InMaintenance = scomView.EntityInMaintenanceMode,
                Group = scomView.GroupDisplayNames,
                TopGroup = scomView.TopGroupDisplayNames,
                
                AlertState = scomView.EntityHealthState.ToHealthState(),
                
                FullName = scomView.EntityFullName,
                MonitorName = scomView.RuleDisplayName,
                
                Host = scomView.TopLevelHostDisplayName,
                HostPath = scomView.EntityPath,
                Value = scomView.LastSampledValue ?? -1,
                ObjectName =
                    scomView.ObjectName + ";" + scomView.CounterName + ";"
                    + scomView.InstanceName,
                ModificationTime = scomView.LastModified,
                UpdateTime = DateTime.Now,
                SourceConnector = "ScomRepo." + config.ScomDb.GetConfigId(),
                Url = mPerfUrl
            };
        }
    }
}