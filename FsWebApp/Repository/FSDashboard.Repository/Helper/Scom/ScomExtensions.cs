using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Repository.Helper.Scom
{
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FSHelper.Scom.Repository.Model;

    using global::FsDashboard.Repository.Models;

    using log4net;

    public static class ScomExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        
        public static FsDbPerformanceList GetDbPerformanceList(this FsScomConfiguration config)
        {
            var perfList = new FsDbPerformanceList();
            if (config.IsComplete)
            {
                var scomEngine = new ScomEngine(config.ToScomConfiguration());
                var scomPerfData = scomEngine.GetAllScomPerformance(config.DefaultPerformanceFilter);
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
            return "{0}.{1}".FormatString(config.DbSetting.DataSource, config.DbSetting.Database);
        }
    }
}
