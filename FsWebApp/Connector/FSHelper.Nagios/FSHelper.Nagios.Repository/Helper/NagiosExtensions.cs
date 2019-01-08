using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Foreshow.Helper;
using FSHelper.Nagios.Model;
using log4net;

namespace FSHelper.Nagios.Repository.Helper
{
    public static class NagiosExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetConfigId(this NagiosConfiguration config)
        {
            return "{0}-{1}-{2}".FormatString(config.Mysql.Server, config.Mysql.Database, config.Mysql.UserName);
        }

        public static NagiosServicesCache ToNagiosServicesCache(this NagiosServiceStateViews stateView)
        {
            return new NagiosServicesCache
            {
                NagiosServices = stateView,
                UpdateTime = DateTime.Now
            };
        }

        public static List<NagiosServicePerformanceRawView> ToPerformanceRawViews(
            this NagiosServicePerformanceViews performanceViews)
        {
            var perfRaws = new List<NagiosServicePerformanceRawView>();
            foreach (var perfView in performanceViews)
            {
                foreach (var nagiosPerfValue in perfView.NagiosPerfValues)
                {
                    var perfRaw = new NagiosServicePerformanceRawView().CopyFrom(perfView);
                    perfRaw.Id += nagiosPerfValue.Description;
                    perfRaw.NagiosPerfValue = nagiosPerfValue;
                    perfRaws.Add(perfRaw);
                }
            }
            return perfRaws;
        }

        public static NagiosServicePerformanceView ToPerformanceView(this NagiosServiceStateView stateView)
        {
            var perfView = new NagiosServicePerformanceView();
            perfView = perfView.CopyFrom(stateView);
            return perfView;
        }

        public static NagiosServicePerformanceViews ToPerformanceViews(
            this List<NagiosServiceStateView> nagiosServicesList)
        {
            return new NagiosServicePerformanceViews(nagiosServicesList.Select(s => s.ToPerformanceView()));
        }

        public static NagiosServicePerformanceViews ToPerformanceViews(this NagiosServiceStateViews nagiosServicesList)
        {
            try
            {
                if (nagiosServicesList.IsNull() || !nagiosServicesList.Any())
                {
                    Logger.Warn("ToPerformanceViews Warn: No nagios Service Data?");
                    return new NagiosServicePerformanceViews();
                }
                var perfNotEmpty = nagiosServicesList.Where(p => !p.ServicePerfData.IsEmpty()).ToList();

                if (perfNotEmpty.Any())
                    return new NagiosServicePerformanceViews(perfNotEmpty
                        .Select(s => s.ToPerformanceView()));
            }
            catch (Exception exp)
            {
                Logger.Error("ToPerformanceViews Error".Add(
                    exp.Message
                    ), exp);
            }


            return new NagiosServicePerformanceViews();
        }

        public static List<NagiosPerfValue> GetPerfValues(this string perfData, string mainSplitBy = "&",
            string subSplitBy = "|")
        {
            var nagiosPerfValueList = new List<NagiosPerfValue>();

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
                    var nagiosPerfValue = new NagiosPerfValue(
                        n.TryGetDouble(),
                        unit,
                        description + "@v" + valNum);
                    valNum++;
                    nagiosPerfValueList.Add(nagiosPerfValue);
                }
            }
            return nagiosPerfValueList;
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

        public static NagiosServiceStateViews Filter(this NagiosServiceStateViews serviceStateViews,
            NagiosServiceStateFilter filter)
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
                return filterNode.ToList().ToNagiosServices();
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: Error" + exp.Message, exp);
                return new NagiosServiceStateViews();
            }
        }

        public static NagiosServiceStateViews ToNagiosServices(this List<NagiosServiceStateView> nagiosServicesList)
        {
            return new NagiosServiceStateViews(nagiosServicesList);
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