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
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Repository.Models;

    using log4net;

    #endregion

    /// <summary>
    /// The nagios extensions.
    /// </summary>
    public static class NagiosExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        [Obsolete("Please Use: NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, FsNagiosConfiguration>(connector)")]
        public static FsNagiosConfiguration ToFsNagiosConfiguration(this NagiosConnectorConfiguration connector)
        {
            return new FsNagiosConfiguration(
                server:connector.MysqlServer,
                port:connector.MysqlPort,
                database:connector.MysqlDatabase,
                username:connector.MysqlUsername,
                password:connector.MysqlPassword.Decrypt()
                )
                       {
                           CacheDatabaseTime = TimeSpan.FromMinutes(connector.CacheDatabaseMinute) ,
                           //CacheFolder = connector.CacheFolder,
                       };
        }

        [Obsolete("Please Use: NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConfiguration>(connecto)")]
        public static NagiosConfiguration ToNagiosConfiguration(this NagiosConnectorConfiguration connector)
        {
            return new NagiosConfiguration(connector.MysqlServer,
                connector.MysqlPort,
                connector.MysqlDatabase,
                connector.MysqlUsername,
                connector.MysqlPassword.Decrypt())
            {
                CacheDatabaseTime = TimeSpan.FromMinutes(connector.CacheDatabaseMinute),
                CacheFolder = connector.CacheFolder,
            };
        }

        /// <summary>
        /// The get health state list.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <returns>
        /// The <see cref="FsDbHealthStateList"/>.
        /// </returns>
        public static FsDbHealthStateList GetHealthStateList(this FsNagiosConfiguration config)
        {
            var healthStateList = new FsDbHealthStateList();
            if (config.IsComplete)
            {
                var nagiosEngine = new NagiosEngine(config.ToNagiosConfiguration());

                //Todo: get filter from webappRepo.
                var healthStateData = nagiosEngine.GetAllNagiosHealthStateData(config.DefaultServiceStateFilters);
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

        /// <summary>
        /// The get db performance list.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <returns>
        /// The <see cref="FsDbPerformanceList"/>.
        /// </returns>
        public static FsDbPerformanceList GetDbPerformanceList(this FsNagiosConfiguration config)
        {
            var perfList = new FsDbPerformanceList();
            if (config.IsComplete)
            {
                var nagiosEngine = new NagiosEngine(config.ToNagiosConfiguration());
                var perfData = nagiosEngine.GetAllNagiosPerformanceData(config.DefaultPerformanceFilters);
                if(perfData.IsNotNull() && perfData.Any())
                {
                    perfList.AddRange(perfData);
                }
            }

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
            return "{0}.{1}.{2}".FormatString(config.MySql.Server, config.MySql.Port, config.MySql.Database);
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