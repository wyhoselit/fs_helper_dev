// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The nagios extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Nagios.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.Remoting.Messaging;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Helpers;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The nagios extensions.
    /// </summary>
    public static class NagiosExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public static bool IsComplete(this NagiosConnectorConfiguration config)
        {
            return
                !(config.MysqlServer.IsEmpty() 
                || config.MysqlDatabase.IsEmpty() || config.MysqlPort <= 0
                  || config.MysqlUsername.IsEmpty() || config.MysqlPassword.IsEmpty());
        }

        public static FsDbHealthStateList GetHealthStateList(this NagiosConnectorConfiguration config,IWebAppRepository webAppRepo)
        {
            var healthStateList = new FsDbHealthStateList();
            if (config.IsComplete())
            {
                var nagiosConfig = NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration,NagiosConfiguration>(config);
                var nagiosEngine = new NagiosEngine(nagiosConfig);
                //var nagiosFilters = webAppRepo.GetNagiosHealthStateFilters(config.Id);

                //Todo: get filter from webappRepo.
                var filters = new List<NagiosServiceStateFilter>();
                
                var healthStateData = nagiosEngine.GetAllNagiosHealthStateData(filters);
                if (healthStateData.IsNotNull() && healthStateData.Any())
                {
                    healthStateList.AddRange(healthStateData);
                }

            }
            //Logger.Debug("Nagios Config:".Add(
            //    config.ToJson(JsonFormatting.Indented)
            //    ));
            //Logger.Debug("NagiosEngine:" + healthStateList.Count);
            return healthStateList;
        }

        public static FsDbPerformanceList GetDbPerformanceList(this NagiosConnectorConfiguration config, IWebAppRepository webAppRepo)
        {
            return Task.Run(() => GetDbPerformanceListAsync(config, webAppRepo)).Result;
         }

        public static async Task<FsDbPerformanceList> GetDbPerformanceListAsync(this NagiosConnectorConfiguration config, IWebAppRepository webAppRepo)
        {
            var perfList = new FsDbPerformanceList();

            
            if (config.IsComplete())
            {
                var nagiosConfig = NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConfiguration>(config);
               
                 var nagiosEngine = new NagiosEngine(nagiosConfig);
                //Todo: get filter from webappRepo.
                var filters = new List<NagiosServiceStateFilter>();

                var perfData = nagiosEngine.GetAllNagiosPerformanceData(filters);
                config.NumberOfPerformance = perfData.Count;

                if (perfData.IsNotNull() && perfData.Any())
                {
                    config.NumberOfRetry = 0;
                    perfList.AddRange(perfData);
                }
                else
                {
                    config.NumberOfRetry++;
                }
            }
            else
            {
                config.CanConnect = false;
                config.NumberOfRetry++;
            }
            config.LastUpdateTime = DateTime.Now;
            var nagisConfigView =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>(
                    config);
            webAppRepo.SaveNagiosConfiguration(nagisConfigView);

            return perfList;
        }

        /// <summary>
        /// The get config id.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string GetConfigId(this NagiosConfiguration config)
        {
            return "{0}.{1}.{2}".FormatString(config.Mysql.Server, config.Mysql.Port, config.Mysql.Database);
        }

        /// <summary>
        /// The to fs db health state list.
        /// </summary>
        /// <param name="nagiosServices">
        /// The nagios services.
        /// </param>
        /// <param name="dbName">
        /// The db name.
        /// </param>
        /// <param name="config"></param>
        /// <returns>
        /// The <see cref="FsDbHealthStateList"/>.
        /// </returns>
        public static FsDbHealthStateList ToFsDbHealthStateList(
            this NagiosServiceStateViews nagiosServices, 
           NagiosConfiguration config)
        {
            if (nagiosServices.IsNull()) return null;
            var stateList = new FsDbHealthStateList();
            if (nagiosServices.Any())
            {
                stateList.AddRange(nagiosServices.Select(s => s.ToFsDbHealthState(config)));
            }
            
            return stateList;
        }

        public static FsDbPerformanceList ToFsDbPerformanceList(
            this List<NagiosServicePerformanceRawView> nagiosPerfRaw,
           NagiosConfiguration config)
        {
            if (nagiosPerfRaw.IsNull()) return null;
            var perfList = new FsDbPerformanceList();
            if (nagiosPerfRaw.Any())
            {
                perfList.AddRange(nagiosPerfRaw.Select(s => s.ToFsDbPerformance(config)));
            }
            
            return perfList;
        }


        /// <summary>
        /// The to fs db health state.
        /// </summary>
        /// <param name="serviceState">
        /// The service state.
        /// </param>
        /// <param name="dbName">
        /// The db name.
        /// </param>
        /// <returns>
        /// The <see cref="FsDbHealthState"/>.
        /// </returns>
        public static FsDbHealthState ToFsDbHealthState(this NagiosServiceStateView serviceState, NagiosConfiguration config)
        {
            return new FsDbHealthState
                       {
                           Group = serviceState.HostGroup, 
                           DisplayName = serviceState.HostAlias + " " + serviceState.ServiceDisplayName, 
                           AlertState =
                               (serviceState.ServiceCurrentState == 0)
                                   ? AlertState.OnLine
                                   : AlertState.OffLine, 
                           HostAlias = serviceState.HostAlias, 
                           MonitorName = serviceState.ServiceDisplayName, 
                           Description = serviceState.ServiceOutput, 
                           Host = serviceState.HostDisplayName, 
                           FullName =
                               "{0}${1}".FormatString(
                                   serviceState.HostDisplayName, 
                                   serviceState.HostAddress), 
                           Value = serviceState.ServiceCurrentState, 
                           RawData = serviceState.RawData, 
                           ModificationTime = serviceState.StatusUpdateTime, 
                           SourceConnector = "NagiosRepo." + config.GetConfigId()
                       };
        }

        public static FsDbPerformance ToFsDbPerformance(this NagiosServicePerformanceRawView perfRawView, NagiosConfiguration config)
        {
            return new FsDbPerformance()
            {
                Group = perfRawView.HostGroup,
                DisplayName = perfRawView.HostAlias + " " + perfRawView.ServiceDisplayName + " "+ perfRawView.NagiosPerfValue.Description ,
                AlertState =
                    (perfRawView.ServiceCurrentState == 0)
                        ? AlertState.OnLine
                        : AlertState.OffLine,
                HostAlias = perfRawView.HostAlias,
                MonitorName = perfRawView.ServiceDisplayName,
                Description =  perfRawView.ServicePerfData +" "+ perfRawView.ServiceOutput,
                Host = perfRawView.HostDisplayName,
                FullName =
                    perfRawView.HostDisplayName +"$"+ perfRawView.HostAddress +"$"+perfRawView.NagiosPerfValue.Description,
                Value = perfRawView.NagiosPerfValue.Amount,
                ObjectName = perfRawView.NagiosPerfValue.Description,
                Unit = perfRawView.NagiosPerfValue.Unit,
                RawData = perfRawView.RawData,
                ModificationTime = perfRawView.StatusUpdateTime,
                SourceConnector = "NagiosRepo." + config.GetConfigId()
            };
        }

    }
}