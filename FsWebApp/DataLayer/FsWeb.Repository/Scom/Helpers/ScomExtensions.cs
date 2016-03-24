namespace FsWeb.Repository.Scom.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers.FsDashboard;

    using FSHelper.Scom.Model;

    using global::FsDashboard.Model;
    using global::FsDashboard.Repository;

    using log4net;

    #endregion

    public static class ScomExtensions
    {
        public static string ConfigId(this ScomConnectorConfiguration config)
        {
            return "{0}{1}{2}".FormatString(
                config.ScomDbDataSource,
                config.ScomDbDatabase,
                config.ScomDbIntegratedSerurity ? "Integrated" : config.ScomDbUsername);
        }

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsDbHealthStateList GetHealthStateList(
            this ScomConnectorConfiguration config,
            IWebAppRepository webRepo)
        {
            var healthStateList = new FsDbHealthStateList();
            if (config.IsComplete)
            {
                var scomConfig = ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConfiguration>(config);
                var scomEngine = new ScomEngine(scomConfig);
                var filters = new List<ScomPerformanceDataFilter>();
                //Todo: Get All healthState;
                //healthStateList.AddRange();
            }
            return healthStateList;
        }

        public static FsDbPerformanceList GetDbPerformanceList(
            this ScomConnectorConfiguration config,
            IWebAppRepository webAppRepo)
        {
            return AsyncHelper.RunSync(() => GetDbPerformanceListAsync(config, webAppRepo));
        }

        public static async Task<FsDbPerformanceList> GetDbPerformanceListAsync(
            this ScomConnectorConfiguration config,
            IWebAppRepository webAppRepo)
        {
            try
            {
                var perfList = new FsDbPerformanceList();
                if (config.IsComplete)
                {
                    var scomConfig = ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConfiguration>(config);
                    var scomEngine = new ScomEngine(scomConfig);
                    //Todo: get filter from webappRepo.

                    var filters = new List<ScomPerformanceDataFilter>();
                    var perfData = await scomEngine.GetAllScomPerformanceAsync(filters);
                    if (perfData.IsNotNull() && perfData.Any())
                    {
                        config.NumberOfPerformance = perfData.Count;
                        config.LastPerformanceTime = perfData.Max(m => m.ModificationTime);
                        config.NumberOfRetry = 0;
                        perfList.AddRange(perfData);
                    }
                    else
                    {
                        config.Message = "No Data Return.";
                        config.NumberOfRetry++;
                    }
                }
                else
                {
                    config.CanConnect = false;
                    config.NumberOfRetry++;
                }
                config.LastUpdateTime = DateTime.Now;
                await webAppRepo.SaveScomConnectorConfigAsync(config);

                return perfList;
            }
            catch (Exception exp)
            {
                Logger.Error("GetDbPerformanceListAsync Error.", exp);
            }
            return null;
        }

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
       


        public static AlertState ToAlertState(this int healthState)
        {
            switch (healthState)
            {
                case 1:
                    return AlertState.Critical;
                case 2:
                    return AlertState.Warning;
                case 3:
                    return AlertState.Critical;
                default:
                    return AlertState.Unknown;
            }
        }

        public static FsDbPerformance ToFsDbPerformance(
            this ScomPerformanceDataView scomPerfView,
            ScomConfiguration config)
        {
            return new FsDbPerformance
                       {
                           Guid = scomPerfView.ManagedEntityId,
                           IsAvailable = scomPerfView.EntityIsAvailable,
                           InMaintenance = scomPerfView.EntityInMaintenanceMode,
                           Group = scomPerfView.GroupDisplayNames,
                           DisplayName = scomPerfView.EntityDisplayName,
                           AlertState = scomPerfView.EntityHealthState.ToAlertState(),
                           HostAlias = scomPerfView.TopLevelHostDisplayName.RegReplace(@"\..*",""),
                           FullName = scomPerfView.EntityFullName,
                           MonitorName = scomPerfView.RuleDisplayName,
                           Description = scomPerfView.EntityFullName + " " + scomPerfView.RuleDescription,
                           Host = scomPerfView.TopLevelHostDisplayName,
                           HostPath = scomPerfView.EntityPath,
                           Value = scomPerfView.LastSampledValue ?? -1,
                           ObjectName =
                               scomPerfView.ObjectName + ";" + scomPerfView.CounterName + ";"
                               + scomPerfView.InstanceName,
                           ModificationTime = scomPerfView.LastModified,
                           SourceConnector = "ScomRepo." + config.ScomDb.GetConfigId()
                       };
        }

        [Obsolete("Use ScomAutoMapperConfig")]
        public static ScomConfiguration ToScomConfiguration(this FsScomConfiguration fsConfig)
        {
            if (fsConfig.IsNull() || !fsConfig.IsComplete)
            {
                return null;
            }
            var dbsetting = new DbSetting
                                {
                                    Database = fsConfig.ScomDatabase,
                                    DataSource = fsConfig.ScomDataSource,
                                    IntegratedSecuity = fsConfig.ScomIntegratedSerurity,
                                    UserName = fsConfig.ScomUsername,
                                    Password = fsConfig.ScomPassword.Decrypt()
                                };
            return new ScomConfiguration(dbsetting)
                       {
                           CacheDatabaseTime = fsConfig.CacheDatabaseTime,
                           CacheFolder = fsConfig.CacheFolder
                       };
        }
    }
}