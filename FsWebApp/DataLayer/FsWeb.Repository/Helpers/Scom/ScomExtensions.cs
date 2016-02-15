namespace FsWeb.Repository.Helpers.Scom
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;
    using FsWeb.Repository.Scom.Helpers;

    using FSHelper.Scom.Model;

    using global::FsDashboard.Repository;
    using global::FsDashboard.Model;

    using log4net;

    public static class ScomExtensions
    {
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

        public static FsDbPerformanceList GetDbPerformanceList(this ScomConnectorConfiguration config, IWebAppRepository webAppRepo)
        {
            var perfList = new FsDbPerformanceList();
            if (config.IsComplete)
            {
                var scomConfig = ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConfiguration>(config);
                var scomEngine = new ScomEngine(scomConfig);
                var filters = new List<ScomPerformanceDataFilter>();
                var scomPerfData = scomEngine.GetAllScomPerformance(filters);
                if (scomPerfData.IsNotNull() && scomPerfData.Any())
                {
                    perfList.AddRange(scomPerfData);
                }
            }
            return perfList;
        }

        public static FsDbPerformanceList ToFsDbPerformanceList(this ScomPerformanceDataViews scomPerfViews, ScomConfiguration config)
        {
            if (scomPerfViews.IsNull()) return null;
            var perfList = new FsDbPerformanceList();
            if (scomPerfViews.Any())
            {
                perfList.AddRange(
                    scomPerfViews.Select(s => s.ToFsDbPerformance(config))
                    );
            }
            return perfList;
        }

        public static AlertState ToAlertState(this int healthState)
        {
            switch (healthState)
            {
                case 1 : return AlertState.Critical;
                case 2: return AlertState.Warning;
                case 3: return AlertState.Critical;
                default: return AlertState.Unknown;
            }
        }

        public static FsDbPerformance ToFsDbPerformance(this ScomPerformanceDataView scomPerfView, ScomConfiguration config)
        {
            return new FsDbPerformance()
                       {
                           Id = scomPerfView.ManagedEntityId,
                           IsAvailable = scomPerfView.EntityIsAvailable,
                           IsMaintenance = scomPerfView.EntityInMaintenanceMode,
                           Group = scomPerfView.GroupDisplayNames,
                           DisplayName = scomPerfView.EntityDisplayName,
                           AlertState = scomPerfView.EntityHealthState.ToAlertState(),
                           HostAlias = scomPerfView.TopLevelHostDisplayName,
                           FullName = scomPerfView.EntityFullName,
                           MonitorName = scomPerfView.RuleDisplayName,
                           Description =
                               scomPerfView.EntityFullName + " " + scomPerfView.RuleDescription,
                           Host = scomPerfView.TopLevelHostDisplayName,
                           HostPath = scomPerfView.EntityPath,
                           Value = scomPerfView.LastSampledValue ?? -1,
                           ObjectName = scomPerfView.ObjectName + "|" + scomPerfView.CounterName + "|"
                               + scomPerfView.InstanceName,
                           ModificationTime = scomPerfView.LastModified,
                           SourceConnector = "ScomRepo." + config.GetConfigId(),
                           
                       };
        }

        [Obsolete("Use ScomAutoMapperConfig")]
        public static ScomConfiguration ToScomConfiguration(this FsScomConfiguration fsConfig)
        {
            if(fsConfig.IsNull() || !fsConfig.IsComplete) return null;
            var dbsetting = new DbSetting()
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
        public static string GetConfigId(this ScomConfiguration config)
        {
            return "{0}.{1}".FormatString(config.ScomDb.DataSource, config.ScomDb.Database);
        }
    }
}
