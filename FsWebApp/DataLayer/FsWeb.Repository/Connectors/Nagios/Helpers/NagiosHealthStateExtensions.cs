using System;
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

    public static class NagiosHealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //public static FsDbHealthStateList GetHealthStateList(
        //    this NagiosConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    return AsyncHelper.RunSync(() => GetDbHealthStateListAsync(config, webAppRepo));
        //}

        //public static async Task<FsDbHealthStateList> GetDbHealthStateListAsync(
        //    this NagiosConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    try
        //    {
        //        var dataList = new FsDbHealthStateList();

        //        if (config.IsComplete())
        //        {
        //            var nagiosEngine = new NagiosEngine(config.ToNagiosConfiguration());
        //            //Todo: get filter from webappRepo.
        //            var filters = new List<NagiosServiceStateFilter>();

        //            var nagiosData = nagiosEngine.GetAllNagiosHealthStateData(filters);
        //            //sqLite in Utc Time.
        //            config.LastUpdateTime = DateTime.UtcNow;
        //            if (nagiosData.IsNotNull() && nagiosData.Any())
        //            {
        //                config.NumberOfStatus = nagiosData.Count;
        //                config.LastStatusTime = nagiosData.Max(m => m.ModificationTime);
        //                config.NumberOfRetry = 0;
        //                config.CanConnect = true;
        //                config.Message = "";
        //                config.ExceptionMessage = "";
        //                dataList.AddRange(nagiosData);
        //                webAppRepo.UpdateAllConfigurationInMemory(config);

        //                return dataList;
        //            }
        //            else
        //            {
        //                Logger.Warn("Nagios GetDbHealthStateListAsync no data:" + config.ConfigId);
        //                config.NumberOfStatus = 0;
        //                config.Message = "No Data Return.";
        //                config.NumberOfRetry++;

        //            }
        //        }
        //        else
        //        {
        //            Logger.Info("Nagios GetDbHealthStateListAsync Config not Complete:" + config.ConfigId);
        //            config.NumberOfStatus = 0;
        //            config.CanConnect = false;
        //            config.NumberOfRetry++;
        //        }


        //    }
        //    catch (Exception exp)
        //    {
        //        config.LastUpdateTime = DateTime.UtcNow;
        //        config.NumberOfStatus = 0;
        //        config.CanConnect = false;
        //        config.NumberOfRetry++;
        //        config.Message = "Exception: " + exp.Message;
        //        config.ExceptionMessage = exp.Message;

        //        Logger.Error("Nagios GetDbHealthStateListAsync Error." + config.ConfigId, exp);
        //    }
        //    webAppRepo.UpdateAllConfigurationInMemory(config);

        //    return null;

        //}

        /// <summary>
        ///     The to fs db health state list.
        /// </summary>
        /// <param name="nagiosServices">
        ///     The nagios services.
        /// </param>
        /// <param name="dbName">
        ///     The db name.
        /// </param>
        /// <param name="config"></param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbHealthStateList ToFsDbHealthStateList(
            this NagiosServiceStateViews nagiosServices,
            NagiosConfiguration config)
        {
            if (nagiosServices.IsNull())
            {
                return null;
            }
            var stateList = new FsDbHealthStateList();
            if (nagiosServices.Any())
            {
                stateList.AddRange(nagiosServices.Select(s => s.ToFsDbHealthState(config)));
            }

            return stateList;
        }

        /// <summary>
        ///     The to fs db health state.
        /// </summary>
        /// <param name="view">
        ///     The service state.
        /// </param>
        /// <param name="dbName">
        ///     The db name.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthState" />.
        /// </returns>
        public static FsDbHealthState ToFsDbHealthState(
            this NagiosServiceStateView view,
            NagiosConfiguration config)
        {
            return new FsDbHealthState
            {
                FsKey = $"{view.HostDisplayName}${view.ServiceDisplayName}@{config.GetConfigId()}",
                TopGroup = view.HostGroup,
                Group = view.ServiceGroup,
                DisplayName = view.HostAlias + " " + view.ServiceDisplayName,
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
                Description = view.ServiceDisplayName,
                Host = view.HostDisplayName,
                FullName =
                    $"{view.HostDisplayName}${view.HostAddress}",
                Value = view.ServiceCurrentState,
                RawData = view.RawData,
                ModificationTime = view.StatusUpdateTime,
                UpdateTime = DateTime.Now,
                SourceConnector = "NagiosRepo." + config.GetConfigId()
            };
        }
    }
}