using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FSHelper.Nagios.Model;
using log4net;

namespace FsWeb.Repository.Nagios.Helpers
{
    #region

    

    #endregion

    public static class NagiosPerformanceExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        //public static FsDbPerformanceList GetDbPerformanceList(
        //    this NagiosConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    return AsyncHelper.RunSync(() => GetDbPerformanceListAsync(config, webAppRepo));
        //}

        //public static async Task<FsDbPerformanceList> GetDbPerformanceListAsync(
        //    this NagiosConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    try
        //    {
        //        var perfList = new FsDbPerformanceList();

        //        if (config.IsComplete())
        //        {

        //            var nagiosEngine = new NagiosEngine(config.ToNagiosConfiguration());
        //            //Todo: get filter from webappRepo.
        //            var filters = new List<NagiosServiceStateFilter>();

        //            var perfData = nagiosEngine.GetAllNagiosPerformanceData(filters);

        //            config.LastUpdateTime = DateTime.UtcNow;

        //            if (perfData.IsNotNull() && perfData.Any())
        //            {
        //                config.NumberOfRetry = 0;
        //                config.CanConnect = true;
        //                config.LastPerformanceTime = perfData.Max(m => m.ModificationTime);

        //                config.NumberOfPerformance = perfData.Count;

        //                config.Message = "";
        //                config.ExceptionMessage = "";
        //                perfList.AddRange(perfData);
        //                webAppRepo.UpdateAllConfigurationInMemory(config);

        //                return perfList;
        //            }
        //            else
        //            {

        //                config.NumberOfPerformance = 0;
        //                config.Message = "No Data Return.";
        //                Logger.Warn("Nagios GetDbPerformanceListAsync no data:" + config.ConfigId);
        //                config.NumberOfRetry++;
        //            }
        //        }
        //        else
        //        {
        //            Logger.Info("Nagios GetDbPerformanceListAsync Config not Complete:" + config.ConfigId);
        //            config.Message = "Config Not Complete.";
        //            config.CanConnect = false;
        //            config.NumberOfRetry++;
        //        }

        //    }
        //    catch (Exception exp)
        //    {
        //        Logger.Error("Nagios GetDbPerformanceListAsync Error." + config.ConfigId, exp);
        //        config.LastUpdateTime = DateTime.UtcNow;
        //        config.NumberOfPerformance = 0;
        //        config.CanConnect = false;
        //        config.NumberOfRetry++;
        //        config.Message = "Exception: " + exp.Message;
        //        config.ExceptionMessage = exp.Message;

        //    }

        //    webAppRepo.UpdateAllConfigurationInMemory(config);

        //    return null;

        //}

        public static FsDbPerformanceList ToFsDbPerformanceList(
            this List<NagiosServicePerformanceRawView> nagiosPerfRaw,
            NagiosConfiguration config)
        {
            if (nagiosPerfRaw.IsNull())
            {
                return null;
            }
            var perfList = new FsDbPerformanceList();
            if (nagiosPerfRaw.Any())
            {
                perfList.AddRange(nagiosPerfRaw.Select(s => s.ToFsDbPerformance(config)));
            }

            return perfList;
        }

        public static FsDbPerformance ToFsDbPerformance(
            this NagiosServicePerformanceRawView view,
            NagiosConfiguration config)
        {
            //update performanceView.html
            return new FsDbPerformance
            {
                TopGroup = view.HostGroup,
                Group = view.ServiceGroup,
                DisplayName =
                    view.HostAlias + " " + view.ServiceDisplayName + " "
                    + view.NagiosPerfValue.Description,
                HealthState =
                    (view.ServiceCurrentState == 0)
                        ? AlertState.OnLine
                        : AlertState.Critical,
                AlertState =
                    (view.ServiceCurrentState == 0)
                        ? AlertState.OnLine
                        : AlertState.Critical,
                HostAlias = view.HostAlias,
                MonitorName = view.ServiceDisplayName,
                //Description = view.ServicePerfData + " " + view.ServiceOutput,
                Description = view.ServiceDisplayName,
                Host = view.HostDisplayName,
                FullName =
                    view.HostDisplayName + "$" + view.HostAddress + "$"
                    + view.NagiosPerfValue.Description,
                Value = view.NagiosPerfValue.Amount,
                ObjectName = view.NagiosPerfValue.Description,
                Unit = view.NagiosPerfValue.Unit,
                RawData = view.RawData,
                ModificationTime = view.StatusUpdateTime,
                FsKey = $"{view.HostDisplayName}${view.ServiceDisplayName}${view.NagiosPerfValue.Description}@{config.GetConfigId()}",
                UpdateTime = DateTime.Now,
                SourceConnector = "NagiosRepo." + config.GetConfigId()
            };
        }
    }
}