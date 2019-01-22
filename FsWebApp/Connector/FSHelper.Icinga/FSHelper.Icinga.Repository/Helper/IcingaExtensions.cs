using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FSHelper.Icinga.Model;
using log4net;

namespace FSHelper.Icinga.Repository.Helper
{
    public static class IcingaExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetConfigId(this IcingaConfiguration config)
        {
            return "{0}-{1}-{2}".FormatString(config.Mysql.Server, config.Mysql.Database, config.Mysql.UserName);
        }

        public static IcingaServicesCache ToIcingaServicesCache(this IcingaServiceStateViews stateView)
        {
            return new IcingaServicesCache
            {
                IcingaServices = stateView,
                UpdateTime = DateTime.Now
            };
        }

        public static List<IcingaServicePerformanceRawView> ToPerformanceRawViews(
            this IcingaServicePerformanceViews performanceViews)
        {
            var perfRaws = new List<IcingaServicePerformanceRawView>();
            foreach (var perfView in performanceViews)
            {
                foreach (var icingaPerfValue in perfView.PerfValues)
                {
                    var perfRaw = new IcingaServicePerformanceRawView().CopyFrom(perfView);
                    perfRaw.Id += icingaPerfValue.Description;
                    perfRaw.PerfValue = icingaPerfValue;
                    perfRaws.Add(perfRaw);
                }
            }
            return perfRaws;
        }

        public static IcingaServicePerformanceView ToPerformanceView(this IcingaServiceStateView stateView)
        {
            var perfView = new IcingaServicePerformanceView();
            perfView = perfView.CopyFrom(stateView);
            return perfView;
        }

        public static IcingaServicePerformanceViews ToPerformanceViews(
            this List<IcingaServiceStateView> icingaServicesList)
        {
            return new IcingaServicePerformanceViews(icingaServicesList.Select(s => s.ToPerformanceView()));
        }

        public static IcingaServicePerformanceViews ToPerformanceViews(this IcingaServiceStateViews icingaServicesList)
        {
            try
            {
                if (icingaServicesList.IsNull() || !icingaServicesList.Any())
                {
                    Logger.Warn("ToPerformanceViews Warn: No icinga Service Data?");
                    return new IcingaServicePerformanceViews();
                }
                //var perfNotEmpty = icingaServicesList.Where(p => !p.ServicePerfData.IsEmpty()).ToList();

                return new IcingaServicePerformanceViews(icingaServicesList
                    .Select(s => s.ToPerformanceView()));
            }
            catch (Exception exp)
            {
                Logger.Error("ToPerformanceViews Error".Add(
                    exp.Message
                    ), exp);
            }


            return new IcingaServicePerformanceViews();
        }

        public static IcingaServiceStateViews Filter(this IcingaServiceStateViews serviceStateViews,
            IcingaServiceStateFilter filter)
        {
            try
            {
                if (filter.IsNull()) return serviceStateViews;
                if (filter.IsEmpty) return serviceStateViews;

                var filterNode = serviceStateViews
                    .Where(
                        s => (
                            (filter.HostAlias.IsNull() || !filter.HostAlias.Any())
                            || filter.HostAlias.Trim()
                                .Split(filter.SplitBy)
                                .Any(
                                    f => s.HostAlias.Match(f))
                            )
                             && (
                                 (filter.HostGroup.IsNull() || !filter.HostGroup.Any())
                                 || filter.HostGroup.Trim()
                                     .Split(filter.SplitBy)
                                     .Any(f => s.HostGroup.Match(f))
                                 )
                             && (
                                 (filter.ServiceDisplayName.IsNull() || !filter.ServiceDisplayName.Any())
                                 || filter.ServiceDisplayName.Trim()
                                     .Split(filter.SplitBy)
                                     .Any(f => s.ServiceDisplayName.Match(f))
                                 )
                             && (
                                 (filter.HostAddress.IsNull() || !filter.HostAddress.Any())
                                 || filter.HostAddress.Trim()
                                     .Split(filter.SplitBy)
                                     .Any(f => s.HostAddress.Match(f))
                                 )
                             && (
                                 filter.ServiceCurrentStateRange.IsNull()
                                 || filter.ServiceCurrentStateRange.Includes(s.ServiceCurrentState)
                                 )
                             && (
                                 (filter.ServiceOutput.IsNull() || !filter.ServiceOutput.Any())
                                 || filter.ServiceOutput.Trim()
                                     .Split(filter.SplitBy)
                                     .Any(f => s.ServiceOutput.Match(f))
                                 )
                             && (
                                 (filter.ServicePerfData.IsNull() || !filter.ServicePerfData.Any())
                                 || filter.ServicePerfData.Trim()
                                     .Split(filter.SplitBy)
                                     .Any(f => s.ServicePerfData.Match(f))
                                 )
                             && (
                                 filter.ServiceUpdateRange.IsNull()
                                 || filter.ServiceUpdateRange.ToTimeRange().HasInside(s.StatusUpdateTime)
                                 )
                    );
                return filterNode.ToList().ToIcingaServices();
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: Error" + exp.Message, exp);
                return new IcingaServiceStateViews();
            }
        }

        public static IcingaServiceStateViews ToIcingaServices(this List<IcingaServiceStateView> icingaServicesList)
        {
            return new IcingaServiceStateViews(icingaServicesList);
        }

        public static string ToConnectionString(this MysqlDbSetting dbSetting)
        {
            //https://www.connectionstrings.com/mysql/
            return "server={0};port={1};database={2};uid={3};Pwd={4};".FormatString(
                dbSetting.Server, dbSetting.Port, dbSetting.Database, dbSetting.UserName, dbSetting.Password
                );
        }
    }
}