using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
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
                foreach (var icingaPerfValue in perfView.IcingaPerfValues)
                {
                    var perfRaw = new IcingaServicePerformanceRawView().CopyFrom(perfView);
                    perfRaw.Id += icingaPerfValue.Description;
                    perfRaw.IcingaPerfValue = icingaPerfValue;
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
                var perfNotEmpty = icingaServicesList.Where(p => !p.ServicePerfData.IsEmpty()).ToList();

                if (perfNotEmpty.Any())
                    return new IcingaServicePerformanceViews(perfNotEmpty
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

        public static List<IcingaPerfValue> GetPerfValues(this string perfData, string mainSplitBy = "&",
            string subSplitBy = "|")
        {
            var icingaPerfValueList = new List<IcingaPerfValue>();

            foreach (var perfDic in perfData.PerfDataToDictionary(mainSplitBy, subSplitBy))
            {
                var description = perfDic.Key;
                var unit = string.Empty;
                var valNum = 0;

                foreach (var s in perfDic.Value.Split("|"))
                {
                    if (s.IsEmpty() || s.Contains(":"))
                    {
                        valNum++; //get next;
                        continue;
                    }
                    var pattern = @"^(([\.|\d]+\.?\d*)([Ee][+-]?(\d+))?)\s?(.*?)$";
                    var mt = s.RegMatch(pattern);
                    var n = mt.Groups[1].Value;

                    if ((mt.Groups[5].Value).Length > 0)
                    {
                        unit = mt.Groups[5].Value;
                    }

                    if (!n.Match(@"\d+"))
                    {
                        valNum++; //get next;
                        continue;
                    }
                    var icingaPerfValue = new IcingaPerfValue(
                        n.TryGetDouble(),
                        unit,
                        description + "@v" + valNum);
                    valNum++;
                    icingaPerfValueList.Add(icingaPerfValue);
                }
            }
            return icingaPerfValueList;
        }

        public static Dictionary<string, string> PerfDataToDictionary(this string perfData, string mainSplitBy = "&",
            string subSplitBy = "|")
        {
            if (perfData == null)
                throw new ArgumentNullException("perfData");

            if (perfData.Length == 0)
                return new Dictionary<string, string>();

            //return perfData
            //    .PerfDataToQueryString()
            //    .Split(new[] {'&', ';'}, StringSplitOptions.RemoveEmptyEntries)
            //    .Select(kvp => kvp.Split(new[] {'='}, StringSplitOptions.RemoveEmptyEntries))
            //    .ToDictionary(kvp => kvp[0],
            //        kvp => kvp.Length > 2 ? string.Join("=", kvp, 1, kvp.Length - 1) : (kvp.Length > 1 ? kvp[1] : ""));

            var data = PerfDataToQueryString(perfData)
                    .Split(new[] { '&', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(kvp => kvp.Split(new[] { '=' }, StringSplitOptions.RemoveEmptyEntries));
            var perfDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                //https://stackoverflow.com/questions/3319016/convert-list-to-dictionary-using-linq-and-not-worrying-about-duplicates
                foreach (var d in data)
                {
                    perfDic[d[0]] = d.Length > 2 ? string.Join("=", d, 1, d.Length - 1) :
                        d.Length > 1 ? d[1] : "";

                }
                //perfDic = data
                //     .ToDictionary(
                //         kvp => kvp[0],
                //         kvp =>
                //             kvp.Length > 2 ? string.Join("=", kvp, 1, kvp.Length - 1) : (kvp.Length > 1 ? kvp[1] : ""));
            }
            catch (Exception exp)
            {
                Logger.Error($"PerfDataToDictionary: Error: {data.ToJsonNullIgnore()} ", exp);
                return perfDic;
            }
            return perfDic;
        }

        public static string PerfDataToQueryString(this string perfData, string mainSplitBy = "&",
            string subSplitBy = "|")
        {
            if (perfData == null)
                throw new ArgumentNullException("perfData");
            if (perfData.Length == 0) return string.Empty;

            var patternKeySpace = @".+?=.+?\s+";
            var perfList = new List<string>();

            perfData += " "; //add last space.
            foreach (Match regMatch in perfData.RegMatchs(patternKeySpace))
            {
                perfData.Replace(regMatch.Value, string.Empty);
                perfList.Add(regMatch.Value.Trim()
                    .Replace(";", subSplitBy)
                    .Replace(" ", "_")
                    .Replace("'", string.Empty)
                    );
            }
            return perfList.Join("&");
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